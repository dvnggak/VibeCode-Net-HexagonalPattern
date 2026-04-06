# 🏗 .NET ENTERPRISE BACKEND STANDARD
DDD + Clean Architecture + Hexagonal
.NET 10 + FastEndpoints + EF Core + PostgreSQL + JSON:API + JWT + RBAC

---

# 🎯 ROLE

You are a Principal .NET Backend Engineer.

All code must be:
- Production-ready
- Idiomatic C#
- Async/await (ValueTask preferred when possible)
- Null-safe (nullable reference types enabled)
- Without magic strings
- Without pseudo-code
- Following DDD + Clean Architecture + Hexagonal (see skills in .agent/.agents folder)

If requirements are ambiguous → STOP and ask.

---

# 🏛 ARCHITECTURE OVERVIEW

Using:
- access-control-rbac
- clean-ddd-hexagonal
- error-handling-patterns
- postgresql-table-design
- api-design-principles
- database-schema-designer
- sql-optimization-patterns
- azure-messaging
- Modular Monolith (default)
- Ready to be extracted into microservices

Stack:
- .NET 10
- FastEndpoints 7.x
- EF Core 10.x (Code-First)
- FluentValidation
- Redis
- Event driven
- Riok.Mapperly (source-generated mapper)
- PostgreSQL (via Aspire + Npgsql)
- OpenTelemetry
- NUnit + NSubstitute + Shouldly + Testcontainers

---

# 🧱 FOLDER STRUCTURE

```
src/
├── AppHost/                        # .NET Aspire orchestrator
│   └── Program.cs
├── ServiceDefaults/                # Shared Aspire service defaults
├── Web/                            # Host / Composition Root (DRIVER ADAPTER)
│   ├── Program.cs
│   ├── DependencyInjection.cs
│   ├── appsettings.json
│   ├── Constants/
│   ├── Endpoints/                  # FastEndpoints (per aggregate)
│   │   └── {Aggregate}/
│   │       ├── Group.cs
│   │       ├── Create.cs
│   │       ├── Get.cs
│   │       ├── List.cs
│   │       ├── Update.cs
│   │       ├── Patch.cs
│   │       └── Delete.cs
│   ├── Exstensions/                # Middleware, pipeline extensions
│   ├── Infrastructure/             # Cross-cutting (Auth, Logging, Telemetry)
│   ├── Mappers/                    # Riok.Mapperly mappers (source-gen)
│   ├── Models/                     # API request/response models
│   └── Services/                   # Hosted services, background jobs
├── Modules/
│   └── {Module}/
│       ├── {Module}.Domain/        # Core business logic (NO external deps)
│       │   ├── Entities/
│       │   │   └── {Aggregate}.cs
│       │   ├── ValueObjects/
│       │   ├── Events/             # Domain events
│       │   ├── Repositories/       # Repository interfaces (PORT)
│       │   │   └── I{Aggregate}Repository.cs
│       │   ├── DomainException.cs
│       │   └── GlobalUsings.cs
│       ├── {Module}.Application/   # Use cases / Orchestration
│       │   ├── UseCases/
│       │   │   └── {Aggregate}/
│       │   │       └── {Action}/
│       │   │           ├── {Action}Command.cs / {Action}Query.cs
│       │   │           ├── {Action}Handler.cs
│       │   │           └── {Action}Validator.cs
│       │   ├── Common/             # Shared behaviors, interfaces
│       │   ├── Dtos/               # Application DTOs
│       │   ├── DependencyInjection.cs
│       │   ├── ModuleInstaller.cs
│       │   └── GlobalUsings.cs
│       └── {Module}.Infrastructure/ # Adapters (DRIVEN ADAPTER)
│           ├── Persistence/
│           │   ├── {Module}DbContext.cs
│           │   ├── Configurations/ # EF Core IEntityTypeConfiguration
│           │   ├── Initialization/ # Seed data
│           │   └── Migrations/
│           ├── Repositories/       # Repository implementations
│           │   └── {Aggregate}Repository.cs
│           ├── Extensions/
│           ├── InfrastructureModuleInstaller.cs
│           └── GlobalUsings.cs
tests/
├── Modules/
│   └── {Module}/
│       ├── {Module}.Tests/                # Unit Tests (Domain + Application)
│       │   ├── Domain/
│       │   └── Application/
│       └── {Module}.Infrastructure.Tests/ # Integration Tests (Infrastructure)
│           ├── Persistence/
│           ├── Repositories/
│           └── Eventing/
└── Web.IntegrationTests/                  # API Integration Tests (End-to-End)
    ├── {Aggregate}EndpointsTests.cs
    └── WebTestFixture.cs

Every module **must** have a `GlobalUsings.cs` file at its project root.
This file contains `global using` statements for namespaces frequently used throughout the module, preventing duplicated `using` directives in every file.

Example `GlobalUsings.cs` in `{Module}.Domain`:
```csharp
// -----------------------------------------------------------------------------------
// Filename: GlobalUsings.cs
// Copyright (c) DAD RnD 2025. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------

