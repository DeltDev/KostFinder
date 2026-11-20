namespace KostFinder.E2ETests.Utilities;

public static class TestDataFactory
{
    public static string UniqueName(string prefix) =>
        $"{prefix} E2E {DateTime.UtcNow:yyyyMMddHHmmssfff} {Guid.NewGuid():N8}";
}
