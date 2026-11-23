using System.Net;
using System.Text.RegularExpressions;
using KostFinder.E2ETests.Components;
using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Tests;

public class MyReviewsTests : BaseTest
{
    private async Task ExpectSubratingsAsync(int overall, int cleanliness, int safety)
    {
        await Expect(Page.GetByText(new Regex($@"Penilaian Keseluruhan:\s*{overall}/5")))
            .ToBeVisibleAsync();
        await Expect(Page.GetByText(new Regex($@"Kebersihan:\s*{cleanliness}/5")))
            .ToBeVisibleAsync();
        await Expect(Page.GetByText(new Regex($@"Keamanan:\s*{safety}/5")))
            .ToBeVisibleAsync();
    }

    [Test]
    public async Task MyReviews_AsGuest_RedirectsToLogin()
    {
        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await Expect(Page).ToHaveURLAsync(E2ERegularExpressions.LoginRedirectPrefix());

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/account/reviews");
        await Expect(Page).ToHaveURLAsync(E2ERegularExpressions.LoginRedirectPrefix());
    }

    [Test]
    [Category("Role:User")]
    public async Task MyReviews_AsUser_ShowsOwnReviewFields()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostName = TestDataFactory.UniqueName("Review Fields Kost");
        var kostId = await CreateDiscoveryKostAsync(adminLease, kostName);
        await using var userLease = await CreateLeaseAsync("User", "MyReviews User", true);
        var comment = TestDataFactory.UniqueName("Review fields");
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(kostId, comment));

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();

        await Expect(page.Heading).ToBeVisibleAsync();
        await Expect(Page.GetByText("Ulasan yang pernah Anda tulis untuk kost.")).ToBeVisibleAsync();
        await Expect(Page.GetByText("1 ulasan", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(page.CardByComment(comment)).ToBeVisibleAsync();
        await Expect(page.KostLink(kostName)).ToBeVisibleAsync();
        await ExpectSubratingsAsync(5, 4, 3);
        await Expect(Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Edit Ulasan" }))
            .ToBeVisibleAsync();
        await Expect(Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Hapus Ulasan" }))
            .ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:User")]
    public async Task MyReviews_AsUser_SearchNarrowsResults()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Search Kost"));
        await using var userLease = await CreateLeaseAsync("User", "MyReviews User", true);
        var target = TestDataFactory.UniqueName("Target review");
        var other = TestDataFactory.UniqueName("Other review");
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(kostId, target));
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(kostId, other));

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(target);
        await Expect(page.CardByComment(target)).ToBeVisibleAsync();
        await Expect(page.CardByComment(other)).ToHaveCountAsync(0);

        await page.ClearSearchAsync();
        await Expect(page.CardByComment(other)).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:User")]
    public async Task MyReviews_AsUser_RatingFilterNarrowsResults()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Rating Kost"));
        await using var userLease = await CreateLeaseAsync("User", "MyReviews User", true);
        var high = TestDataFactory.UniqueName("Five star");
        var low = TestDataFactory.UniqueName("Three star");
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(kostId, high));
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(kostId, low, 3));

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.FilterRatingAsync("5 Bintang");
        await Expect(page.CardByComment(high)).ToBeVisibleAsync();
        await Expect(page.CardByComment(low)).ToHaveCountAsync(0);

        var apiReviews = await userLease.Api.GetMyReviewsAsync(rating: 5);
        Assert.Multiple(() =>
        {
            Assert.That(apiReviews.Any(review => review.Comment == high), Is.True);
            Assert.That(apiReviews.Any(review => review.Comment == low), Is.False);
        });
    }

    [Test]
    [Category("Role:User")]
    public async Task MyReviews_NoMatch_ShowsResetFilterState()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Reset Kost"));
        await using var userLease = await CreateLeaseAsync("User", "MyReviews User", true);
        var comment = TestDataFactory.UniqueName("Reset review");
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(kostId, comment));

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(TestDataFactory.UniqueName("NoSuchReview"));
        await Expect(Page.GetByText("Ulasan tidak ditemukan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        await Expect(Page.GetByText("Tidak ada ulasan yang sesuai dengan kriteria pencarian Anda.")).ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Reset Filter" }).ClickAsync();
        await Expect(page.CardByComment(comment)).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:User")]
    public async Task MyReviews_AsNewUser_ShowsEmptyState()
    {
        await using var userLease = await CreateLeaseAsync("User", "MyReviews New User", true);
        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();

        await Expect(Page.GetByText("Belum ada ulasan", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(
                Page.GetByText(
                    "Ulasan yang Anda tulis akan muncul di sini setelah Anda menginap dan memberikan penilaian."))
            .ToBeVisibleAsync();
        await Page.GetByText("Jelajahi Kost", new PageGetByTextOptions { Exact = true }).ClickAsync();
        await Expect(Page).ToHaveURLAsync(E2ERegularExpressions.KostsRoute());
    }

    [Test]
    [Category("Role:User")]
    public async Task MyReviews_AsAuthor_EditsAllFormInputs()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Edit Inputs Kost"));
        await using var userLease = await CreateLeaseAsync("User", "MyReviews Editor", true);
        var original = TestDataFactory.UniqueName("Original input review");
        var photo = await userLease.Api.UploadImageAsync("reviews", TestDataFactory.TestImagePath);
        var reviewId = await userLease.Api.CreateReviewAsync(
            kostId,
            original,
            images:
            [
                new KostImagePayload(photo.Url, photo.ThumbnailUrl, "Foto awal", 0)
            ]);
        userLease.TrackReview(reviewId);

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(original);
        await page.EditAsync();

        var form = new ReviewForm(Page);
        var edited = TestDataFactory.UniqueName("Edited input review");
        await form.SetRatingAsync("Beri rating", 4);
        await form.SetRatingAsync("Kebersihan", 3);
        await form.SetRatingAsync("Keamanan", 2);
        await form.FillCommentAsync(edited);
        await form.RemovePhotoAsync(1);
        await form.UploadPhotosAsync(TestDataFactory.TestImagePath);
        await form.SetCaptionAsync(0, "Foto edit");
        await form.SubmitEditAsync();

        await Expect(Page.GetByText("Ulasan Diperbarui", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await page.SearchAsync(edited);
        await Expect(page.CardByComment(edited)).ToBeVisibleAsync();
        await ExpectSubratingsAsync(4, 3, 2);

        var saved = await userLease.Api.GetMyReviewsAsync(edited);
        Assert.That(saved, Has.Count.EqualTo(1));
        Assert.Multiple(() =>
        {
            Assert.That(saved[0].Rating, Is.EqualTo(4));
            Assert.That(saved[0].CleanlinessRating, Is.EqualTo(3));
            Assert.That(saved[0].SafetyRating, Is.EqualTo(2));
            Assert.That(saved[0].Comment, Is.EqualTo(edited));
            Assert.That(saved[0].Images, Has.Count.EqualTo(1));
            Assert.That(saved[0].Images[0].Caption, Is.EqualTo("Foto edit"));
        });
    }

    [Test]
    [Category("Role:User")]
    public async Task MyReviews_AsAuthor_DeletesReviewFromCard()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Delete Kost"));
        await using var userLease = await CreateLeaseAsync("User", "MyReviews Deleter", true);
        var comment = TestDataFactory.UniqueName("Delete review");
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(kostId, comment));

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(comment);
        await Expect(page.CardByComment(comment)).ToBeVisibleAsync();

        await page.DeleteAsync();
        await Expect(Page.GetByText("Ulasan Dihapus", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        await Expect(page.CardByComment(comment)).ToHaveCountAsync(0);
        Assert.That(await userLease.Api.GetMyReviewsAsync(comment), Is.Empty);
    }

    [Test]
    [Category("Role:User")]
    public async Task MyReviews_AsAuthor_ViewsPhotoInLightbox()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Photo Kost"));
        await using var userLease = await CreateLeaseAsync("User", "MyReviews Photographer", true);
        var comment = TestDataFactory.UniqueName("Photo review");
        var photo = await userLease.Api.UploadImageAsync("reviews", TestDataFactory.TestImagePath);
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(
            kostId,
            comment,
            images: [new KostImagePayload(photo.Url, photo.ThumbnailUrl, "Foto my reviews", 0)]));

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        // The throwaway author has exactly one review; searching here would add
        // a 300 ms debounce and a list re-render that can swallow the photo click.
        await Expect(page.CardByComment(comment)).ToBeVisibleAsync();
        await page.OpenFirstPhotoAsync();

        var dialog = Page.GetByRole(AriaRole.Dialog).Filter(new LocatorFilterOptions
        {
            Has = Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tutup galeri" })
        });
        await Expect(dialog).ToBeVisibleAsync();
        await Expect(dialog.GetByRole(AriaRole.Img, new LocatorGetByRoleOptions { Name = "Foto my reviews" }))
            .ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:User")]
    public async Task MyReviews_AsUser_KostLinkOpensDetail()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostName = TestDataFactory.UniqueName("Link Kost");
        var kostId = await CreateDiscoveryKostAsync(adminLease, kostName);
        await using var userLease = await CreateLeaseAsync("User", "MyReviews Link User", true);
        var comment = TestDataFactory.UniqueName("Link review");
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(kostId, comment));

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(comment);
        await page.KostLink(kostName).ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex($"/kosts/{kostId}/?$"));
    }

    [Test]
    [Category("Role:Admin")]
    public async Task MyReviews_AsAdmin_ShowsOnlyOwnReviews()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin Viewer");
        await using var userLease = await CreateLeaseAsync("User", "MyReviews Author", true, false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Admin Scope Kost"));
        var other = TestDataFactory.UniqueName("Other author review");
        var own = TestDataFactory.UniqueName("Admin own review");
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(kostId, other));
        adminLease.TrackReview(await adminLease.Api.CreateReviewAsync(kostId, own));

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await Expect(page.CardByComment(own)).ToBeVisibleAsync();
        await Expect(page.CardByComment(other)).ToHaveCountAsync(0);
        Assert.That((await adminLease.Api.GetMyReviewsAsync()).Select(review => review.Comment),
            Does.Not.Contain(other));
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task MyReviews_AsOwner_ViewOnlyWithEmptyState()
    {
        await SeedAuthAsync(UserForRole("KostOwner"));
        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await Expect(Page.GetByText("Belum ada ulasan", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:User")]
    public async Task MyReviews_AsUser_CreatesReviewWithAllInputs()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("User Create Kost"));
        await using var userLease = await CreateLeaseAsync("User", "MyReviews Creator", true);
        var comment = TestDataFactory.UniqueName("User create review");

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        var form = new ReviewForm(Page);
        await form.OpenCreateAsync();
        await form.SetRatingAsync("Beri rating", 5);
        await form.SetRatingAsync("Kebersihan", 4);
        await form.SetRatingAsync("Keamanan", 3);
        await form.FillCommentAsync(comment);
        await form.UploadPhotosAsync(TestDataFactory.TestImagePath);
        await form.SetCaptionAsync(0, "Foto create user");
        await form.SubmitCreateAsync();
        await Expect(Page.GetByText("Ulasan Berhasil Dikirim", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var saved = await userLease.Api.GetMyReviewsAsync(comment);
        Assert.That(saved, Has.Count.EqualTo(1));
        userLease.TrackReview(saved[0].Id);

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(comment);
        await Expect(page.CardByComment(comment)).ToBeVisibleAsync();
        await ExpectSubratingsAsync(5, 4, 3);
    }

    [Test]
    [Category("Role:HumanResources")]
    public async Task MyReviews_AsHr_CreatesReviewWithAllInputs()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("HR Create Kost"));
        await using var hrLease = await CreateLeaseAsync("HumanResources", "MyReviews HR Creator");
        var comment = TestDataFactory.UniqueName("HR create review");

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        var form = new ReviewForm(Page);
        await form.OpenCreateAsync();
        await form.SetRatingAsync("Beri rating", 5);
        await form.SetRatingAsync("Kebersihan", 4);
        await form.SetRatingAsync("Keamanan", 3);
        await form.FillCommentAsync(comment);
        await form.UploadPhotosAsync(TestDataFactory.TestImagePath);
        await form.SetCaptionAsync(0, "Foto create HR");
        await form.SubmitCreateAsync();
        await Expect(Page.GetByText("Ulasan Berhasil Dikirim", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var saved = await hrLease.Api.GetMyReviewsAsync(comment);
        Assert.That(saved, Has.Count.EqualTo(1));
        hrLease.TrackReview(saved[0].Id);

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(comment);
        await Expect(page.CardByComment(comment)).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:Admin")]
    public async Task MyReviews_AsAdmin_CreatesReviewWithAllInputs()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin Creator");
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Admin Create Kost"));
        var comment = TestDataFactory.UniqueName("Admin create review");

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        var form = new ReviewForm(Page);
        await form.OpenCreateAsync();
        await form.SetRatingAsync("Beri rating", 5);
        await form.SetRatingAsync("Kebersihan", 4);
        await form.SetRatingAsync("Keamanan", 3);
        await form.FillCommentAsync(comment);
        await form.UploadPhotosAsync(TestDataFactory.TestImagePath);
        await form.SetCaptionAsync(0, "Foto create admin");
        await form.SubmitCreateAsync();
        await Expect(Page.GetByText("Ulasan Berhasil Dikirim", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var saved = await adminLease.Api.GetMyReviewsAsync(comment);
        Assert.That(saved, Has.Count.EqualTo(1));
        adminLease.TrackReview(saved[0].Id);

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await page.SearchAsync(comment);
        await Expect(page.CardByComment(comment)).ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task MyReviews_AsOwner_WriteCtaUnavailableAndApiForbidden()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "MyReviews Admin", false, false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Owner No Write Kost"));
        await using var ownerLease = await CreateLeaseAsync("KostOwner", "MyReviews Owner");

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        await Expect(Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tulis Ulasan" }))
            .ToHaveCountAsync(0);

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await Expect(Page.GetByText("Belum ada ulasan", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();
        Assert.That(await ownerLease.Api.GetCreateReviewStatusAsync(kostId, TestDataFactory.UniqueName("Owner write")),
            Is.EqualTo(HttpStatusCode.Forbidden));
    }

    [Test]
    [Category("Role:HumanResources")]
    public async Task MyReviews_AsHr_ShowsOnlyOwnReviews()
    {
        await using var hrLease = await CreateLeaseAsync("HumanResources", "MyReviews HR Viewer");
        await using var userLease = await CreateLeaseAsync("User", "MyReviews Other Author", true, false);
        var kostId = await CreateDiscoveryKostAsync(hrLease, TestDataFactory.UniqueName("HR Scope Kost"));
        var other = TestDataFactory.UniqueName("Other author HR review");
        var own = TestDataFactory.UniqueName("HR own review");
        userLease.TrackReview(await userLease.Api.CreateReviewAsync(kostId, other));
        hrLease.TrackReview(await hrLease.Api.CreateReviewAsync(kostId, own));

        var page = new MyReviewsPage(Page, Settings.BaseUrl);
        await page.OpenAsync();
        await Expect(page.CardByComment(own)).ToBeVisibleAsync();
        await Expect(page.CardByComment(other)).ToHaveCountAsync(0);
        Assert.That((await hrLease.Api.GetMyReviewsAsync()).Select(review => review.Comment), Does.Not.Contain(other));
    }
}