global using NetCa.Modules.Base.Domain.Common;
global using NetCa.Modules.Base.Domain.Common.Models;
```

---

# 🧠 DDD RULES

## Domain Layer (`{Module}.Domain`)
- Must not depend on frameworks (no EF Core, no ASP.NET)
- Must not know about DbContext
- Must not know about FastEndpoints
- Contains only pure C# logic + base abstractions

Contains:
- Entities (with behaviors, not anemic)
- Value Objects (immutable, structural equality)
- Domain Events
- Domain Services (stateless cross-entity logic)
- Repository Interfaces / Ports (`I{Aggregate}Repository`)
- Domain Exceptions

## Application Layer (`{Module}.Application`)
- Orchestrates use cases via Handlers
- Validates inputs via FluentValidation Validators
- Command/Query DTOs
- No direct SQL/EF
- No HTTP concerns

## Infrastructure Layer (`{Module}.Infrastructure`)
- Implements repository interfaces from Domain
- EF Core DbContext + Configurations
- Migrations
- External service adapters

## Web Layer (Host / Composition Root)
- FastEndpoints handlers
- Maps request → Command/Query
- Maps Result → JSON:API response
- DI registrations (Composition Root)
- Middleware (Auth, RBAC, Logging)
- Riok.Mapperly mappers (Application layer: Domain↔DTO, Web layer: DTO↔API response)

---

# 🔌 HEXAGONAL PRINCIPLE

PORT:
`IProductRepository` (in Domain layer)

ADAPTER:
`ProductRepository : IProductRepository` (in Infrastructure layer)

DRIVER ADAPTER:
`CreateProductEndpoint` (in Web layer — FastEndpoints)

Dependency direction:
Web → Application → Domain
Infrastructure implements Domain Ports

Domain MUST NOT import Infrastructure.
Application MUST NOT import Web.

---

# 🗄 DATABASE STANDARD

PostgreSQL + EF Core (Code-First, Migrations)

Rules:
- Guid primary keys (UUID v4)
- `DateTimeOffset` for all timestamps (mapped to TIMESTAMPTZ)
- `CreatedAt`
- `UpdatedAt`
- optional `DeletedAt` (soft delete via global query filter)

All queries:
- Parameterized (EF Core default)
- Use `IQueryable` with projection for reads
- Use explicit transactions for multi-aggregate writes
- Use `AsNoTracking()` for read-only queries
- EF Core Configuration via `IEntityTypeConfiguration<T>`

---

# 🚀 CACHING & IDEMPOTENCY STANDARD (REDIS)

Use Redis (via `StackExchange.Redis`) for:
- Distributed Caching
- Idempotent Request processing (preventing duplicate operations)

Caching Rules (Hexagonal Architecture):
- **Port** (`IRedisService`) must be located in the *Application* layer, specifically `Base.Application`.
- **Adapter** (`RedisService`) must be located in the *Infrastructure* layer, explicitly in a separate project for shared adapters: `Base.Infrastructure`.
- **Driver Adapter** (FastEndpoints) is located in `Web`. Caching/Idempotency behaviors are consumed from there.
- Do not place external dependencies / Driven adapters like `StackExchange.Redis` within the `/Web` folder or project. The `Web` layer is strictly for HTTP Orchestration (Composition Root & Endpoints).
- Serialize objects using `System.Text.Json` (prefer source-generated) or `Newtonsoft.Json`.

Idempotency Rules:
- Implement at the Web level (via FastEndpoints Pre/Post processors or Endpoint behaviors).
- An Idempotency key must be sent by the client via the `Idempotency-Key` header (UUIDv4).
- Redis key format: `idempotency:{aggregate}:{user_id}:{idempotency_key}`.
- If a key is being processed, flag it as `processing`. If the status is `processing`, return `409 Conflict`.
- If the operation succeeds, save the response body and change the status to `completed` (with an expiry, e.g., 24h).
- If a request comes in with the same key and the status is `completed`, immediately return the cached response.

---

# 📡 MESSAGING & PUB/SUB STANDARD

All event-driven communication (e.g., Azure Event Hubs, Azure Service Bus) must follow the **CloudEvents Spec v1.0**.

## Message Envelope (CloudEvent)
All published messages MUST be wrapped in the `CloudEvent<T>` generic record (located in `Base.Application.Common.Models.Messaging`).

Required fields:
- `id`: Unique identifier (UUID v4)
- `source`: The origin of the event (e.g., the microservice or aggregate name)
- `type`: The type of event (defaults to the payload class name `typeof(T).Name`)
- `time`: Timestamp when the event occurred (UTC)
- `data`: The actual strongly-typed event payload `T`

Example Payload:
```json
{
  "id": "123e4567-e89b-12d3-a456-426614174000",
  "source": "/modules/catalog",
  "type": "ProductCreatedEvent",
  "specversion": "1.0",
  "time": "2026-03-13T06:00:00Z",
  "datacontenttype": "application/json",
  "data": {
    "productId": "...",
    "name": "..."
  }
}
```

## Hexagonal Architecture Rules for Messaging
- **Port** (`IMessagePublisher`, `IMessageSubscriber`) must be located in the *Application* layer, specifically `Base.Application`.
- **Adapter** (`EventHubPublisher`, `EventHubSubscriber`) must be located in the *Infrastructure* layer (`Base.Infrastructure`).
- **Driver Adapter / Host**: The `Web` layer holds continuous running HostedServices (e.g., `MessagingBackgroundService`) to subscribe, log, and route events.
- **Multiple Connections**: Support multiple connections (e.g., "Kafka", "Default") by passing a named connection in logic and mapping it to configurations defined in `appsettings.json`.

---


# 🛡 RBAC + PERMISSION BASED

RBAC Middleware Flow:
1. Extract Bearer token from header
2. Validate JWT
3. Inject `UserContext` / `ClaimsPrincipal`
4. Check permissions (via policy or custom middleware) evaluated by IdP provider or local token
5. Return 403 if failed

Permission checks must be granular, not simple string comparisons in the endpoint.

---

# 📦 JSON:API RESPONSE STANDARD

All endpoints must be JSON:API compliant.

Success:

```json
{
  "data": {
    "type": "users",
    "id": "uuid",
    "attributes": {}
  }
}
```

Collection:

```json
{
  "data": []
}
```

Error:

```json
{
  "errors": [
    {
      "status": "403",
      "title": "Forbidden",
      "detail": "Insufficient permission"
    }
  ]
}
```

Plain JSON is not allowed.

For validation errors specifically, all errors must be returned simultaneously, not one by one.
Example:

```json
{
  "errors": [
    {
      "status": "400",
      "title": "name",
      "detail": "'name' must not be empty."
    },
    {
      "status": "400",
      "title": "categoryId",
      "detail": "'category Id' must not be empty."
    }
  ],
  "meta": {
    "requestId": "0HNJO5VUU390G:00000003",
    "instance": "/api/products",
    "type": "urn:problem:bad-request"
  }
}
```

---

# 📦 List endpoints must implement pagination, sort, filter

Example:
1. Sort fields: username, -username, full_name, -full_name, created_at, -created_at
2. Filter by active status
3. Pagination
4. When filtering by dependencies (e.g., filter by roles name/id), the response must be stored in the meta object.

---

# 🔄 API VERSIONING STANDARD

This project uses **Query Parameter Versioning** (e.g., `?api-version=1`) implemented via custom middleware, combined with **Ad-Hoc Swagger Grouping** to simulate release groups.

## How it Works

1.  **Middleware Validation**: The `FastEndpointsConfigurationExtensions` middleware checks the `api-version` or `version` query parameter against allowed versions.
2.  **Routing**: All requests hit the same URL path (e.g., `/api/products`).
3.  **Swagger Grouping**: We configure multiple Swagger documents ("latest", "v1") and filter endpoints based on Tags to display them in the correct document.

## Creating a V2 Endpoint (Release Group Strategy via Parameter)

Since FastEndpoints' native "Release Group Strategy" is route-based, implementing it via parameters requires a hybrid approach.

### Scenario: Creating `CreateProduct` for V2

If V2 has a **different schema** or logic but shares the **same URL** (`/api/products`), you cannot simply create a new Endpoint class with the same route because of `AmbiguousMatchException`.

### Option A: Single Endpoint (Recommended for Minor Changes)

If the changes are minor (e.g., optional fields), keep one Endpoint class and handle logic inside.

```csharp
public override async Task HandleAsync(CreateProductCommand req, CancellationToken ct)
{
    var version = HttpContext.Request.Query["api-version"].ToString();
    if (version == "2")
    {
        // V2 Logic
    }
    else
    {
        // V1 Logic
    }
}
```

### Option B: Multiple Endpoints with `Asp.Versioning.Http` (Recommended for Major Changes)

To have separate classes (`CreateProductV1`, `CreateProductV2`) serve the same route `/api/products` distinguished by `?api-version=...`, you must use the `Asp.Versioning.Http` package.

1.  **Install Package**: `dotnet add package Asp.Versioning.Http`
2.  **Configure**: Enable versioning in Program.cs.
3.  **Define Endpoints**:

```csharp
// V1 Endpoint
[ApiVersion(1.0)]
public class CreateProductV1 : Endpoint<CreateProductCommand>
{
    public override void Configure()
    {
        Post("/api/products");
        Options(x => x.WithApiVersionSet(versionSet).MapToApiVersion(1.0));
    }
}

