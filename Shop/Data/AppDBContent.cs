using Microsoft.EntityFrameworkCore;
using Shop.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Data
{
    //класс для работы с базами данных
        public class AppDBContent : DbContext
    {//конструктор по умолчанию вызывает базовый конструктор
        public AppDBContent(DbContextOptions<AppDBContent> options) : base(options)
        {
        }
        //первая функция получает все товары в магазине, вторая все категории
        public DbSet<Painter> Painter {  get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<ShopPaintertItem> ShopPaintertItem { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<OrderDetail> OrderDetail { get; set; }
    }
}
