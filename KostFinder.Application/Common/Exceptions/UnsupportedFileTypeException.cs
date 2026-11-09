namespace KostFinder.Application.Common.Exceptions;

public sealed class UnsupportedFileTypeException : FileStorageException
{
    public UnsupportedFileTypeException(string message) : base(message)
    {
    }
}
