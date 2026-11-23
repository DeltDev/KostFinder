# Page objects and reusable components

Starter files: `templates/LoginPage.cs`.

## Pages

A page object represents a page and exposes user-oriented actions such as `LoginAsync`, `SearchKostAsync`, or `SubmitReviewAsync`. Keep most business outcome assertions in the test.

## Components

A component object represents a reusable UI region such as `Navbar`, `SearchBar`, `Pagination`, or `ReviewSection`. A page can compose one or more component objects.

## Example component

```csharp
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Components;

public sealed class Navbar
{
    private readonly IPage _page;

    public Navbar(IPage page) => _page = page;

    public Task OpenLoginAsync() =>
        _page.GetByRole(AriaRole.Link, new() { Name = "Login" }).ClickAsync();
}
```

## Example page

```csharp
using Microsoft.Playwright;
using KostFinder.E2ETests.Components;

namespace KostFinder.E2ETests.Pages;

public sealed class HomePage
{
    private readonly IPage _page;

    public Navbar Navbar { get; }

    public HomePage(IPage page)
    {
        _page = page;
        Navbar = new Navbar(page);
    }

    public Task OpenAsync(string baseUrl) =>
        _page.GotoAsync(baseUrl.TrimEnd('/') + "/");
}
```

Names and routes above are examples. Inspect the actual UI before adopting them. Do not create a `BasePage` unless shared page behavior justifies it.
