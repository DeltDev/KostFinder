namespace KostFinder.Application.Common.Exceptions;

public sealed class FileSizeExceededException : FileStorageException
{
    public FileSizeExceededException(string message) : base(message)
    {
    }
}
