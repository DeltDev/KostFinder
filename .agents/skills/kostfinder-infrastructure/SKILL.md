---
name: kostfinder-infrastructure
description: >-
  Enforces folder structure, external dependency boundaries, persistence rules,
  and service conventions in KostFinder.Infrastructure. Use whenever working with
  database access, EF Core migrations, external SDK services, repositories, or identity models.
---

# KostFinder.Infrastructure Architecture & Guidelines

Guidelines, folder structure rules, and design standards for the [`KostFinder.Infrastructure`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Infrastructure) project.

---

## 1. Architectural Role & Boundary

`KostFinder.Infrastructure` encapsulates all communication with **external dependencies and technical implementations**:

- **External Libraries & Services**: Database engines (Entity Framework Core), Microsoft Identity, cloud SDKs, payment gateways, file storage, email providers, etc.
- **Dependency Flow**:
  - References `KostFinder.Application` and `KostFinder.Domain`.
  - Implements abstraction interfaces defined in `KostFinder.Application/Interfaces/` (both repositories and external services).
- **Encapsulation Rule**: External types (such as `ApplicationUser`, `DbContext`, `IdentityResult`, or third-party SDK objects) must **never leak** into `KostFinder.Application` or `KostFinder.Domain`. Return domain entities or Application DTOs instead.

---

## 2. Standard Folder Structure

```text
KostFinder.Infrastructure/
├── Mappings/                # AutoMapper profiles for infrastructure models (e.g., ApplicationUser <-> Domain User)
├── Migrations/              # Entity Framework Core migrations generated via dotnet ef
├── Models/                  # Classes bound to external dependencies (e.g., ApplicationUser)
├── Persistence/             # Database context, Fluent API configurations, and seeders
│   ├── Configurations/      # EF Core IEntityTypeConfiguration<T> Fluent API mappings
│   ├── Seeders/             # Initial database seeders
│   └── AppDbContext.cs      # EF Core DbContext / IdentityDbContext
├── Repositories/            # Implementations of KostFinder.Application.Interfaces.Repositories
│   ├── KostRepository.cs
│   └── UserRepository.cs
├── Jobs/                    # Scheduled background job implementations (scheduler entry points)
│   ├── CleanupTemporaryStorageJob.cs
│   └── KostSoftDeleteCleanupJob.cs
├── Services/                # Implementations of services coupled to external dependencies
│   ├── AuthService.cs       # Uses Microsoft Identity (UserManager/SignInManager)
│   └── LocalFileStorageService.cs
└── DependencyInjection.cs   # Service collection registration for the Infrastructure layer
```

---

## 3. Directory Details & Standards

### A. `Mappings/`

Contains AutoMapper profiles bridging infrastructure models and domain/application types:

- Example: Mapping `ApplicationUser` to domain `User` or `UserDto`.

### B. `Migrations/`

Stores auto-generated EF Core migration files (`.cs` snapshots and migration steps):

- Generated using `dotnet ef migrations add <MigrationName> --project KostFinder.Infrastructure --startup-project KostFinder.API`.
- Do not manually modify migrations unless executing data conversions.

### C. `Models/`

Contains model classes that are tightly coupled to external libraries or third-party SDKs:

- **`ApplicationUser`**: Extends `Microsoft.AspNetCore.Identity.IdentityUser<Guid>`.
- Any external API request/response contracts (e.g. payment gateway webhook payloads).

```csharp
using Microsoft.AspNetCore.Identity;

namespace KostFinder.Infrastructure.Models;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### D. `Persistence/`

Houses database access configuration, context, and seeders:

- **`AppDbContext.cs`**: Inherits from `IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>` or `DbContext`.
- **`Configurations/`**: Uses `IEntityTypeConfiguration<TEntity>` to configure table mappings, keys, relationships, and column lengths without polluting domain models with EF Core attributes.
- **`Seeders/`**: Initial data seeding logic (e.g., default admin user, initial roles).

```csharp
using KostFinder.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KostFinder.Infrastructure.Persistence.Configurations;

public class KostConfiguration : IEntityTypeConfiguration<Kost>
{
    public void Configure(EntityTypeBuilder<Kost> builder)
    {
        builder.HasKey(k => k.Id);
        builder.Property(k => k.Name).IsRequired().HasMaxLength(150);
        builder.Property(k => k.PricePerMonth).HasPrecision(18, 2);

        builder.HasMany(k => k.Rooms)
            .WithOne()
            .HasForeignKey(r => r.KostId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
```

### E. `Repositories/`

Houses concrete repository implementations of interfaces declared in `KostFinder.Application.Interfaces.Repositories`:

- Injects `AppDbContext` to execute LINQ queries and persistence.
- Returns domain entities or mapped results.

```csharp
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Domain.Models;
using KostFinder.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KostFinder.Infrastructure.Repositories;

public class KostRepository : IKostRepository
{
    private readonly AppDbContext _context;

    public KostRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Kost?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return await _context.Kosts
            .Include(k => k.Rooms)
            .FirstOrDefaultAsync(k => k.Id == id, ct);
    }
}
```

### F. `Services/`

Houses services that require direct access to external dependencies:

- **`AuthService`**: Uses `UserManager<ApplicationUser>`, `SignInManager<ApplicationUser>`, or JWT signing libraries.
  > **Why here?** The Application layer must remain free of Microsoft Identity packages. The `IAuthService` interface is declared in `KostFinder.Application.Interfaces.Services`, while its implementation lives here in `KostFinder.Infrastructure.Services`.
- **`LocalFileStorageService`**: Implements file writing/reading directly interacting with the file system.
- **`EmailService`**: Implements sending emails using SMTP clients or SendGrid SDK.

### G. `Jobs/`

Houses scheduled background job implementations that act as entry points (like controllers) triggered by the scheduler (Hangfire):

- Implement contracts declared in `KostFinder.Application.Interfaces.Jobs`.
- Keep jobs thin: business logic belongs in Application services, and EF Core/file system details stay in Infrastructure.
- Examples: `CleanupTemporaryStorageJob`, `KostSoftDeleteCleanupJob`.
- Register them in `DependencyInjection.cs` through their interface, not the concrete type, so the API schedules abstractions.

---

## 4. Layer Registration (`DependencyInjection.cs`)

Exposes an extension method to register database context, Identity, repositories, and services in `KostFinder.API/Program.cs`:

```csharp
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Infrastructure.Persistence;
using KostFinder.Infrastructure.Repositories;
using KostFinder.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KostFinder.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // EF Core DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        // Repositories
        services.AddScoped<IKostRepository, KostRepository>();

        // External Services
        services.AddScoped<IAuthService, AuthService>();

        return services;
    }
}
```

---

## 5. Prohibited Practices in `KostFinder.Infrastructure`

- ❌ **No UI/Web Presentation Logic**: Do not place controllers, HTTP request endpoints, or presentation views here.
- ❌ **No Bypassing Application Interfaces**: Repositories and external services must implement interfaces defined in `KostFinder.Application.Interfaces` to maintain inverted dependency control.
- ❌ **No Leaking External Types**: Never expose EF Core internal types (`IQueryable`, entity tracking states) or Identity types across layer boundaries.