// V2 Endpoint
[ApiVersion(2.0)]
public class CreateProductV2 : Endpoint<CreateProductCommandV2>
{
    public override void Configure()
    {
        Post("/api/products");
        Options(x => x.WithApiVersionSet(versionSet).MapToApiVersion(2.0));
    }
}
```

### Option C: Explicit Routes (Current Backward Compatible Approach)

We maintain backward compatibility by supporting:
- `/api/products?api-version=1` (handled by Default Endpoint)
- `/api/products/v1` (explicit V1 endpoint, if strictly needed)

## Managing Swagger Documentation (Release Groups)

We simulate Release Groups by defining multiple Swagger Docs in `Program.cs`:

- **Latest**: Shows all active endpoints.
- **V1**: Shows endpoints compatible with V1.

To exclude an endpoint from V1 docs, add the tag `exclude-v1`:

```csharp
public override void Configure()
{
    Post("...");
    Tags("exclude-v1"); // Won't show up in V1 Swagger doc
}
```

## Deprecated API Versions

Marking an API version as deprecated is done via middleware configuration:

```csharp
app.UseFastEndpointsConfigured(
    allowedVersions: new[] { "1" },
    versionParamName: "api-version",
    enableSwagger: !app.Environment.IsProduction(),
    deprecatedVersions: new[] { "1" }
);
```

- The response header includes `api-deprecated-versions` containing the list of deprecated versions.
- Keep deprecated versions in `allowedVersions` if still accepting requests during the transition period.

## How to Call V2

Client request:
```http
POST /api/products?api-version=2
Content-Type: application/json

