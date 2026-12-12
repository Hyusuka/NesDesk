# Security Architecture & Guidelines

NexDesk ERP is designed around defense-in-depth principles across identity, authorization, data integrity, API handling, and secret management.

---

## 1. Authentication & Token Lifecycle

Authentication is stateless for API requests using **JWT (JSON Web Tokens)** backed by **ASP.NET Core Identity** and persistent **Refresh Tokens** in SQL Server.

### Login Flow (`POST /api/v1/auth/login`)

1. `LoginCommandHandler` looks up the `ApplicationUser` by username.
2. Verifies `user.IsActive == true` (disabled accounts are rejected with `Auth.AccountDisabled`).
3. Validates the password hash using ASP.NET Core Identity (`UserManager.CheckPasswordAsync`, PBKDF2 password hashing).
4. Queries the user's effective permissions via `IdentityService.GetUserPermissionsAsync` (`Roles` → `RolePermissions` → `Permissions`).
5. Issues:
   - **Access Token**: Signed with `HMAC-SHA256` (`JwtTokenService.GenerateAccessToken`) containing `sub`, `jti`, `email`, `nameid`, `name`, and `Permission` claims.
   - **Refresh Token**: 32-byte cryptographically random value (`RandomNumberGenerator.Create()`), stored in the `RefreshTokens` table with a **7-day expiration** (`ExpiresAt`).

### Refresh Token Rotation (`POST /api/v1/auth/refresh`)

To limit the impact of stolen refresh tokens, NexDesk implements **single-use refresh token rotation** in `RefreshTokenCommandHandler`:

1. Validates that the submitted refresh token exists and `IsActive` (`RevokedAt == null && ExpiresAt > DateTime.UtcNow`).
2. Confirms the associated user exists and `user.IsActive == true`.
3. Immediately revokes the old refresh token (`RevokedAt = DateTime.UtcNow`, `ReasonRevoked = "Replaced by new token"`, `ReplacedByToken = <newToken>`).
4. Issues a fresh access token with up-to-date permission claims and persists a new 7-day refresh token.

### JWT Validation Parameters (`NexDesk.Infrastructure/DependencyInjection.cs`)

All authenticated API endpoints validate incoming Bearer tokens with:
- `ValidateIssuerSigningKey = true`
- `ValidateIssuer = true`
- `ValidateAudience = true`
- `ClockSkew = TimeSpan.Zero` (no extra grace period after token expiration)

### Frontend Authentication State (`NexDesk.Web`)

`CustomAuthStateProvider` parses the JWT from `Blazored.LocalStorage`, validates the `exp` claim against `DateTimeOffset.UtcNow`, and treats expired or malformed tokens as unauthenticated.

---

## 2. Password & Identity Policies

Configured in `NexDesk.Infrastructure/DependencyInjection.cs` (`AddIdentity<ApplicationUser, ApplicationRole>`):
- **Minimum Length**: 8 characters
- **Complexity**: Must contain at least one digit (`0-9`), one lowercase letter (`a-z`), one uppercase letter (`A-Z`), and one non-alphanumeric character
- **Unique Email**: `RequireUniqueEmail = true`
- **Account Status**: `ApplicationUser.IsActive` must be `true` to obtain or refresh tokens

---

## 3. Authorization Model (RBAC + Permissions)

NexDesk supports a two-tier authorization architecture defined in `NexDesk.Contracts` and `NexDesk.Infrastructure/Identity`:

- **Roles** (`NexDesk.Contracts.Constants.Roles`):
  - `SystemAdmin`, `TenantAdmin`, `Manager`, `Agent`, `Employee`
- **Granular Permissions** (`NexDesk.Contracts.Constants.Permissions`):
  - Format `{module}.{action}`, e.g.:
    - `users.read`, `users.create`, `users.update`, `users.delete`
    - `roles.read`, `roles.create`, `roles.update`, `roles.delete`
    - `tickets.read`, `tickets.create`, `tickets.update`, `tickets.delete`, `tickets.assign`, `tickets.resolve`, `tickets.close`
    - `knowledge.read`, `knowledge.create`, `knowledge.update`, `knowledge.publish`
    - `assets.read`, `assets.create`, `assets.update`, `assets.delete`
    - `invoices.read`, `invoices.create`, `invoices.update`, `invoices.delete`, `invoices.approve`
    - `reports.read`, `reports.export`, `settings.read`, `settings.update`
