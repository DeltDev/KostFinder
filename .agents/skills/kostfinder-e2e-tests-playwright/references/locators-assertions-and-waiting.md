# Locators, assertions, and waiting

## Locator priority

1. `GetByRole(...)` with accessible name.
2. `GetByLabel(...)`.
3. `GetByPlaceholder(...)`.
4. `GetByText(...)` for non-interactive content.
5. `GetByTestId(...)` for a deliberate stable test contract.
6. CSS/XPath only as a last resort with a reason.

Use unique locators. Scope repeated controls to a meaningful container. Do not use `.First`/`.Nth` merely to silence strict-mode errors.

## Assertions

Use Playwright web-first assertions. Add `using static Microsoft.Playwright.Assertions;` so `Expect` resolves:

```csharp
await Expect(Page.GetByText("Review submitted"))
    .ToBeVisibleAsync();

await Expect(Page.GetByLabel("Email"))
    .ToHaveValueAsync("tester@example.test");
```

NUnit assertions are suitable for ordinary C# values; Playwright assertions are preferable for browser state because they retry.

## Synchronization

Wait for observable state:

```csharp
await Page.GetByRole(AriaRole.Button, new() { Name = "Save" }).ClickAsync();
await Expect(Page.GetByText("Changes saved")).ToBeVisibleAsync();
```

Use `WaitForURLAsync` or `WaitForResponseAsync` for meaningful navigation/network events. Do not use fixed sleeps or `networkidle` as universal readiness signals. Diagnose missing synchronization rather than increasing global timeouts.
