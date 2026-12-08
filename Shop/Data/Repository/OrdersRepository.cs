using Shop.Data.interfaces;
using Shop.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Data.Repository
{
    public class OrdersRepository : IAllOrders
    {
        private readonly AppDBContent appDBContent;
        private readonly ShopPaintert shopCart;
        public OrdersRepository(AppDBContent appDBContent, ShopPaintert shopCart)
        {
            this.appDBContent = appDBContent;
            this.shopCart = shopCart;
        }
        public void createOrder(Order order)
        {
            order.orderTime = DateTime.Now;
            appDBContent.Order.Add(order);

            // One OrderDetail row per product; quantity = how many times it was in the cart.
            var lines = shopCart.listShopItems
                .GroupBy(el => el.painter.id)
                .Select(g => new
                {
                    Painter = g.First().painter,
                    Quantity = g.Count()
                });

            foreach (var line in lines)
            {
                appDBContent.OrderDetail.Add(new OrderDetail
                {
                    PainterID = line.Painter.id,
                    orderID = order.id,
                    price = line.Painter.price,
                    quantity = line.Quantity,
                    order = order
                });
            }
            appDBContent.SaveChanges();
        }
    }
}
