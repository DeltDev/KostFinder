namespace KostFinder.Application.Interfaces.Repositories;

/// <summary>
/// Read-only view of the image paths stored rows still point at, so storage cleanup can tell a live
/// photo from an orphan.
/// </summary>
public interface IImageReferenceRepository
{
    /// <summary>
    /// Returns every image and thumbnail path referenced by a kost, room or review photo row.
    /// </summary>
    /// <param name="cancellationToken">Propagates notification that the request has been cancelled.</param>
    /// <returns>The referenced relative paths, e.g. <c>/images/reviews/{guid}.webp</c>.</returns>
    Task<IReadOnlyCollection<string>> GetAllReferencedImagePathsAsync(
        CancellationToken cancellationToken = default);
}
