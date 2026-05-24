# Inventory Management System

Full-stack inventory management demo: ASP.NET Core 8 Web API + Angular 18 SPA.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)

## Backend

```powershell
cd backend\src\InventoryManagement.Api
dotnet run
```

API: http://localhost:5090  
Swagger: http://localhost:5090/swagger

### Highlights

- Generic `Repository<T>` with EF Core (products/categories) and in-memory `List`/`Dictionary` (inventory transactions)
- `ProductSearchEngine<T>` — fuzzy search (Levenshtein), weighted fields, BCL only
- Custom `RequestTimingMiddleware`, search result cache, category tree, `IComparable<Product>`
- Record DTOs, pattern-matching validation, manual form binding (`POST /api/products/manual`)
- Custom JSON export (`GET /api/products/export`)

## Frontend

```powershell
cd client
npm install
npm start
```

App: http://localhost:4200 (proxies `/api` to the backend)

```powershell
npm test
```

## Seed data

Sample categories (Electronics → Computers, Office Supplies) and products (Laptop, Mouse, Notebook) are loaded on startup.

## Example API calls

```http
GET /api/products?search=lptop&page=1&pageSize=10
GET /api/categories/tree
POST /api/inventory/adjust
Content-Type: application/json

{ "productId": "...", "delta": -5, "reason": "Sold" }
```
