using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shop.Data;
using Shop.Data.interfaces;
using Shop.Data.Models;
using Shop.Data.Repository;
using System;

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
            services.AddMvc(options => options.EnableEndpointRouting = false);
            services.AddMemoryCache();
            services.AddSession();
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
            app.UseSession();
            app.UseMvc(routes =>
            {
                routes.MapRoute(name: "default", template: "{controller=Home}/{action=Index}/{id?}");
                routes.MapRoute(
                    name: "CategoryFilter",
                    template: "Painter/{action}/{category?}",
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
