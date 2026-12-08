using Microsoft.AspNetCore.Mvc;
using Shop.Data.interfaces;
using Shop.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Controllers
{
    public class HomeController:Controller
    {
        private IAllPainters _painterRep;
        
        public HomeController(IAllPainters painterRep)
        {
            _painterRep = painterRep;
        }
        public ViewResult Index()
        {
            var homePainters = new HomeViewModel
            {
                favPainters = _painterRep.getFavPainters
            };
            return View(homePainters);
        }
    }
}
