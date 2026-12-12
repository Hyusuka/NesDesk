# Security

NexDesk ERP enforces strict security standards.

## Authentication
Authentication is handled via JWT (JSON Web Tokens).
- `access_token`: Short-lived token used for API requests.
- `refresh_token`: Long-lived token stored securely (e.g., HttpOnly cookie or secure storage) to obtain new access tokens.

## Authorization
Authorization is granular and based on Permissions, not just Roles.
- **Roles**: High-level groupings (e.g., `SystemAdmin`, `TenantAdmin`, `Agent`).
- **Permissions**: Specific atomic actions (e.g., `Users.Create`, `Tickets.Update`).
- **Implementation**: The API uses `[HasPermission(Permissions.Users.View)]` which ties into a custom ASP.NET Core `AuthorizationHandler`.

## Data Protection
- **Soft Deletes**: Entities implementing `ISoftDeletable` are never physically deleted from the database. An EF Core Interceptor automatically sets `IsDeleted = true` and `DeletedAt = DateTime.UtcNow`, and global query filters exclude them from read queries.
- **Auditing**: `AuditableEntity` implementations automatically receive `CreatedBy`, `CreatedAt`, `UpdatedBy`, and `UpdatedAt` values via the `AuditableEntityInterceptor`.
