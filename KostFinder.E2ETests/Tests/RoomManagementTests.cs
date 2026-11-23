using KostFinder.E2ETests.Pages;
using KostFinder.E2ETests.Setup;
using KostFinder.E2ETests.Utilities;
using Microsoft.Playwright;

namespace KostFinder.E2ETests.Tests;

public class RoomManagementTests : BaseTest
{
    [Test]
    [Category("Role:KostOwner")]
    public async Task RoomManagement_CreateRoom_SyncsBasePrice()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var kostName = TestDataFactory.UniqueName("Kost Rooms");
        var roomName = TestDataFactory.UniqueName("Kamar");
        var kostId = await CreatePrivateKostAsync(lease, kostName);

        var rooms = new ManageRoomsPage(Page, Settings.BaseUrl);
        await rooms.OpenAsync(kostId);
        await rooms.AddRoomButton.ClickAsync();

        var form = new RoomFormPage(Page, Settings.BaseUrl);
        await form.FillAsync(roomName, "1250000", "2");
        await form.UploadImageAsync(TestDataFactory.TestImagePath);
        await form.SubmitCreateAsync();

        await Expect(Page.GetByText("Tipe Kamar Ditambahkan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        await Expect(rooms.RoomRowByName(roomName)).ToBeVisibleAsync();

        var state = await lease.Api.GetKostStateAsync(kostId);
        Assert.That(state.BasePriceMonthly, Is.EqualTo(1250000m));
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task RoomManagement_DuplicateName_ShowsConflict()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var kostName = TestDataFactory.UniqueName("Kost Duplicate");
        var roomName = TestDataFactory.UniqueName("Kamar Duplicate");
        var kostId = await CreatePrivateKostAsync(lease, kostName);
        await CreateRoomAsync(lease, kostId, roomName, 1000000m);

        var form = new RoomFormPage(Page, Settings.BaseUrl);
        await form.OpenCreateAsync(kostId);
        await form.FillAsync(roomName.ToLowerInvariant(), "1500000", "1");
        await form.UploadImageAsync(TestDataFactory.TestImagePath);
        await form.SubmitCreateAsync();

        await Expect(Page.GetByText("Gagal Menambahkan Tipe Kamar", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task RoomManagement_UpdateAvailability_ReflectsInCatalog()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var kostName = TestDataFactory.UniqueName("Kost Availability");
        var roomName = TestDataFactory.UniqueName("Kamar Availability");
        await CreatePublishedKostWithRoomAsync(lease, kostName, roomName, 1250000m, 2);

        var rooms = new ManageRoomsPage(Page, Settings.BaseUrl);
        var kostId = await lease.Api.FindManagedKostIdAsync(kostName);
        Assert.That(kostId, Is.Not.Null);
        await rooms.OpenAsync(kostId!.Value);
        await rooms.ChangeAvailabilityAsync(roomName, 0);

        await Expect(Page.GetByText("Ketersediaan Diperbarui", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var catalog = new KostExplorerPage(Page, Settings.BaseUrl);
        await catalog.OpenAsync();
        await catalog.SearchBox.FillAsync(kostName);
        await Expect(catalog.KostCardByName(kostName)).ToBeVisibleAsync();
        await Expect(Page.GetByText("Penuh", new PageGetByTextOptions { Exact = true })).ToHaveCountAsync(1);
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task RoomManagement_EditRoom_UpdatesPriceAndFacilities()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var kostName = TestDataFactory.UniqueName("Kost Edit Room");
        var roomName = TestDataFactory.UniqueName("Kamar Edit");
        var kostId = await CreatePrivateKostAsync(lease, kostName);
        await CreateRoomAsync(lease, kostId, roomName, 1000000m);
        var roomId = await lease.Api.FindRoomIdByNameAsync(kostId, roomName);
        Assert.That(roomId, Is.Not.Null);

        var form = new RoomFormPage(Page, Settings.BaseUrl);
        await form.OpenEditAsync(kostId, roomId!.Value);
        await form.FillAsync(roomName, "1750000", "2");
        await form.SubmitEditAsync();

        await Expect(Page.GetByText("Perubahan Disimpan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var state = await lease.Api.GetKostStateAsync(kostId);
        Assert.That(state.BasePriceMonthly, Is.EqualTo(1750000m));
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task RoomManagement_DeleteLastRoom_ResetsPriceAndStatus()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "E2E Owner");
        var kostName = TestDataFactory.UniqueName("Kost Last Room");
        var roomName = TestDataFactory.UniqueName("Kamar Last");
        var kostId = await CreatePublishedKostWithRoomAsync(lease, kostName, roomName, 1250000m);

        var rooms = new ManageRoomsPage(Page, Settings.BaseUrl);
        await rooms.OpenAsync(kostId);
        await rooms.DeleteRoomAsync(roomName);

        await Expect(Page.GetByText("Tipe Kamar Dihapus", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var state = await lease.Api.GetKostStateAsync(kostId);
        Assert.Multiple(() =>
        {
            Assert.That(state.Status, Is.EqualTo("Private"));
            Assert.That(state.BasePriceMonthly, Is.EqualTo(0m));
        });
    }

    [Test]
    [Category("Role:HumanResources")]
    public async Task RoomManagement_DeleteRoom_KeepsCheaperRoomAsBasePrice()
    {
        await using var lease = await CreateLeaseAsync("HumanResources", "E2E HR");
        var kostName = TestDataFactory.UniqueName("Kost Two Rooms");
        var cheapRoom = TestDataFactory.UniqueName("Kamar Murah");
        var priceyRoom = TestDataFactory.UniqueName("Kamar Mahal");
        var kostId = await CreatePrivateKostAsync(lease, kostName);
        await CreateRoomAsync(lease, kostId, cheapRoom, 1000000m);
        await CreateRoomAsync(lease, kostId, priceyRoom, 1500000m);

        var rooms = new ManageRoomsPage(Page, Settings.BaseUrl);
        await rooms.OpenAsync(kostId);
        await rooms.DeleteRoomAsync(cheapRoom);

        await Expect(Page.GetByText("Tipe Kamar Dihapus", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var state = await lease.Api.GetKostStateAsync(kostId);
        Assert.That(state.BasePriceMonthly, Is.EqualTo(1500000m));
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task RoomManagement_EditAllFields_PersistsChanges()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Room Form Owner");
        var kostId = await CreatePrivateKostAsync(lease, TestDataFactory.UniqueName("Room Form Kost"));
        var roomName = TestDataFactory.UniqueName("Room Before");
        await CreateRoomAsync(lease, kostId, roomName, 1_000_000m);
        var roomId = await lease.Api.FindRoomIdByNameAsync(kostId, roomName);
        Assert.That(roomId, Is.Not.Null);

        var form = new RoomFormPage(Page, Settings.BaseUrl);
        await form.OpenEditAsync(kostId, roomId!.Value);

        var newName = TestDataFactory.UniqueName("Room After");
        await form.FillAllFieldsAsync(newName, "1750000", "4", "4.2", "3.8", "Updated room description");
        await form.ToggleFacilityAsync("AC");
        await form.ToggleFacilityAsync("Kasur");
        await form.SubmitEditAsync();

        await Expect(Page.GetByText("Perubahan Disimpan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var detail = await lease.Api.GetKostDetailAsync(kostId);
        var room = detail.Rooms.Single(r => r.Id == roomId.Value);
        Assert.Multiple(() =>
        {
            Assert.That(room.Name, Is.EqualTo(newName));
            Assert.That(room.PriceMonthly, Is.EqualTo(1750000m));
            Assert.That(room.AvailableRooms, Is.EqualTo(4));
            Assert.That(room.Length, Is.EqualTo(4.2m));
            Assert.That(room.Width, Is.EqualTo(3.8m));
            Assert.That(room.Description, Is.EqualTo("Updated room description"));
            Assert.That(room.FacilityIds, Does.Contain(2).And.Contain(4));
            Assert.That(detail.BasePriceMonthly, Is.EqualTo(1750000m));
        });
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task RoomManagement_GalleryCoverAndRemove_Persists()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Room Gallery Owner");
        var kostId = await CreatePrivateKostAsync(lease, TestDataFactory.UniqueName("Room Gallery Kost"));
        var roomName = TestDataFactory.UniqueName("Room Gallery");
        await CreateRoomAsync(lease, kostId, roomName, 1_250_000m);
        var roomId = await lease.Api.FindRoomIdByNameAsync(kostId, roomName);
        Assert.That(roomId, Is.Not.Null);

        var form = new RoomFormPage(Page, Settings.BaseUrl);
        await form.OpenEditAsync(kostId, roomId!.Value);
        // The fixture room already has one image; add one more to reach two.
        await form.UploadImagesAsync(TestDataFactory.TestImagePath);

        await form.SetCoverAsync(1);
        await Expect(Page.GetByText("Foto Utama Diperbarui", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();
        await form.SubmitEditAsync();
        await Expect(Page.GetByText("Perubahan Disimpan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var afterCover = await lease.Api.GetKostDetailAsync(kostId);
        var roomAfterCover = afterCover.Rooms.Single(r => r.Id == roomId.Value);
        Assert.That(roomAfterCover.Images, Has.Count.EqualTo(2));
        Assert.That(roomAfterCover.Images[0].Caption, Is.Not.EqualTo("Foto Kamar"));

        await form.OpenEditAsync(kostId, roomId.Value);
        await form.RemovePhotoAsync(1);
        await form.SubmitEditAsync();
        await Expect(Page.GetByText("Perubahan Disimpan", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var afterRemove = await lease.Api.GetKostDetailAsync(kostId);
        Assert.That(afterRemove.Rooms.Single(r => r.Id == roomId.Value).Images, Has.Count.EqualTo(1));
    }

    [Test]
    [Category("Role:KostOwner")]
    public async Task RoomManagement_AvailabilityStepper_UpdatesCount()
    {
        await using var lease = await CreateLeaseAsync("KostOwner", "Stepper Owner");
        var roomName = TestDataFactory.UniqueName("Stepper Room");
        var kostId = await CreatePublishedKostWithRoomAsync(
            lease,
            TestDataFactory.UniqueName("Stepper Kost"),
            roomName,
            1_250_000m,
            2);

        var rooms = new ManageRoomsPage(Page, Settings.BaseUrl);
        await rooms.OpenAsync(kostId);
        await rooms.ChangeAvailabilityWithStepperAsync(roomName, 1, true);

        await Expect(Page.GetByText("Ketersediaan Diperbarui", new PageGetByTextOptions { Exact = true }))
            .ToBeVisibleAsync();

        var detail = await lease.Api.GetKostDetailAsync(kostId);
        Assert.That(detail.Rooms.Single().AvailableRooms, Is.EqualTo(3));
    }
}