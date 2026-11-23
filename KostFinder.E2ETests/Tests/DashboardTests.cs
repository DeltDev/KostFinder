using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;

namespace KostFinder.E2ETests.Tests;

public class DashboardTests : BaseTest
{
    [Test]
    [Category("Role:Admin")]
    public async Task Dashboard_AsAdmin_ShowsAdminMetrics()
    {
        await SeedAuthAsync(UserForRole("Admin"));
        var dashboard = new DashboardPage(Page, Settings.BaseUrl);
        await dashboard.OpenAsync();

        await Expect(dashboard.RoleBadge("Administrator")).ToBeVisibleAsync();
        await Expect(dashboard.SectionTitle("Aksi Cepat")).ToBeVisibleAsync();
        await Expect(dashboard.Kpi("Total Pengguna")).ToBeVisibleAsync();
        await Expect(dashboard.Kpi("Total Kost")).ToBeVisibleAsync();
        await Expect(dashboard.Kpi("Kantor Aktif")).ToBeVisibleAsync();

        await Expect(dashboard.QuickAction("Pengguna & Role")).ToBeVisibleAsync();
        await Expect(dashboard.QuickAction("Master Fasilitas")).ToBeVisibleAsync();
        await Expect(dashboard.QuickAction("Kantor FMLX")).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:HumanResources")]
    public async Task Dashboard_AsHr_ShowsHrMetrics()
    {
        await SeedAuthAsync(UserForRole("HumanResources"));
        var dashboard = new DashboardPage(Page, Settings.BaseUrl);
        await dashboard.OpenAsync();

        await Expect(dashboard.RoleBadge("HR Onboarding")).ToBeVisibleAsync();
        await Expect(dashboard.SectionTitle("Rekomendasi Onboarding")).ToBeVisibleAsync();
        await Expect(dashboard.Kpi("Total Kost")).ToBeVisibleAsync();
        await Expect(dashboard.Kpi("Belum Ada Owner")).ToBeVisibleAsync();
        await Expect(dashboard.Kpi("Kamar Tersedia")).ToBeVisibleAsync();
        await Expect(dashboard.QuickAction("Rekomendasi HR")).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task Dashboard_AsOwner_ShowsOwnerMetrics()
    {
        await SeedAuthAsync(UserForRole("KostOwner"));
        var dashboard = new DashboardPage(Page, Settings.BaseUrl);
        await dashboard.OpenAsync();

        await Expect(dashboard.RoleBadge("Kost Owner")).ToBeVisibleAsync();
        await Expect(dashboard.SectionTitle("Kost Saya")).ToBeVisibleAsync();
        await Expect(dashboard.Kpi("Total Kost")).ToBeVisibleAsync();
        await Expect(dashboard.Kpi("Kamar Tersedia")).ToBeVisibleAsync();
        await Expect(dashboard.Kpi("Tingkat Hunian")).ToBeVisibleAsync();
        await Expect(dashboard.Kpi("Rating Rata-rata")).ToBeVisibleAsync();
        await Expect(dashboard.QuickAction("Tambah Kost")).ToBeVisibleAsync();
    }
}
