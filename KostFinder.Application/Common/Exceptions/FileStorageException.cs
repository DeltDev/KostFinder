namespace KostFinder.Application.Common.Exceptions;

/// <summary>
/// Base type for file storage failures that should be surfaced as client errors.
/// </summary>
public abstract class FileStorageException : Exception
{
    protected FileStorageException(string message) : base(message)
    {
    }

    protected FileStorageException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
