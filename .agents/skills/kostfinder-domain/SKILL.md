---
name: kostfinder-domain
description: >-
  Enforces folder structure, domain modeling rules, and architectural constraints in KostFinder.Domain.
  Use whenever creating, modifying, or reviewing domain entities, models, or enums in KostFinder.Domain.
---

# KostFinder.Domain Architecture & Guidelines

Guidelines, folder structure rules, and design standards for the [`KostFinder.Domain`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Domain) project.

---

## 1. Architectural Boundaries & Responsibility

`KostFinder.Domain` represents the **Domain Core** in Clean Architecture:

- **Core of the Solution**: It sits at the center of the dependency graph and has **zero project references** to any other layer in the solution (`KostFinder.Application`, `KostFinder.Infrastructure`, `KostFinder.API`, etc.).
- **Zero External Dependencies**: Must not depend on any third-party frameworks, persistence libraries, database drivers, ORMs (no Entity Framework Core packages), or web frameworks.
- **Pure Domain State & Logic**: Encapsulates enterprise business rules, entities, and domain enumerations using standard C# language primitives.

---

## 2. Strict Folder Structure Rules

In `KostFinder.Domain`, **only two source folders are permitted**:

```text
KostFinder.Domain/
├── Enums/               # ONLY for domain enumerations
│   ├── GenderRestriction.cs
│   └── RoomStatus.cs
├── Models/              # ONLY for domain entity models and aggregates
│   ├── Kost.cs
│   ├── Room.cs
│   └── User.cs
└── KostFinder.Domain.csproj
```

> [!CAUTION]
> **DO NOT** create any other source folders inside `KostFinder.Domain` (such as `Services/`, `Repositories/`, `DTOs/`, `Interfaces/`, `Controllers/`, `Data/`, etc.).
> - DTOs, application interfaces, and business workflows belong in [`KostFinder.Application`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Application).
> - Database persistence, EF configurations, and repositories belong in [`KostFinder.Infrastructure`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Infrastructure).
> - Web routing and HTTP endpoints belong in [`KostFinder.API`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.API).

*(Note: Standard .NET tooling build directories `bin/` and `obj/` are ignored by git).*

---

## 3. Directory Details & Standards

### A. `Enums/`
Contains all domain enumerations representing discrete domain states, types, or categories.

- **Conventions**:
  - Namespace: `KostFinder.Domain.Enums`
  - PascalCase for enum type names and values.
  - Explicit integer values where persistence consistency is critical.

- **Example**:
  ```csharp
  namespace KostFinder.Domain.Enums;

  public enum GenderRestriction
  {
      All = 0,
      MaleOnly = 1,
      FemaleOnly = 2,
      Mixed = 3
  }
  ```

### B. `Models/`
Contains all domain entities, aggregates, and core domain models representing the business concepts of the KostFinder system.

- **Conventions**:
  - Namespace: `KostFinder.Domain.Models`
  - Represents persistent business concepts (e.g., `Kost`, `Room`, `Facility`, `User`, `Booking`).
  - Common base model classes (e.g. `BaseEntity`) if needed must reside directly inside `Models/`.
  - Prefer strong typing (e.g., `Guid` for IDs, explicit `DateTimeOffset` or `DateTime` for timestamps).
  - Navigation properties and relations must point to other domain models in `KostFinder.Domain.Models` or enums in `KostFinder.Domain.Enums`.

- **Example**:
  ```csharp
  using KostFinder.Domain.Enums;

  namespace KostFinder.Domain.Models;

  public class Kost
  {
      public Guid Id { get; set; }
      public string Name { get; set; } = string.Empty;
      public string Description { get; set; } = string.Empty;
      public string Address { get; set; } = string.Empty;
      public decimal PricePerMonth { get; set; }
      public GenderRestriction GenderRestriction { get; set; }
      public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
      public DateTime? UpdatedAt { get; set; }

      // Navigation properties
      public ICollection<Room> Rooms { get; set; } = new List<Room>();
  }
  ```

---

## 4. Prohibited Practices in `KostFinder.Domain`

- ❌ **No Framework Attributes**: Do not add ORM attributes like `[Table]`, `[Key]`, `[ForeignKey]`, or `[Column]`. EF Core configurations belong to Fluent API configuration classes in `KostFinder.Infrastructure`.
- ❌ **No UI/Validation Attributes**: Do not add UI/MVC validation attributes like `[Required]`, `[StringLength]`. Validations belong to FluentValidation in `KostFinder.Application/Validators`.
- ❌ **No Additional Folders**: Keep everything strictly organized within either `Enums/` or `Models/`.

