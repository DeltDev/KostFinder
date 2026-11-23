using System.Text.RegularExpressions;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Tests;

public class OfficeManagementTests : BaseTest
{
    [Test]
    [Category("Role:Admin")]
    public async Task OfficeManagement_AsAdmin_CreatesOfficeAvailableInExplorer()
    {
        await using var lease = await CreateLeaseAsync("Admin", "Office Admin");
        var name = TestDataFactory.UniqueName("E2E Office");
        var page = new AdminOfficesPage(Page, Settings.BaseUrl);

        await page.OpenAsync();
        await page.CreateAsync(
            name,
            "Yogyakarta",
            "Jl. E2E Kaliurang KM 7, Sleman",
            "-7.752411",
            "110.391285",
            "https://www.google.com/maps/@-7.752411,110.391285,17z");
        await Expect(Page.GetByText("Cabang Ditambahkan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        await page.SearchAsync(name);
        await Expect(page.CardByName(name)).ToBeVisibleAsync();

        var office = await lease.Api.FindOfficeAsync(name);
        Assert.That(office, Is.Not.Null, "created office must be discoverable for cleanup");
        lease.TrackOffice(office!.Id);
        Assert.Multiple(() =>
        {
            Assert.That(office.City, Is.EqualTo("Yogyakarta"));
            Assert.That(office.Address, Is.EqualTo("Jl. E2E Kaliurang KM 7, Sleman"));
            Assert.That(office.Latitude, Is.EqualTo(-7.752411).Within(0.000001));
            Assert.That(office.Longitude, Is.EqualTo(110.391285).Within(0.000001));
            Assert.That(office.IsActive, Is.True);
        });

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SelectOfficeAsync(name);
        await Expect(Page).ToHaveURLAsync(new Regex($"officeId={office.Id}"));
    }

    [Test]
    [Category("Role:Admin")]
    public async Task OfficeManagement_AsAdmin_UpdatesOfficeStatus()
    {
        await using var lease = await CreateLeaseAsync("Admin", "Office Editor");
        var name = TestDataFactory.UniqueName("Office Status");
        var id = await lease.Api.CreateOfficeAsync(
            name, "Salatiga", "Jl. E2E Status No. 2", -7.36, 110.51);
        lease.TrackOffice(id);

        var page = new AdminOfficesPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(name);
        await Expect(page.CardByName(name)).ToBeVisibleAsync();

        await page.SetStatusAsync(name, "Nonaktif");
        await Expect(Page.GetByText("Cabang Diperbarui", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        Assert.Multiple(async () =>
        {
            Assert.That((await lease.Api.FindOfficeAsync(name))!.IsActive, Is.False);
            Assert.That(await lease.Api.GetPublicOfficeNamesAsync(), Does.Not.Contain(name));
        });
    }

    [Test]
    [Category("Role:Admin")]
    public async Task OfficeManagement_AsAdmin_DeletesAndRestoresOffice()
    {
        await using var lease = await CreateLeaseAsync("Admin", "Office Deleter");
        var name = TestDataFactory.UniqueName("Office Delete");
        var id = await lease.Api.CreateOfficeAsync(
            name, "Semarang", "Jl. E2E Delete No. 3", -6.98, 110.42);
        lease.TrackOffice(id);

        var page = new AdminOfficesPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(name);
        await Expect(page.CardByName(name)).ToBeVisibleAsync();

        await page.DeleteAsync(name);
        await Expect(Page.GetByText("Cabang Dihapus", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(page.CardByName(name)).ToHaveCountAsync(0);

        await page.UndoDeleteAsync();
        await Expect(Page.GetByText("Cabang Dipulihkan", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await page.SearchAsync(name);
        await Expect(page.CardByName(name)).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:HumanResources")]
    public async Task OfficeManagement_AsHr_RedirectedFromAdminPortal()
    {
        await SeedAuthAsync(UserForRole("HumanResources"));
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/admin/office");
        await Expect(Page).ToHaveURLAsync(E2ERegularExpressions.DashboardRoute());
    }
}