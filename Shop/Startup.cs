using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Shop.Data;
using Shop.Data.interfaces;
using Shop.Data.Models;
using Shop.Data.Repository;
using System;
using System.IO;
using System.Reflection;
using System.Threading.RateLimiting;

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

            services.AddDbContext<AppDBContent>(options =>
            {
                if (connectionString.Contains("Data Source=", StringComparison.OrdinalIgnoreCase)
                    || connectionString.Contains(".db", StringComparison.OrdinalIgnoreCase)
                    || connectionString.StartsWith("Filename=", StringComparison.OrdinalIgnoreCase))
                {
                    options.UseSqlite(connectionString);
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
                    policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
            });

            services.AddRateLimiter(options =>
            {
                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
                options.AddFixedWindowLimiter("api", limiter =>
                {
                    limiter.PermitLimit = 60;
                    limiter.Window = TimeSpan.FromMinutes(1);
                    limiter.QueueLimit = 0;
                });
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
                    Description = "API key from server env MALYAKA_API_KEY. Send as X-Api-Key header.",
                    Name = "X-Api-Key",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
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
                        Array.Empty<string>()
                    }
                });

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
                // Rate limiting is applied only via [EnableRateLimiting("api")] on API controllers.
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
                DBobjects.Initial(content);
            }
        }
    }
}
