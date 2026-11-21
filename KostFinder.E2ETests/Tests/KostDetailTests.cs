using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class KostDetailTests : BaseTest
{
    [Test]
    public async Task KostDetail_PublicKost_ShowsRoomsFacilitiesAndPrice()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Detail Owner");
        var name = TestDataFactory.UniqueName("Disc Detail");
        var kostId = await CreateDiscoveryKostAsync(lease, name);

        var detail = new KostDetailPage(Page, Settings.BaseUrl);
        await detail.OpenAsync(kostId.ToString());

        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = name })).ToBeVisibleAsync();
        await Expect(detail.Overview).ToBeVisibleAsync();
        await Expect(detail.RoomsSection).ToBeVisibleAsync();
    }

    [Test]
    public async Task KostDetail_WhatsAppButton_OpensPrefilledMessage()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Detail Owner");
        var name = TestDataFactory.UniqueName("Disc WhatsApp");
        var kostId = await CreateDiscoveryKostAsync(lease, name);

        var detail = new KostDetailPage(Page, Settings.BaseUrl);
        await detail.OpenAsync(kostId.ToString());
        await Expect(detail.WhatsAppLink).ToBeVisibleAsync();

        var href = await detail.WhatsAppLink.GetAttributeAsync("href");

        Assert.That(href, Does.StartWith("https://wa.me/"));
        Assert.That(href, Does.Contain(Uri.EscapeDataString(name)));
    }

    [Test]
    public async Task KostDetail_UnknownId_ShowsNotFound()
    {
        var detail = new KostDetailPage(Page, Settings.BaseUrl);

        await detail.OpenAsync(Guid.NewGuid().ToString());

        await Expect(detail.NotFound).ToBeVisibleAsync(new() { Timeout = 15000 });
    }

    [Test]
    public async Task KostDetail_PrivateKostAsGuest_ShowsNotFound()
    {
        using var api = await CreateAdminApiAsync();
        var name = TestDataFactory.UniqueName("Disc Private");
        var kostId = await CreatePrivateKostFixtureAsync(api, name);

        try
        {
            var detail = new KostDetailPage(Page, Settings.BaseUrl);
            await detail.OpenAsync(kostId.ToString());

            await Expect(detail.NotFound).ToBeVisibleAsync(new() { Timeout = 15000 });
        }
        finally
        {
            await api.DeleteKostAsync(kostId);
        }
    }

    private static async Task<Guid> CreatePrivateKostFixtureAsync(ApiClient api, string name)
    {
        var kostImage = await api.UploadImageAsync("kosts", TestDataFactory.TestImagePath);
        var kostId = await api.CreateKostAsync(new KostPayload(
            name,
            "E2E private fixture",
            "Mixed",
            "Jl. E2E Private No. 1, Salatiga",
            -7.3665,
            110.5145,
            string.Empty,
            "E2E Contact",
            "08123456789",
            Array.Empty<int>(),
            new[] { new KostImagePayload(kostImage.Url, kostImage.ThumbnailUrl, "Foto Utama", 0) }));

        var roomImage = await api.UploadImageAsync("rooms", TestDataFactory.TestImagePath);
        await api.CreateRoomAsync(new RoomPayload(
            kostId,
            TestDataFactory.UniqueName("Kamar"),
            1,
            1_250_000m,
            3.5m,
            3.0m,
            "E2E room fixture",
            Array.Empty<int>(),
            new[] { new KostImagePayload(roomImage.Url, roomImage.ThumbnailUrl, "Foto Kamar", 0) }));

        return kostId;
    }
}
