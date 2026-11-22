using KostFinder.E2ETests.Models;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright.NUnit;
using NUnit.Framework.Interfaces;
using NUnit.Framework.Internal;

namespace KostFinder.E2ETests.Setup;

public abstract class BaseTest : PageTest
{
    protected TestSettings Settings { get; private set; } = null!;

    protected virtual string Locale => "id";

    private bool _traceEnabled;

    [SetUp]
    public async Task BaseSetupAsync()
    {
        Settings = TestSettings.Load();
        await LocaleSeed.SeedAsync(Context, Locale);

        // Tracing is opt-in (CI sets E2E_TRACE=1) to keep local runs fast.
        _traceEnabled = string.Equals(
            System.Environment.GetEnvironmentVariable("E2E_TRACE"), "1",
            StringComparison.Ordinal);
        if (_traceEnabled)
        {
            await Context.Tracing.StartAsync(new Microsoft.Playwright.TracingStartOptions
            {
                Title = TestContext.CurrentContext.Test.Name,
                Screenshots = true,
                Snapshots = true,
                Sources = true
            });
        }
    }

    /// <summary>
    /// Seeds a real authenticated session for journeys where login is not the subject.
    /// The token comes from a supported API endpoint, never from committed state.
    /// </summary>
    protected async Task<AuthResult> SeedAuthAsync(TestUser user)
    {
        using var api = new ApiClient(Settings.ApiBaseUrl);
        var result = await api.LoginAsync(user);
        var seededUser = user with { Id = result.UserId, FullName = result.FullName };
        await AuthSeed.SeedAsync(Context, seededUser, result.AccessToken);
        return result;
    }

    protected async Task<ApiClient> CreateAdminApiAsync()
    {
        var api = new ApiClient(Settings.ApiBaseUrl);
        var admin = await api.LoginAsync(TestUser.FromEnvironment("Admin", "Admin"));
        api.Authenticate(admin.AccessToken);
        return api;
    }

