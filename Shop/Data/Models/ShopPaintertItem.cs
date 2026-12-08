using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Data.Models
{
    public class ShopPaintertItem
    {
        public int id { get; set; }
        public Painter painter { get; set; }
        public int price { get; set; }
        public string  ShopPaintertId{ get; set; }
    }
}
