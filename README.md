<p align="center">
  <img src="Shop/wwwroot/img/logo.gif" alt="MALYAKA logo" width="96" height="96" />
</p>

<h1 align="center">MALYAKA</h1>

<p align="center">
  <strong>Online store for art supplies</strong><br/>
  ASP.NET Core · Entity Framework Core · SQLite
</p>

<p align="center">
  <a href="https://malyaka-shop.fly.dev/"><strong>🌐 Live demo</strong></a>
</p>

<p align="center">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="MVC" src="https://img.shields.io/badge/ASP.NET-MVC-blue?style=for-the-badge" />
  <img alt="SQLite" src="https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white" />
  <img alt="Fly.io" src="https://img.shields.io/badge/Fly.io-purple?style=for-the-badge&logo=flydotio&logoColor=white" />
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
| Backend | ASP.NET Core 8.0, MVC + REST API |
| Data | Entity Framework Core 8, SQLite (LocalDB also supported) |
| API docs | Swagger / OpenAPI (`/swagger`) |
| Hosting | [Fly.io](https://malyaka-shop.fly.dev/) |
| Frontend | Razor Views, Bootstrap, custom CSS |
| Architecture | Repository pattern, DTOs, session cart |

---

## Project structure

```text
├── painter_Shop.sln
├── README.md
├── .gitignore
├── docs/screenshots/
└── Shop/
    ├── Controllers/       # MVC + Controllers/Api (REST)
    ├── Api/               # DTOs, mapping, API key filter
    ├── Data/              # DbContext, models, repositories, migrations
    ├── Views/
    ├── ViewModels/
    ├── wwwroot/           # css, js, img, favicon
    ├── dbsettings.json
    └── dbsettings.example.json
```

---

## REST API

Interactive docs: **[/swagger](https://malyaka-shop.fly.dev/swagger)** (also `http://localhost:5000/swagger` locally)

| Resource | Methods | Notes |
|----------|---------|--------|
| `/api/products` | GET, GET/{id}, POST, PUT, DELETE | Search, filters, sort, pagination |
| `/api/categories` | GET, GET/{id}, GET/{id}/products, POST, PUT | Includes product counts |
| `/api/orders` | GET, GET/{id}, POST | Create order with line items |
| `/api/stats` | GET | Analytics: counts, revenue, favourites |

Write endpoints (POST/PUT/DELETE) require header:

```http
X-Api-Key: malyaka-dev-key
```

Examples:

```bash
# Paginated products (available only, sort by price)
curl "https://malyaka-shop.fly.dev/api/products?available=true&sortBy=price&sortDir=desc&page=1&pageSize=5"

# Stats
curl "https://malyaka-shop.fly.dev/api/stats"

# Create order
curl -X POST "https://malyaka-shop.fly.dev/api/orders" \
  -H "Content-Type: application/json" \
  -H "X-Api-Key: malyaka-dev-key" \
  -d "{\"name\":\"Anna\",\"surname\":\"Ivanova\",\"address\":\"Minsk\",\"phone\":\"+375291112233\",\"email\":\"anna@example.com\",\"items\":[{\"productId\":1,\"quantity\":2}]}"
```

**Resume-friendly highlights**

- REST API with Swagger/OpenAPI documentation  
- DTO layer + validation for API contracts  
- Filtering, sorting and pagination on products  
- API key protection for mutating endpoints  
- Built-in rate limiting (60 req/min)  
- Shop analytics endpoint (`/api/stats`)

---

## Quick start

### Live demo

**https://malyaka-shop.fly.dev/**

(Free Fly.io plan may sleep after idle — first open can take ~30–60s.)

### Requirements

- [.NET SDK 8](https://dotnet.microsoft.com/download)

### Run locally

```bash
cd Shop
dotnet restore
dotnet run
```

Open http://localhost:5000

### Database

By default the app uses **SQLite** (`malyaka.db`). On startup it creates the schema and seeds products.

```json
"DefaultConnection": "Data Source=malyaka.db"
```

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
- REST API + Swagger UI  
- Seed data on first run  
- Responsive Bootstrap layout  
- Custom favicon / logo GIF  

---

## Author

Student project · introductory practice **2024**

---
<img width="1400" height="600" alt="1546282789_snowing pixel art gif" src="https://github.com/user-attachments/assets/4e85a65a-c855-4391-815a-b872420307b7" />


<p align="center">
  <sub>Made with love for art and clean code</sub>
</p>
