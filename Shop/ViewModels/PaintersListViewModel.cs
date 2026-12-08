using Shop.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.ViewModels
{
    public class PaintersListViewModel
    {
        public IEnumerable<Painter> allPainters { get; set; }//получает все товары
        public string currCategory { get; set; }//переменная, в нее помещаем категорию с которой сейчас работаем
    }
}
