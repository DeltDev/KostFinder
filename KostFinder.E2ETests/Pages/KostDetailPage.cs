using Microsoft.Playwright;

namespace KostFinder.E2ETests.Pages;

public sealed class KostDetailPage(IPage page, string baseUrl)
{
    private readonly IPage _page = page;
    private readonly string _baseUrl = baseUrl;

    public ILocator NotFound => _page.GetByText("Kost Tidak Ditemukan");

    public ILocator WhatsAppLink => _page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = "Hubungi via WhatsApp" });

    public ILocator Overview => _page.GetByText("Tentang Kost Ini");

    public ILocator RoomsSection => _page.GetByText("Pilihan Kamar");

    public Task OpenAsync(string kostId) =>
        _page.GotoAsync(_baseUrl.TrimEnd('/') + "/kosts/" + kostId);
}