    /// <summary>
    /// Resolves a stable account from .env for the given role.
    /// Role strings match the backend enum; AuthSeed lowercases them for the UI.
    /// </summary>
    protected static TestUser UserForRole(string role) => role switch
    {
        "Admin" => TestUser.FromEnvironment("Admin", "Admin"),
        "HumanResources" => TestUser.FromEnvironment("HR", "HumanResources"),
        "KostOwner" => TestUser.FromEnvironment("Owner", "KostOwner"),
        "User" => TestUser.FromEnvironment("User", "User"),
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, "Unknown test role.")
    };

    /// <summary>
    /// Creates a lease for a role account. By default the account comes from .env and
    /// is never deleted. Set throwaway only for tests that create a second identity
    /// of the same role (e.g. owner-vs-owner scoping).
    /// </summary>
    protected async Task<TestLease> CreateLeaseAsync(
        string role,
        string displayName,
        bool throwaway = false,
        bool seedBrowserAuth = true)
    {
        var adminApi = await CreateAdminApiAsync();

        TestUser user;
        Guid userId;

        if (throwaway)
        {
            var email = TestDataFactory.UniqueEmail($"lease.{role.ToLowerInvariant()}");
            const string password = "E2ELeasePass123!";
            userId = await adminApi.CreateUserAsync(email, password, displayName, role);
            user = new TestUser("Lease", email, password, role, displayName, userId);
        }
        else
        {
            user = UserForRole(role);
            userId = user.Id;
        }

        var auth = await adminApi.LoginAsync(user);
        var api = new ApiClient(Settings.ApiBaseUrl);
        api.Authenticate(auth.AccessToken);

        if (seedBrowserAuth)
        {
            await AuthSeed.SeedAsync(
                Context,
                user with { Id = auth.UserId, FullName = auth.FullName },
                auth.AccessToken);
        }

        return new TestLease(api, adminApi, user, auth.UserId, role, ownsUser: throwaway);
    }

    protected async Task<Guid> CreatePrivateKostAsync(TestLease lease, string name)
    {
        var image = await lease.Api.UploadImageAsync("kosts", TestDataFactory.TestImagePath);
        var id = await lease.Api.CreateKostAsync(new KostPayload(
            name,
            "E2E kost description",
            "Mixed",
            "Jl. E2E No. 1, Salatiga",
            -7.35,
            110.51,
            string.Empty,
            "E2E Contact",
            "08123456789",
            [],
            [new KostImagePayload(image.Url, image.ThumbnailUrl, "Foto Utama", 0)]));

        lease.TrackKost(id);
        return id;
    }

    protected async Task<Guid> CreateRoomAsync(
        TestLease lease,
        Guid kostId,
        string name,
        decimal price,
        int availableRooms = 1)
    {
        var image = await lease.Api.UploadImageAsync("rooms", TestDataFactory.TestImagePath);
        return await lease.Api.CreateRoomAsync(new RoomPayload(
            kostId,
            name,
            availableRooms,
            price,
            3.5m,
            3.0m,
            "E2E room description",
            [],
            [new KostImagePayload(image.Url, image.ThumbnailUrl, "Foto Kamar", 0)]));
    }

    /// <summary>
    /// Creates a configurable, publicly visible kost for discovery edge tests.
    /// Coordinates are relative to the Salatiga office by default so distance
    /// filters can be asserted deterministically.
    /// </summary>
    protected async Task<Guid> CreateDiscoveryKostAsync(
        TestLease lease,
        string name,
        string type = "Mixed",
        decimal price = 1_250_000m,
        int availableRooms = 1,
        double latitude = -7.3665,
        double longitude = 110.5145,
        int[]? facilityIds = null,
        bool publish = true,
        int imageCount = 1)
    {
        var kostImages = new List<KostImagePayload>();
        for (var i = 0; i < imageCount; i++)
        {
            var uploaded = await lease.Api.UploadImageAsync("kosts", TestDataFactory.TestImagePath);
            kostImages.Add(new KostImagePayload(
                uploaded.Url,
                uploaded.ThumbnailUrl,
                i == 0 ? "Foto Utama" : $"Foto {i + 1}",
                i));
        }

        var roomImage = await lease.Api.UploadImageAsync("rooms", TestDataFactory.TestImagePath);

        var kostId = await lease.Api.CreateKostAsync(new KostPayload(
            name,
            "E2E discovery fixture",
            type,
            "Jl. E2E Discovery No. 1, Salatiga",
            latitude,
            longitude,
            string.Empty,
            "E2E Contact",
            "08123456789",
            facilityIds ?? [],
            kostImages.ToArray()));

        lease.TrackKost(kostId);

        await lease.Api.CreateRoomAsync(new RoomPayload(
            kostId,
            TestDataFactory.UniqueName("Kamar"),
            availableRooms,
            price,
            3.5m,
            3.0m,
            "E2E room fixture",
            [1],
            [new KostImagePayload(roomImage.Url, roomImage.ThumbnailUrl, "Foto Kamar", 0)]));

        if (publish)
        {
            await lease.Api.SetKostStatusAsync(kostId, "Public");
        }

        return kostId;
    }

    protected async Task<Guid> CreateReviewFixtureAsync(
        TestLease lease,
        Guid kostId,
        string comment,
        bool withPhoto = false)
    {
        KostImagePayload[] images = [];
        if (withPhoto)
        {
            var photo = await lease.Api.UploadImageAsync("reviews", TestDataFactory.TestImagePath);
            images = [new KostImagePayload(photo.Url, photo.ThumbnailUrl, "Foto ulasan E2E", 0)];
        }

        var reviewId = await lease.Api.CreateReviewAsync(
            kostId,
            comment,
            rating: 5,
            cleanlinessRating: 4,
            safetyRating: 3,
            images: images);

        lease.TrackReview(reviewId);
        return reviewId;
    }

    protected async Task<Guid> CreatePublishedKostWithRoomAsync(
        TestLease lease,
        string kostName,
        string roomName,
        decimal price,
        int availableRooms = 1)
    {
        var kostId = await CreatePrivateKostAsync(lease, kostName);
        await CreateRoomAsync(lease, kostId, roomName, price, availableRooms);
        await lease.Api.SetKostStatusAsync(kostId, "Public");
        return kostId;
    }

    [TearDown]
    public async Task CaptureFailureArtifactsAsync()
    {
        // CurrentResult is the live result during teardown; TestContext.Result
        // is not finalized yet and reported failures for passing tests.
        var result = TestExecutionContext.CurrentContext.CurrentResult;
        var failed = result.ResultState.Status == TestStatus.Failed && result.FailCount > 0;
        var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "failure-artifacts");
        var safeName = string.Concat(TestContext.CurrentContext.Test.Name.Split(Path.GetInvalidFileNameChars()));

        try
        {
            if (failed)
            {
                Directory.CreateDirectory(directory);
                await Page.ScreenshotAsync(new Microsoft.Playwright.PageScreenshotOptions
                {
                    Path = Path.Combine(directory, safeName + ".png"),
                    FullPage = true
                });
            }
        }
        catch
        {
            // Never mask the original test failure.
        }
        finally
        {
            if (_traceEnabled)
            {
                try
                {
                    await Context.Tracing.StopAsync(new Microsoft.Playwright.TracingStopOptions
                    {
                        Path = failed ? Path.Combine(directory, safeName + ".zip") : null
                    });
                }
                catch
                {
                    // Never mask the original test result.
                }
            }
        }
    }
}