- **Policy Enforcement Infrastructure**:
  - `PermissionPolicyProvider` dynamically builds `AuthorizationPolicy` instances requiring a `PermissionRequirement` matching the policy name.
  - `PermissionAuthorizationHandler` verifies whether the authenticated `ClaimsPrincipal` possesses a `"Permission"` claim matching `requirement.Permission`.
  - **Current Controller Status**: All module API controllers enforce `[Authorize]` (authenticated JWT required). Fine-grained `[Authorize(Policy = Permissions.*)]` attributes can be enabled per endpoint once `RolePermission` mappings are seeded for each role.

---

## 4. Data Protection, Auditability & Concurrency

### Automatic Audit Trail (`AuditableEntityInterceptor`)

Any entity inheriting `AuditableEntity` automatically receives server-side audit metadata on `SaveChanges` / `SaveChangesAsync`:
- On insert: `CreatedAt` (`IDateTime.UtcNow`) and `CreatedBy` (`ICurrentUser.Id`).
- On update (including owned entities): `UpdatedAt` and `UpdatedBy`.

### Domain Audit History & Financial Integrity

- **Helpdesk (`TicketHistory`)**: Ticket creation, assignment changes, and status transitions append immutable `TicketHistory` records (`FieldName`, `OldValue`, `NewValue`, `ChangedById`, `ChangedAt`) inside `Ticket.Assign` and `Ticket.TransitionStatus`.
- **Finance (`JournalEntry`)**: Enforces balanced double-entry accounting (`TotalDebit == TotalCredit` and non-zero totals) before posting.

### Soft Deletion (`SoftDeleteInterceptor`)

Entities implementing `ISoftDeletable` are protected from accidental physical deletion:
- Intercepts `EntityState.Deleted` and converts it into `EntityState.Modified`.
- Sets `IsDeleted = true`, `DeletedAt = DateTime.UtcNow`, and `DeletedBy = _currentUser.Id`.

### Optimistic Concurrency

`BaseEntity` defines `byte[] RowVersion` to support optimistic concurrency checks and prevent lost updates across concurrent requests.

---

## 5. Input Validation, Error Handling & Traceability

- **Input Validation**: `ServiceCollectionExtensions` disables default ASP.NET model-state short-circuiting (`SuppressModelStateInvalidFilter = true`) in favor of `ValidationBehavior<TRequest, TResponse>` executing **FluentValidation** rules in the MediatR pipeline.
- **Centralized Exception Handling (`GlobalExceptionMiddleware`)**:
  - Catches unhandled exceptions and maps known domain/application exceptions (`ValidationException`, `NotFoundException`, `UnauthorizedException`, `ForbiddenAccessException`, `InvalidOperationException`) to standardized **RFC 7807 `ProblemDetails`** responses (`application/problem+json`).
  - Attaches `traceId` from `X-Correlation-Id` without leaking stack traces in HTTP responses.
- **Correlation IDs (`CorrelationIdMiddleware`)**:
  - Reads or generates `X-Correlation-Id` on every request, echoes it in response headers, and pushes `CorrelationId` into `Serilog.Context.LogContext` for end-to-end log tracing.

---

## 6. Secret Management & Production Hardening Checklist

Before deploying NexDesk ERP outside a local development environment:

1. **Remove/Override Development Secrets**:
   - Never deploy using the placeholder `Jwt:Secret` or `ConnectionStrings:DefaultConnection` values in `appsettings.json` / `appsettings.Development.json` or `docker-compose.yml`.
   - Supply secrets via environment variables (`Jwt__Secret`, `ConnectionStrings__DefaultConnection`, `ConnectionStrings__Redis`), Azure Key Vault, or Docker/Kubernetes secrets.
   - Use a cryptographically strong `Jwt:Secret` of at least 64 bytes.
2. **Rotate Seeded Credentials**:
   - Change the seeded `admin` password (`Admin@123456` in `IdentitySeeder`) immediately on first login or disable auto-seeding of default passwords in production.
3. **Enforce HTTPS**:
   - Set `JwtBearerOptions.RequireHttpsMetadata = true` in production (`NexDesk.Infrastructure/DependencyInjection.cs`).
4. **Seed & Enforce Granular Permissions**:
   - Populate `Permissions` and `RolePermissions` in database seeding and apply `[Authorize(Policy = Permissions.<Module>.<Action>)]` across sensitive endpoints.
5. **Enable Perimeter Controls**:
   - Configure explicit CORS policies (`WithOrigins(...)`) instead of open wildcard access.
   - Wire `AspNetCoreRateLimit` (package already referenced in `Directory.Packages.props`) on authentication and public-facing endpoints to mitigate brute-force and abuse.
   - Consider a Backend-for-Frontend (BFF) / `HttpOnly` cookie pattern if strict XSS token isolation is required in browser deployments.
