using KostFinder.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace KostFinder.Tests.Support;

/// <summary>
///     Keeps one named in-memory SQLite database alive for the lifetime of a test and hands out independent
///     <see cref="AppDbContext"/> instances that all see the same committed data. This lets a test commit
///     with one context and read the state back with another one, which is how the atomicity tests prove
///     whether an earlier step was already persisted.
/// </summary>
public sealed class SqliteTestDatabase : IDisposable
{
    private readonly string _connectionString;
    private readonly SqliteConnection _keeperConnection;

    public SqliteTestDatabase()
    {
        var databaseName = $"kostfinder-tests-{Guid.NewGuid():N}";
        _connectionString = $"Data Source={databaseName};Mode=Memory;Cache=Shared";

        _keeperConnection = new SqliteConnection(_connectionString);
        _keeperConnection.Open();

        using var context = CreateContext();
        context.Database.EnsureCreated();
    }

    public AppDbContext CreateContext(params IInterceptor[] interceptors)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connectionString)
            .AddInterceptors(interceptors)
            .Options;

        return new AppDbContext(options);
    }

    public void Dispose() => _keeperConnection.Dispose();
}
