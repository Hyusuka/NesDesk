# NexDesk ERP

NexDesk is a modern, Modular Monolithic ERP built on .NET 10 and Blazor WebAssembly, following Clean Architecture principles.

## Quick Start

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

### Running Locally
1. Start infrastructure services:
   ```bash
   docker-compose up -d
   ```
2. Run the API:
   ```bash
   dotnet run --project src/NexDesk.Api/NexDesk.Api.csproj
   ```
3. Run the Blazor Web Frontend:
   ```bash
   dotnet run --project src/NexDesk.Web/NexDesk.Web.csproj
   ```

## Architecture
See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for details on the Clean Architecture and Modular Monolith design.

## Security
See [docs/SECURITY.md](docs/SECURITY.md) for details on Authentication, Authorization, and Data Protection.
