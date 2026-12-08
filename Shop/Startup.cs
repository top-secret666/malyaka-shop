using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Shop.Api.Swagger;
using Shop.Data;
using Shop.Data.interfaces;
using Shop.Data.Models;
using Shop.Data.Repository;
using Shop.Data.Sqlite;
using System;
using System.IO;
using System.Reflection;
using System.Threading.RateLimiting;
using System.Threading.Tasks;

namespace Shop
{
    public class Startup
    {
        private readonly IConfigurationRoot _confsting;
        private readonly IWebHostEnvironment _env;

        public Startup(IWebHostEnvironment hostEnv)
        {
            _env = hostEnv;
            _confsting = new ConfigurationBuilder()
                .SetBasePath(hostEnv.ContentRootPath)
                .AddJsonFile("dbsettings.json", optional: true)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables()
                .Build();
        }

        public void ConfigureServices(IServiceCollection services)
        {
            var connectionString = _confsting.GetConnectionString("DefaultConnection")
                ?? "Data Source=malyaka.db";

            var useSqlite = connectionString.Contains("Data Source=", StringComparison.OrdinalIgnoreCase)
                || connectionString.Contains(".db", StringComparison.OrdinalIgnoreCase)
                || connectionString.StartsWith("Filename=", StringComparison.OrdinalIgnoreCase);

            services.AddDbContext<AppDBContent>(options =>
            {
                if (useSqlite)
                {
                    options.UseSqlite(connectionString);
                    options.AddInterceptors(new SqliteUnicodeConnectionInterceptor());
                }
                else
                {
                    options.UseSqlServer(connectionString);
                }
            });

            services.AddTransient<IAllPainters, PainterRepository>();
            services.AddTransient<IPaintersCategory, CategoryRepository>();
            services.AddTransient<IAllOrders, OrdersRepository>();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddScoped(sp => ShopPaintert.GetPaintert(sp));
            services.AddControllersWithViews();
            services.AddMemoryCache();
            services.AddSession();

            services.AddCors(options =>
            {
                options.AddPolicy("ApiCors", policy =>
                    policy.WithOrigins(
                            "https://malyaka-shop.fly.dev",
                            "http://localhost:5000",
                            "https://localhost:5001",
                            "http://localhost:5090")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
            });

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddPolicy("api", httpContext =>
                    RateLimitPartition.GetFixedWindowLimiter(
                        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                        factory: _ => new FixedWindowRateLimiterOptions
                        {
                            PermitLimit = 60,
                            Window = TimeSpan.FromMinutes(1),
                            QueueLimit = 0
                        }));
            });

            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "MALYAKA Shop API",
                    Version = "v1",
                    Description = "REST API for products, categories, orders and shop statistics."
                });

                c.DocInclusionPredicate((_, api) =>
                    api.RelativePath != null &&
                    api.RelativePath.StartsWith("api/", StringComparison.OrdinalIgnoreCase));

                c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Description = "Required only for protected endpoints. Value from env MALYAKA_API_KEY.",
                    Name = "X-Api-Key",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey
                });

                // Do not require key globally — only on [ApiKey] actions.
                c.OperationFilter<ApiKeyOperationFilter>();

                var xml = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
                if (File.Exists(xml))
                    c.IncludeXmlComments(xml);
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Index");
            }

            app.UseStatusCodePages();
            app.UseStaticFiles();

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "MALYAKA API v1");
                c.DocumentTitle = "MALYAKA API";
            });

            app.UseRouting();
            app.UseCors("ApiCors");
            app.UseRateLimiter();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapControllerRoute(
                    name: "CategoryFilter",
                    pattern: "Painter/{action}/{category?}",
                    defaults: new { Controller = "Painter", action = "List" });
            });

            using (var scope = app.ApplicationServices.CreateScope())
            {
                var content = scope.ServiceProvider.GetRequiredService<AppDBContent>();
                content.Database.EnsureCreated();
                DbSchemaFixes.EnsureOrderDetailQuantityAsync(content).GetAwaiter().GetResult();
                DBobjects.Initial(content);
            }
        }
    }
}
