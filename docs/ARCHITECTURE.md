# Architecture

NexDesk is built using a Modular Monolith architecture based on Clean Architecture principles.

## Layers

1. **Domain (`NexDesk.Domain`)**: Contains enterprise logic and types (Entities, Value Objects, Domain Events). Has NO dependencies on any other layer.
2. **Application (`NexDesk.Application`)**: Contains business logic, CQRS commands/queries (MediatR), and interface definitions (`IApplicationDbContext`). Depends only on `Domain`.
3. **Infrastructure (`NexDesk.Infrastructure`)**: Contains implementations of Application interfaces. This includes EF Core (`NexDeskDbContext`), Redis cache, JWT generation, and RabbitMQ messaging. Depends on `Application`.
4. **API (`NexDesk.Api`)**: The presentation layer. Contains Controllers and Middleware. Depends on `Infrastructure` and `Application` for DI registration.
5. **Contracts (`NexDesk.Contracts`)**: Shared constants (Roles, Permissions) and integration event schemas used across boundaries.
6. **Worker (`NexDesk.Worker`)**: Background service host for outbox processing, cron jobs, and message consumption.
7. **Web (`NexDesk.Web`)**: Blazor WebAssembly frontend. Communicates exclusively via the API.

## Cross-Cutting Concerns
- **Result Pattern**: `Result<T>` is used for all Application layer returns instead of throwing exceptions for business validation.
- **Central Package Management (CPM)**: All NuGet dependencies are versioned centrally in `Directory.Packages.props`.
