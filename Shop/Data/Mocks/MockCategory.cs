using Shop.Data.interfaces;
using Shop.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Data.Mocks
{
    public class MockCategory : IPaintersCategory
    {
        //реализует интерфейс ICarsCategory
        public IEnumerable<Category> AllCategories
        {
            get
            {//создание проектов в коде а не в базе
                return new List<Category>
                {//создаем два объекта
                    new Category {categoryName="ГРАФИКА", desc="Маркеры, Пастель, Каллиграфия, Уголь"},
                    new Category {categoryName="КИСТИ И ИНСТРУМЕНТЫ", desc="Кисти, Держатели для кистей, Мастихины"},
                    new Category {categoryName="КРАСКИ", desc="Художественные краски, Аэрозольные краски, Сопутствующие товары"},
                    new Category {categoryName="СКУЛЬПТУРА И ЛЕПКА", desc="Гипсовые фигуры, Полимерная глина, Скульптура"}
                };
                    }
        }
    }
}
