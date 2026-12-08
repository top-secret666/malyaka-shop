using Microsoft.AspNetCore.Mvc;
using Shop.Data.interfaces;
using Shop.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Controllers
{
    public class OrderController: Controller
    {
        private readonly IAllOrders allOrders;
        private readonly ShopPaintert shopPaintert;
        public OrderController(IAllOrders allOrders, ShopPaintert shopPaintert)
        {
            this.shopPaintert = shopPaintert;
            this.allOrders = allOrders;
        }
        public IActionResult Checkout()
            //функция возвращающая шаблон html, в нем находится форма где находится кнопка оплатить
        {
            return View();
        }
        [HttpPost]
        public IActionResult Checkout(Order order)      
        {
            shopPaintert.listShopItems = shopPaintert.getShopItems();
            if (shopPaintert.listShopItems.Count == 0)
            {
                ModelState.AddModelError("","У Вас должны быть товары!");
            }
            if (ModelState.IsValid)
            {
                allOrders.createOrder(order);
                return RedirectToAction("Complete");
            }
            return View(order);
        }
        public IActionResult Complete()
        {
            ViewBag.Message = "Заказ успешно обработан";
            return View();
        }
    }
}
