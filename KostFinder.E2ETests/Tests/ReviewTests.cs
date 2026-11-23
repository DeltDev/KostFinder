using System.Text.RegularExpressions;
using KostFinder.E2ETests.Components;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Tests;

public class ReviewTests : BaseTest
{
    [Test]
    public async Task Review_AsUser_CreatesReviewOnPublicKost()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "Review Admin", seedBrowserAuth: false);
        var kostName = TestDataFactory.UniqueName("Review Kost");
        var kostId = await CreateDiscoveryKostAsync(adminLease, kostName);
        await using var userLease = await CreateLeaseAsync("User", "Review User");

        var comment = TestDataFactory.UniqueName("Review comment");
        var form = new ReviewForm(Page);
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        await form.OpenCreateAsync();

        await form.SetRatingAsync("Beri rating", 5);
        await form.SetRatingAsync("Kebersihan", 4);
        await form.SetRatingAsync("Keamanan", 3);
        await form.FillCommentAsync(comment);
        await form.UploadPhotosAsync(TestDataFactory.TestImagePath);
        await form.SetCaptionAsync(0, "Foto depan kost");
        await form.SubmitCreateAsync();

        await Expect(Page.GetByText("Ulasan Berhasil Dikirim", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        await Expect(Page.GetByText(comment, new PageGetByTextOptions { Exact = false })).ToBeVisibleAsync();

        var reviews = await userLease.Api.GetReviewsForKostAsync(kostId, comment);
        Assert.That(reviews, Has.Count.EqualTo(1));
        Assert.Multiple(() =>
        {
            Assert.That(reviews[0].Rating, Is.EqualTo(5));
            Assert.That(reviews[0].CleanlinessRating, Is.EqualTo(4));
            Assert.That(reviews[0].SafetyRating, Is.EqualTo(3));
            Assert.That(reviews[0].Comment, Is.EqualTo(comment));
            Assert.That(reviews[0].Images, Has.Count.EqualTo(1));
            Assert.That(reviews[0].Images[0].Caption, Is.EqualTo("Foto depan kost"));
        });

        userLease.TrackReview(reviews[0].Id);
    }

    [Test]
    public async Task Review_AsAuthor_EditsAllFieldsAndPhotos()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "Edit Admin", seedBrowserAuth: false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Edit Review Kost"));
        await using var userLease = await CreateLeaseAsync("User", "Edit Reviewer");

        var originalComment = TestDataFactory.UniqueName("Original review");
        await CreateReviewFixtureAsync(userLease, kostId, originalComment, true);

        var form = new ReviewForm(Page);
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        await Expect(Page.GetByText(originalComment, new PageGetByTextOptions { Exact = false })).ToBeVisibleAsync();
        await form.OpenEditAsync();

        var editedComment = TestDataFactory.UniqueName("Edited review");
        await form.SetRatingAsync("Beri rating", 4);
        await form.SetRatingAsync("Kebersihan", 3);
        await form.SetRatingAsync("Keamanan", 2);
        await form.FillCommentAsync(editedComment);
        await form.RemovePhotoAsync(1);
        await form.UploadPhotosAsync(TestDataFactory.TestImagePath);
        await form.SetCaptionAsync(0, "Foto baru");
        await form.SubmitEditAsync();

        await Expect(Page.GetByText("Ulasan Diperbarui", new PageGetByTextOptions { Exact = true })).ToBeVisibleAsync();

        var reviews = await userLease.Api.GetReviewsForKostAsync(kostId, editedComment);
        Assert.That(reviews, Has.Count.EqualTo(1));
        Assert.Multiple(() =>
        {
            Assert.That(reviews[0].Rating, Is.EqualTo(4));
            Assert.That(reviews[0].CleanlinessRating, Is.EqualTo(3));
            Assert.That(reviews[0].SafetyRating, Is.EqualTo(2));
            Assert.That(reviews[0].Comment, Is.EqualTo(editedComment));
            Assert.That(reviews[0].Images, Has.Count.EqualTo(1));
            Assert.That(reviews[0].Images[0].Caption, Is.EqualTo("Foto baru"));
        });
    }

    [Test]
    public async Task Review_AsGuest_WriteCtaRedirectsToLogin()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "Guest CTA Admin", seedBrowserAuth: false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Guest CTA Kost"));

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tulis Ulasan" }).ClickAsync();

        // The CTA now remembers the detail page as a relative redirect target
        // (getLoginRedirectTarget). TanStack Router may percent-encode the slashes.
        await Expect(Page).ToHaveURLAsync(new Regex(
            @"/auth/login\?redirect=(?:%2[Ff]|/)kosts(?:%2[Ff]|/)" + kostId));
    }

    [Test]
    public async Task Review_AsOwner_WriteActionUnavailable()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "Owner CTA Admin", seedBrowserAuth: false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Owner CTA Kost"));
        await SeedAuthAsync(UserForRole("KostOwner"));

        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);

        await Expect(Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tulis Ulasan" }))
            .ToHaveCountAsync(0);
    }

    [Test]
    public async Task Review_AsAuthor_ViewsAttachedPhotosInLightbox()
    {
        await using var adminLease = await CreateLeaseAsync("Admin", "Photo Viewer Admin", seedBrowserAuth: false);
        var kostId = await CreateDiscoveryKostAsync(adminLease, TestDataFactory.UniqueName("Photo Viewer Kost"));
        await using var userLease = await CreateLeaseAsync("User", "Photo Viewer");

        var comment = TestDataFactory.UniqueName("Photo review");
        var form = new ReviewForm(Page);
        await Page.GotoAsync(Settings.BaseUrl.TrimEnd('/') + "/kosts/" + kostId);
        await form.OpenCreateAsync();
        await form.FillCommentAsync(comment);
        await form.UploadPhotosAsync(TestDataFactory.TestImagePath, TestDataFactory.TestImagePath);
        await form.SetCaptionAsync(0, "Foto satu");
        await form.SetCaptionAsync(1, "Foto dua");
        await form.SubmitCreateAsync();
        await Expect(Page.GetByText("Ulasan Berhasil Dikirim", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        await Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Perbesar foto ulasan 1" })
            .ClickAsync();
        var dialog = Page.GetByRole(AriaRole.Dialog).Filter(new LocatorFilterOptions
        {
            Has = Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Tutup galeri" })
        });
        await Expect(dialog).ToBeVisibleAsync();
        // Photo order is not guaranteed; assert both captions are present in the gallery.
        await Expect(dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Foto satu" }).First)
            .ToBeVisibleAsync();
        await Expect(dialog.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Foto dua" }).First)
            .ToBeVisibleAsync();
    }
}