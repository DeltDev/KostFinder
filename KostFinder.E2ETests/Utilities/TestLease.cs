using KostFinder.E2ETests.Models;

namespace KostFinder.E2ETests.Utilities;

/// <summary>
/// Owns a throwaway test user and any kosts created by it.
/// Cleanup is resilient to tests that already deleted a record.
/// </summary>
public sealed class TestLease(
    ApiClient api,
    ApiClient adminApi,
    TestUser user,
    Guid userId,
    string role,
    bool ownsUser)
    : IAsyncDisposable
{
    private readonly List<Guid> _kostIds = [];
    private readonly List<Guid> _reviewIds = [];
    private readonly List<int> _facilityIds = [];
    private readonly List<Guid> _officeIds = [];

    public ApiClient Api { get; } = api;
    public TestUser User { get; } = user;
    public Guid UserId { get; } = userId;
    public string Role { get; } = role;

    public void TrackKost(Guid kostId) => _kostIds.Add(kostId);

    public void TrackReview(Guid reviewId) => _reviewIds.Add(reviewId);

    public void TrackFacility(int facilityId) => _facilityIds.Add(facilityId);

    public void TrackOffice(Guid officeId) => _officeIds.Add(officeId);

    public async ValueTask DisposeAsync()
    {
        try
        {
            foreach (var kostId in _kostIds.Distinct())
            {
                await TryIgnoreAsync(() => Api.DeleteKostAsync(kostId));
                await TryIgnoreAsync(() => adminApi.DeleteKostAsync(kostId));
            }

            foreach (var reviewId in _reviewIds.Distinct())
            {
                await TryIgnoreAsync(() => Api.DeleteReviewAsync(reviewId));
                await TryIgnoreAsync(() => adminApi.DeleteReviewAsync(reviewId));
            }

            foreach (var facilityId in _facilityIds.Distinct())
            {
                await TryIgnoreAsync(() => adminApi.DeleteFacilityAsync(facilityId));
            }

            foreach (var officeId in _officeIds.Distinct())
            {
                // Restore first so an office deleted by the test is still removed
                // from the active set, then soft-delete it again.
                await TryIgnoreAsync(() => adminApi.RestoreOfficeAsync(officeId));
                await TryIgnoreAsync(() => adminApi.DeleteOfficeAsync(officeId));
            }

            // Stable .env accounts are shared across tests; never delete them.
            if (ownsUser)
            {
                await TryIgnoreAsync(() => adminApi.DeleteUserAsync(UserId));
            }
        }
        finally
        {
            Api.Dispose();
            adminApi.Dispose();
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
