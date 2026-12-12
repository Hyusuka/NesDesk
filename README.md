# NexDesk ERP

**NexDesk ERP** is an integrated **Enterprise Resource Planning (ERP)** and **IT Service Management (ITSM)** platform built with **.NET 10**, **ASP.NET Core**, **Entity Framework Core**, and **Blazor WebAssembly**.

Designed as a **Modular Monolith** following **Clean Architecture** and **Domain-Driven Design (DDD)** principles, NexDesk ERP unifies core business operations—Organization, Human Resources, CRM, Product Catalog, Inventory, Procurement, Sales, Finance, Asset Management, and IT Helpdesk—within a single maintainable, strongly typed codebase.

---

## Table of Contents

- [Architecture Overview](#architecture-overview)
- [How the System Works](#how-the-system-works)
- [Business Modules & Domain Workflows](#business-modules--domain-workflows)
- [Security Summary](#security-summary)
- [Technology Stack](#technology-stack)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [Testing & CI](#testing--ci)
- [Documentation](#documentation)

---

## Architecture Overview

NexDesk ERP separates business logic from infrastructure and delivery mechanisms across seven projects, with dependency boundaries verified automatically by `NexDesk.ArchitectureTests`:

```text
NexDesk.Web (Blazor WASM + MudBlazor)
       │  HTTP / JSON + JWT Bearer
       ▼
NexDesk.Api (Controllers, Middleware, Swagger/OpenAPI)
       │
       ├──► NexDesk.Application (CQRS Commands/Queries, MediatR Pipeline, FluentValidation, DTOs)
       │           │
       │           ▼
       │    NexDesk.Domain (Entities, Enums, Domain Rules, Result Pattern, Events)
       │
       └──► NexDesk.Infrastructure (EF Core DbContext, Interceptors, Identity, JWT, Redis Cache)
                   ▲
NexDesk.Worker ────┘ (Background Worker Host)
NexDesk.Contracts  (Shared Role & Permission Constants, Integration Event Contracts)
```

### Key Architectural Patterns

- **Clean Architecture Dependency Rule**: `Domain` has zero dependencies on external projects; `Application` depends only on `Domain`; `Infrastructure` implements Application abstractions; `Api` composes the runtime pipeline.
- **Modular Monolith with Schema Isolation**: Each business domain owns its entities, EF Core configurations, and dedicated SQL Server schema (`organization`, `hr`, `crm`, `catalog`, `inventory`, `procurement`, `sales`, `finance`, `assets`, `helpdesk`), making future extraction into independent services straightforward.
- **CQRS with MediatR**: Commands and queries are isolated per feature with dedicated handlers, keeping controllers thin and free of business logic.
- **Result Pattern (`Result` / `Result<T>`)**: Expected business rule failures (e.g., invalid ticket transitions, unbalanced journal entries, duplicate SKUs/tags) return structured `Result` failures instead of throwing exceptions for control flow.

---

## How the System Works

Every API request flows through a standardized, observable pipeline from client to database:

```text
1. Client (NexDesk.Web / API Consumer)
   └─ Sends HTTP request with `Authorization: Bearer <access_token>` and optional `X-Correlation-Id`.

2. API Middleware Pipeline (NexDesk.Api)
   ├─ CorrelationIdMiddleware   ─ Ensures every request/response carries `X-Correlation-Id` and enriches Serilog logs.
   ├─ GlobalExceptionMiddleware ─ Catches unhandled/validation exceptions and returns RFC 7807 `ProblemDetails` (`application/problem+json`).
   └─ Auth Middleware           ─ Validates JWT signature, issuer, audience, and lifetime (`ClockSkew = TimeSpan.Zero`).

3. Application CQRS Pipeline (NexDesk.Application via MediatR)
   ├─ LoggingBehavior           ─ Logs request execution and timing.
   ├─ ValidationBehavior        ─ Executes all FluentValidation `AbstractValidator<T>` rules before the handler runs.
   └─ Command / Query Handler   ─ Enforces application/domain rules via `IApplicationDbContext`, `ICurrentUser`, `IDateTime`.

4. Persistence & Interceptors (NexDesk.Infrastructure)
   ├─ AuditableEntityInterceptor    ─ Automatically populates `CreatedAt`, `CreatedBy`, `UpdatedAt`, `UpdatedBy` (UTC).
   ├─ SoftDeleteInterceptor         ─ Converts `Delete` operations on `ISoftDeletable` entities into soft deletes (`IsDeleted = true`).
   ├─ DomainEventDispatcher         ─ Dispatches domain events upon save.
   └─ SQL Server + Redis            ─ Persists transactional data and provides distributed caching (`ICacheService`).

5. Standardized Response Envelope
   └─ Controllers return `ApiResponse<T>` (`Success`, `Message`, `Data`, `Errors`) or `ProblemDetails` on error.
```

---

## Business Modules & Domain Workflows

| Module | Schema | Core Entities | Key Implemented Workflows & Rules |
| :--- | :--- | :--- | :--- |
| **Identity** | `dbo` | `ApplicationUser`, `ApplicationRole`, `Permission`, `RolePermission`, `RefreshToken` | Registration, JWT login, refresh token rotation, role & permission lookup |
| **Organization** | `organization` | `Company`, `Branch`, `Department`, `Position`, `Currency` | Multi-company/branch structure, department hierarchy, currency configuration |
| **Human Resources** | `hr` | `Employee`, `LeaveTypeConfig`, `LeaveBalance`, `LeaveRequest` | Employee directory linked optionally to Identity users (`UserId`), leave structures |
| **CRM** | `crm` | `Customer`, `CustomerContact`, `CustomerAddress`, `CustomerInteraction` | Customer directory, contacts, addresses, interaction tracking |
| **Product Catalog** | `catalog` | `ProductCategory`, `UnitOfMeasure`, `Product`, `ProductVariant`, `PriceList`, `PriceListItem` | SKU/product management, variants, units of measure, pricing lists |
| **Inventory** | `inventory` | `Warehouse`, `WarehouseLocation`, `InventoryItem`, `InventoryTransaction`, `StockAdjustment`, `StockTransfer` | Warehouse & location tracking, stock movements, adjustments, transfers |
| **Procurement** | `procurement` | `Supplier`, `PurchaseRequest`, `PurchaseOrder`, `GoodsReceipt`, `SupplierInvoice` | Supplier directory, purchase requests & orders, goods receiving, supplier invoicing |
| **Sales** | `sales` | `Quotation`, `SalesOrder`, `CustomerInvoice`, `Payment`, `Shipment` | Quotations, sales orders, invoicing, payment & shipment records |
| **Finance** | `finance` | `Account`, `JournalEntry`, `JournalEntryLine`, `Receivable`, `Payable`, `Expense`, `Revenue`, `TaxTransaction` | Chart of accounts, double-entry journal posting enforcing **Total Debit = Total Credit** |
| **Asset Management** | `assets` | `AssetCategory`, `Asset`, `AssetAssignment`, `AssetMaintenance`, `AssetTransfer`, `AssetWarranty` | Asset registration with unique `AssetTag`, lifecycle status (`Procured` → `InStock` → `Assigned` → `Maintenance` → `Disposed`) |
| **NexDesk ITSM** | `helpdesk` | `Ticket`, `TicketComment`, `TicketHistory`, `KnowledgeArticle` | Ticket queue (`INC-YYYYMMDD-XXXX`), priority-based SLA due dates, lifecycle transitions (`Open` → `Assigned` → `InProgress` / `WaitingUser` → `Resolved` → `Closed`, plus reopen), internal/public comments, audit history, IT asset linking, Knowledge Base publishing |

---

## Security Summary

NexDesk ERP applies defense-in-depth security across authentication, authorization, validation, auditing, and error handling. See [docs/SECURITY.md](docs/SECURITY.md) for full technical details.

- **JWT Bearer Authentication**: Short-lived HMAC-SHA256 signed access tokens (`Jwt:ExpirationInMinutes`, zero clock skew) paired with cryptographically random 256-bit refresh tokens stored in SQL Server (`RefreshTokens`) with **7-day expiry and automatic rotation/revocation** on use.
- **Password & Account Enforcement**: ASP.NET Core Identity enforces a minimum 8-character password containing uppercase, lowercase, digit, and special characters, unique email addresses, and an `IsActive` account status check on both login and token refresh.
- **Permission-Based Authorization Architecture**: Combines coarse-grained `Roles` with fine-grained `Permission` constants (`tickets.read`, `tickets.assign`, `tickets.resolve`, `assets.read`, `invoices.approve`, etc.) backed by `PermissionPolicyProvider` and `PermissionAuthorizationHandler`.
- **Auditability & Soft Delete**: `AuditableEntityInterceptor` and `SoftDeleteInterceptor` automatically stamp user/timestamp audit fields and prevent accidental physical deletion of soft-deletable records.
- **Safe Error Handling & Traceability**: `GlobalExceptionMiddleware` converts exceptions into RFC 7807 `ProblemDetails` correlated via `X-Correlation-Id`, avoiding raw stack traces in API responses.
- **Optimistic Concurrency**: `BaseEntity` provides a `RowVersion` concurrency token across domain entities.

> **Important Security Notice**: Development configuration files (`appsettings.json`, `appsettings.Development.json`, `docker-compose.yml`) contain placeholder local credentials and JWT keys for local setup only. Always override `ConnectionStrings` and `Jwt:Secret` via environment variables or a secret manager before deploying to any shared or production environment, and change the seeded default admin password (`Admin@123456`) immediately.

---

## Technology Stack

- **Runtime & Framework**: .NET 10, ASP.NET Core 10, Blazor WebAssembly
- **UI Components**: MudBlazor 8
- **Persistence**: Entity Framework Core 10, SQL Server 2022
- **Caching**: Redis (`StackExchange.Redis`)
- **Messaging & Background Jobs**: MassTransit + RabbitMQ *(packages & Docker service configured)*
- **CQRS & Validation**: MediatR, FluentValidation
- **Logging & Observability**: Serilog, Swagger / OpenAPI (`Swashbuckle.AspNetCore`)
- **Testing**: xUnit, FluentAssertions, NetArchTest.Rules, Testcontainers (SQL Server)
- **Containerization & CI**: Docker Compose, GitHub Actions

---

## Project Structure

```text
NexDesk ERP/
├── .github/workflows/ci.yml        # GitHub Actions CI pipeline (restore, build, test)
├── docs/
│   ├── ARCHITECTURE.md             # Layering and cross-cutting architecture notes
│   └── SECURITY.md                 # Authentication, authorization, data protection, hardening
├── src/
│   ├── NexDesk.Api/                # REST API controllers, middleware, Swagger, DI composition
│   ├── NexDesk.Application/        # CQRS commands/queries, validators, DTOs, interfaces
│   ├── NexDesk.Contracts/          # Shared role/permission constants and integration events
│   ├── NexDesk.Domain/             # Core entities, enums, domain rules, Result pattern
│   ├── NexDesk.Infrastructure/     # EF Core DbContext, migrations, Identity, JWT, Redis
│   ├── NexDesk.Web/                # Blazor WebAssembly UI, MudBlazor pages, HTTP services
│   └── NexDesk.Worker/             # Background worker host
├── tests/
│   ├── NexDesk.UnitTests/          # Domain & business rule unit tests
│   ├── NexDesk.ArchitectureTests/  # Clean Architecture dependency boundary tests
│   └── NexDesk.IntegrationTests/   # API + Testcontainers SQL Server integration tests
├── Directory.Build.props
├── Directory.Packages.props        # Central Package Management (CPM)
├── docker-compose.yml              # Local SQL Server, Redis, and RabbitMQ services
└── NexDesk.slnx                    # Solution file
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop) (for SQL Server, Redis, RabbitMQ, and integration tests)

### 1. Start Infrastructure Services

```bash
docker-compose up -d
```

This starts:
- **SQL Server 2022** on `localhost:1433`
- **Redis 7** on `localhost:6379`
- **RabbitMQ 4 (Management)** on `localhost:5672` and UI `http://localhost:15672`

### 2. Apply Database Migrations

```bash
dotnet ef database update --project src/NexDesk.Infrastructure --startup-project src/NexDesk.Api
```

### 3. Run the Backend API

```bash
dotnet run --project src/NexDesk.Api/NexDesk.Api.csproj
```

- Swagger UI (Development): `https://localhost:<port>/swagger`
- On startup, `IdentitySeeder` seeds system roles (`SystemAdmin`, `TenantAdmin`, `Manager`, `Agent`, `Employee`) and the default administrator account:
  - **Username**: `admin`
  - **Password**: `Admin@123456` *(development seed only — rotate immediately in non-local environments)*

### 4. Run the Blazor WebAssembly Frontend

```bash
dotnet run --project src/NexDesk.Web/NexDesk.Web.csproj
```

---

## Testing & CI

Run the unit and architecture test suites locally:

```bash
dotnet build
dotnet test tests/NexDesk.UnitTests/NexDesk.UnitTests.csproj --no-build
dotnet test tests/NexDesk.ArchitectureTests/NexDesk.ArchitectureTests.csproj --no-build
```

Run the full suite including SQL Server integration tests (requires Docker Desktop running):

```bash
dotnet test --no-build
```

GitHub Actions automatically runs restore, build, and test verification on pushes and pull requests to `main` via [.github/workflows/ci.yml](.github/workflows/ci.yml).

---

## Documentation

- [Architecture Guide](docs/ARCHITECTURE.md)
- [Security Architecture & Hardening](docs/SECURITY.md)
