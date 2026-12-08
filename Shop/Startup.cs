using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Shop.Data;
using Shop.Data.interfaces;
using Shop.Data.Mocks;
using Shop.Data.Models;
using Shop.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IHostingEnvironment = Microsoft.Extensions.Hosting.IHostingEnvironment;

namespace Shop
{
    public class Startup
    {
        private IConfigurationRoot _confsting;
        //конструктор 
        public Startup(IHostingEnvironment hostEnv)
        {
            _confsting = new ConfigurationBuilder().SetBasePath(hostEnv.ContentRootPath).AddJsonFile("dbsettings.json").Build();

        }
        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            //команда позволяет соединить интерфейс и класс который реализует данный интерфейс
            //первый параметр с каким классом работаем, второй-какой класс реализует интерфейс
            services.AddDbContext<AppDBContent>(options => options.UseSqlServer(_confsting.GetConnectionString("DefaultConnection")));
            // указываем какой сервер нужно подключить
            services.AddTransient<IAllPainters, PainterRepository>();
            services.AddTransient<IPaintersCategory, CategoryRepository>();
            services.AddTransient<IAllOrders, OrdersRepository>();

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            //если войдут 2 пользователя то увидят разную карзину
            services.AddScoped(sp => ShopPaintert.GetPaintert(sp));
            //включили поддержку MVC
            services.AddMvc(options => options.EnableEndpointRouting = false);
            //services.AddMvc();
            services.AddMemoryCache();
            services.AddSession();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //if (env.IsDevelopment())
            //{
            app.UseDeveloperExceptionPage();
            app.UseStatusCodePages();
            app.UseStaticFiles();
            app.UseSession();
            // функция может отслеживать URL адрес который вызывает контроллер по умолчанию
            //app.UseMvcWithDefaultRoute();
            app.UseMvc(routes =>
            {
                routes.MapRoute(name: "default", template: "{controller=Home}/{action=Index}/{id?}");
                routes.MapRoute(name: "CategoryFilter", template: "Painter/{ action}/{category?}", defaults: new { Controller = "Painter", action = "List" });
                });

            //AppDBContent content;
            using (var score = app.ApplicationServices.CreateScope())
            {

                AppDBContent content = score.ServiceProvider.GetRequiredService<AppDBContent>();
                DBobjects.Initial(content);
            }

            //DBobjects.Initial(app);
            //}

            //app.UseRouting();

            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapGet("/", async context =>
            //    {
            //        await context.Response.WriteAsync("Hello World!");
            //    });
            //});
        }
    }
}
