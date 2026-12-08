<p align="center">
  <img src="Shop/wwwroot/img/logo.gif" alt="МАЛЯКА" width="96" height="96" />
</p>

<h1 align="center">МАЛЯКА</h1>

<p align="center">
  <strong>Интернет-магазин товаров для художников</strong><br/>
  ASP.NET Core · Entity Framework Core · SQL Server LocalDB
</p>

<p align="center">
  <img alt=".NET" src="https://img.shields.io/badge/.NET_Core-3.1-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="MVC" src="https://img.shields.io/badge/ASP.NET-MVC-blue?style=for-the-badge" />
  <img alt="SQL" src="https://img.shields.io/badge/SQL_Server-LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" />
  <img alt="License" src="https://img.shields.io/badge/Учебный_проект-2024-0ea5e9?style=for-the-badge" />
</p>

---

## О проекте

**МАЛЯКА** — учебный веб-магазин художественных товаров: маркеры, краски, кисти, материалы для лепки и скульптуры.

Пользователь может:

- смотреть избранные товары на главной;
- фильтровать каталог по категориям;
- добавлять товары в корзину;
- оформлять заказ.

---

## Стек

| Слой | Технологии |
|------|------------|
| Backend | ASP.NET Core 3.1, MVC |
| Данные | Entity Framework Core 3.1, SQL Server LocalDB |
| Frontend | Razor Views, Bootstrap, кастомный CSS |
| Архитектура | Repository + интерфейсы, сессии для корзины |

---

## Структура

```text
├── painter_Shop.sln          # решение Visual Studio
├── README.md
├── .gitignore
└── Shop/
    ├── Controllers/          # Home, Painters, Order, ShopPaintert
    ├── Data/                 # DbContext, модели, репозитории, миграции
    ├── Views/                # Razor-страницы и layout
    ├── ViewModels/
    ├── wwwroot/              # css, js, img, favicon
    ├── dbsettings.json       # строка подключения (локально)
    └── dbsettings.example.json
```

---

## Быстрый старт

### Что нужно

- [.NET SDK](https://dotnet.microsoft.com/download) (в проекте целевая платформа `netcoreapp3.1`; подойдёт SDK 3.1 или более новый с runtime 3.1)
- [SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb)

### Запуск

```bash
cd Shop
dotnet restore
dotnet run
```

Сайт откроется по адресу:

- http://localhost:5000  
- или https://localhost:5001 (если включён HTTPS-профиль)

### База данных

1. Скопируйте пример настроек при необходимости:

```bash
copy dbsettings.example.json dbsettings.json
```

2. Убедитесь, что LocalDB запущен:

```bash
sqllocaldb start MSSQLLocalDB
```

3. Создайте БД `Shop` (если её ещё нет) и примените миграции / дождитесь инициализации seed-данных при старте приложения.

Строка подключения по умолчанию:

```text
Server=(localdb)\MSSQLLocalDB;Database=Shop;Trusted_Connection=True;MultipleActiveResultSets=true
```

---

## Основные разделы сайта

| Раздел | URL | Описание |
|--------|-----|----------|
| Главная | `/` | Избранные товары |
| Графика | `/Painters/List/graphics` | Маркеры, пастель и др. |
| Кисти | `/Painters/List/brush` | Кисти и инструменты |
| Краски | `/Painters/List/paints` | Краски |
| Лепка | `/Painters/List/gypsum` | Скульптура и лепка |
| Корзина | `/ShopPaintert/` | Корзина покупок |
| Заказ | `/Order/Checkout` | Оформление заказа |

---

## Возможности

- Каталог с категориями и карточками товаров  
- Корзина на основе сессий  
- Оформление заказа с сохранением в БД  
- Seed начальных товаров при первом запуске  
- Адаптивная вёрстка (Bootstrap)

---

## Автор

Учебный проект · ознакомительная практика **2024**

---

<p align="center">
  <sub>Сделано с любовью к искусству и чистому коду</sub>
</p>
