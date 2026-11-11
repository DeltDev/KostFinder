namespace KostFinder.Application.Interfaces.Repositories;

public interface IUserLookupRepository
{
    Task<bool> ExistsAsync(Guid userId, CancellationToken cancellationToken = default);
}
