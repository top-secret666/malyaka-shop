<p align="center">
  <img src="Shop/wwwroot/img/logo.gif" alt="MALYAKA logo" width="96" height="96" />
</p>

<h1 align="center">MALYAKA</h1>

<p align="center">
  <strong>Online store for art supplies</strong><br/>
  ASP.NET Core · Entity Framework Core · SQL Server LocalDB
</p>

<p align="center">
  <img alt=".NET" src="https://img.shields.io/badge/.NET_Core-3.1-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="MVC" src="https://img.shields.io/badge/ASP.NET-MVC-blue?style=for-the-badge" />
  <img alt="SQL" src="https://img.shields.io/badge/SQL_Server-LocalDB-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" />
  <img alt="Project" src="https://img.shields.io/badge/Student_Project-2024-0ea5e9?style=for-the-badge" />
</p>

---

## About

**MALYAKA** (МАЛЯКА) is a student e-commerce web app for artists: markers, paints, brushes, sculpture and modeling materials.

Users can:

- browse featured products on the home page;
- filter the catalog by category;
- add items to the cart;
- place an order.

---

## Screenshots

### Catalog — Graphics

Shows the product grid, Starry Night theme, and category navigation.

![Catalog — Graphics](docs/screenshots/catalog-graphics.png)

### Catalog — Sculpture & Modeling

Another category view with plaster models and sculpting clay.

![Catalog — Sculpture](docs/screenshots/catalog-sculpture.png)

### Checkout

Order form: name, address, phone, email.

![Checkout](docs/screenshots/checkout.jpg)

---

## Tech stack

| Layer | Technologies |
|------|--------------|
| Backend | ASP.NET Core 3.1, MVC |
| Data | Entity Framework Core 3.1, SQL Server LocalDB |
| Frontend | Razor Views, Bootstrap, custom CSS |
| Architecture | Repository pattern, session-based shopping cart |

---

## Project structure

```text
├── painter_Shop.sln
├── README.md
├── .gitignore
├── docs/screenshots/
└── Shop/
    ├── Controllers/       # Home, Painters, Order, ShopPaintert
    ├── Data/              # DbContext, models, repositories, migrations
    ├── Views/
    ├── ViewModels/
    ├── wwwroot/           # css, js, img, favicon
    ├── dbsettings.json
    └── dbsettings.example.json
```

---

## Quick start

### Requirements

- [.NET SDK](https://dotnet.microsoft.com/download) (target framework: `netcoreapp3.1`)
- [SQL Server LocalDB](https://learn.microsoft.com/sql/database-engine/configure-windows/sql-server-express-localdb)

### Run

```bash
cd Shop
dotnet restore
dotnet run
```

Open:

- http://localhost:5000  
- or https://localhost:5001 (HTTPS profile)

### Database

```bash
copy dbsettings.example.json dbsettings.json
sqllocaldb start MSSQLLocalDB
```

Default connection string:

```text
Server=(localdb)\MSSQLLocalDB;Database=Shop;Trusted_Connection=True;MultipleActiveResultSets=true
```

On startup the app seeds initial categories and products if the database is empty.

---

## Main pages

| Page | URL | Description |
|------|-----|-------------|
| Home | `/` | Featured products |
| Graphics | `/Painters/List/graphics` | Markers, pastels, etc. |
| Brushes | `/Painters/List/brush` | Brushes and tools |
| Paints | `/Painters/List/paints` | Paints |
| Sculpture | `/Painters/List/gypsum` | Sculpture and modeling |
| Cart | `/ShopPaintert/` | Shopping cart |
| Checkout | `/Order/Checkout` | Place an order |

---

## Features

- Category catalog with product cards  
- Session-based shopping cart  
- Order checkout saved to the database  
- Seed data on first run  
- Responsive Bootstrap layout  
- Custom favicon / logo GIF  

---

## Author

Student project · introductory practice **2024**

---

<p align="center">
  <sub>Made with love for art and clean code</sub>
</p>
