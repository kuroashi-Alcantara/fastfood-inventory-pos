**[English](README.md) | [Español](README.es.md)**

# FastFood Inventory & POS

A lightweight Windows desktop point-of-sale, optional inventory, and sales history system for fast-food businesses. Built with C# and WinForms on .NET 8 with a local SQLite database — no server, no external services, no setup beyond running the app.

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4) ![C#](https://img.shields.io/badge/C%23-239120) ![WinForms](https://img.shields.io/badge/WinForms-0078D4) ![SQLite](https://img.shields.io/badge/SQLite-003B57) ![v1.1](https://img.shields.io/badge/version-v1.1-16A34A)

## Context & Current Status

Originally built in 2025 for a local fast-food business, the project was refactored in 2026 into **v1.1** after testing real counter workflows: rapid repeated clicks, optional stock tracking, explicit administrative button states, payment change calculation, and sales history.

It is a single-machine desktop application backed by a local SQLite file (`empanaderia.db`) generated automatically on first launch. The next planned step (**v1.2**) is packaging a Windows installer for desktop deployment.

## Screenshots

Screenshot slots are ready; drop the PNG files into `docs/screenshots/` to render them.

| Point of Sale | Inventory & Categories | Sales History |
| --- | --- | --- |
| [POS](docs/screenshots/pos.png) | [Inventory & Categories](docs/screenshots/inventory.png) | [Sales History](docs/screenshots/history.png) |
| ![POS](docs/screenshots/pos.png) | ![Inventory & Categories](docs/screenshots/inventory.png) | ![Sales History](docs/screenshots/history.png) |

## Key Features

### Point of Sale
- Filterable catalog by search text and category buttons (`TODOS`, `Limpiar búsqueda`).
- One-click `Vender` and `−` grid buttons for fast repeated clicks.
- Live total and change (`Devuelta`) calculation.
- Payment methods: `Efectivo` (optional amount received, `Vacío = pago exacto`), `Transferencia`, and `Tarjeta`.
- Non-blocking low-stock confirmation shown only for products whose `ControlaStock` is enabled.
- Daily counter report via `Reporte de ventas de hoy`.

### Inventory & Categories
- Optional stock per product: `ControlaStock = 0` renders `-` (made to order); `ControlaStock = 1` uses numeric stock with color cues (`0` red, `1–5` amber).
- One-click product editing with explicit button states (`Guardar`, `Actualizar`, `Inhabilitar` / `Reactivar`).
- Toggleable `Ver inhabilitados` and `Ver inhabilitadas` views plus soft deletion through the `Activo` flag.
- Cross-entity integrity rules: deactivating a category with active products is blocked; reactivating an inactive product reactivates its inactive category in a single transaction (with confirmation); inactive duplicate product names are detected on save.

### Sales History
- Period filters: `Hoy`, `Últimos 7 días`, `Este mes`, `Todas`, and a custom date range.
- Summary of sale count, total, and totals per payment method (`Efectivo`, `Transferencia`, `Tarjeta`).
- Automatic loading of the first sale's detail, including payment and change breakdown for cash sales.

## Tech Stack

| Component | Exact value |
| --- | --- |
| Framework | .NET 8 (`net8.0-windows`) |
| Language | C# (nullable reference types, implicit usings enabled) |
| UI | Windows Forms (`UseWindowsForms = true`) |
| Database | SQLite via `Microsoft.Data.Sqlite` `8.0.25` |
| Local DB file | `empanaderia.db` (generated on first run, ignored by Git) |
| Solution | `Sistema simple de empanadas.sln` |

## Engineering Decisions & SQLite Schema

Four real tables created by `Conexion.InicializarBaseDeDatos()`:

| Table | Columns |
| --- | --- |
| `Productos` | `Id`, `Nombre`, `Categoria`, `Precio`, `Stock`, `Activo`, `ControlaStock` |
| `Categorias` | `Id`, `Nombre` (`UNIQUE`), `Activo` |
| `Ventas` | `Id`, `Fecha`, `Total`, `MetodoPago`, `MontoRecibido`, `Devuelta` |
| `DetalleVenta` | `Id`, `VentaId` (`FK` → `Ventas.Id`), `Producto`, `PrecioCobrado`, `Cantidad` |

- **Idempotent migrations:** `CREATE TABLE IF NOT EXISTS` plus `AsegurarColumna(...)` inspects `PRAGMA table_info` before `ALTER TABLE ADD COLUMN`, backfilling `ControlaStock = 1` for existing rows with `Stock > 0` without losing data.
- **Atomic transactions:** checkout writes the sale, its line items, and the stock decrement in one transaction; joint category + product reactivation is likewise transactional.
- **Separation of concerns:** the sales flow stays isolated from catalog/category administration and read-only history.
- **Centralized styling:** `EstilosUI.cs` defines the light-theme palette, grid/button/cell rendering, stock color cues, disabled/hover states, and currency formatting (`RD$ #,##0.00`).
- **Maintainability:** UTF-8 sources, WinForms Designer-compatible `*.Designer.cs` files, and read-only grids with explicit `FillWeight` / `MinimumWidth` sizing.

## Run Locally

**Requirements:** Windows and the .NET 8 SDK.

```bash
git clone https://github.com/kuroashi-Alcantara/fastfood-inventory-pos.git
cd fastfood-inventory-pos
dotnet restore "Sistema simple de empanadas.sln"
dotnet build "Sistema simple de empanadas.sln"
dotnet run --project "Sistema simple de empanadas/Sistema simple de empanadas.csproj"
```

The SQLite database (`empanaderia.db`) is created automatically on first launch in the working directory and is listed in `.gitignore`.

## Repository Structure

```text
.
├── README.md
├── README.es.md
├── docs/
│   └── screenshots/          # pos.png, inventory.png, history.png
├── Sistema simple de empanadas.sln
└── Sistema simple de empanadas/
    ├── Program.cs
    ├── Conexion.cs           # SQLite schema and idempotent migrations
    ├── EstilosUI.cs          # Theme, grids, buttons and cell formatting
    ├── Form1.cs              # POS + Inventory & Categories
    ├── Form1.Designer.cs
    ├── FormHistorial.cs      # Sales history
    ├── FormHistorial.Designer.cs
    ├── FormNuevaCategoria.cs # Category creation
    ├── FormNuevaCategoria.Designer.cs
    └── Sistema simple de empanadas.csproj
```

## Roadmap

- **v1.2:** Windows installer for desktop deployment.
- **Optional future improvements:** automatic database backup, exportable reports.

## Author

**Feliberto Alcantara Otañez** — [GitHub](https://github.com/kuroashi-Alcantara) · [Portafolio](https://portafolio-web-dun-nine.vercel.app)
