using Microsoft.OpenApi.Models;
using Shop.Api.Security;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Collections.Generic;
using System.Linq;

namespace Shop.Api.Swagger
{
    /// <summary>
    /// Marks only actions with [ApiKey] as requiring the API key in Swagger.
    /// </summary>
    public sealed class ApiKeyOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var hasApiKey =
                context.MethodInfo.GetCustomAttributes(true).OfType<ApiKeyAttribute>().Any() ||
                context.MethodInfo.DeclaringType?.GetCustomAttributes(true).OfType<ApiKeyAttribute>().Any() == true;

            if (!hasApiKey)
            {
                operation.Security?.Clear();
                return;
            }

            operation.Security ??= new List<OpenApiSecurityRequirement>();
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "ApiKey"
                        }
                    },
                    System.Array.Empty<string>()
                }
            });
        }
    }
}
