**[English](README.md) | [Español](README.es.md)**

# FastFood Inventory & POS

Sistema de escritorio ligero de punto de venta, inventario opcional e historial de ventas para negocios de comida rápida. Desarrollado en C# y WinForms sobre .NET 8 con una base de datos SQLite local: sin servidor, sin servicios externos y sin instalación adicional para ejecutarlo.

![.NET 8](https://img.shields.io/badge/.NET-8-512BD4) ![C#](https://img.shields.io/badge/C%23-239120) ![WinForms](https://img.shields.io/badge/WinForms-0078D4) ![SQLite](https://img.shields.io/badge/SQLite-003B57) ![v1.1](https://img.shields.io/badge/version-v1.1-16A34A)

## Contexto y estado actual

Nació en 2025 para un negocio local de comida rápida y fue refactorizado en 2026 hasta la **v1.1** tras probar flujos reales de mostrador: clics repetidos rápidos, control opcional de stock, estados explícitos de botones administrativos, cálculo de devuelta e historial de ventas.

Es una aplicación de escritorio de una sola máquina respaldada por un archivo SQLite local (`empanaderia.db`) generado automáticamente en el primer arranque. La próxima etapa planificada (**v1.2**) es empaquetar un instalador de Windows para su despliegue en escritorio.

## Capturas de pantalla

Los espacios están listos; coloca los PNG en `docs/screenshots/` para que se rendericen.

| Punto de Venta | Inventario y Categorías | Historial de Ventas |
| --- | --- | --- |
| [POS](docs/screenshots/pos.png) | [Inventario y Categorías](docs/screenshots/inventory.png) | [Historial de Ventas](docs/screenshots/history.png) |
| ![POS](docs/screenshots/pos.png) | ![Inventario y Categorías](docs/screenshots/inventory.png) | ![Historial de Ventas](docs/screenshots/history.png) |

## Funcionalidades principales

### Punto de Venta
- Catálogo filtrable por búsqueda y botones de categoría (`TODOS`, `Limpiar búsqueda`).
- Botones rápidos `Vender` y `−` en la grilla para clics repetidos ágiles.
- Cálculo en vivo del total y la devuelta (`Devuelta`).
- Métodos de pago: `Efectivo` (monto recibido opcional, `Vacío = pago exacto`), `Transferencia` y `Tarjeta`.
- Alerta no bloqueante de stock insuficiente mostrada solo para productos con `ControlaStock` habilitado.
- Reporte de cierre diario mediante `Reporte de ventas de hoy`.

### Inventario y Categorías
- Stock opcional por producto: `ControlaStock = 0` muestra `-` (hecho al momento); `ControlaStock = 1` usa stock numérico con alertas cromáticas (`0` rojo, `1–5` ámbar).
- Edición a un clic con estados explícitos de botones (`Guardar`, `Actualizar`, `Inhabilitar` / `Reactivar`).
- Vistas `Ver inhabilitados` y `Ver inhabilitadas`, además de borrado lógico mediante el campo `Activo`.
- Reglas de integridad cruzada: se bloquea inhabilitar una categoría con productos activos; reactivar un producto inactivo reactiva también su categoría inhabilitada en una sola transacción (con confirmación); se detectan nombres de producto duplicados inhabilitados al guardar.

### Historial de Ventas
- Filtros por período: `Hoy`, `Últimos 7 días`, `Este mes`, `Todas` y rango de fechas personalizado.
- Resumen de cantidad de ventas, total y totales por método de pago (`Efectivo`, `Transferencia`, `Tarjeta`).
- Carga automática del detalle de la primera venta, incluido el desglose de pago y devuelta en ventas en efectivo.

## Stack tecnológico

| Componente | Valor exacto |
| --- | --- |
| Framework | .NET 8 (`net8.0-windows`) |
| Lenguaje | C# (tipos de referencia anulables e `using` implícitos habilitados) |
| Interfaz | Windows Forms (`UseWindowsForms = true`) |
| Base de datos | SQLite mediante `Microsoft.Data.Sqlite` `8.0.25` |
| Archivo local | `empanaderia.db` (generado en el primer arranque, ignorado por Git) |
| Solución | `Sistema simple de empanadas.sln` |

## Decisiones técnicas y esquema SQLite

Cuatro tablas reales creadas por `Conexion.InicializarBaseDeDatos()`:

| Tabla | Columnas |
| --- | --- |
| `Productos` | `Id`, `Nombre`, `Categoria`, `Precio`, `Stock`, `Activo`, `ControlaStock` |
| `Categorias` | `Id`, `Nombre` (`UNIQUE`), `Activo` |
| `Ventas` | `Id`, `Fecha`, `Total`, `MetodoPago`, `MontoRecibido`, `Devuelta` |
| `DetalleVenta` | `Id`, `VentaId` (`FK` → `Ventas.Id`), `Producto`, `PrecioCobrado`, `Cantidad` |

- **Migraciones idempotentes:** `CREATE TABLE IF NOT EXISTS` y `AsegurarColumna(...)` consulta `PRAGMA table_info` antes de `ALTER TABLE ADD COLUMN`, completando `ControlaStock = 1` en filas existentes con `Stock > 0` sin pérdida de datos.
- **Transacciones atómicas:** el cobro registra la venta, sus líneas y el descuento de stock en una sola transacción; la reactivación conjunta de categoría + producto también es transaccional.
- **Separación de responsabilidades:** el flujo de venta permanece aislado de la administración de catálogo/categorías y del historial de solo lectura.
- **Estilos centralizados:** `EstilosUI.cs` define la paleta clara, el renderizado de grillas/botones/celdas, los colores de stock, los estados deshabilitados/hover y el formato de moneda (`RD$ #,##0.00`).
- **Mantenibilidad:** fuentes en UTF-8, archivos `*.Designer.cs` compatibles con el Diseñador de WinForms y grillas de solo lectura con `FillWeight` / `MinimumWidth` explícitos.

## Cómo ejecutarlo localmente

**Requisitos:** Windows y el SDK de .NET 8.

```bash
git clone https://github.com/kuroashi-Alcantara/fastfood-inventory-pos.git
cd fastfood-inventory-pos
dotnet restore "Sistema simple de empanadas.sln"
dotnet build "Sistema simple de empanadas.sln"
dotnet run --project "Sistema simple de empanadas/Sistema simple de empanadas.csproj"
```

La base de datos SQLite (`empanaderia.db`) se genera automáticamente en el primer arranque en el directorio de trabajo y está incluida en `.gitignore`.

## Estructura del repositorio

```text
.
├── README.md
├── README.es.md
├── docs/
│   └── screenshots/          # pos.png, inventory.png, history.png
├── Sistema simple de empanadas.sln
└── Sistema simple de empanadas/
    ├── Program.cs
    ├── Conexion.cs           # Esquema SQLite y migraciones idempotentes
    ├── EstilosUI.cs          # Tema, grillas, botones y formato de celdas
    ├── Form1.cs              # Punto de Venta + Inventario y Categorías
    ├── Form1.Designer.cs
    ├── FormHistorial.cs      # Historial de ventas
    ├── FormHistorial.Designer.cs
    ├── FormNuevaCategoria.cs # Alta de categorías
    ├── FormNuevaCategoria.Designer.cs
    └── Sistema simple de empanadas.csproj
```

## Hoja de ruta (Roadmap)

- **v1.2:** instalador de Windows para despliegue en escritorio.
- **Mejoras futuras opcionales:** respaldo automático de la base de datos, reportes exportables.

## Autor

**Feliberto Alcantara Otañez** — [GitHub](https://github.com/kuroashi-Alcantara) · [Portafolio](https://portafolio-web-dun-nine.vercel.app)
