---
name: kostfinder-application
description: >-
  Enforces folder structure, architectural boundaries, and coding standards in KostFinder.Application.
  Use whenever creating, modifying, or reviewing business logic, services, DTOs, mappings, or validators in KostFinder.Application.
---

# KostFinder.Application Architecture & Guidelines

Guidelines, folder structure rules, and design standards for the [`KostFinder.Application`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Application) project.

---

## 1. Architectural Boundaries & Responsibility

`KostFinder.Application` represents the **Application Business Logic** layer of the Clean Architecture:

- **Independent of External Dependencies**: This project must never depend on UI frameworks (e.g., ASP.NET Core MVC/Controllers), database implementations (e.g., Entity Framework Core DbContext, SQL providers), or third-party infrastructure SDKs.
- **Pure Abstraction & Orchestration**: It defines and orchestrates application use cases by interacting with domain models and calling abstract interfaces (`IRepository`, `IService`).
- **Dependencies Allowed**:
  - `KostFinder.Domain` (Project reference)
  - Abstraction & helper libraries (e.g., `AutoMapper`, `FluentValidation`, Microsoft DI abstractions, Options abstractions).

---

## 2. Standard Folder Structure

The project is strictly organized into the following directories:

```text
KostFinder.Application/
├── Common/                  # Shared application utilities, base classes, pagination helpers, results
├── Configurations/          # Strongly-typed configuration options (e.g., JwtSettings, SmtpSettings)
├── DTOs/                    # Data Transfer Objects organized by feature
│   ├── Auth/
│   ├── Kosts/
│   └── Rooms/
├── Interfaces/              # Abstraction contracts
│   ├── Repositories/        # Repository contracts (e.g., IKostRepository, IUserRepository)
│   ├── Services/            # Application service contracts (e.g., IKostService, IAuthService)
│   └── Jobs/                # Scheduled background job contracts (e.g., IKostSoftDeleteCleanupJob)
├── Mappings/                # AutoMapper profile classes (e.g., KostMappingProfile)
├── Services/                # Application service implementations (implementing Interfaces/Services)
│   ├── AuthService.cs
│   └── KostService.cs
├── Validators/              # FluentValidation validators organized by feature
│   ├── Auth/
│   │   └── LoginDtoValidator.cs
│   └── Kosts/
│       └── CreateKostDtoValidator.cs
└── DependencyInjection.cs   # Service collection registration for the Application layer
```

---

## 3. Directory Details & Conventions

### A. `Common/`
Houses cross-cutting helpers and core abstractions used throughout the application layer:
- Base response envelopes (e.g., `Result<T>`, `PagedResult<T>`)
- Pagination parameters (`PaginationParams`)
- Application-level exceptions (`ValidationException`, `NotFoundException`, `ForbiddenException`)

### B. `Configurations/`
Houses strongly-typed configuration/options classes bound from `appsettings.json`:
- Examples: `JwtOptions.cs`, `FileStorageOptions.cs`
- Must be plain C# classes (POCOs) with properties matching configuration sections.

### C. `DTOs/` (Feature-Partitioned)
DTOs must be separated into subfolders according to feature/domain:
- Files must be categorized under `DTOs/<FeatureName>/` (e.g., `DTOs/Kosts/KostResponseDto.cs`, `DTOs/Kosts/CreateKostRequestDto.cs`).
- DTOs should be immutable records or classes containing only data fields without business behavior.

### D. `Interfaces/` (Repositories, Services & Jobs)
Strictly partitioned into three distinct subfolders:
1. **`Interfaces/Repositories/`**:
   - Data access contracts implemented in `KostFinder.Infrastructure`.
   - Examples: `IKostRepository.cs`, `IUserRepository.cs`, `IRepository<T>.cs`.
2. **`Interfaces/Services/`**:
   - High-level business capability contracts implemented in `KostFinder.Application/Services`.
   - Examples: `IKostService.cs`, `IAuthService.cs`, `IImageStorageService.cs`.
