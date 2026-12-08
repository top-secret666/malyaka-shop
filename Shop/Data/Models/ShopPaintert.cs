using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Shop.Data.Models
{
    public class ShopPaintert
    {// необходимо для работы с базой данных
        private readonly AppDBContent appDBContent;
        public ShopPaintert(AppDBContent appDBContent)
        {
            this.appDBContent = appDBContent;
        }
        public string ShopPaintertId { get; set; }
        public List<ShopPaintertItem> listShopItems { get; set; }
        public static ShopPaintert GetPaintert(IServiceProvider services)
        //проверяем добавлялся ли ранее товар
        {
            ISession session = services.GetRequiredService<IHttpContextAccessor>()?.HttpContext.Session;
            var context = services.GetService<AppDBContent>();
            string shopPaintertid = session.GetString("PaintertId") ?? Guid.NewGuid().ToString();
            session.SetString("PaintertId", shopPaintertid);
            return new ShopPaintert(context)
            {
                ShopPaintertId = shopPaintertid
            };
        }
        public void AddToPaintert(Painter painter)
        //функция добавляет товары в корзину
        {
            appDBContent.ShopPaintertItem.Add(new ShopPaintertItem
            {
                ShopPaintertId = ShopPaintertId,
                painter = painter,
                price = painter.price
            });
            appDBContent.SaveChanges();
        }
        public List<ShopPaintertItem> getShopItems()
        {
            return appDBContent.ShopPaintertItem.Where(c => c.ShopPaintertId == ShopPaintertId).Include(s => s.painter).ToList();
        }
    }
}
