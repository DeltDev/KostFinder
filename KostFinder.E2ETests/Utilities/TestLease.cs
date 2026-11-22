using KostFinder.E2ETests.Models;

namespace KostFinder.E2ETests.Utilities;

/// <summary>
/// Owns a throwaway test user and any kosts created by it.
/// Cleanup is resilient to tests that already deleted a record.
/// </summary>
public sealed class TestLease : IAsyncDisposable
{
    private readonly ApiClient _adminApi;
    private readonly List<Guid> _kostIds = new();
    private readonly List<Guid> _reviewIds = new();

    private readonly bool _ownsUser;

    public TestLease(
        ApiClient api,
        ApiClient adminApi,
        TestUser user,
        Guid userId,
        string role,
        bool ownsUser)
    {
        Api = api;
        _adminApi = adminApi;
        User = user;
        UserId = userId;
        Role = role;
        _ownsUser = ownsUser;
    }

    public ApiClient Api { get; }
    public TestUser User { get; }
    public Guid UserId { get; }
    public string Role { get; }

    public void TrackKost(Guid kostId) => _kostIds.Add(kostId);

    public void TrackReview(Guid reviewId) => _reviewIds.Add(reviewId);

    public async ValueTask DisposeAsync()
    {
        try
        {
            foreach (var kostId in _kostIds.Distinct())
            {
                await TryIgnoreAsync(() => Api.DeleteKostAsync(kostId));
                await TryIgnoreAsync(() => _adminApi.DeleteKostAsync(kostId));
            }

            foreach (var reviewId in _reviewIds.Distinct())
            {
                await TryIgnoreAsync(() => Api.DeleteReviewAsync(reviewId));
                await TryIgnoreAsync(() => _adminApi.DeleteReviewAsync(reviewId));
            }

            // Stable .env accounts are shared across tests; never delete them.
            if (_ownsUser)
            {
                await TryIgnoreAsync(() => _adminApi.DeleteUserAsync(UserId));
            }
        }
        finally
        {
            Api.Dispose();
            _adminApi.Dispose();
        }
    }

    private static async Task TryIgnoreAsync(Func<Task<bool>> action)
    {
        try
        {
            await action();
        }
        catch
        {
            // cleanup must not mask the test result
        }
    }

    private static async Task TryIgnoreAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch
        {
            // cleanup must not mask the test result
        }
    }
}
