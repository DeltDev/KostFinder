namespace KostFinder.Tests.Support;

/// <summary>
///     Raised by <see cref="FailOnSaveInterceptor"/> to simulate a database failure on a specific save.
/// </summary>
public sealed class SimulatedDatabaseFailureException(string message) : Exception(message);
