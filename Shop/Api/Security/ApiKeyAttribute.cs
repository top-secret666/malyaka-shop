using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading.Tasks;

namespace Shop.Api.Security
{
    /// <summary>
    /// Protects sensitive endpoints with X-Api-Key header.
    /// Key is read from MALYAKA_API_KEY (preferred) or ApiSettings:ApiKey.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    public sealed class ApiKeyAttribute : Attribute, IAsyncActionFilter
    {
        public const string HeaderName = "X-Api-Key";
        public const string EnvVarName = "MALYAKA_API_KEY";

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var config = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
            var expected = Environment.GetEnvironmentVariable(EnvVarName)
                ?? config["ApiSettings:ApiKey"];

            if (string.IsNullOrWhiteSpace(expected))
            {
                context.Result = new ObjectResult(new
                {
                    error = "API key is not configured on the server.",
                    hint = $"Set environment variable {EnvVarName}"
                })
                {
                    StatusCode = StatusCodes.Status503ServiceUnavailable
                };
                return;
            }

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
