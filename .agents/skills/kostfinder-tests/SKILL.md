---
name: kostfinder-tests
description: >-
  Enforces unit test method naming conventions and standards in KostFinder.Tests.
  Use whenever creating, writing, or reviewing unit tests in the KostFinder.Tests project.
---

# KostFinder.Tests Unit Test Naming Conventions

This skill defines the mandatory method naming convention and standards for all unit tests in [`KostFinder.Tests`](file:///d:/code/projects/fmlx-kost-finder/KostFinder.Tests).

---

## 1. Mandatory Test Method Naming Pattern

Every test method must strictly follow the three-part convention separated by underscores:

```text
UnitOfWork_StateUnderTest_ExpectedBehavior
```

### Breakdown of the Pattern:

| Segment | Purpose | Examples |
| :--- | :--- | :--- |
| **`UnitOfWork`** | The method, handler, or component capability being tested. | `AddProduct`, `GetKostById`, `CreateUser`, `CalculatePrice` |
| **`StateUnderTest`** | The input scenario, precondition, or state under which the unit is tested. | `ProductNameExists`, `ProductNameDoesNotExist`, `InvalidIdProvided`, `UserIsInactive` |
| **`ExpectedBehavior`** | The expected outcome, return value, or side effect. | `ThrowsException`, `Succeeds`, `ReturnsNotFound`, `UpdatesStatus` |

---

## 2. Examples

### Standard Scenarios
- `AddProduct_ProductNameExists_ThrowsException`
- `AddProduct_ProductNameDoesNotExist_Succeeds`
- `GetById_IdDoesNotExist_ReturnsNull`
- `GetById_ValidId_ReturnsExpectedEntity`
- `Handle_InvalidCommand_ThrowsValidationException`
- `Handle_ValidCommand_PersistsEntityAndReturnsId`

### NUnit Code Example

```csharp
using NUnit.Framework;

namespace KostFinder.Tests.Application.Kosts;

[TestFixture]
public class AddProductTests
{
    [Test]
    public void AddProduct_ProductNameExists_ThrowsException()
    {
        // Arrange
        var service = new ProductService();
        service.Add(new Product { Name = "Deluxe Room" });

        // Act & Assert
        Assert.Throws<DuplicateProductException>(() =>
        {
            service.Add(new Product { Name = "Deluxe Room" });
        });
    }

    [Test]
    public void AddProduct_ProductNameDoesNotExist_Succeeds()
    {
        // Arrange
        var service = new ProductService();
        var product = new Product { Name = "Standard Room" };

        // Act
        var result = service.Add(product);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("Standard Room"));
    }
}
```

---

## 3. Best Practices & Rules

1. **Exact Structure**: Always keep the two underscores separating the three parts. Do not use camelCase or random formats like `TestAddProduct()` or `Should_Throw_When_Exists()`.
2. **Clear Intent**: The test method name must act as executable documentation—anyone reading the test runner failure report should understand what broke, under what circumstances, and what was expected without inspecting the code.
3. **AAA Structure**: Structure every test body using the **Arrange**, **Act**, and **Assert** pattern.
4. **Focused Assertions**: Each test method should test one logical concept/outcome to keep failures clear and actionable.

