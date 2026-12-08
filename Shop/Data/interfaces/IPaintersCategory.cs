using Shop.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Data.interfaces
{
    public interface IPaintersCategory
    {
        //отвечает за получение всех категорий из модели Category
        //реализация в другом классе
        IEnumerable<Category> AllCategories { get; }
    }
}
