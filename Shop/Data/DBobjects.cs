using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Shop.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shop.Data
{
    public class DBobjects
    {//все функции будут статические, что бы к ним можно было обращаться просто по имени функции из 
        // других классов
        public static void Initial(AppDBContent content)
        {

            //AppDBContent content;

            //using (var scope = app.ApplicationServices.CreateScope())
            //{

            //    content = scope.ServiceProvider.GetRequiredService<AppDBContent>();
            //}
            // подключились к базе данных(ниже)
            //    AppDBContent content = app.ApplicationServices.GetRequiredService<AppDBContent>();
            //если нет объектов, будем их добавлять
            if (!content.Category.Any())
                content.Category.AddRange(Categories.Select(c => c.Value));
            //добавляем все необходимые объекты товаров
            if (!content.Painter.Any())
            {
                content.AddRange(
                     new Painter
                     {
                         name = "Touch BRUSH",
                         shortDesc = "Набор маркеров Touch BRUSH 60 цветов (A)",
                         longDesc = "Touch BRUSH - созданы для тонкой работы, маркеры содержат чернила на спиртовой основе, разработаны по новейшей технологии, которая дает насыщенность и мягкость накладывания цвета и равномерное покрытие.",
                         img = "/img/Touch BRUSH.jpg",
                         price = 760,
                         isFavourite = true,
                         available = true,
                         Category = Categories["ГРАФИКА"]
                     },
                    new Painter
                    {
                        name = "CHAMELEON",
                        shortDesc = "Маркер CHAMELEON",
                        longDesc = "Маркеры Chameleon с инновационной системой смешивания цветов, которая позволяет создавать плавные переходы и градиенты с использованием всего одного маркера.",
                        img = "/img/CHAMELEON.jpg",
                        price = 11,
                        isFavourite = false,
                        available = false,
                        Category = Categories["ГРАФИКА"]
                    },
                    new Painter
                    {
                        name = "Сонет",
                        shortDesc = "Набор художественной пастели \"Сонет\" 24 цветов",
                        longDesc = "Она прекрасно ложится на ровную и текстурную поверхности, легко растушевывается, дает четкий штрих.",
                        img = "/img/Сонет.jpg",
                        price = 35,
                        isFavourite = false,
                        available = false,
                        Category = Categories["ГРАФИКА"]
                    },
                    new Painter
                    {
                        name = "Подольские товары для художников",
                        shortDesc = "Соус \"Ассорти\" в блистере (10 штук)",
                        longDesc = "Художественные соусы – это сухие мелки, по своему составу напоминающие сепию или пастель натуральных оттенков.",
                        img = "/img/Соус.jpg",
                        price = 22,
                        isFavourite = false,
                        available = false,
                        Category = Categories["ГРАФИКА"]
                    },
                    new Painter
                    {
                        name = "Sennelier",
                        shortDesc = "Набор масляной пастели стандарт \"Портрет\", 24 цвета, картон, Sennelier",
                        longDesc = "Все оттенки масляной пастели «Sennelier» содержат в себе высококачественные пигменты, высокой степени очистки синтетическое связующее и минеральный воск.",
                        img = "/img/Sennelier.jpg",
                        price = 200,
                        isFavourite = false,
                        available = false,
                        Category = Categories["ГРАФИКА"]
                    },
                    new Painter
                    {
                        name = "Cretacolor",
                        shortDesc = "Набор для каллиграфии, 7 предметов, картон.каробка",
                        longDesc = "Данный набор содержит все необходимые материалы, чтобы освоить основы каллиграфии.",
                        img = "/img/Cretacolor.jpg",
                        price = 300,
                        isFavourite = false,
                        available = false,
                        Category = Categories["ГРАФИКА"]
                    },
                    new Painter
                    {
                        name = "KOH-I-NOOR",
                        shortDesc = "Набор профессиональных чернографитных карандашей ART, \"KOH-I-NOOR\" 24шт (8B-10H)",
                        longDesc = "Набор профессиональных трехгранных чернографитных карандашей Art, \"KOH-I-NOOR\" - 24 карандаша шестигранной формы в металлической коробке.",
                        img = "/img/KOH-I-NOOR.jpg",
                        price = 90,
                        isFavourite = true,
                        available = true,
                        Category = Categories["ГРАФИКА"]
                    },
                    new Painter
                    {
                        name = "KOH-I-NOOR - клячка",
                        shortDesc = "Ластик-клячка пластичный в полиэтиленовой упаковке, экстра мягкий KOH-I-NOOR 6423",
                        longDesc = "Экстра мягкий ластик-клячка Koh-I-Noor 6423 отлично подходит для работы с мягкими чернографитными карандашами.",
                        img = "/img/клячка.jpg",
                        price = 4,
                        isFavourite = false,
                        available = false,
                        Category = Categories["ГРАФИКА"]
                    },
                     new Painter
                     {
                         name = "Carbo",
                         shortDesc = "Уголь натуральный Carbo 12 штук, Ø 4-6мм, длина 140мм, набор",
                         longDesc = "Художественный уголь \"Carbo\" изготавливается из ивового дерева, дает богатые технические возможности для создания выразительных работ.",
                         img = "/img/Carbo.jpg",
                         price = 10,
                         isFavourite = false,
                         available = false,
                         Category = Categories["ГРАФИКА"]
                     },
                      new Painter
                      {
                          name = "Pinax Creative",
                          shortDesc = "Кисть синтетика плоская №24 (25,5 мм) \"Pinax Creative\"",
                          longDesc = "В производстве синтетических кистей использовано высококачественное волокно GoldenTaklon.",
                          img = "/img/Pinax Creative.jpg",
                          price = 7,
                          isFavourite = false,
                          available = false,
                          Category = Categories["КИСТИ И ИНСТРУМЕНТЫ"]
                      },
                       new Painter
                       {
                           name = "Декола",
                           shortDesc = "Кисть синтетика, овальная, №6 (6 мм) \"Декола\"",
                           longDesc = "Кисти Decola из качественной синтетики средней жесткости отличаются высокой упругостью и эластичностью, подходят для большинства материалов.",
                           img = "/img/Декола.jpg",
                           price = 4,
                           isFavourite = false,
                           available = false,
                           Category = Categories["КИСТИ И ИНСТРУМЕНТЫ"]
                       },
                        new Painter
                        {
                            name = "ПАЛИТРА",
                            shortDesc = "Кисть флейц №75, волос щетина \"ПАЛИТРА\"",
                            longDesc = "Такая кисть является незаменимым инструментом для покрытия краской и нанесения подмалевка на полотно крупного формата.",
                            img = "/img/ПАЛИТРА.jpg",
                            price = 30,
                            isFavourite = true,
                            available = true,
                            Category = Categories["КИСТИ И ИНСТРУМЕНТЫ"]
                        },
                        new Painter
                        {
                            name = "Phoenix",
                            shortDesc = "Мастихин №21 (капля), Phoenix",
                            longDesc = "Мастихины Phoenix представляют собой стальную пластину на деревянной ручке и используются для нанесения красок широким ровным слоем или рельефным мазком.",
                            img = "/img/Phoenix.jpg",
                            price = 10,
                            isFavourite = false,
                            available = false,
                            Category = Categories["КИСТИ И ИНСТРУМЕНТЫ"]
                        },
                        new Painter
                        {
                            name = "Azart",
                            shortDesc = "Мастихин №11 (капля), Azart",
                            longDesc = "Каплевидная форма лезвия - универсальная форма для большинства художественных задач. Можно создавать мозаику, не боясь повредить холст.",
                            img = "/img/Azart.jpg",
                            price = 6,
                            isFavourite = false,
                            available = false,
                            Category = Categories["КИСТИ И ИНСТРУМЕНТЫ"]
                        },
                        new Painter
                        {
                             name = "Белые ночи",
                             shortDesc = "Набор акварели \"Белые ночи\" в металлическом пенале (35 цветов, кювета по 2,5 мл)",
                             longDesc = "Художественные акварельные краски \"Белые ночи\" изготавливаются из тонкотертых пигментов и связующего из натурального гуммиарабика.",
                             img = "/img/Белые ночи.jpg",
                             price = 187,
                             isFavourite = false,
                             available = false,
                             Category = Categories["КРАСКИ"]
                        },
                        new Painter
                        {
                            name = "Невская палитра",
                            shortDesc = "Набор масла Земли Армении \"МК\" (8 туб по 18мл)",
                            longDesc = "Это краски наивысшего качества, которые изготавливаются по традиционным рецептурам и технологиям. ",
                            img = "/img/Невская палитра.jpg",
                            price = 50,
                            isFavourite = true,
                            available = true,
                            Category = Categories["КРАСКИ"]
                        },
                        new Painter
                        {
                            name = "Montana Cans",
                            shortDesc = "Аэрозольная краска Montana эффект Night Glow люминесцентная, 400 мл.",
                            longDesc = "Montana эффект Night Glow - акриловая краска содержит люминесцентные пигменты. ",
                            img = "/img/Montana Cans.jpg",
                            price = 100,
                            isFavourite = true,
                             available = true,
                             Category = Categories["КРАСКИ"]
                        },
                        new Painter
                        {
                            name = "MTN",
                            shortDesc = "Насадка-распылитель MTN Yellow Skinny Caр",
                            longDesc = "Универсальный тонкий кэп, подходит ко всем баллонам линейки MTN и др.",
                            img = "/img/MTN.jpg",
                            price = 3,
                            isFavourite = false,
                            available = false,
                            Category = Categories["КРАСКИ"]
                        },
                        new Painter
                        {
                            name = "CERNIT",
                            shortDesc = "Полимерная глина CERNIT (56г)",
                            longDesc = "Полимерная глина, пластика, «цернит» - это все названия искусственной глины используемой для лепки прочных художественных работ.",
                            img = "/img/CERNIT.jpg",
                            price = 30,
                            isFavourite = false,
                            available = false,
                            Category = Categories["СКУЛЬПТУРА И ЛЕПКА"]
                        },
                         new Painter
                         {
                             name = "ГАММА",
                             shortDesc = "Пластилин скульптурный оливковый \"Студия\" (твердый, 1 кг)",
                             longDesc = "ластилин скульптурный твердый \"Студия\" сохраняет пластичность и плотность в процессе работы, поэтому находит применение в работах, где требуется очень тонкая и четкая проработка формы.",
                             img = "/img/ГАММА.jpg",
                             price = 40,
                             isFavourite = false,
                             available = false,
                             Category = Categories["СКУЛЬПТУРА И ЛЕПКА"]
                         },
                         new Painter
                         {
                             name = "Гомер",
                             shortDesc = "Гипсовый бюст \"Гомер\"",
                             longDesc = "Учебные гипсовые пособия производства  Мастерской Экорше отливаются из тонкомолотого гипса абсолютно белого цвета.",
                             img = "/img/Гомер.jpg",
                             price = 300,
                             isFavourite = true,
                             available = true,
                             Category = Categories["СКУЛЬПТУРА И ЛЕПКА"]
                         },
                         new Painter
                         {
                             name = "Давид",
                             shortDesc = "Гипсовая модель \"Давид. Микеланджело\"",
                             longDesc = "Учебные гипсовые пособия производства  Мастерской Экорше отливаются из тонкомолотого гипса абсолютно белого цвета.",
                             img = "/img/Давид.jpg",
                             price = 200,
                             isFavourite = false,
                             available = false,
                             Category = Categories["СКУЛЬПТУРА И ЛЕПКА"]
                         },
                         new Painter
                         {
                             name = "Акант",
                             shortDesc = "Гипсовая модель \"Орнамент лист Акант\"60-623",
                             longDesc = "Учебные гипсовые пособия производства  Мастерской Экорше отливаются из тонкомолотого гипса абсолютно белого цвета.",
                             img = "/img/Акант.jpg",
                             price = 170,
                             isFavourite = false,
                             available = false,
                             Category = Categories["СКУЛЬПТУРА И ЛЕПКА"]
                         },
                        new Painter
                        {
                            name = "Обрубовка",
                            shortDesc = "Гипсовая модель \"Обрубовка по Гудону\" 10-160 (1)",
                            longDesc = "Учебные гипсовые пособия производства  Мастерской Экорше отливаются из тонкомолотого гипса абсолютно белого цвета.",
                            img = "/img/Обрубовка.jpg",
                            price = 107,
                            isFavourite = false,
                             available = false,
                             Category = Categories["СКУЛЬПТУРА И ЛЕПКА"]
                         }

                    );

            }
            content.SaveChanges();
        }

        //переменная
        private static Dictionary<string, Category> category;
        //ключи с типом данных , второй параметр тип данных для значений переменных
        public static Dictionary<string, Category> Categories
        // метод
        {
            get
            {
                if (category == null)
                //внутри переменной ничего не записано
                {
                    var list = new Category[]
                    {
                        new Category {categoryName="ГРАФИКА", desc="Маркеры, Пастель, Каллиграфия, Уголь"},
                        new Category {categoryName="КИСТИ И ИНСТРУМЕНТЫ", desc="Кисти, Держатели для кистей, Мастихины"},
                        new Category {categoryName="КРАСКИ", desc="Художественные краски, Аэрозольные краски, Сопутствующие товары"},
                        new Category {categoryName="СКУЛЬПТУРА И ЛЕПКА", desc="Гипсовые фигуры, Полимерная глина, Скульптура"}
                    };
                    category = new Dictionary<string, Category>();
                    foreach (Category el in list)
                        category.Add(el.categoryName, el);
                    //создаем переменную el(за каждую иттерацию добавляем элемент)
                }
                return category;
            }
        }
    }
}
