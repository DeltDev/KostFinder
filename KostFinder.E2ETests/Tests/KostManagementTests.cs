using KostFinder.E2ETests.Models;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Tests;

public class KostManagementTests : BaseTest
{
    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_AsOwner_CreatesPrivateKost()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var name = TestDataFactory.UniqueName("Kost E2E");
        var form = new KostFormPage(Page, Settings.BaseUrl);

        await form.OpenCreateAsync();
        await form.FillAsync(name, "Campur (Pria & Wanita)", "E2E description", "Jl. E2E No. 1", "08123456789");
        await form.UploadImageAsync(TestDataFactory.TestImagePath);
        await Expect(Page.GetByText("Foto Berhasil Diunggah", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        await form.SubmitCreateAsync();

        await Expect(Page.GetByText("Kost Berhasil Didaftarkan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(E2ERegularExpressions.ManageKostsRoute());

        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await Expect(manage.RowByName(name)).ToBeVisibleAsync();
        await Expect(manage.RowByName(name).GetByText("Privat", new LocatorGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var id = await lease.Api.FindManagedKostIdAsync(name);
        Assert.That(id, Is.Not.Null, "created kost should be queryable via manage endpoint");
        if (id.HasValue) lease.TrackKost(id.Value);
    }

    [Test]
    [Category("Role:Admin")]
    public async Task KostManagement_AsAdmin_ShowsAllKosts()
    {
        await using var owner = await CreateLeaseAsync("KostOwner", "Other Owner");
        var name = TestDataFactory.UniqueName("Kost Other Owner");
        await CreatePrivateKostAsync(owner, name);

        await SeedAuthAsync(TestUser.FromEnvironment("Admin", "Admin"));
        var manage = new ManageKostsPage(Page, Settings.BaseUrl);

        await manage.OpenAsync();
        await manage.SearchBox.FillAsync(name);

        await Expect(manage.RowByName(name)).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_WithoutRooms_CannotPublish()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var name = TestDataFactory.UniqueName("Kost No Rooms");
        await CreatePrivateKostAsync(lease, name);

        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await manage.OpenAsync();
        await manage.ChangeStatusAsync(name, "Publik");

        await Expect(Page.GetByText("Gagal Mengubah Status", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        // The dialog stays open on failure and its modal hides the table from ARIA lookups.
        await Page.GetByRole(AriaRole.Alertdialog)
            .GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Batal" }).ClickAsync();
        await Expect(manage.RowByName(name).GetByText("Privat", new LocatorGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_WithRoom_PublishesToCatalog()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var name = TestDataFactory.UniqueName("Kost Publishable");
        var kostId = await CreatePrivateKostAsync(lease, name);
        await CreateRoomAsync(lease, kostId, TestDataFactory.UniqueName("Kamar"), 1250000m);

        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await manage.OpenAsync();
        await manage.ChangeStatusAsync(name, "Publik");

        await Expect(Page.GetByText("Status Berhasil Diperbarui", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(name);
        await Expect(catalog.KostCardByName(name)).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_UpdateDetails_ReflectsOnDetailPage()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var originalName = TestDataFactory.UniqueName("Kost Before Edit");
        var newName = TestDataFactory.UniqueName("Kost After Edit");
        var kostId = await CreatePublishedKostWithRoomAsync(
            lease, originalName, TestDataFactory.UniqueName("Kamar"), 1250000m);

        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await manage.OpenAsync();
        await manage.OpenEditAsync(originalName);

        var form = new KostFormPage(Page, Settings.BaseUrl);
        await form.FillAsync(newName, "Campur (Pria & Wanita)", "Updated description", "Jl. Updated No. 2",
            "08123456789");
        await form.SubmitEditAsync();

        await Expect(Page.GetByText("Perubahan Disimpan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var detail = new KostDetailPage(Page, Settings.BaseUrl);
        await detail.OpenAsync(kostId.ToString());
        await Expect(Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = newName })).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_DeleteKost_RemovesFromCatalog()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var name = TestDataFactory.UniqueName("Kost To Delete");
        await CreatePublishedKostWithRoomAsync(lease, name, TestDataFactory.UniqueName("Kamar"), 1250000m);

        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await manage.OpenAsync();
        await manage.DeleteAsync(name);

        await Expect(Page.GetByText("Kost Dihapus", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(manage.RowByName(name)).ToHaveCountAsync(0);

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(name);
        await Expect(catalog.EmptyState).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_RestoreDeletedKost_Reappears()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var name = TestDataFactory.UniqueName("Kost To Restore");
        await CreatePrivateKostAsync(lease, name);

        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await manage.OpenAsync();
        await manage.DeleteAsync(name);
        await Expect(manage.RowByName(name)).ToHaveCountAsync(0);

        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Urungkan" }).ClickAsync();

        await Expect(Page.GetByText("Kost Dipulihkan", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(manage.RowByName(name)).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_AsOtherOwner_HidesOwnedKost()
    {
        // Two distinct owners are required here, so use throwaway identities.
        await using var ownerA = await CreateLeaseAsync("KostOwner", "Owner A", true);
        var name = TestDataFactory.UniqueName("Kost Owner A");
        await CreatePrivateKostAsync(ownerA, name);

        await using var ownerB = await CreateLeaseAsync("KostOwner", "Owner B", true);
        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await manage.OpenAsync();
        await manage.SearchBox.FillAsync(name);

        await Expect(manage.RowByName(name)).ToHaveCountAsync(0);
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_InvalidImageType_ShowsError()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var form = new KostFormPage(Page, Settings.BaseUrl);

        await form.OpenCreateAsync();
        await form.UploadInvalidFileAsync(TestDataFactory.BadImagePath);

        await Expect(Page.GetByText("Format Tidak Didukung", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_EditAllFields_PersistsChanges()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Form Owner");
        var kostId = await CreatePrivateKostAsync(lease, TestDataFactory.UniqueName("Form Before"));

        var form = new KostFormPage(Page, Settings.BaseUrl);
        await form.OpenEditAsync(kostId);

        var name = TestDataFactory.UniqueName("Form After");
        await form.FillAllFieldsAsync(
            name,
            "Putri (Khusus Wanita)",
            "Updated description for E2E",
            "Jl. Updated No. 42, Salatiga",
            "https://maps.google.com/?q=-7.36,110.52",
            "-7.36",
            "110.52",
            "Updated Contact",
            "081234567890");
        await form.ToggleFacilityAsync("Wi-Fi");
        await form.ToggleFacilityAsync("Kulkas");
        await form.SubmitEditAsync();

        await Expect(Page.GetByText("Perubahan Disimpan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var detail = await lease.Api.GetKostDetailAsync(kostId);
        Assert.Multiple(() =>
        {
            Assert.That(detail.Name, Is.EqualTo(name));
            Assert.That(detail.Description, Is.EqualTo("Updated description for E2E"));
            Assert.That(detail.Type, Is.EqualTo("Female"));
            Assert.That(detail.Address, Is.EqualTo("Jl. Updated No. 42, Salatiga"));
            Assert.That(detail.Latitude, Is.EqualTo(-7.36).Within(0.0001));
            Assert.That(detail.Longitude, Is.EqualTo(110.52).Within(0.0001));
            Assert.That(detail.GmapsUrl, Does.Contain("maps.google.com"));
            Assert.That(detail.ContactName, Is.EqualTo("Updated Contact"));
            Assert.That(detail.ContactNumber, Is.EqualTo("6281234567890"));
            Assert.That(detail.FacilityIds, Does.Contain(3).And.Contain(11));
        });
    }

    [Test]
    [Category("Role:HumanResources")]
    public async Task KostManagement_AsHr_CreatesKostForOwner()
    {
        await using var lease = await CreateLeaseAsync("HumanResources", "HR Creator");
        var name = TestDataFactory.UniqueName("HR Created");
        var form = new KostFormPage(Page, Settings.BaseUrl);

        await form.OpenCreateAsync();
        await form.FillAsync(name, "Campur (Pria & Wanita)", "HR fixture", "Jl. HR No. 1", "08123456789");
        await form.UploadImageAsync(TestDataFactory.TestImagePath);
        await form.SubmitCreateAsync();

        await Expect(Page.GetByText("Kost Berhasil Didaftarkan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(E2ERegularExpressions.ManageKostsRoute());

        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await Expect(manage.RowByName(name)).ToBeVisibleAsync();

        // Capture the created id so the lease can clean up this UI-created kost.
        var kostId = await lease.Api.FindManagedKostIdAsync(name);
        Assert.That(kostId, Is.Not.Null, "created kost must be discoverable for cleanup");
        lease.TrackKost(kostId!.Value);
    }

    [Test]
    [Category("Role:Admin")]
    public async Task KostManagement_AssignOwner_UpdatesOwner()
    {
        await using var lease = await CreateLeaseAsync("Admin", "Admin Assigner");
        var name = TestDataFactory.UniqueName("Assign Owner");
        var kostId = await CreatePrivateKostAsync(lease, name);

        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await manage.OpenAsync();
        await manage.SearchAsync(name);
        await Expect(manage.RowByName(name)).ToBeVisibleAsync();

        // Combobox filters on "Full Name (email)", not on email alone.
        await manage.AssignOwnerAsync(name, "Kost Owner Demo");

        await Expect(Page.GetByText("Kepemilikan Ditautkan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var detail = await lease.Api.GetKostDetailAsync(kostId);
        Assert.That(detail.OwnerId, Is.Not.Null);
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_GalleryCoverAndRemove_Persists()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Gallery Owner");
        var kostId = await CreatePrivateKostAsync(lease, TestDataFactory.UniqueName("Gallery Kost"));

        var form = new KostFormPage(Page, Settings.BaseUrl);
        await form.OpenEditAsync(kostId);
        // The fixture already has one image; add one more to reach two.
        await form.UploadImagesAsync(TestDataFactory.TestImagePath);

        await form.SetCoverAsync(1);
        await Expect(Page.GetByText("Foto Utama Diperbarui", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        await form.SubmitEditAsync();
        await Expect(Page.GetByText("Perubahan Disimpan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var afterCover = await lease.Api.GetKostDetailAsync(kostId);
        Assert.That(afterCover.Images, Has.Count.EqualTo(2));
        Assert.That(afterCover.Images[0].Caption, Is.EqualTo("Foto Fasilitas Kost #2"));

        await form.OpenEditAsync(kostId);
        await form.RemovePhotoAsync(1);
        await form.SubmitEditAsync();
        await Expect(Page.GetByText("Perubahan Disimpan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var afterRemove = await lease.Api.GetKostDetailAsync(kostId);
        Assert.That(afterRemove.Images, Has.Count.EqualTo(1));
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_MissingFields_ShowsValidationError()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Validation Owner");
        var form = new KostFormPage(Page, Settings.BaseUrl);

        await form.OpenCreateAsync();
        await form.UploadImageAsync(TestDataFactory.TestImagePath);
        await form.SubmitCreateAsync();

        await Expect(Page.GetByText("Formulir Belum Lengkap", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
    }
}