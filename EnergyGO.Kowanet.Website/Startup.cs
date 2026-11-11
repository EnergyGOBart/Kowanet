using EnergyGO.Kowanet.Website.Common;
using EnergyGO.Kowanet.Website.Controllers;
using EnergyGO.Kowanet.Website.Models.Options;
using EnergyGO.Kowanet.Website.Services;
using EnergyGO.Kowanet.Website.Validation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Localization.Routing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Rewrite;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.RateLimiting;
using System.Threading.Tasks;

namespace EnergyGO.Kowanet.Website
{
    public partial class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            // Telemetry is sent to Application Insights in every environment (e.g. a test slot) that has
            // the following app setting. Without it (e.g. when running locally) nothing is collected.
            //  APPLICATIONINSIGHTS_CONNECTION_STRING=<Your Connection String>
            if (!string.IsNullOrWhiteSpace(Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]))
            {
                // Calls to Lettermint (HTTP) and Blob Storage (Azure SDK) are collected automatically.
                services.AddApplicationInsightsTelemetry();
            }

            // Enable MVC
            var mvc = services.AddControllersWithViews(options =>
            {
                // Add localization pipeline
                options.Filters.Add(new MiddlewareFilterAttribute(typeof(LocalizationPipeline)));
            });

            // Adds a single data annotations resource file
            mvc.AddDataAnnotationsLocalization(options =>
            {
                options.DataAnnotationLocalizerProvider = (type, factory) =>
                {
                    return factory.Create(typeof(ValidationMessages));
                };
            });

            ApplicationOptions(services);
            EnableLocalization(services);
            EnableForwardedHeaders(services);
            EnableRateLimiting(services);
            DependencyInjection(services);
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILogger<Startup> logger,
            IEmailSender emailSender, IOptions<EmailOptions> mailOptions, IOptions<StorageOptions> storageOptions)
        {
            CheckConfiguration(logger, emailSender, mailOptions.Value, storageOptions.Value);

            // Must run first, so the scheme and client IP from the Azure front end are used.
            app.UseForwardedHeaders();

            // The site is served from the domain without www only, www.* is permanently redirected to it.
            app.UseRewriter(new RewriteOptions().AddRedirectToNonWwwPermanent());

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseStatusCodePagesWithRedirects("/Error/{0}");
                app.UseExceptionHandler("/Error/Unknown");

                // [NwebSec] Registered before static files to always set header
                app.UseHsts(hsts => hsts.MaxAge(365));
            }

            app.UseXContentTypeOptions();
            app.UseReferrerPolicy(opts => opts.NoReferrer());

            app.UseStaticFiles();

            // [NwebSec] Registered after static files, to set headers for dynamic content.
            app.UseXfo(xfo => xfo.Deny());
            app.UseRedirectValidation(opts => // Register this earlier if there's middleware that might redirect.
            {
                opts.AllowedDestinations(ResultsController.WikiUrl);
            });
            ConfigureCsp(app);

            app.UseRouting();
            app.UseRateLimiter();

            app.UseEndpoints(endpoints =>
            {
                // Localization
                endpoints.MapControllerRoute(
                    name: "localization",
                    pattern: "{culture=nl}/{controller=Home}/{action=Index}/{id?}");

                // Default route
                endpoints.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }

        /// <summary>
        ///    Read application properties from the appsettings.json file
        /// </summary>
        /// <param name="services"></param>
        private void ApplicationOptions(IServiceCollection services)
        {
            services.AddOptions();
            services.Configure<EmailOptions>(Configuration.GetSection("Lettermint"));
            services.Configure<StorageOptions>(Configuration.GetSection("Storage"));
        }

        /// <summary>
        ///    Logs an error for every required setting that is missing, so a misconfigured
        ///    deployment shows up in the log at startup instead of on first use. The app
        ///    still starts: pages that don't need the setting keep working.
        /// </summary>
        private static void CheckConfiguration(ILogger logger, IEmailSender emailSender, EmailOptions mail, StorageOptions storage)
        {
            var settings = new Dictionary<string, string>
            {
                ["Lettermint:Recipient"] = mail.Recipient,
                ["Storage:ConnectionString"] = storage.ConnectionString,
                ["Storage:ContainerName"] = storage.ContainerName,
            };

            foreach (var setting in settings)
            {
                // appsettings.json holds a placeholder for secrets that are set in Azure.
                if (string.IsNullOrWhiteSpace(setting.Value) || setting.Value == "<ReplacedInAzure>")
                {
                    LogSettingMissing(logger, setting.Key, setting.Key.Replace(":", "__", StringComparison.Ordinal));
                }
            }

            // The token is also checked for its format (lm_...).
            if (!emailSender.IsConfigured)
            {
                LogSettingMissing(logger, "Lettermint:ProjectToken", "Lettermint__ProjectToken");
            }
        }

        [LoggerMessage(Level = LogLevel.Error, Message = "Setting {Setting} is missing or invalid (app setting {AppSetting})")]
        private static partial void LogSettingMissing(ILogger logger, string setting, string appSetting);

        /// <summary>
        ///    Trusts the X-Forwarded-For/-Proto headers set by the Azure App Service front end,
        ///    which terminates TLS before forwarding the request to the app.
        /// </summary>
        /// <param name="services"></param>
        private static void EnableForwardedHeaders(IServiceCollection services)
        {
            services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

                // The App Service front ends are not on a fixed address. Only the last
                // forwarded value (added by the front end itself) is used.
                options.KnownIPNetworks.Clear();
                options.KnownProxies.Clear();
            });
        }

        /// <summary>
        ///    Limits how often a single client can post the contact form.
        /// </summary>
        /// <param name="services"></param>
        private static void EnableRateLimiting(IServiceCollection services)
        {
            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy(ContactController.RateLimitPolicy, context =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 5,
                            Window = TimeSpan.FromMinutes(10)
                        }));
                options.OnRejected = (context, cancellationToken) =>
                {
                    // The client IP is personal data, so only the path is logged.
                    var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Startup>>();
                    LogRateLimited(logger, context.HttpContext.Request.Path);
                    return ValueTask.CompletedTask;
                };
            });
        }

        [LoggerMessage(Level = LogLevel.Warning, Message = "Rate limit exceeded for {Path}")]
        private static partial void LogRateLimited(ILogger logger, string path);

        /// <summary>
        ///    Configures the dependency injection.
        /// </summary>
        /// <param name="services"></param>
        private static void DependencyInjection(IServiceCollection services)
        {
            services.AddSingleton<IEmailSender, EmailSender>();
        }

        /// <summary>
        ///    Enables localization.
        /// </summary>
        /// <param name="services"></param>
        private static void EnableLocalization(IServiceCollection services)
        {
            // Defines the supported cultures
            var supportedCultures = new[]
            {
                new CultureInfo("nl"),
                new CultureInfo("en"),
            };

            // Configures the localization options.
            var localizationOptions = new RequestLocalizationOptions()
            {
                DefaultRequestCulture = new RequestCulture(culture: "nl-NL", uiCulture: "nl-NL"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures
            };

            /* Providers to determine a culture for each request, in order. The site uses no
             * cookies, so the cookie provider is not used.
             *   1. The route path (/en/...)
             *   2. The query string (?culture=en-US&ui-culture=en-US)
             *   3. The Accept-Language header
             *   4. The default culture
             */
            localizationOptions.RequestCultureProviders = new List<IRequestCultureProvider>()
            {
                // Gets the culture from the route path (url).
                new RouteDataRequestCultureProvider() { Options = localizationOptions },

                // Get the culture from the query data (?culture=en-US&ui-culture=en-US)
                new QueryStringRequestCultureProvider() {Options = localizationOptions},

                // Gets the culture from the Accept-language header
                new AcceptLanguageHeaderRequestCultureProvider() {Options = localizationOptions }
            };

            // Add the RequestLocalizationOptions to the services
            services.AddSingleton(localizationOptions);

            /* Enable the Razor View Engine to search for Localized views.
             * It looks in subfolders, i.e.
             *    Views/Controller/en/Action
             *    Views/Shared/en/
             */
            services.Configure<RazorViewEngineOptions>(options =>
            {
                options.ViewLocationExpanders.Add(new LanguageViewLocationExpander(LanguageViewLocationExpanderFormat.SubFolder));
            });

            // Add resource files for localization.
            // Resource file are named ResourcePath/<resource>_en.resx
            services.AddLocalization(options => options.ResourcesPath = "Resources");
        }

        /// <summary>
        ///    Configure content security protocol (CSP).
        /// </summary>
        /// <param name="app"></param>
        private static void ConfigureCsp(IApplicationBuilder app)
        {
            app.UseCsp(options => options
               .DefaultSources(s => s.Self())
                .FrameSources(s => s.CustomSources("https://www.youtube-nocookie.com"))  // Forward compatibility
                .ChildSources(s => s.CustomSources("https://www.youtube-nocookie.com"))  // Backward compatibility
            );
            //               .ReportUris(r => r.Uris("/report")));

            //            app.UseCspReportOnly(options => options
            //                .DefaultSources(s => s.Self())
            //                .ImageSources(s => s.None()));
        }
    }
}
