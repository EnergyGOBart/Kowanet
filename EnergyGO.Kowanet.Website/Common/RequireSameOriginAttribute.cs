using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System;

namespace EnergyGO.Kowanet.Website.Common
{
    /// <summary>
    ///    Rejects form posts that a browser sends from another site (cross-site request forgery).
    ///    Replaces the antiforgery token, which needs a cookie; this check uses request headers only.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class RequireSameOriginAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (!IsSameOrigin(context.HttpContext.Request))
            {
                context.Result = new BadRequestResult();
            }
        }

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
