namespace KostFinder.E2ETests.Utilities;

public static class TestDataFactory
{
    public static string UniqueName(string prefix) =>
        $"{prefix} E2E {DateTime.UtcNow:yyyyMMddHHmmssfff} {Guid.NewGuid():N}";

    public static string UniqueEmail(string prefix) =>
        $"{prefix}.{Guid.NewGuid().ToString("N")[..8]}@example.test";

    public static string TestImagePath =>
        Path.Combine(AppContext.BaseDirectory, "TestData", "Images", "test-image.png");

    public static string BadImagePath =>
        Path.Combine(AppContext.BaseDirectory, "TestData", "Images", "bad.txt");
}
