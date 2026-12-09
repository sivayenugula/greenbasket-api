# GreenBasket — Vegetable Shop Management System

ఇది real-world style learning project: ఒక vegetable shopలో products, suppliers, purchase receiving, sales billing, stock, low-stock alert, dashboard report నిర్వహించడానికి ASP.NET Core Web API.

## Technology
- C# / .NET 10
- ASP.NET Core Web API + Controllers
- Entity Framework Core
- SQLite database
- Swagger UI
- Dependency Injection, DTOs, validation, middleware
- Service layer + transaction-based stock updates

## Run చేయడం — Ubuntu / WSL మాత్రమే
మీ Windows Smart App Control Windows-built .NET binariesని block చేసింది. అందువల్ల Windows PowerShellలో run చేయకండి. Smart App Controlని disable చేయవద్దు.

1. ZIP extract చేయండి.
2. VS Codeలో `GreenBasket.Api` folder open చేయండి.
3. Ubuntu (WSL) terminal open చేయండి.
4. Terminal project folderలో ఉందని `pwd`తో verify చేయండి.
5. Commands:
   ```bash
   dotnet restore
   dotnet build
   dotnet run
   ```
6. Terminalలో చూపించే localhost URLకి `/swagger` జోడించి browserలో open చేయండి. ఉదా: `http://localhost:5000/swagger` (మీ terminal చూపించిన portనే వాడండి).

Database `greenbasket.db` fileగా project run అయ్యే directoryలో create అవుతుంది. First runలో sample supplier, five vegetables seed అవుతాయి.

## API endpoints

| Method | Endpoint | Purpose |
|---|---|---|
| GET | `/api/products` | All vegetables |
| GET | `/api/products/1` | One product |
| GET | `/api/products/low-stock` | Reorder alerts |
| POST | `/api/products` | Add vegetable |
| PUT | `/api/products/1/price` | Change selling price |
| GET/POST | `/api/suppliers` | Supplier list / add supplier |
| GET/POST | `/api/purchases` | Purchase history / receive stock |
| GET/POST | `/api/sales` | Sales history / create bill |
| GET | `/api/reports/dashboard` | Daily shop summary |
| GET | `/api/reports/stock-movements` | Stock in/out history |

## Example requests

### Add product — POST `/api/products`
```json
{
  "sku": "VEG-BEA-001",
  "name": "Beans",
  "category": "Vegetable",
  "unit": "kg",
  "unitPrice": 75,
  "openingStock": 12,
  "reorderLevel": 4
}
```

### Add supplier — POST `/api/suppliers`
```json
{
  "name": "Local Farm Supplier",
  "phone": "9876543210",
  "address": "Hyderabad"
}
```

### Record purchase / receive stock — POST `/api/purchases`
```json
{
  "supplierId": 1,
  "items": [
    { "productId": 1, "quantity": 20, "unitCost": 18.50 },
    { "productId": 2, "quantity": 10, "unitCost": 24.00 }
  ]
}
```
Purchase increases stock and records stock movements.

### Create sale — POST `/api/sales`
```json
{
  "paymentMethod": "UPI",
  "items": [
    { "productId": 1, "quantity": 2 },
    { "productId": 3, "quantity": 1 }
  ]
}
```
Sale uses each product's current selling price, reduces stock, calculates total, and rejects insufficient stock.

## How the code is organized
- `Models`: database entities (Product, Supplier, Purchase, Sale, StockMovement)
- `DTOs`: request contracts and validation
- `Data`: EF Core DbContext and sample seed data
- `Services`: business rules for purchase/sale and stock updates
- `Controllers`: HTTP endpoints
- `Middleware`: consistent API error responses
- `Program.cs`: dependency injection, database setup, Swagger, middleware, routes

## Learning order
1. Run API and explore Swagger.
2. Read `Program.cs` and understand service registration.
3. Study Product model and Product DTO.
4. Trace `POST /api/products` from controller to DbContext.
5. Trace `POST /api/purchases` and stock increment.
6. Trace `POST /api/sales` and insufficient-stock validation.
7. Inspect stock movement and dashboard endpoints.
8. Add category filtering and product search as your first feature.
9. Add unit tests, authentication, pagination, logging and EF migrations as next improvements.

## Honest production caveats
This is a complete learning MVP, not a production-ready retail system. Before real shop deployment add authentication/authorization, audit/user identity, proper EF Core migrations, automated tests, concurrency protection for simultaneous sales, tax/discount/returns, payment reconciliation, backups, and deployment configuration. `EnsureCreated` is used only to simplify first-time learning.
