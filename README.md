# E-commerce Web API

ASP.NET Core Web API (.NET 10) with EF Core, built step by step across the course sessions.
Domain: categories, products, customers and orders (with order lines).

## Session 1: full CRUD

- `Create / Update / Delete / GetAll / GetById` endpoints for **Categories, Products, Customers, Orders**
- EF Core (SQLite), DTOs (`records` with validation attributes) and `async/await` everywhere
- Business rules: unknown category/customer/product -> `400`, duplicate email or deleting a used
  category/product/customer -> `409`, missing id -> `404`

### Run

```bash
cd src/EcommerceApi
dotnet run --urls http://localhost:5205
```

OpenAPI document (Development): `http://localhost:5205/openapi/v1.json`

## Session 2: EF Core configuration, migrations and seeding

- One `IEntityTypeConfiguration<T>` class per entity (`Data/Configurations`), loaded with
  `ApplyConfigurationsFromAssembly`: max lengths, unique indexes (category name, customer email),
  `DeleteBehavior`, and a `CHECK (Quantity > 0)` constraint on order lines
- Real migrations (`Data/Migrations`) applied on startup with `Database.MigrateAsync()`
- First-run seed data loaded from `Data/Seeding/seed.json` by `StoreSeeder` (idempotent)
- Duplicate category name -> `409`

## Session 3: Filters

Registered globally in `Program.cs`:

| Filter | Type | What it does |
|---|---|---|
| `ActionTimingFilter` | `IAsyncActionFilter` | Adds an `X-Elapsed-Ms` response header |
| `ActionLoggingFilter` | `IActionFilter` | Logs the action, its arguments and its result |
| `ExceptionHandlingFilter` | `IExceptionFilter` | Converts exceptions to `ProblemDetails` (`DbUpdateException` -> 409, `KeyNotFoundException` -> 404, anything else -> 500, message only in Development) |

`DiagnosticsController` (`/api/diagnostics/slow|error|missing`) exists only to demonstrate them.