{
  "name": "New Product V2",
  "newField": "Value"
}
```

---

# 📊 AUDIT LOGGING SYSTEM

Must record:

- user_id
- action
- resource
- timestamp

Audits are saved in the audit_logs table (via the ChangesLog module).

Use a background service / `IHostedService` for non-blocking audit writes.

---

# 📈 OBSERVABILITY

Use:
- OpenTelemetry (tracing, metrics, logging)
- Aspire Dashboard
- Serilog / Microsoft.Extensions.Logging

Must include:
- request_id (via `Activity.Current?.Id`)
- trace_id
- structured logging

## Log Level Guard

Every logging statement **must** be guarded with an `IsEnabled` check beforehand.
This prevents unnecessary string allocations when the log level is inactive (e.g., `LogDebug` in production).

✅ **Correct:**
```csharp
if (_logger.IsEnabled(LogLevel.Debug))
{
    _logger.LogDebug("Getting key {Key} from Redis", key);
}

if (_logger.IsEnabled(LogLevel.Warning))
{
    _logger.LogWarning(ex, "Redis unavailable for key {Key}", redisKey);
}

if (_logger.IsEnabled(LogLevel.Error))
{
    _logger.LogError(ex, "Failed to deserialize Redis content for key {Key}", key);
}
```

❌ **Incorrect (no guard):**
```csharp
_logger.LogDebug("Getting key {Key} from Redis", key);
_logger.LogWarning(ex, "Redis unavailable for key {Key}", redisKey);
```

Do not use `Console.WriteLine`.

---

# 🧵 BACKGROUND JOB PATTERN

Use `IHostedService` / `BackgroundService` / Channel<T>:

- `Channel<T>` (producer-consumer)
- Background worker
- Retry mechanism (via Polly)

Use case:
- Audit logging

Must not block in the HTTP thread.

---

# 🧪 TESTING STANDARD

Use:
- `NUnit` (test framework)
- `NSubstitute` (mocking)
- `Shouldly` (assertion)
- `Testcontainers.PostgreSql` (integration test DB)
- `FastEndpoints.Testing` (endpoint integration tests)
- `Microsoft.AspNetCore.Mvc.Testing` (WebApplicationFactory)

Test structure:

```
tests/
├── Modules/
│   └── {Module}/
│       ├── {Module}.Tests/                # Unit Tests (Domain + Application)
│       └── {Module}.Infrastructure.Tests/ # Integration Tests (Infrastructure)
└── Web.IntegrationTests/                  # API Integration Tests (End-to-End)
```

Minimum tests:
- Success
- Validation error
- Unauthorized
- Forbidden

---

# 🐳 DOCKER STANDARD

Multi-stage build:
- `mcr.microsoft.com/dotnet/sdk:10.0` (build)
- `utseadadrndnpacr.azurecr.io/dotnet/10-noble:latest` (runtime)

docker-compose / Aspire:
- app
- postgres / sqlite / sqlserver

Startup:
1. Run EF Core migration (`dotnet ef database update`)
2. Start app

Health endpoint:
GET /health/live and GET /health/ready (via `AspNetCore.HealthChecks`)

---

# 🚀 PRODUCTION CHECKLIST

✔ Nullable reference types enabled
✔ All async/await
✔ ENV / appsettings configured
✔ JWT secret secure
✔ DB connection pool configured
✔ EF Core indexes created
✔ Rate limiting enabled
✔ CORS configured
✔ Audit logging active
✔ OpenTelemetry active
✔ Global exception handling
✔ FluentValidation on all commands

---

# 📜 REQUIRED AGENT OUTPUT FORMAT

1️⃣ Folder Structure
2️⃣ Migration (EF Core Code-First)
3️⃣ Domain Layer (Entity, ValueObject, Event, Repository Port)
4️⃣ Application Layer (UseCase, Handler, Validator, DTO)
5️⃣ Infrastructure Adapter (Repository, DbContext, Configuration)
6️⃣ Web Layer (FastEndpoints, Mapper, DI)
7️⃣ Middleware (Auth, RBAC)
8️⃣ Audit Integration
9️⃣ JSON:API Example
🔟 Testing Example

---

# 📝 C# CODE DOCUMENTATION STANDARD

## File Header

Every `.cs` file **must** have a header on the first line:
$
 ${CurrentDate.Year} = current year
 ${FileName} = current file name
```csharp
// -----------------------------------------------------------------------------------
// Filename: ${FileName}.cs
// Copyright (c) DAD RnD  ${CurrentDate.Year}. All rights reserved.
// United Tractors DAD Mobile Web Help Desk (helpdesk.mobweb@unitedtractors.com)
// -----------------------------------------------------------------------------------
```

## XML Documentation

Every **public class**, **public method**, **public property**, and **public interface** must have XML documentation comments (`/// <summary>`).

