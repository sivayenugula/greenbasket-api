# Postman test sequence

Base URL: use the exact URL shown by `dotnet run`, for example `http://localhost:5000`.

1. `GET /api/products` — see seeded vegetables.
2. `GET /api/reports/dashboard` — see dashboard totals.
3. `POST /api/products` — add Beans using README JSON.
4. `POST /api/suppliers` — add a supplier.
5. `POST /api/purchases` — receive stock; verify product stock increased with `GET /api/products`.
6. `POST /api/sales` — create a sale; verify stock decreased.
7. Try selling more than available stock — API should return HTTP 400.
8. `GET /api/products/low-stock` — see reorder list.
9. `GET /api/reports/stock-movements` — inspect stock in/out records.
