using Microsoft.AspNetCore.Builder;

namespace EnergyGO.Kowanet.Website.Common
{
    public class LocalizationPipeline
    {
        public void Configure(IApplicationBuilder app, RequestLocalizationOptions options)
        {
            app.UseRequestLocalization(options);
        }
    }
}
