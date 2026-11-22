using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace KostFinder.E2ETests.Tests;

public class ReviewModerationTests : BaseTest
{
    [Test]
    public async Task ReviewModeration_AsHr_DeletesReview()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "Moderation Admin", seedBrowserAuth: false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Moderation Kost"));
        var comment = TestDataFactory.UniqueName("Review to delete");
        var reviewId = await adminLease.Api.CreateReviewAsync(kostId, comment);
        adminLease.TrackReview(reviewId);

        await SeedAuthAsync(UserForRole("HumanResources"));
        var page = new ManageReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(comment);
        await Expect(page.RowByComment(comment)).ToBeVisibleAsync();

        await page.DeleteAsync(comment);

        await Expect(Page.GetByText("Ulasan Dihapus", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(page.RowByComment(comment)).ToHaveCountAsync(0);
        Assert.That(await adminLease.Api.GetReviewsForKostAsync(kostId, comment), Is.Empty);
    }

    [Test]
    public async Task ReviewModeration_AsOwner_CannotDeleteReview()
    {
        await using var ownerLease = await CreateLeaseAsync("KostOwner", "Review Owner", seedBrowserAuth: false);
        var kostId = await CreateDiscoveryKostAsync(ownerLease, TestDataFactory.UniqueName("Owner Moderation Kost"));
        using var adminApi = await CreateAdminApiAsync();
        var comment = TestDataFactory.UniqueName("Owner review");
        var reviewId = await adminApi.CreateReviewAsync(kostId, comment);

        try
        {
            await SeedAuthAsync(UserForRole("KostOwner"));
            var page = new ManageReviewsPage(Page, Settings.BaseUrl);
            await page.OpenAsync();
            await page.SearchAsync(comment);
            await Expect(page.RowByComment(comment)).ToBeVisibleAsync();

            await page.RowByComment(comment).GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Menu Aksi" }).ClickAsync();

            await Expect(Page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = "Hapus Ulasan" })).ToHaveCountAsync(0);
        }
        finally
        {
            await adminApi.DeleteReviewAsync(reviewId);
        }
    }

    [Test]
    public async Task ReviewModeration_AsAdmin_FiltersByRating()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "Filter Admin", seedBrowserAuth: false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Filter Kost"));
        var comment = TestDataFactory.UniqueName("Five star review");
        var reviewId = await adminLease.Api.CreateReviewAsync(kostId, comment, rating: 5);
        adminLease.TrackReview(reviewId);

        await SeedAuthAsync(UserForRole("Admin"));
        var page = new ManageReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(comment);
        await Expect(page.RowByComment(comment)).ToBeVisibleAsync();

        await page.FilterRatingAsync("Bintang 5");

        await Expect(page.RowByComment(comment)).ToBeVisibleAsync();
    }
}