3. **`Interfaces/Jobs/`**:
   - Scheduled background job contracts implemented in `KostFinder.Infrastructure/Jobs`.
   - Jobs are entry points (like controllers), not application services; keep them out of `Interfaces/Services`.
   - Examples: `ICleanupTemporaryStorageJob.cs`, `IKostSoftDeleteCleanupJob.cs`.

### E. `Mappings/`
Houses AutoMapper profile classes for object-to-object mapping:
- Profile classes inherit from `AutoMapper.Profile`.
- Examples: `KostMappingProfile.cs`:
  ```csharp
  using AutoMapper;
  using KostFinder.Application.DTOs.Kosts;
  using KostFinder.Domain.Entities;

  namespace KostFinder.Application.Mappings;

  public class KostMappingProfile : Profile
  {
      public KostMappingProfile()
      {
          CreateMap<Kost, KostResponseDto>();
          CreateMap<CreateKostRequestDto, Kost>();
      }
  }
  ```

### F. `Services/`
Houses concrete application services implementing the interfaces defined in `Interfaces/Services/`:
- Injects repository interfaces (`Interfaces/Repositories`) and AutoMapper (`IMapper`).
- Encapsulates business orchestration, transaction coordination, and business rule enforcement.
- Example:
  ```csharp
  using AutoMapper;
  using KostFinder.Application.DTOs.Kosts;
  using KostFinder.Application.Interfaces.Repositories;
  using KostFinder.Application.Interfaces.Services;

  namespace KostFinder.Application.Services;

  public class KostService : IKostService
  {
      private readonly IKostRepository _kostRepository;
      private readonly IMapper _mapper;

      public KostService(IKostRepository kostRepository, IMapper mapper)
      {
          _kostRepository = kostRepository;
          _mapper = mapper;
      }

      public async Task<KostResponseDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
      {
          var kost = await _kostRepository.GetByIdAsync(id, ct);
          return kost is null ? null : _mapper.Map<KostResponseDto>(kost);
      }
  }
  ```

### G. `Validators/` (Feature-Partitioned)
Houses FluentValidation validator classes partitioned by feature:
- Files must be organized under `Validators/<FeatureName>/`.
- Validators inherit from `AbstractValidator<TDto>`.
- Example: `Validators/Kosts/CreateKostRequestDtoValidator.cs`:
  ```csharp
  using FluentValidation;
  using KostFinder.Application.DTOs.Kosts;

  namespace KostFinder.Application.Validators.Kosts;

  public class CreateKostRequestDtoValidator : AbstractValidator<CreateKostRequestDto>
  {
      public CreateKostRequestDtoValidator()
      {
          RuleFor(x => x.Name)
              .NotEmpty().WithMessage("Kost name is required.")
              .MaximumLength(150).WithMessage("Kost name must not exceed 150 characters.");

          RuleFor(x => x.PricePerMonth)
              .GreaterThan(0).WithMessage("Price must be greater than zero.");
      }
  }
  ```

---

## 4. Layer Registration (`DependencyInjection.cs`)

Expose a single extension method to register Application layer dependencies in `Program.cs`:

```csharp
using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace KostFinder.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        // AutoMapper
        services.AddAutoMapper(assembly);

        // FluentValidation
        services.AddValidatorsFromAssembly(assembly);

        // Register application services
        // services.AddScoped<IKostService, KostService>();

        return services;
    }
}
```

---

## 5. Prohibited Practices in `KostFinder.Application`

- ❌ **No direct database references**: Never reference EF Core `DbContext`, SQL queries, or persistence libraries.
- ❌ **No HTTP / Web framework types**: Do not reference `HttpContext`, `IActionResult`, `HttpRequest`, or `Microsoft.AspNetCore.Mvc`.
- ❌ **No mixing of Interfaces**: Never place service, job, and repository interfaces in the same folder; keep them strictly in `Interfaces/Services`, `Interfaces/Jobs`, and `Interfaces/Repositories`.
- ❌ **No flat DTOs or Validators**: Always group DTOs and Validators into feature folders.

