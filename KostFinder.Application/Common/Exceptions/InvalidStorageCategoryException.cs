namespace KostFinder.Application.Common.Exceptions;

public sealed class InvalidStorageCategoryException : FileStorageException
{
    public InvalidStorageCategoryException(string message) : base(message)
    {
    }
}
