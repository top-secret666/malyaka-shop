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
    public class PaintersController : Controller
    {//здесь находятся функции которые возвращают тип данных viu result
        // это результат который идет в виде html странички
        private readonly IAllPainters _allPainters;
        private readonly IPaintersCategory _allCategories;
        //конструктор
        public PaintersController(IAllPainters iAllPainters, IPaintersCategory iPaintersCat)
        {
            _allPainters = iAllPainters;
            _allCategories = iPaintersCat;

        }
        [Route("Painters/List")]
        [Route("Painters/List/{category}")]
        public ViewResult List(string category)
        {
            string _category = category;
            IEnumerable<Painter> painters = null;
            string currCategory = "";
            if (string.IsNullOrEmpty(category))
            {
                painters = _allPainters.Painters.OrderBy(i => i.id);
            }
            else
            {
                if (string.Equals("graphics", category, StringComparison.OrdinalIgnoreCase))
                {
                    painters = _allPainters.Painters.Where(i => i.Category.categoryName.Equals("ГРАФИКА")).OrderBy(i => i.id);
                    currCategory = "ГРАФИКА";
                }
                else if (string.Equals("brush", category, StringComparison.OrdinalIgnoreCase))
                {
                    painters = _allPainters.Painters.Where(i => i.Category.categoryName.Equals("КИСТИ И ИНСТРУМЕНТЫ")).OrderBy(i => i.id);
                    currCategory = "КИСТИ И ИНСТРУМЕНТЫ";
                }
                else if (string.Equals("paints", category, StringComparison.OrdinalIgnoreCase))
                {
                    painters = _allPainters.Painters.Where(i => i.Category.categoryName.Equals("КРАСКИ")).OrderBy(i => i.id);
                    currCategory = "КРАСКИ";
                }
                else if (string.Equals("gypsum", category, StringComparison.OrdinalIgnoreCase))
                {
                    painters = _allPainters.Painters.Where(i => i.Category.categoryName.Equals("СКУЛЬПТУРА И ЛЕПКА")).OrderBy(i => i.id);
                    currCategory = "СКУЛЬПТУРА И ЛЕПКА";
                }
            }
            var painterobj = new PaintersListViewModel
            {
                allPainters = painters,
                currCategory = currCategory
            };

            ViewBag.Title = "Страница с товарами";            
            return View(painterobj);
        }
    }
}
