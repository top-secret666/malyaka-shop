using Microsoft.AspNetCore.Mvc;
using Shop.Data.interfaces;
using Shop.Data.Models;
using Shop.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Controllers
{
    public class ShopPaintertController:Controller
    {
        private  IAllPainters _painterRep;
        private readonly ShopPaintert _shopPaintert;
        public ShopPaintertController(IAllPainters painterRep, ShopPaintert shopPaintert )
        {
            _painterRep = painterRep;
            _shopPaintert = shopPaintert;
        }
        public ViewResult Index()
            //возвращает некоторый шаблон
        {
            var items = _shopPaintert.getShopItems();
            _shopPaintert.listShopItems = items;
            var obj = new ShopPaintertViewModel
            {
                shopPaintert = _shopPaintert
            };
            return View(obj);
        }
        public RedirectToActionResult addToPaintert(int id)
        {
            var item = _painterRep.Painters.FirstOrDefault(i => i.id == id);
            if (item != null)
            {
                _shopPaintert.AddToPaintert(item);
            }
            return RedirectToAction("Index");
        }
    }
}
