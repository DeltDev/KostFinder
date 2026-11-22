using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class FacilityManagementTests : BaseTest
{
    [Test]
    [Category("Role:Admin")]
    public async Task FacilityManagement_AsAdmin_CreatesFacilityAvailableInFilter()
    {
        await using var lease = await CreateLeaseAsync("Admin", "Facility Admin");
        var name = TestDataFactory.UniqueName("E2E Facility");
        var page = new AdminFacilitiesPage(Page, Settings.BaseUrl);

        await page.OpenAsync();
        await page.CreateAsync(
            name,
            "Fasilitas Bersama (Shared) - Digunakan bersama");
        await Expect(Page.GetByText("Fasilitas Ditambahkan", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        await page.SearchAsync(name);
        await Expect(page.RowByName(name)).ToBeVisibleAsync();

        var id = await lease.Api.FindFacilityIdAsync(name);
        Assert.That(id, Is.Not.Null, "created facility must be discoverable for cleanup");
        lease.TrackFacility(id!.Value);

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.OpenFilterAsync();
        await Expect(Page.GetByText(name, new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:Admin")]
    public async Task FacilityManagement_AsAdmin_UpdatesFacility()
    {
        await using var lease = await CreateLeaseAsync("Admin", "Facility Editor");
        var original = TestDataFactory.UniqueName("Facility Before");
        var id = await lease.Api.CreateFacilityAsync(original, "Shared", "wifi");
        lease.TrackFacility(id);

        var renamed = TestDataFactory.UniqueName("Facility After");
        var page = new AdminFacilitiesPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(original);
        await Expect(page.RowByName(original)).ToBeVisibleAsync();

        await page.RenameAsync(original, renamed);
        await Expect(Page.GetByText("Fasilitas Diperbarui", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await page.SearchAsync(renamed);
        await Expect(page.RowByName(renamed)).ToBeVisibleAsync();
        Assert.That(await lease.Api.FindFacilityIdAsync(original), Is.Null);
    }

    [Test]
    [Category("Role:Admin")]
    public async Task FacilityManagement_AsAdmin_DeletesFacility()
    {
        await using var lease = await CreateLeaseAsync("Admin", "Facility Deleter");
        var name = TestDataFactory.UniqueName("Facility To Delete");
        var id = await lease.Api.CreateFacilityAsync(name, "Room", "wifi");
        lease.TrackFacility(id);

        var page = new AdminFacilitiesPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(name);
        await Expect(page.RowByName(name)).ToBeVisibleAsync();

        await page.DeleteAsync(name);
        await Expect(Page.GetByText("Fasilitas Dihapus", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(page.RowByName(name)).ToHaveCountAsync(0);
        Assert.That(await lease.Api.FindFacilityIdAsync(name), Is.Null);
    }

    [Test]
    [Category("Role:Admin")]
    public async Task FacilityManagement_DuplicateName_ShowsConflict()
    {
        await using var lease = await CreateLeaseAsync("Admin", "Facility Duplicate");
        var name = TestDataFactory.UniqueName("Duplicate Facility");
        var id = await lease.Api.CreateFacilityAsync(name, "Shared", "wifi");
        lease.TrackFacility(id);

        var page = new AdminFacilitiesPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(name);
        await Expect(page.RowByName(name)).ToBeVisibleAsync();

        await page.OpenCreateAsync();
        await page.FillCreateAsync(name, "Fasilitas Bersama (Shared) - Digunakan bersama");
        await page.SubmitCreateAsync();
        await Expect(Page.GetByText("Gagal Menambahkan Fasilitas", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Dialog, new PageGetByRoleOptions { Name = "Tambah Fasilitas Baru" }))
            .ToBeVisibleAsync();
        Assert.That(await lease.Api.FindFacilityIdAsync(name), Is.Not.Null,
            "the original facility must remain after a rejected duplicate");
    }

    [Test]
    [Category("Role:HumanResources")]
    public async Task FacilityManagement_AsHr_RedirectedFromAdminPortal()
    {
        await SeedAuthAsync(UserForRole("HumanResources"));
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/admin/facilities");
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex(@"/dashboard/?$"));
    }
}
