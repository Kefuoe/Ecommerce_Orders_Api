# Fragomen Orders API

A minimal Orderss API  **ASP.NET Core Web API**. It allows users to manage(CRUD) orders.

---
## How to Run the Project
# From repo root
docker compose -f src/docker-compose.yml up -d

# First time: create DB schema
dotnet tool install --global dotnet-ef
dotnet ef migrations add Initial --project src/OrdersApi --startup-project src/OrdersApi
dotnet ef database update --project src/OrdersApi --startup-project src/OrdersApi

# Run API
dotnet run --project src/OrdersApi
# Browse
# https://localhost:52944/swagger/index.html  (port depends on Kestrel; check console)

--

## Assumptions
- Order numbers must be strictly increasing per insert; we use a database sequence for concurrency safety.
- Update replaces entire item collection
- Caching uses cache-aside pattern with explicit invalidation on create/update/delete.
- Messaging only publishes the event; no consumer is required.

--

## Features
- Minimal API + EF Core (SQL Server) + Swagger

- Validation (at least one item)

- Business logic: incrementing order numbers via SQL Server sequence

- Persistent storage (SQL Server, Docker)

- Logging + ProblemDetails

- Caching: Hybrid (in-memory + Redis distributed)

- Messaging: MassTransit + RabbitMQ publishes OrderStateChangedEvent

- Dependency composition: docker-compose (SQL Server, Redis, RabbitMQ)

- Unit tests (endpoints + business logic + event publishing)

## 📦 Technologies Used

### 🔧 Backend (ASP.NET Core)
- .NET 8 Web API
- Entity Framework Core
- SQL Server (LocalDB or any)
- DTOs
- Error Handling & Logging
- Messaging (RabbitMq and MassTransit)
- Caching with Redis


---

## Endpoints

Profiles

GET /Orders - Retrieves all orders.

GET /Orders/{id} - Retrieve an Order by ID.

POST /Orders - Create a new order.

PUT /Orders/{id} - Update an existing order.

DELETE /Orders/{id} - Delete an order.

## Unit Testing
Backend Tests
Navigate to the test project directory:

Run the tests:
dotnet test

License

This project is licensed under the MIT License.

Contributors
Kefuoe Mofoka - Developer

Feel free to contribute to this project by submitting issues or pull requests!
