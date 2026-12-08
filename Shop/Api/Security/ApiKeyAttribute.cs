using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace Shop.Api.Security
{
    /// <summary>
    /// Protects write endpoints with X-Api-Key header.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class ApiKeyAttribute : Attribute, IAsyncActionFilter
    {
        public const string HeaderName = "X-Api-Key";

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var config = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            var expected = config["ApiSettings:ApiKey"] ?? "malyaka-dev-key";

            if (!context.HttpContext.Request.Headers.TryGetValue(HeaderName, out var provided)
                || !string.Equals(provided.ToString(), expected, StringComparison.Ordinal))
            {
                context.Result = new UnauthorizedObjectResult(new
                {
                    error = "Invalid or missing API key.",
                    hint = $"Send header {HeaderName}"
                });
                return;
            }

            await next();
        }
    }
}
