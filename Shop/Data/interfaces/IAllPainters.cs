using Shop.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Data.interfaces
{
    //функция, которая будет возвращать товар по его ID
   public interface IAllPainters
    {

        IEnumerable<Painter> Painters { get;  }//возвращает список
        IEnumerable<Painter> getFavPainters { get; }
        Painter getobjectPainter(int painterId);
        //возвращает один обьект на основе класса Painter
    }
}
