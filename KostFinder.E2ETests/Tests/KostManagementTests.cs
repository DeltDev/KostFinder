using System.Text.RegularExpressions;
using KostFinder.E2ETests.Models;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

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
        await Expect(Page.GetByText("Foto Berhasil Diunggah", new() { Exact = true })).ToBeVisibleAsync();
        await form.SubmitCreateAsync();

        await Expect(Page.GetByText("Kost Berhasil Didaftarkan", new() { Exact = true })).ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(new Regex(@"/manage/kosts/?$"));

        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await Expect(manage.RowByName(name)).ToBeVisibleAsync();
        await Expect(manage.RowByName(name).GetByText("Privat", new() { Exact = true })).ToBeVisibleAsync();

        var id = await lease.Api.FindManagedKostIdAsync(name);
        Assert.That(id, Is.Not.Null, "created kost should be queryable via manage endpoint");
        if (id.HasValue)
        {
            lease.TrackKost(id.Value);
        }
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

        await Expect(Page.GetByText("Gagal Mengubah Status", new() { Exact = true })).ToBeVisibleAsync();

        // The dialog stays open on failure and its modal hides the table from ARIA lookups.
        await Page.GetByRole(AriaRole.Alertdialog).GetByRole(AriaRole.Button, new() { Name = "Batal" }).ClickAsync();
        await Expect(manage.RowByName(name).GetByText("Privat", new() { Exact = true })).ToBeVisibleAsync();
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

        await Expect(Page.GetByText("Status Berhasil Diperbarui", new() { Exact = true })).ToBeVisibleAsync();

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
        await form.FillAsync(newName, "Campur (Pria & Wanita)", "Updated description", "Jl. Updated No. 2", "08123456789");
        await form.SubmitEditAsync();

        await Expect(Page.GetByText("Perubahan Disimpan", new() { Exact = true })).ToBeVisibleAsync();

        var detail = new KostDetailPage(Page, Settings.BaseUrl);
        await detail.OpenAsync(kostId.ToString());
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = newName })).ToBeVisibleAsync();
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

        await Expect(Page.GetByText("Kost Dihapus", new() { Exact = true })).ToBeVisibleAsync();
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

        await Page.GetByRole(AriaRole.Button, new() { Name = "Urungkan" }).ClickAsync();

        await Expect(Page.GetByText("Kost Dipulihkan", new() { Exact = true })).ToBeVisibleAsync();
        await Expect(manage.RowByName(name)).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task KostManagement_AsOtherOwner_HidesOwnedKost()
    {
        // Two distinct owners are required here, so use throwaway identities.
        await using var ownerA = await CreateLeaseAsync("KostOwner", "Owner A", throwaway: true);
        var name = TestDataFactory.UniqueName("Kost Owner A");
        await CreatePrivateKostAsync(ownerA, name);

        await using var ownerB = await CreateLeaseAsync("KostOwner", "Owner B", throwaway: true);
        var manage = new ManageKostsPage(Page, Settings.BaseUrl);
        await manage.OpenAsync();
        await manage.SearchBox.FillAsync(name);

        await Expect(manage.RowByName(name)).ToHaveCountAsync(0);
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task ImageUpload_InvalidType_ShowsError()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var form = new KostFormPage(Page, Settings.BaseUrl);

        await form.OpenCreateAsync();
        await form.UploadImageAsync(TestDataFactory.BadImagePath);

        await Expect(Page.GetByText("Format Tidak Didukung", new() { Exact = true })).ToBeVisibleAsync();
    }
}