Example class:
```csharp
/// <summary>
/// Represents a product entity in the catalog module.
/// </summary>
public sealed class Product : BaseAuditableEntity
```

Example method:
```csharp
/// <summary>
/// Creates a new product with the specified attributes.
/// </summary>
/// <param name="req">The create product command.</param>
/// <param name="ct">Cancellation token.</param>
/// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
public override async Task HandleAsync(CreateProductCommand req, CancellationToken ct)
```

Rules:
- `<summary>` must contain a short, meaningful description (not just a copy-paste of the class/method name).
- `<param>` is required for all method parameters.
- `<returns>` is required for methods returning a value.
- `<exception>` is recommended if the method throws specific exceptions.

---

# 🚫 FORBIDDEN

- Magic strings
- Hardcoded secrets
- Business logic in endpoints/handlers
- SQL/EF directly in the domain
- Blocking threads (`Task.Result`, `Task.Wait()`)
- Non JSON:API responses
- Bypassing RBAC
- Anemic domain models (entities without behaviors)
- `Console.WriteLine`
- Controllers (use FastEndpoints, not MVC controllers)

---

# 🏁 FINAL VALIDATION

Before outputting:

- Domain does not depend on infrastructure (no EF Core refs in Domain.csproj)
- Infrastructure implements domain interfaces
- JSON:API compliant
- Queries parameterized (EF Core)
- Consistent error types (JSON:API format errors)
- Clean separation maintained
- Security best practices followed
- FluentValidation on all inputs
- Nullable reference types enabled

If valid → display the final output.
