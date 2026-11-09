---
name: kostfinder-api
description: >-
  Enforces folder structure, controller rules, and file storage conventions in KostFinder.API.
  Use whenever creating, modifying, or reviewing code in the KostFinder.API project.
---

# KostFinder.API Architecture & Guidelines

Architecture rules, folder constraints, and coding standards for the `KostFinder.API` project.

---

## 1. Strict Folder Structure Rules

In `KostFinder.API`, **only the following source folders are permitted**:

```text
KostFinder.API/
├── Controllers/         # ONLY for API Controllers
├── Middlewares/         # ONLY for HTTP pipeline middlewares and exception handlers
├── Storage/             # ONLY for file system storage (currently Images/ only)
│   └── Images/          # Kost photos, room images, amenities, etc.
├── Program.cs           # Application entry point & DI configuration
├── appsettings.json     # Configuration settings
└── KostFinder.API.csproj
```

> [!CAUTION]
> **DO NOT** create business logic or data folders inside `KostFinder.API` (such as `Services/`, `Models/`, `DTOs/`, `Repositories/`, `Entities/`, `Data/`, etc.).
> All domain models, business logic, application services, and database persistence belong to their respective Clean Architecture layers:
>
> - **`KostFinder.Domain`**: Entities, Enums, Value Objects, Domain Exceptions.
> - **`KostFinder.Application`**: Use cases, CQRS Commands/Queries, DTOs, Interfaces, Validators.
> - **`KostFinder.Infrastructure`**: EF Core DbContext, repository implementations, third-party services.

_(Note: Standard .NET build and runtime directories such as `bin/`, `obj/`, and `Properties/` are maintained by tooling)._

---

## 2. Controllers Guidelines

The [`KostFinder.API/Controllers/`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.API/Controllers) directory is exclusively reserved for API controllers.

### Controller Responsibilities:

- **Thin Controllers**: A controller MUST only receive HTTP requests, perform basic route/parameter binding, delegate execution to the Application layer (e.g., via MediatR or application services), and return appropriate HTTP responses (`Ok`, `Created`, `NotFound`, `BadRequest`).
- **PROHIBITED**:
  - Writing business logic inside controllers.
  - Executing direct database queries from controllers.
  - Performing direct file system manipulation inside controllers.

### Standard Controller Pattern:

```csharp
using Microsoft.AspNetCore.Mvc;

namespace KostFinder.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class KostsController : ControllerBase
{
    private readonly IMediator _mediator; // Or application service interface

    public KostsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetKostByIdQuery(id), ct);
        return result is not null ? Ok(result) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateKostCommand command, CancellationToken ct)
    {
        var id = await _mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }
}
```

---

## 3. Storage Guidelines

The [`KostFinder.API/Storage/`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.API/Storage) directory manages local **file system** storage.

### Scope & Structure:

- **`Images`**: Currently, file storage is restricted to image files within the capitalized **`Images/`** subfolder. Document storage is intentionally omitted for now.

```text
Storage/
└── Images/
    ├── Kosts/          # Property/building photographs
    └── Rooms/          # Individual room photographs
```

### Conventions & Best Practices:

1. **Capitalized Naming**: Always use capitalized naming (`Images/`, `Kosts/`, `Rooms/`).
2. **Unique Filenames & Sanitization**:
   - Always generate unique filenames (e.g., `Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)`) to prevent file collisions and path traversal vulnerabilities.
   - Never save files directly using user-supplied filenames without sanitization.
3. **Serving Static Images**:
   - Serve static images using ASP.NET Core `app.UseStaticFiles()` configured with a `PhysicalFileProvider` pointing to the `Storage/Images` directory:
   ```csharp
   app.UseStaticFiles(new StaticFileOptions
   {
       FileProvider = new PhysicalFileProvider(
           Path.Combine(builder.Environment.ContentRootPath, "Storage", "Images")),
       RequestPath = "/images"
   });
   ```
