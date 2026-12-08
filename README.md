<p align="center">
  <img src="Shop/wwwroot/img/logo.gif" alt="MALYAKA logo" width="96" height="96" />
</p>

<h1 align="center">MALYAKA</h1>

<p align="center">
  <strong>Art supplies e-commerce</strong><br/>
  ASP.NET Core 8 · MVC + REST API · EF Core · SQLite · Swagger
</p>

<p align="center">
  <a href="https://malyaka-shop.fly.dev/"><strong>Live demo</strong></a>
  ·
  <a href="https://malyaka-shop.fly.dev/swagger"><strong>Swagger</strong></a>
  ·
  <a href="https://github.com/top-secret666/malyaka-shop"><strong>Source</strong></a>
</p>

<p align="center">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="REST" src="https://img.shields.io/badge/REST_API-Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black" />
  <img alt="SQLite" src="https://img.shields.io/badge/SQLite-003B57?style=for-the-badge&logo=sqlite&logoColor=white" />
  <img alt="Fly.io" src="https://img.shields.io/badge/Fly.io-purple?style=for-the-badge&logo=flydotio&logoColor=white" />
</p>

---

## About

**MALYAKA** (МАЛЯКА) is a student portfolio project: an online shop for artists (markers, paints, brushes, sculpture materials).

It includes:

- a classic **MVC storefront** (catalog, cart, checkout);
- a **REST API** with Swagger for products, categories, orders and stats.

> Live demo runs on Fly.io free tier — after idle time the first request may take 30–60 seconds.

---

## Screenshots

| Catalog — Graphics | Catalog — Sculpture | Checkout |
|:---:|:---:|:---:|
| ![Graphics](docs/screenshots/catalog-graphics.png) | ![Sculpture](docs/screenshots/catalog-sculpture.png) | ![Checkout](docs/screenshots/checkout.jpg) |

---

## Tech stack

| Layer | Stack |
|------|--------|
| Web UI | ASP.NET Core MVC, Razor, Bootstrap |
| API | REST + Swagger/OpenAPI |
| Data | Entity Framework Core 8, SQLite |
| Cross-cutting | DTOs, validation, API key, rate limiting |
| Hosting | Fly.io (`malyaka-shop.fly.dev`) |

---

## Features

**Storefront**

- Category catalog and product cards  
- Session-based shopping cart  
- Order checkout persisted in DB  
- Seed data on first run  

**REST API**

- CRUD-style endpoints for products & categories  
- Orders with line items  
- Search / filter / sort / pagination (Cyrillic search runs in SQLite via `lower_u`)  
- Orders: pagination + one line per product with `quantity`  
- Analytics endpoint (`/api/stats`)  
- `X-Api-Key` only on protected endpoints (Swagger marks the same)  
- Rate limit on `/api/*` only, **per client IP** (60 req/min)  
- CORS limited to the shop origin + localhost  

---

## REST API

Docs UI: [malyaka-shop.fly.dev/swagger](https://malyaka-shop.fly.dev/swagger)

| Endpoint | Methods | Description |
|----------|---------|-------------|
| `/api/products` | GET, POST, PUT, DELETE | Catalog + filters & pagination |
| `/api/categories` | GET, POST, PUT | Categories + products by category |
| `/api/orders` | GET, POST | Orders with items + pagination (**API key**) |
| `/api/stats` | GET | Counts, revenue, favourites |

Protected endpoints need header `X-Api-Key`.  
Server reads the key from environment variable **`MALYAKA_API_KEY`** (not committed to the repo).

Local development: set the variable, or use `appsettings.Development.json` → `ApiSettings:ApiKey`.

```bash
# Windows PowerShell
$env:MALYAKA_API_KEY = "your-secret"

# Products (Cyrillic search + filters)
curl "https://malyaka-shop.fly.dev/api/products?search=мастихин&page=1&pageSize=5"

# Stats (public)
curl "https://malyaka-shop.fly.dev/api/stats"
```

---

## Quick start

```bash
git clone https://github.com/top-secret666/malyaka-shop.git
cd malyaka-shop/Shop
dotnet restore
dotnet run
```

- Store: http://localhost:5000  
- Swagger: http://localhost:5000/swagger  

Database defaults to SQLite (`malyaka.db`). Schema + seed run on startup.

```json
"DefaultConnection": "Data Source=malyaka.db"
```

---

## Project structure

```text
├── painter_Shop.sln
├── Dockerfile / fly.toml
├── docs/screenshots/
└── Shop/
    ├── Controllers/        # MVC pages
    ├── Controllers/Api/    # REST endpoints
    ├── Api/                # DTOs, mapping, API key filter
    ├── Data/               # EF Core, models, repositories
    ├── Views/ · ViewModels/
    └── wwwroot/            # static assets
```

---

## Store pages

| Page | URL |
|------|-----|
| Home | `/` |
| Graphics | `/Painters/List/graphics` |
| Brushes | `/Painters/List/brush` |
| Paints | `/Painters/List/paints` |
| Sculpture | `/Painters/List/gypsum` |
| Cart | `/ShopPaintert/` |
| Checkout | `/Order/Checkout` |

---

## Author

Student project · introductory practice **2024** · portfolio / .NET junior

<p align="center">
  <sub>Made for learning, demos and clean commit history</sub>
</p>
