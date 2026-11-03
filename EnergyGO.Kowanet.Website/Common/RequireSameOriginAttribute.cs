using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;

namespace EnergyGO.Kowanet.Website.Common
{
    /// <summary>
    ///    Rejects form posts that a browser sends from another site (cross-site request forgery).
    ///    Replaces the antiforgery token, which needs a cookie; this check uses request headers only.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed partial class RequireSameOriginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var request = context.HttpContext.Request;
            if (!IsSameOrigin(request))
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<RequireSameOriginAttribute>>();
                LogRejected(logger, request.Path, request.Headers["Sec-Fetch-Site"].ToString(), request.Headers.Origin.ToString());
                context.Result = new BadRequestResult();
            }
        }

        [LoggerMessage(Level = LogLevel.Warning, Message = "Rejected cross-site post to {Path} (Sec-Fetch-Site: {FetchSite}, Origin: {Origin})")]
        private static partial void LogRejected(ILogger logger, string path, string fetchSite, string origin);

        private static bool IsSameOrigin(HttpRequest request)
        {
            // Sent by all current browsers.
            var fetchSite = request.Headers["Sec-Fetch-Site"].ToString();
            if (fetchSite.Length > 0)
            {
                return fetchSite == "same-origin";
            }

            // Older browsers send the Origin header with a POST.
            var origin = request.Headers.Origin.ToString();
            if (origin.Length > 0)
            {
                return string.Equals(origin, request.Scheme + "://" + request.Host, StringComparison.OrdinalIgnoreCase);
            }

            // Neither header: not sent by a (cross-site) browser form.
            return true;
        }
    }
}
