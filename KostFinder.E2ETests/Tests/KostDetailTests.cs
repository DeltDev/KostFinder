using KostFinder.E2ETests.Components;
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

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = name })).ToBeVisibleAsync();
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

        await Expect(detail.NotFound).ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = 15000 });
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

            await Expect(detail.NotFound).ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = 15000 });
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
    [Test]
    [Category("Role:KostOwner")]
    public async Task KostDetail_Gallery_OpensNavigatesAndCloses()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Gallery Viewer");
        var name = TestDataFactory.UniqueName("Gallery View");
        var kostId = await CreateDiscoveryKostAsync(lease, name, imageCount: 3);

        var gallery = new KostGallery(Page);
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);

        await gallery.OpenAsync(1, 3);
        await Expect(gallery.Dialog).ToBeVisibleAsync();

        await gallery.NextAsync();
        await gallery.ActiveCaptionAsync("Foto 2");
        await gallery.PreviousAsync();
        await gallery.ActiveCaptionAsync("Foto Utama");
        await gallery.SelectThumbnailAsync(3, "Foto 3");
        await gallery.ActiveCaptionAsync("Foto 3");
        await Expect(Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tutup galeri" })).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostDetail_GalleryClose_ClosesLightbox()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Gallery Close");
        var name = TestDataFactory.UniqueName("Gallery Close Kost");
        var kostId = await CreateDiscoveryKostAsync(lease, name, imageCount: 2);

        var gallery = new KostGallery(Page);
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        await gallery.OpenAsync(1, 2);
        await Expect(gallery.Dialog).ToBeVisibleAsync();

        await gallery.CloseAsync();

        await Expect(Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tutup galeri" })).ToHaveCountAsync(0);
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostDetail_GalleryViewAll_OpensLightbox()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Gallery Overlay");
        var name = TestDataFactory.UniqueName("Gallery Overlay Kost");
        var kostId = await CreateDiscoveryKostAsync(lease, name, imageCount: 6);

        var gallery = new KostGallery(Page);
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);

        await gallery.OpenAllAsync(6);
        await Expect(gallery.Dialog).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostDetail_ContactButtons_UseNormalizedWhatsAppAndPhone()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Contact Owner");
        var name = TestDataFactory.UniqueName("Contact Kost");
        var roomName = TestDataFactory.UniqueName("Contact Room");
        var kostId = await CreatePrivateKostAsync(lease, name);
        await CreateRoomAsync(lease, kostId, roomName, 1_250_000m);
        await lease.Api.SetKostStatusAsync(kostId, "Public");

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);

        var whatsapp = Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Hubungi via WhatsApp" });
        await Expect(whatsapp).ToBeVisibleAsync();
        var href = await whatsapp.GetAttributeAsync("href");
        Assert.That(href, Does.StartWith("https://wa.me/628123456789"));
        Assert.That(href, Does.Contain(Uri.EscapeDataString(name)));

        var phone = Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Telepon E2E Contact" });
        await Expect(phone).ToHaveAttributeAsync("href", "tel:628123456789");

        var roomInquiry = Page.GetByRole(AriaRole.Link)
            .Filter(new LocatorFilterOptions { HasText = "Tanya Kamar" }).First;
        var roomHref = await roomInquiry.GetAttributeAsync("href");
        Assert.That(roomHref, Does.StartWith("https://wa.me/628123456789"));
        Assert.That(roomHref, Does.Contain(Uri.EscapeDataString(roomName)));
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostDetail_Share_CopiesLink()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Share Owner");
        var name = TestDataFactory.UniqueName("Share Kost");
        var kostId = await CreateDiscoveryKostAsync(lease, name);

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Bagikan" }).ClickAsync();

        await Expect(Page.GetByText("Link Disalin", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    public async Task KostDetail_EmptyGuid_ShowsNotFound()
    {
        var detail = new KostDetailPage(Page, Settings.BaseUrl);

        await detail.OpenAsync(Guid.Empty.ToString());

        await Expect(detail.NotFound).ToBeVisibleAsync(new LocatorAssertionsToBeVisibleOptions { Timeout = 15000 });
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostDetail_AsOwner_ShowsOwnPrivateKost()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Private Viewer");
        var name = TestDataFactory.UniqueName("Private Visible");
        var kostId = await CreatePrivateKostAsync(lease, name);

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);

        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = name })).ToBeVisibleAsync();
    }
}
