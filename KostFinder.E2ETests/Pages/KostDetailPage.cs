using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class KostDetailPage(IPage page, string baseUrl)
{
    public ILocator NotFound => page.GetByText("Kost Tidak Ditemukan");

    public ILocator WhatsAppLink => page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Hubungi via WhatsApp" });

    public ILocator Overview => page.GetByText("Tentang Kost Ini");

    public ILocator RoomsSection => page.GetByText("Pilihan Kamar");

    public Task OpenAsync(string kostId) =>
        page.GotoAsync(baseUrl.TrimEnd('/') + "/kosts/" + kostId);
}
