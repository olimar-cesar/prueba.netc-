# Product Management API

REST API for product management built with .NET 8 following Clean Architecture and best practices.

## Architecture

The solution follows Clean Architecture with four layers:

- **Product.Domain** - Core entities, business rules, value objects
- **Product.Application** - Use cases, CQRS, DTOs, validation
- **Product.Infrastructure** - Persistence, external services, caching
- **Product.Api** - Controllers, middleware, configuration

## Patterns Used

### Repository Pattern
Abstracts data access behind `IProductRepository` interface. `ProductRepository` handles EF Core operations.

### CQRS (Command Query Responsibility Segregation)
Separates write operations (Commands) from read operations (Queries) using MediatR:
- `CreateProductCommand` / `UpdateProductCommand`
- `GetProductByIdQuery`

### Mediator Pattern
MediatR decouples controllers from handlers. Controllers send requests through MediatR, which routes them to the appropriate handler.

### Dependency Injection
All dependencies are registered via built-in DI container in `DependencyInjection` classes per layer.

## SOLID Principles Applied

- **S** - Each class has a single responsibility (handlers, validators, repositories)
- **O** - Open for extension via interfaces (`IProductRepository`, `IDiscountService`)
- **L** - Implementations are interchangeable (e.g., `DiscountService` implements `IDiscountService`)
- **I** - Interfaces are small and specific
- **D** - High-level modules depend on abstractions, not concrete implementations

## Technologies

- .NET 8 Web API
- Entity Framework Core (SQLite)
- MediatR (CQRS)
- FluentValidation
- Swagger/OpenAPI
- xUnit + Moq + FluentAssertions
- Docker

## Requirements

- .NET 8 SDK
- SQLite (included with EF Core)

## Running Locally

```bash
# Clone the repository
git clone https://github.com/yourusername/product-management.git
cd product-management

# Restore dependencies
dotnet restore

# Run migrations
dotnet ef database update --project Product.Infrastructure --startup-project Product.Api

# Run the API
dotnet run --project Product.Api
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`.

Access Swagger UI at `https://localhost:5001/swagger`.

## Running with Docker

```bash
docker-compose up --build
```

## Running Tests

```bash
dotnet test
```

## API Endpoints

| Method | Path | Description |
|--------|------|-------------|
| POST | /api/v1/products | Create a product |
| PUT | /api/v1/products/{id} | Update a product |
| GET | /api/v1/products/{id} | Get product by ID |
| GET | /health | Health check |

## Health Checks

The `/health` endpoint returns the API health status, including database connectivity.
