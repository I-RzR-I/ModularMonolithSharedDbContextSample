# MMDbConnect — Modular Monolith with EF Core & PostgreSQL

A sample solution demonstrating how to implement a **Modular Monolith** architecture using **ASP.NET Core 8**, **Entity Framework Core 8**, and **PostgreSQL**. Four implementation approaches are provided side-by-side so you can see how a single DB context can be used throughout the application, while each module can use its own DB context.

---

## Table of Contents

- [Overview](#overview)
- [Solution Structure](#solution-structure)
- [Domain Model](#domain-model)
- [Technology Stack](#technology-stack)
- [v1 — Direct Interface Implementation](#v1--direct-interface-implementation)
- [v2 — Adapter Pattern with Generic Context](#v2--adapter-pattern-with-generic-context)
- [v3 — Inherited Interface with Direct Registration](#v3--inherited-interface-with-direct-registration)
- [v3\_1 — Standalone Interface with Direct Registration](#v3_1--standalone-interface-with-direct-registration)
- [v4 — Repository + Unit of Work with Data Models](#v4--repository--unit-of-work-with-data-models)
- [v1 vs v2 vs v3 vs v3\_1 vs v4 Comparison](#v1-vs-v2-vs-v3-vs-v3_1-vs-v4-comparison)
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
   ├── v2/                          # Approach 2 — Adapter pattern with IMMCoreContext
   │   ├── Core/MMCore              # IMMCoreContext interface
   │   ├── Infrastructure/MMCoreInfrastructure   # AppDbContext, migrations, extensions
   │   ├── Host/MMDbConnect.Host    # ASP.NET Core entry point, endpoints
   │   └── Modules/
   │       ├── Identity/IdentityService   # + IdentityDbContextAdapter
   │       └── Document/DocumentService   # + DocumentDbContextAdapter
   │
   ├── v3/                          # Approach 3 — Inherited interface, no adapters
   │   ├── Core/MMCore              # IMMCoreContext interface (same as v2)
   │   ├── Infrastructure/MMCoreInfrastructure   # AppDbContext (same as v2)
   │   ├── Host/MMDbConnect.Host    # ASP.NET Core entry point, endpoints
   │   └── Modules/
   │       ├── Identity/IdentityService   # IIdentityDbContext : IMMCoreContext
   │       └── Document/DocumentService   # IDocumentDbContext : IMMCoreContext
   │
   ├── v3_1/                        # Approach 3.1 — Standalone interface, no adapters, direct cast
   │   ├── Core/MMCore              # IMMCoreContext interface (same as v2/v3)
   │   ├── Infrastructure/MMCoreInfrastructure   # AppDbContext (same as v2/v3)
   │   ├── Host/MMDbConnect.Host    # ASP.NET Core entry point, endpoints
   │   └── Modules/
   │       ├── Identity/IdentityService   # IIdentityDbContext (standalone, no IMMCoreContext)
   │       └── Document/DocumentService   # IDocumentDbContext (standalone, no IMMCoreContext)
   │
   └── v4/                          # Approach 4 — Repository + Unit of Work with Data Models
       ├── Core/MMCore              # IRepository<T>, IUnitOfWork, MMCoreInfo
       ├── Infrastructure/MMCoreInfrastructure   # AppDbContext, Repository<T>, UnitOfWork, per-module DbContexts
       ├── Host/MMDbConnect.Host    # ASP.NET Core entry point, endpoints
       └── Modules/
           ├── Identity/IdentityService   # IIdentityDbContext, IdentityDbContext, UserDataModel
           └── Document/DocumentService   # IDocumentDbContext, DocumentDbContext, DocumentDataModel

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

## v3 — Inherited Interface with Direct Registration

### Concept

v3 keeps the clean `AppDbContext` from v2 (only `IMMCoreContext`, zero knowledge of module entities) but **eliminates the adapter classes** entirely. Instead, the module interfaces extend `IMMCoreContext` directly, inheriting `SetEntity<T>()` and `AppContext`. The per-module standalone contexts (`DocumentDbContext`, `IdentityDbContext`) implement the full interface chain through explicit interface members, and DI registration is a plain direct cast — no adapter object is constructed.

### Key design change

| | v2 | v3 |
|---|---|---|
| Module interface base | Standalone | Extends `IMMCoreContext` |
| Adapter class | Required | **Removed** |
| DI wiring | `new XxxAdapter(IMMCoreContext)` | `GetRequiredService<XxxDbContext>()` |
| `AppDbContext` | `IMMCoreContext` only | `IMMCoreContext` only (identical) |

### Project dependency graph

```
IdentityService         ->  MMCore (IMMCoreContext)
DocumentService         ->  MMCore (IMMCoreContext)
MMCoreInfrastructure    ->  IdentityService
                        ->  DocumentService
MMDbConnect.Host        ->  MMCoreInfrastructure
```

### Key files

**`MMCore/Abstractions/IMMCoreContext.cs`** — unchanged from v2
```csharp
public interface IMMCoreContext
{
    DbContext AppContext { get; }
    DbSet<TEntity> SetEntity<TEntity>() where TEntity : class;
}
```

**`DocumentService/Abstractions/IDocumentDbContext.cs`**
```csharp
public interface IDocumentDbContext : IMMCoreContext
{
    DbSet<DocumentDataModel> Documents { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
```

By inheriting `IMMCoreContext`, the module interface gains `SetEntity<T>()` and `AppContext`. Any consumer of `IDocumentDbContext` can perform cross-entity LINQ joins via `SetEntity<T>()` — no adapter required to bridge the two interfaces.

**`MMCoreInfrastructure/Infrastructure/AppDbContext.cs`** — identical to v2
```csharp
public class AppDbContext : DbContext, IMMCoreContext
{
    public DbContext AppContext => this;
    public DbSet<TEntity> SetEntity<TEntity>() where TEntity : class => Set<TEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .ApplyIdentityModuleConfigurations()
            .ApplyDocumentModuleConfigurations();

        modelBuilder.ApplyConfiguration(new CrossModuleConfiguration());
    }
}
```

**`IdentityService/Infrastructure/IdentityDbContext.cs`** — satisfies the full interface chain
```csharp
public class IdentityDbContext : DbContext, IIdentityDbContext
{
    public DbSet<UserDataModel> Users { get; set; }

    // IMMCoreContext members — explicit, so they don't pollute the public API
    DbContext IMMCoreContext.AppContext => this;
    DbSet<TEntity> IMMCoreContext.SetEntity<TEntity>() => Set<TEntity>();
}
```

No adapter class exists. `IdentityDbContext` itself satisfies `IIdentityDbContext` (and transitively `IMMCoreContext`) in full.

**`IdentityService/Host/IdentityModuleExtensions.cs`** — direct cast, no adapter construction
```csharp
public static IServiceCollection AddIdentityModuleServices(this IServiceCollection services)
{
    services.AddScoped<IIdentityDbContext>(sp => sp.GetRequiredService<IdentityDbContext>());

    return services;
}
```

**`MMCoreInfrastructure/Extensions/AppDbContextExtensions.cs`**
```csharp
public static WebApplicationBuilder RegisterDbContextServices(this WebApplicationBuilder builder)
{
    builder.Services.AddIdentityModuleServices();
    builder.Services.AddDocumentModuleServices();
    builder.Services.AddScoped<IMMCoreContext>(sp => sp.GetRequiredService<AppDbContext>());

    return builder;
}
```

### Cross-module LINQ joins

Cross-module queries at the host layer work exactly as in v2 — inject `IMMCoreContext` and call `SetEntity<T>()`:

```csharp
app.MapGet("/documents/with-user", async (IMMCoreContext db) =>
{
    var result = await db.SetEntity<DocumentDataModel>()
        .Join(db.SetEntity<UserDataModel>(),
            doc => doc.UserId,
            user => user.Id,
            (doc, user) => new { doc.Title, user.UserName })
        .ToListAsync();

    return Results.Ok(result);
});
```

Because `IDocumentDbContext` and `IIdentityDbContext` also inherit `SetEntity<T>()` from `IMMCoreContext`, a consumer holding either module interface can also call `SetEntity<T>()` directly — architectural discipline still gates cross-module joins to the host layer.

---

## v3\_1 — Standalone Interface with Direct Registration

### Concept

v3\_1 answers a simple question: **can we remove adapters without changing the module interface contract?** Yes — as long as the per-module standalone context (`IdentityDbContext`, `DocumentDbContext`) directly implements the module interface, DI can cast it with no intermediate adapter and without the module interface inheriting from `IMMCoreContext`.

The result is identical runtime behaviour to v3, but the module interfaces are **closed** — they no longer expose `SetEntity<T>()` or `AppContext` to their consumers.

### Key design change vs v3

| | v3 | v3\_1 |
|---|---|---|
| Module interface base | Extends `IMMCoreContext` | **Standalone** (like v1/v2) |
| `SetEntity<T>()` via module interface | Yes — inherited | **No** |
| Adapter class | None | None |
| DI wiring | `GetRequiredService<XxxDbContext>()` | `GetRequiredService<XxxDbContext>()` (identical) |
| `AppDbContext` | `IMMCoreContext` only | `IMMCoreContext` only (identical) |
| Explicit `IMMCoreContext` stubs in module `DbContext` | Required | **Not required** |

### Project dependency graph

```
IdentityService         ->  MMCore (IMMCoreContext) — only for standalone context migrations
DocumentService         ->  MMCore (IMMCoreContext) — only for standalone context migrations
MMCoreInfrastructure    ->  IdentityService
                        ->  DocumentService
MMDbConnect.Host        ->  MMCoreInfrastructure
```

> Note: In v3\_1 the module projects still reference `MMCore` because `AppDbContextExtensions` (in `MMCoreInfrastructure`) wires `IMMCoreContext → AppDbContext`. The module interfaces themselves have no knowledge of `IMMCoreContext`.

### Key files

**`DocumentService/Abstractions/IDocumentDbContext.cs`** — standalone, no `IMMCoreContext` base
```csharp
public interface IDocumentDbContext
{
    DbSet<DocumentDataModel> Documents { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
```

**`DocumentService/Infrastructure/DocumentDbContext.cs`** — no `IMMCoreContext` stubs needed
```csharp
public class DocumentDbContext : DbContext, IDocumentDbContext
{
    public DbSet<DocumentDataModel> Documents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("doc");
        modelBuilder.ApplyConfiguration(new DocumentEntityConfiguration());
    }
}
```

Compare with v3 where two explicit stubs were required:
```csharp
// v3 only — not present in v3_1
DbContext IMMCoreContext.AppContext => this;
DbSet<TEntity> IMMCoreContext.SetEntity<TEntity>() => Set<TEntity>();
```

**`MMCoreInfrastructure/Infrastructure/AppDbContext.cs`** — identical to v2/v3
```csharp
public class AppDbContext : DbContext, IMMCoreContext
{
    public DbContext AppContext => this;
    public DbSet<TEntity> SetEntity<TEntity>() where TEntity : class => Set<TEntity>();
}
```

**`IdentityService/Host/IdentityModuleExtensions.cs`** — direct cast, same as v3
```csharp
public static IServiceCollection AddIdentityModuleServices(this IServiceCollection services)
{
    services.AddScoped<IIdentityDbContext>(sp => sp.GetRequiredService<IdentityDbContext>());

    return services;
}
```

### Cross-module LINQ joins

Cross-module queries inject `IMMCoreContext` at the host layer — identical to v2/v3:

```csharp
app.MapGet("/documents/with-user", async (IMMCoreContext db) =>
{
    var result = await db.SetEntity<DocumentDataModel>()
        .Join(db.SetEntity<UserDataModel>(),
            doc => doc.UserId,
            user => user.Id,
            (doc, user) => new { doc.Title, user.UserName })
        .ToListAsync();

    return Results.Ok(result);
});
```

Unlike v3, a consumer holding only `IDocumentDbContext` **cannot** call `SetEntity<T>()` — the interface is closed. Cross-module joins are therefore structurally restricted to the host/infrastructure layer.

---

## v4 — Repository + Unit of Work with Data Models

### Concept

v4 introduces the **Repository + Unit of Work** pattern on top of v3\_1's per-module DbContext infrastructure. It also separates EF Core **Data Models** (`UserDataModel`, `DocumentDataModel`) from any domain concept — entities are pure infrastructure objects with no domain logic.

The generic `IRepository<T>` and `IUnitOfWork` interfaces live in the Core layer. A single `AppDbContext` handles all runtime queries and cross-module joins via `IRepository<T>`. Each module also retains its own standalone `DbContext` (`IdentityDbContext`, `DocumentDbContext`) for isolated migrations — identical to v3\_1.

Modules stay fully decoupled: `DocumentService` does not reference `IdentityService`. The cross-module FK and join queries are managed at the host layer only.

### Key design changes vs v3\_1

| | v3\_1 | v4 |
|---|---|---|
| Data access abstraction | `IXxxDbContext` direct | `IRepository<T>` + `IUnitOfWork` |
| Entity definition | Domain entities in module `Domain/` | **Data Models** in module `Infrastructure/Models/` |
| Cross-module queries | Inject `IMMCoreContext.SetEntity<T>()` | Inject `IRepository<DocumentDataModel>` + `IRepository<UserDataModel>` |
| `AppDbContext` awareness | Calls module configuration extensions | Same |
| Per-module standalone `DbContext` | Yes | Yes (identical) |

### Project dependency graph

```
MMCore                ->  (nothing)
IdentityService       ->  MMCore
DocumentService       ->  MMCore
MMCoreInfrastructure  ->  MMCore
                      ->  IdentityService
                      ->  DocumentService
MMDbConnect.Host      ->  MMCoreInfrastructure
                      ->  IdentityService
                      ->  DocumentService
```

### Key files

**`MMCore/Abstractions/IRepository.cs`**
```csharp
public interface IRepository<T> where T : class
{
    Task<T> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
    IQueryable<T> Query();
    void Add(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<int> SaveChangesAsync();
}
```

**`IdentityService/Infrastructure/Models/UserDataModel.cs`** — plain infrastructure model, no domain logic
```csharp
public class UserDataModel
{
    public Guid Id { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
}
```

**`IdentityService/Infrastructure/IdentityDbContext.cs`** — per-module standalone context
```csharp
public class IdentityDbContext : DbContext, IIdentityDbContext
{
    public DbSet<UserDataModel> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("identity");
        modelBuilder.ApplyConfiguration(new UserEntityConfiguration());
    }
}
```

**`MMCoreInfrastructure/Infrastructure/AppDbContext.cs`** — shared runtime context, delegates to module extension methods
```csharp
public class AppDbContext : DbContext
{
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyIdentityModuleConfigurations();
        modelBuilder.ApplyDocumentModuleConfigurations();
        modelBuilder.ApplyConfiguration(new CrossModuleConfiguration());
    }
}
```

**`MMCoreInfrastructure/Extensions/RepositoryServiceExtensions.cs`** — one call wires everything
```csharp
public static IServiceCollection AddRepositoryPattern(this IServiceCollection services, string connectionString)
{
    services.AddDbContext<IdentityDbContext>(o => o.UseNpgsql(connectionString,
        n => n.MigrationsHistoryTable("__EFMigrationsHistory", "identity")));
    services.AddDbContext<DocumentDbContext>(o => o.UseNpgsql(connectionString,
        n => n.MigrationsHistoryTable("__EFMigrationsHistory", "doc")));
    services.AddDbContext<AppDbContext>(o => o.UseNpgsql(connectionString,
        n => n.MigrationsHistoryTable("__EFMigrationsHistory", "app")));

    services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
    services.AddScoped<IUnitOfWork, UnitOfWork>();
    services.AddScoped<DbContext>(sp => sp.GetRequiredService<AppDbContext>());
    return services;
}
```

**`Program.cs`** — host is thin, endpoints in separate files
```csharp
builder.Services.AddRepositoryPattern(
    builder.Configuration.GetConnectionString("Default") ?? MMCoreInfo.DefaultDbConnection);

builder.Services.AddIdentityModule();
builder.Services.AddDocumentModule();

await app.MigrateDatabaseAsync();
await app.SeedDatabaseAsync();

app.AddIdentityEndpoints();
app.AddDocumentEndpoints();
app.AddCrossModuleEndpoints();
```

**Cross-module join at host layer (no `IMMCoreContext` needed)**
```csharp
app.MapGet("/api/documents", async (
    IRepository<DocumentDataModel> docs,
    IRepository<UserDataModel> users) =>
{
    var result = await (
        from doc in docs.Query()
        join user in users.Query() on doc.UserId equals user.Id
        select new DocumentWithUserDto { ... }
    ).ToListAsync();
    return Results.Ok(result);
});
```

---

## v1 vs v2 vs v3 vs v3\_1 vs v4 Comparison

### Architecture diagram

```
-------------------------------------------------------------------------------------------
  V1                    |      V2                       |    V3
-------------------------------------------------------------------------------------------
                        |                               |
  AppDbContext          |      AppDbContext              |    AppDbContext
  : IIdentityDbContext  |      : IMMCoreContext          |    : IMMCoreContext
  : IDocumentDbContext  |          │                    |        │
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

| | v1 | v2 | v3 | v3\_1 |
|---|---|---|---|---|
| **Core abstraction** | None | `IMMCoreContext` with `SetEntity<T>()` | Same as v2 | Same as v2 | `IRepository<T>` + `IUnitOfWork` |
| **`AppDbContext` knows module entities** | Yes — `DbSet<Users>`, `DbSet<Documents>` | No — zero knowledge of entity types | No — identical to v2 | No — identical to v2 | No — delegates to module configuration extensions |
| **Module interface base** | Standalone | Standalone | Extends `IMMCoreContext` | **Standalone** | Standalone |
| **`SetEntity<T>()` via module interface** | No | No | Yes — inherited from `IMMCoreContext` | **No** | No — use `IRepository<T>.Query()` |
| **Add new module** | Modify `AppDbContext` (add `DbSet<T>`, add interface) | No change to `AppDbContext` — add adapter + extension | No change to `AppDbContext` — add extension only | No change to `AppDbContext` — add extension only | No change to `AppDbContext` — add extension only |
| **Adapter class** | None | `internal XxxDbContextAdapter` per module | **None** — removed | None | None |
| **Module isolation enforced by compiler** | Partial — modules inject their own interface | Full — adapters are `internal`, modules only see their interface | Partial — module interface exposes `SetEntity<T>()` via inheritance | **Full** — module interface is closed | **Full** — no inter-module ProjectReferences |
| **Cross-module queries** | `AppDbContext` exposed directly at host endpoints | `IMMCoreContext.SetEntity<T>()` at host endpoints | `IMMCoreContext.SetEntity<T>()` at host endpoints | `IMMCoreContext.SetEntity<T>()` at host endpoints | `IRepository<T>.Query()` LINQ join at host endpoints |
| **Standalone module deployment** | `IdentityDbContext : IIdentityDbContext` | `IdentityDbContext` — standalone, `IMMCoreContext` stubs explicit | `IdentityDbContext : IIdentityDbContext` — stubs `IMMCoreContext` explicitly | **`IdentityDbContext : IIdentityDbContext`** — no stubs needed | `IdentityDbContext : IIdentityDbContext` — no stubs needed |
| **DI registration** | Host: `IIdentityDbContext → AppDbContext` | Module: `IIdentityDbContext → new Adapter(IMMCoreContext)` | Module: `IIdentityDbContext → IdentityDbContext` (direct) | Module: `IIdentityDbContext → IdentityDbContext` (direct) | Module: `IIdentityDbContext → IdentityDbContext` (direct) + `IRepository<T> → Repository<T>` |
| **Entity definition** | Domain entities | Domain entities | Domain entities | Domain entities | **Infrastructure Data Models** (`XxxDataModel`) |
| **Files per module** | Interface + DbContext + Seeder + Extensions | Interface + DbContext + **Adapter** + Seeder + Extensions | Interface + DbContext + Seeder + Extensions | Interface + DbContext + Seeder + Extensions | Interface + DbContext + DataModel + Configuration + Seeder + Extensions |
| **Testability** | Mock `IIdentityDbContext` | Same | Same | Same | Mock `IRepository<T>` |
| **Migration strategy** | Per-module `DbContext`, per-schema history table | Same | Same | Same | Same |
| **Open/Closed principle** | Violated — `AppDbContext` must be modified per module | Respected — `AppDbContext` is closed for modification | Respected — same as v2 | Respected — same as v2/v3 | Respected — same as v3\_1 |


## Migrations

Migrations are generated per-module using each module's own isolated `DbContext`. Each module's history table lives in its own schema.

### Migration history tables

| Module | Schema | History table |
|--------|--------|--------------|
| Identity | `identity` | `identity.__EFMigrationsHistory` |
| Document | `doc` | `doc.__EFMigrationsHistory` |
| Host (app-level) | `app` | `app.__EFMigrationsHistory` |

### Generate migrations (once per module)

**v1/v2:**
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

**v3:**
```bash
# Identity module
dotnet ef migrations add InitialCreate \
  --project src/v3/Modules/Identity/IdentityService \
  --startup-project src/v3/Host/MMDbConnect.Host \
  --context IdentityDbContext \
  --output-dir Infrastructure/Migrations

# Document module
dotnet ef migrations add InitialCreate \
  --project src/v3/Modules/Document/DocumentService \
  --startup-project src/v3/Host/MMDbConnect.Host \
  --context DocumentDbContext \
  --output-dir Infrastructure/Migrations
```

**v3\_1:**
```bash
# Identity module
dotnet ef migrations add InitialCreate \
  --project src/v3_1/Modules/Identity/IdentityService \
  --startup-project src/v3_1/Host/MMDbConnect.Host \
  --context IdentityDbContext \
  --output-dir Infrastructure/Migrations

# Document module
dotnet ef migrations add InitialCreate \
  --project src/v3_1/Modules/Document/DocumentService \
  --startup-project src/v3_1/Host/MMDbConnect.Host \
  --context DocumentDbContext \
  --output-dir Infrastructure/Migrations
```

**v4:**
```bash
# Identity module
dotnet ef migrations add InitialCreate \
  --project src/v4/Modules/Identity/IdentityService \
  --startup-project src/v4/Host/MMDbConnect.Host \
  --context IdentityDbContext \
  --output-dir Infrastructure/Migrations

# Document module
dotnet ef migrations add InitialCreate \
  --project src/v4/Modules/Document/DocumentService \
  --startup-project src/v4/Host/MMDbConnect.Host \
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

Edit the `appsettings.Development.json` for the version you want to run:

- `src/v1/Host/MMDbConnect.Host/appsettings.Development.json`
- `src/v2/Host/MMDbConnect.Host/appsettings.Development.json`
- `src/v3/Host/MMDbConnect.Host/appsettings.Development.json`
- `src/v3_1/Host/MMDbConnect.Host/appsettings.Development.json`
- `src/v4/Host/MMDbConnect.Host/appsettings.Development.json`

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5432;Database=MMDbContextV4;Username=postgres;Password=yourpassword"
  }
}
```

### 2. Run

```bash
# v1
cd src/v1/Host/MMDbConnect.Host && dotnet run

# v2
cd src/v2/Host/MMDbConnect.Host && dotnet run

# v3
cd src/v3/Host/MMDbConnect.Host && dotnet run

# v3_1
cd src/v3_1/Host/MMDbConnect.Host && dotnet run

# v4
cd src/v4/Host/MMDbConnect.Host && dotnet run
```

On first start, migrations are applied and seed data is inserted automatically.

### 3. Explore the API

Swagger UI is available at: `https://localhost:{port}/swagger`

Available endpoints:

**v1 – v3\_1:**

| Method | Path | Description |
|--------|------|-------------|
| GET | `/users` | List all users |
| GET | `/documents` | List all documents |
| GET | `/documents/with-user` | Documents with owner info (cross-module join) |
| POST | `/documents/paged-with-user` | Paged documents with owner info |

**v4:**

| Method | Path | Description |
|--------|------|-------------|
| GET | `/api/users` | List all users (via `IIdentityDbContext`) |
| GET | `/api/users/{id}` | Get user by ID |
| GET | `/api/users/search?term=` | Search users |
| POST | `/api/users` | Create user |
| PUT | `/api/users/{id}` | Update user |
| DELETE | `/api/users/{id}` | Delete user |
| GET | `/api/documents` | Documents with owner info (cross-module join via `IRepository<T>`) |
| GET | `/api/documents/search?userName=` | Search documents by owner name |
| GET | `/api/documents/all` | All documents (via `IDocumentDbContext`) |
| GET | `/api/documents/user/{userId}` | Documents for a specific user |
| POST | `/api/documents` | Create document |
| PUT | `/api/documents/{id}` | Update document |
| DELETE | `/api/documents/{id}` | Delete document |

---

All three versions produce identical runtime behavior and the same SQL queries. The difference is entirely architectural — in how strongly module separation is enforced at compile time and how much boilerplate is required per module.

| | Compile-time isolation | Boilerplate per module | LINQ join capability via module interface | Data access pattern |
|---|---|---|---|---|
| **v1** | Partial | Low | No | Direct `DbContext` |
| **v2** | Full (internal adapters) | Medium (adapter class) | No | Direct `DbContext` via adapter |
| **v3** | Partial | Low | Yes (via `IMMCoreContext` inheritance) | Direct `DbContext` |
| **v3\_1** | **Full** (closed interface) | Low | No | Direct `DbContext` |
| **v4** | **Full** (no inter-module references) | Medium (DataModel + Repository) | No — use `IRepository<T>.Query()` at host | **Repository + Unit of Work** |
