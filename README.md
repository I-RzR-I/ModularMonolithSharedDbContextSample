# MMDbConnect — Modular Monolith with EF Core & PostgreSQL

A sample solution demonstrating how to implement a **Modular Monolith** architecture using **ASP.NET Core 8**, **Entity Framework Core 8**, and **PostgreSQL**. Two implementation approaches are provided side-by-side so you can see how a single DB context can be used throughout the application, while each module can use its own DB context.

---

## Table of Contents

- [Overview](#overview)
- [Solution Structure](#solution-structure)
- [Domain Model](#domain-model)
- [Technology Stack](#technology-stack)
- [v1 — Direct Interface Implementation](#v1--direct-interface-implementation)
- [v2 — Adapter Pattern with Generic Context](#v2--adapter-pattern-with-generic-context)
- [v1 vs v2 Comparison](#v1-vs-v2-comparison)
- [Migrations](#migrations)
- [Seed Data](#seed-data)
- [Getting Started](#getting-started)

---

## Overview

The solution shows how two independent modules — **Identity** and **Document** — can share a single PostgreSQL database while keeping their schemas, entities, migrations, and data access logic fully isolated from each other.

Key goals demonstrated:

- Each module owns its own schema (`identity`, `doc`)
- Each module owns its own EF Core migrations
- Modules never reference each other's code (no circular dependencies)
- A cross-module foreign key (`Documents.UserId -> Users.Id`) is managed at the host level only
- The host `AppDbContext` is the single runtime context for queries and persistence
- Modules can also be deployed standalone (each with their own isolated `DbContext`)

---

## Solution Structure

```
MMDbConnect.sln
│
├── src/
│   ├── v1/                          # Approach 1 — Direct interface implementation
│   │   ├── Core/MMCore              # Shared core info
│   │   ├── Infrastructure/MMCoreInfrastructure   # AppDbContext, migrations, extensions
│   │   ├── Host/MMDbConnect.Host    # ASP.NET Core entry point, endpoints
│   │   └── Modules/
│   │       ├── Identity/IdentityService
│   │       └── Document/DocumentService
│   │
│   └── v2/                          # Approach 2 — Adapter pattern with IMMCoreContext
│       ├── Core/MMCore              # IMMCoreContext interface
│       ├── Infrastructure/MMCoreInfrastructure   # AppDbContext, migrations, extensions
│       ├── Host/MMDbConnect.Host    # ASP.NET Core entry point, endpoints
│       └── Modules/
│           ├── Identity/IdentityService   # + IdentityDbContextAdapter
│           └── Document/DocumentService   # + DocumentDbContextAdapter
│
└── tests/
    └── v1/DataTestV1
```

---

## Domain Model

Two entities across two PostgreSQL schemas in a single database:

```
identity.Users
  Id          UUID  PK
  UserName    TEXT
  Email       TEXT

doc.Documents
  Id          UUID  PK
  Title       TEXT
  Content     TEXT
  UserId      UUID  FK -> identity.Users.Id
  CreatedAt   TIMESTAMP
```

The FK across schemas (`Documents.UserId -> Users.Id`) is intentionally declared only at the host/infrastructure level — no module knows about the other module's entities.

---

## Technology Stack

| Component | Package | Version |
|-----------|---------|---------|
| Framework | .NET / ASP.NET Core | 8.0 |
| ORM | Entity Framework Core | 8.0.21 |
| Database provider | Npgsql.EntityFrameworkCore.PostgreSQL | 8.0.11 |
| Test framework | MSTest | 3.6.4 |
| Test database | Microsoft.EntityFrameworkCore.Sqlite | 8.0.21 |
| API docs | Swashbuckle.AspNetCore | 6.7.3 |
| Paging | PagedListResult | 3.1.3 |

Package versions are centrally managed via `Directory.Packages.props`.

---

## v1 — Direct Interface Implementation

### Concept

Each module defines an interface that exposes its `DbSet<T>` properties and `SaveChangesAsync`. The host `AppDbContext` directly implements both module interfaces by declaring `DbSet<T>` properties for every entity.

### Project dependency graph

```
IdentityService       ->  MMCore
DocumentService       ->  MMCore
MMCoreInfrastructure  ->  IdentityService
                      ->  DocumentService
MMDbConnect.Host      ->  MMCoreInfrastructure
                      ->  IdentityService
                      ->  DocumentService
```

### Key files

**`IdentityService/Abstractions/IIdentityDbContext.cs`**
```csharp
public interface IIdentityDbContext
{
    DbSet<UserDataModel> Users { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
```

**`DocumentService/Abstractions/IDocumentDbContext.cs`**
```csharp
public interface IDocumentDbContext
{
    DbSet<DocumentDataModel> Documents { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
```

**`MMCoreInfrastructure/Infrastructure/AppDbContext.cs`**
```csharp
public class AppDbContext : DbContext, IIdentityDbContext, IDocumentDbContext
{
    public DbSet<UserDataModel> Users { get; set; }
    public DbSet<DocumentDataModel> Documents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyIdentityModuleConfigurations()
            .ApplyDocumentModuleConfigurations();
            
        modelBuilder.ApplyConfiguration(new CrossModuleConfiguration());
    }
}
```

**DI registration (`AppDbContextExtensions.cs`)**
```csharp
builder.Services.AddScoped<IIdentityDbContext>(sp => sp.GetRequiredService<AppDbContext>());
builder.Services.AddScoped<IDocumentDbContext>(sp => sp.GetRequiredService<AppDbContext>());
```

**Module seeder (injects its own interface)**
```csharp
public class IdentityDataSeeder(IIdentityDbContext db)
{
    public async Task SeedAsync(...)
    {
        db.Users.AddRange(...);
        await db.SaveChangesAsync();
    }
}
```

### Module isolation (standalone deployment)

Each module contains its own concrete `DbContext` for standalone/microservice deployment:

```csharp
// IdentityService — runs standalone without the host AppDbContext
public class IdentityDbContext : DbContext, IIdentityDbContext
{
    public DbSet<UserDataModel> Users { get; set; }
    // own schema, own migrations history table
}
```

Registration for standalone mode:
```csharp
services.AddIdentityContextModule(options => options.UseNpgsql(connectionString));
```

---

## v2 — Adapter Pattern with Generic Context

### Concept

A shared `IMMCoreContext` interface is introduced in the Core layer. It exposes a single generic method `SetEntity<T>()` instead of typed `DbSet<T>` properties. `AppDbContext` implements only this interface — it has no knowledge of any module entity type.

Each module provides its own internal `XxxDbContextAdapter` that wraps `IMMCoreContext` and exposes the typed interface (`IIdentityDbContext`, `IDocumentDbContext`) to its own internal services. The adapter is registered in DI by the module's own extension method, not by the host.

### Project dependency graph

```
IdentityService         ->  MMCore (IMMCoreContext)
DocumentService         -> MMCore (IMMCoreContext)
MMCoreInfrastructure    -> IdentityService
                        -> DocumentService
MMDbConnect.Host        -> MMCoreInfrastructure
```

### Key files

**`MMCore/Abstractions/IMMCoreContext.cs`**
```csharp
public interface IMMCoreContext
{
    DbContext AppContext { get; }
    DbSet<TEntity> SetEntity<TEntity>() where TEntity : class;
}
```

**`MMCoreInfrastructure/Infrastructure/AppDbContext.cs`**
```csharp
public class AppDbContext : DbContext, IMMCoreContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyIdentityModuleConfigurations()
            .ApplyDocumentModuleConfigurations();
            
        modelBuilder.ApplyConfiguration(new CrossModuleConfiguration());
    }

    public DbContext AppContext => this;
    
    public DbSet<TEntity> SetEntity<TEntity>() where TEntity : class => Set<TEntity>();
}
```

`AppDbContext` declares **no** `DbSet<T>` properties and implements **no** module interface.

**`IdentityService/Infrastructure/IdentityDbContextAdapter.cs`**
```csharp
internal sealed class IdentityDbContextAdapter : IIdentityDbContext
{
    private readonly IMMCoreContext _core;
    
    public IdentityDbContextAdapter(IMMCoreContext core) => _core = core;

    public DbSet<UserDataModel> Users => _core.SetEntity<UserDataModel>();
    
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => _core.AppContext.SaveChangesAsync(ct);
}
```

The adapter is `internal` — it is invisible outside the `IdentityService` project.

**`IdentityService/Host/IdentityModuleExtensions.cs`** — module registers its own adapter
```csharp
public static IServiceCollection AddIdentityModuleServices(this IServiceCollection services)
{
    services.AddScoped<IIdentityDbContext>(sp =>
        new IdentityDbContextAdapter(sp.GetRequiredService<IMMCoreContext>()));
        
    return services;
}
```

**`MMCoreInfrastructure/Extensions/AppDbContextExtensions.cs`**
```csharp
public static WebApplicationBuilder RegisterDbContextServices(this WebApplicationBuilder builder)
{
    builder.Services.AddScoped<IMMCoreContext>(sp => sp.GetRequiredService<AppDbContext>());
    builder.Services.AddIdentityModuleServices();
    builder.Services.AddDocumentModuleServices();
    
    return builder;
}
```

---

## v1 vs v2 Comparison

### Architecture diagram

```
-----------------------------------------------------------------------
  V1                    |      V2
-----------------------------------------------------------------------
                        |
  AppDbContext          |      AppDbContext
  : IIdentityDbContext  |      : IMMCoreContext
  : IDocumentDbContext  |          │
     │                  |          │  SetEntity<T>()
     │  DbSet<Users>    |          🢗
     │  DbSet<Documents>|   IdentityDbContextAdapter
     │                  |   : IIdentityDbContext
     🢗                  |         │ Users → SetEntity<UserDataModel>()
  IdentityDataSeeder    |    IdentityDataSeeder
  (IIdentityDbContext)  |     (IIdentityDbContext)
-----------------------------------------------------------------------
```

### Feature comparison table

| | v1 | v2 |
|---|---|---|
| **Core abstraction** | None | `IMMCoreContext` with `SetEntity<T>()` |
| **`AppDbContext` knows module entities** | Yes — `DbSet<Users>`, `DbSet<Documents>` | No — zero knowledge of entity types |
| **Add new module** | Modify `AppDbContext` (add `DbSet<T>`, add interface) | No change to `AppDbContext` — add adapter + extension |
| **Module isolation enforced by compiler** | Partial — modules inject their own interface | Full — adapters are `internal`, modules only see their interface |
| **Cross-module queries** | `AppDbContext` exposed directly at host endpoints | `IMMCoreContext.SetEntity<T>()` at host endpoints |
| **Standalone module deployment** | `IdentityDbContext : IIdentityDbContext` directly | `IdentityDbContext : IMMCoreContext` directly |
| **DI registration** | Host registers: `IIdentityDbContext → AppDbContext` | Module registers its own: `IIdentityDbContext → Adapter(IMMCoreContext)` |
| **Files per module** | Interface + DbContext + Seeder + Extensions | Interface + DbContext + **Adapter** + Seeder + Extensions |
| **Testability** | Mock `IIdentityDbContext` — no other module bleeds in | Same |
| **Migration strategy** | Per-module `DbContext`, per-schema history table | Same |
| **Open/Closed principle** | Violated — `AppDbContext` must be modified per module | Respected — `AppDbContext` is closed for modification |


## Migrations

Migrations are generated per-module using each module's own isolated `DbContext`. Each module's history table lives in its own schema.

### Migration history tables

| Module | Schema | History table |
|--------|--------|--------------|
| Identity | `identity` | `identity.__EFMigrationsHistory` |
| Document | `doc` | `doc.__EFMigrationsHistory` |
| Host (app-level) | `app` | `app.__EFMigrationsHistory` |

### Generate migrations (once per module)

```bash
# Identity module
dotnet ef migrations add InitialCreate \
  --project src/v2/Modules/Identity/IdentityService \
  --startup-project src/v2/Host/MMDbConnect.Host \
  --context IdentityDbContext \
  --output-dir Infrastructure/Migrations

# Document module
dotnet ef migrations add InitialCreate \
  --project src/v2/Modules/Document/DocumentService \
  --startup-project src/v2/Host/MMDbConnect.Host \
  --context DocumentDbContext \
  --output-dir Infrastructure/Migrations
```

### Applied at startup

Migrations are applied automatically when the host starts:

```csharp
await app.MigrateDatabaseAsync();   // runs Identity then Document migrations
await app.SeedDatabaseAsync();      // seeds users then documents
```

---

## Seed Data

Seed data is idempotent (skips if data already exists).

### Identity module

| Id | UserName | Email |
|----|----------|-------|
| a1000000-…-0001 | john.doe | john@example.com |
| a1000000-…-0002 | jane.smith | jane@example.com |

### Document module

| Id | Title | Owner |
|----|-------|-------|
| b2000000-…-0001 | Getting Started Guide | User 1 |
| b2000000-…-0002 | API Reference | User 2 |
| b2000000-…-0003 | Architecture Overview | User 1 |

The `DocumentDataSeeder` receives user IDs as a parameter — it has no reference to the Identity module. Ordering is enforced at the host level (`AppSeedExtensions`): Identity seeds first, then Document.

---

## Getting Started

### Prerequisites

- .NET 8 SDK
- PostgreSQL (local or Docker)
- `dotnet-ef` global tool: `dotnet tool install --global dotnet-ef --version 8.0.21`

### 1. Configure connection string

Edit `src/v2/Host/MMDbConnect.Host/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=MMDbContextV2;Username=postgres;Password=yourpassword"
  }
}
```

### 2. Run

```bash
cd src/v2/Host/MMDbConnect.Host
dotnet run
```

On first start, migrations are applied and seed data is inserted automatically.

### 3. Explore the API

Swagger UI is available at: `https://localhost:{port}/swagger`

Available endpoints:

| Method | Path | Description |
|--------|------|-------------|
| GET | `/users` | List all users |
| GET | `/documents` | List all documents |
| GET | `/documents/paged` | Paged documents with owner info (cross-module join) |
| GET | `/documents/by-user/{userId}` | Documents for a specific user |

---

Both versions produce identical runtime behavior. The difference is entirely in how strongly the architecture enforces module separation at compile time.
