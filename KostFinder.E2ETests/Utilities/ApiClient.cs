using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using KostFinder.E2ETests.Models;

namespace KostFinder.E2ETests.Utilities;

public sealed record StoredFile(string Url, string ThumbnailUrl, string FileName);

public sealed record ReviewImageState(
    string ImagePath,
    string ThumbnailPath,
    string Caption);

public sealed record ReviewState(
    Guid Id,
    string Comment,
    int Rating,
    int? CleanlinessRating,
    int? SafetyRating,
    IReadOnlyList<ReviewImageState> Images);

public sealed record StoredImageState(
    string ImagePath,
    string ThumbnailPath,
    string Caption,
    int DisplayOrder);

public sealed record RoomDetailState(
    Guid Id,
    string Name,
    int AvailableRooms,
    decimal PriceMonthly,
    decimal? Length,
    decimal? Width,
    string Description,
    IReadOnlyList<int> FacilityIds,
    IReadOnlyList<StoredImageState> Images);

public sealed record KostDetailState(
    Guid Id,
    Guid? OwnerId,
    string Name,
    string Description,
    string Type,
    string Address,
    double Latitude,
    double Longitude,
    string GmapsUrl,
    string ContactName,
    string ContactNumber,
    string Status,
    decimal BasePriceMonthly,
    IReadOnlyList<int> FacilityIds,
    IReadOnlyList<StoredImageState> Images,
    IReadOnlyList<RoomDetailState> Rooms);

public sealed record OfficeState(
    Guid Id,
    string Name,
    string City,
    string Address,
    double Latitude,
    double Longitude,
    bool IsActive);

public sealed record KostImagePayload(
    string ImagePath,
    string ThumbnailPath,
    string Caption,
    int DisplayOrder);

public sealed record KostPayload(
    string Name,
    string Description,
    string Type,
    string Address,
    double Latitude,
    double Longitude,
    string GmapsUrl,
    string ContactName,
    string ContactNumber,
    int[] FacilityIds,
    KostImagePayload[] Images,
    Guid? OwnerId = null);

public sealed record RoomPayload(
    Guid KostId,
    string Name,
    int AvailableRooms,
    decimal PriceMonthly,
    decimal? Length,
    decimal? Width,
    string Description,
    int[] FacilityIds,
    KostImagePayload[] Images);

/// <summary>
/// Arranges and cleans up test data through supported public endpoints.
/// It must never replace the browser journey under test.
/// </summary>
public sealed class ApiClient(string apiBaseUrl) : IDisposable
{
    private readonly HttpClient _http = new();
    private readonly string _apiBaseUrl = apiBaseUrl.TrimEnd('/');

    public async Task<AuthResult> LoginAsync(TestUser user)
    {
        var response = await _http.PostAsJsonAsync(
            _apiBaseUrl + "/api/Auth/login",
            new { email = user.Email, password = user.Password });

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;
        var userElement = root.GetProperty("user");
        var roles = userElement.GetProperty("roles")
            .EnumerateArray()
            .Select(role => role.GetString() ?? string.Empty)
            .ToList();

        return new AuthResult(
            root.GetProperty("accessToken").GetString() ?? string.Empty,
            Guid.Parse(userElement.GetProperty("id").GetString() ?? string.Empty),
            userElement.GetProperty("email").GetString() ?? string.Empty,
            userElement.GetProperty("fullName").GetString() ?? string.Empty,
            roles);
    }

    public void Authenticate(string accessToken) =>
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

    public async Task<Guid> CreateUserAsync(string email, string password, string fullName, string role)
    {
        var response = await _http.PostAsJsonAsync(
            _apiBaseUrl + "/api/Users",
            new { email, password, fullName, role });

        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return Guid.Parse(document.RootElement.GetProperty("id").GetString() ?? string.Empty);
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"{_apiBaseUrl}/api/Users/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<Guid?> FindUserIdAsync(string email)
    {
        var url = $"{_apiBaseUrl}/api/Users?search={Uri.EscapeDataString(email)}&pageNumber=1&pageSize=100";
        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        foreach (var item in from item in document.RootElement.GetProperty("items")
                     .EnumerateArray()
                 let candidate = item.GetProperty("email")
                     .GetString()
                 where string.Equals(candidate,
                     email,
                     StringComparison.OrdinalIgnoreCase)
                 select item)
        {
            return Guid.Parse(item.GetProperty("id").GetString() ?? string.Empty);
        }

        return null;
    }

    public async Task<StoredFile> UploadImageAsync(string category, string filePath)
    {
        using var content = new MultipartFormDataContent();
        var bytes = await File.ReadAllBytesAsync(filePath);
        using var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        content.Add(fileContent, "file", Path.GetFileName(filePath));

        var response = await _http.PostAsync($"{_apiBaseUrl}/api/images/{category}", content);
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;
        return new StoredFile(
            root.GetProperty("url").GetString() ?? string.Empty,
            root.GetProperty("thumbnailUrl").GetString() ?? string.Empty,
            root.GetProperty("fileName").GetString() ?? string.Empty);
    }

    public async Task<Guid> CreateKostAsync(KostPayload payload)
    {
        var response = await _http.PostAsJsonAsync(_apiBaseUrl + "/api/kosts", payload);
        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return Guid.Parse(document.RootElement.GetProperty("id").GetString() ?? string.Empty);
    }

    public async Task<Guid> CreateRoomAsync(RoomPayload payload)
    {
        var response = await _http.PostAsJsonAsync(_apiBaseUrl + "/api/Rooms", payload);
        response.EnsureSuccessStatusCode();
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return Guid.Parse(document.RootElement.GetProperty("id").GetString() ?? string.Empty);
    }

    public async Task SetKostStatusAsync(Guid id, string status)
    {
        var response = await _http.PatchAsJsonAsync(
            $"{_apiBaseUrl}/api/kosts/{id}/status",
            new { status });
        response.EnsureSuccessStatusCode();
    }

    public async Task SetRoomAvailabilityAsync(Guid id, int availableRooms)
    {
        var response = await _http.PatchAsJsonAsync(
            $"{_apiBaseUrl}/api/Rooms/{id}/availability",
            new { availableRooms });
        response.EnsureSuccessStatusCode();
    }

    public async Task<KostDetailState> GetKostDetailAsync(Guid id)
    {
        var response = await _http.GetAsync($"{_apiBaseUrl}/api/kosts/{id}");
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;

        return new KostDetailState(
            Guid.Parse(root.GetProperty("id").GetString() ?? string.Empty),
            ParseNullableGuid(root, "ownerId"),
            root.GetProperty("name").GetString() ?? string.Empty,
            root.GetProperty("description").GetString() ?? string.Empty,
            root.GetProperty("type").GetString() ?? string.Empty,
            root.GetProperty("address").GetString() ?? string.Empty,
            root.GetProperty("latitude").GetDouble(),
            root.GetProperty("longitude").GetDouble(),
            root.GetProperty("gmapsUrl").GetString() ?? string.Empty,
            root.GetProperty("contactName").GetString() ?? string.Empty,
            root.GetProperty("contactNumber").GetString() ?? string.Empty,
            root.GetProperty("status").GetString() ?? string.Empty,
            root.GetProperty("basePriceMonthly").GetDecimal(),
            ParseIds(root.GetProperty("facilities")),
            ParseImages(root.GetProperty("images")),
            root.GetProperty("rooms").EnumerateArray().Select(room => new RoomDetailState(
                Guid.Parse(room.GetProperty("id").GetString() ?? string.Empty),
                room.GetProperty("name").GetString() ?? string.Empty,
                room.GetProperty("availableRooms").GetInt32(),
                room.GetProperty("priceMonthly").GetDecimal(),
                ParseNullableDecimal(room, "length"),
                ParseNullableDecimal(room, "width"),
                room.GetProperty("description").GetString() ?? string.Empty,
                ParseIds(room.GetProperty("facilities")),
                ParseImages(room.GetProperty("images")))).ToList());
    }

    private static Guid? ParseNullableGuid(JsonElement element, string name)
    {
        var value = element.GetProperty(name);
        return value.ValueKind == JsonValueKind.Null
            ? null
            : Guid.Parse(value.GetString() ?? string.Empty);
    }

    private static decimal? ParseNullableDecimal(JsonElement element, string name)
    {
        var value = element.GetProperty(name);
        return value.ValueKind == JsonValueKind.Null ? null : value.GetDecimal();
    }

    private static IReadOnlyList<int> ParseIds(JsonElement array) =>
        array.EnumerateArray()
            .Select(item => item.GetProperty("id").GetInt32())
            .ToList();

    private static IReadOnlyList<StoredImageState> ParseImages(JsonElement array) =>
        array.EnumerateArray()
            .Select(item => new StoredImageState(
                item.GetProperty("imagePath").GetString() ?? string.Empty,
                item.GetProperty("thumbnailPath").GetString() ?? string.Empty,
                item.GetProperty("caption").GetString() ?? string.Empty,
                item.GetProperty("displayOrder").GetInt32()))
            .ToList();

    public async Task<Guid> CreateReviewAsync(
        Guid kostId,
        string comment,
        int rating = 5,
        int? cleanlinessRating = 4,
        int? safetyRating = 3,
        IReadOnlyList<KostImagePayload>? images = null)
    {
        var response = await _http.PostAsJsonAsync(_apiBaseUrl + "/api/reviews", new
        {
            kostId,
            rating,
            cleanlinessRating,
            safetyRating,
            comment,
            images = (images ?? Array.Empty<KostImagePayload>()).Select(image => new
            {
                imagePath = image.ImagePath,
                thumbnailPath = image.ThumbnailPath,
                image.Caption
            }).ToArray()
        });
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return Guid.Parse(document.RootElement.GetProperty("id").GetString() ?? string.Empty);
    }

    public async Task<bool> DeleteReviewAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"{_apiBaseUrl}/api/reviews/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<IReadOnlyList<ReviewState>> GetReviewsForKostAsync(Guid kostId, string? searchTerm = null)
    {
        var url = $"{_apiBaseUrl}/api/reviews/kost/{kostId}?pageNumber=1";
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            url += $"&searchTerm={Uri.EscapeDataString(searchTerm)}";
        }

        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("items").EnumerateArray().Select(item => new ReviewState(
            Guid.Parse(item.GetProperty("id").GetString() ?? string.Empty),
            item.GetProperty("comment").GetString() ?? string.Empty,
            item.GetProperty("rating").GetInt32(),
            ParseNullableInt(item, "cleanlinessRating"),
            ParseNullableInt(item, "safetyRating"),
            item.GetProperty("images").EnumerateArray().Select(image => new ReviewImageState(
                image.GetProperty("imagePath").GetString() ?? string.Empty,
                image.GetProperty("thumbnailPath").GetString() ?? string.Empty,
                image.GetProperty("caption").GetString() ?? string.Empty)).ToList())).ToList();
    }

    private static int? ParseNullableInt(JsonElement element, string name)
    {
        var value = element.GetProperty(name);
        return value.ValueKind == JsonValueKind.Null ? null : value.GetInt32();
    }

    public async Task SetRecommendationAsync(Guid id, bool isRecommended)
    {
        var response = await _http.PatchAsJsonAsync(
            $"{_apiBaseUrl}/api/kosts/{id}/recommendation",
            new { isRecommended });
        response.EnsureSuccessStatusCode();
    }

    public async Task<bool> DeleteKostAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"{_apiBaseUrl}/api/kosts/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task RestoreKostAsync(Guid id)
    {
        var response = await _http.PostAsync($"{_apiBaseUrl}/api/kosts/{id}/restore", null);
        response.EnsureSuccessStatusCode();
    }

    public async Task<bool> DeleteRoomAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"{_apiBaseUrl}/api/Rooms/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<Guid?> FindManagedKostIdAsync(string name)
    {
        var url = $"{_apiBaseUrl}/api/kosts/manage?searchTerm={Uri.EscapeDataString(name)}&pageNumber=1&pageSize=100";
        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        foreach (var item in from item in document.RootElement.GetProperty("items")
                     .EnumerateArray()
                 let candidate = item.GetProperty("name")
                     .GetString()
                 where string.Equals(candidate,
                     name,
                     StringComparison.OrdinalIgnoreCase)
                 select item)
        {
            return Guid.Parse(item.GetProperty("id").GetString() ?? string.Empty);
        }

        return null;
    }

    public async Task<Guid?> FindRoomIdByNameAsync(Guid kostId, string roomName)
    {
        var response = await _http.GetAsync($"{_apiBaseUrl}/api/kosts/{kostId}");
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        foreach (var room in from room in document.RootElement.GetProperty("rooms")
                     .EnumerateArray()
                 let candidate = room.GetProperty("name")
                     .GetString()
                 where string.Equals(candidate,
                     roomName,
                     StringComparison.OrdinalIgnoreCase)
                 select room)
        {
            return Guid.Parse(room.GetProperty("id").GetString() ?? string.Empty);
        }

        return null;
    }

    public async Task<(string Status, decimal BasePriceMonthly)> GetKostStateAsync(Guid kostId)
    {
        var response = await _http.GetAsync($"{_apiBaseUrl}/api/kosts/{kostId}");
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var root = document.RootElement;
        return (
            root.GetProperty("status").GetString() ?? string.Empty,
            root.GetProperty("basePriceMonthly").GetDecimal());
    }

    public async Task<int> CreateFacilityAsync(string name, string category, string iconName)
    {
        var response = await _http.PostAsJsonAsync(
            $"{_apiBaseUrl}/api/facilities",
            new { name, iconName, facilityCategory = category });
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("id").GetInt32();
    }

    public async Task<int?> FindFacilityIdAsync(string name)
    {
        var response = await _http.GetAsync(
            $"{_apiBaseUrl}/api/facilities?SearchTerm={Uri.EscapeDataString(name)}");
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        foreach (var item in from item in document.RootElement.GetProperty("items")
                     .EnumerateArray()
                 let candidate = item.GetProperty("name")
                     .GetString()
                 where string.Equals(candidate,
                     name,
                     StringComparison.OrdinalIgnoreCase)
                 select item)
        {
            return item.GetProperty("id").GetInt32();
        }

        return null;
    }

    public async Task<bool> DeleteFacilityAsync(int id)
    {
        var response = await _http.DeleteAsync($"{_apiBaseUrl}/api/facilities/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task<Guid> CreateOfficeAsync(string name, string city, string address, double latitude, double longitude)
    {
        var response = await _http.PostAsJsonAsync(
            $"{_apiBaseUrl}/api/Offices",
            new { name, city, address, latitude, longitude });
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return Guid.Parse(document.RootElement.GetProperty("id").GetString() ?? string.Empty);
    }

    public async Task<OfficeState?> FindOfficeAsync(string name)
    {
        var response = await _http.GetAsync(
            $"{_apiBaseUrl}/api/Offices/manage?Search={Uri.EscapeDataString(name)}");
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return (from item in document.RootElement.EnumerateArray()
            let candidate = item.GetProperty("name")
                .GetString()
            where string.Equals(candidate,
                name,
                StringComparison.OrdinalIgnoreCase)
            select ParseOffice(item)).FirstOrDefault();
    }

    public async Task SetOfficeActiveAsync(Guid id, bool isActive)
    {
        var current = await GetOfficeAsync(id);
        var response = await _http.PutAsJsonAsync(
            $"{_apiBaseUrl}/api/Offices/{id}",
            new
            {
                name = current.Name,
                city = current.City,
                address = current.Address,
                latitude = current.Latitude,
                longitude = current.Longitude,
                isActive
            });
        response.EnsureSuccessStatusCode();
    }

    public async Task<OfficeState> GetOfficeAsync(Guid id)
    {
        var response = await _http.GetAsync($"{_apiBaseUrl}/api/Offices/manage");
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        foreach (var item in document.RootElement.EnumerateArray())
        {
            if (Guid.TryParse(item.GetProperty("id").GetString(), out var parsed) && parsed == id)
            {
                return ParseOffice(item);
            }
        }

        throw new InvalidOperationException($"Office '{id}' was not found.");
    }

    public async Task<bool> DeleteOfficeAsync(Guid id)
    {
        var response = await _http.DeleteAsync($"{_apiBaseUrl}/api/Offices/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }

    public async Task RestoreOfficeAsync(Guid id)
    {
        var response = await _http.PostAsync($"{_apiBaseUrl}/api/Offices/{id}/restore", null);
        response.EnsureSuccessStatusCode();
    }

    public async Task<IReadOnlyList<string>> GetPublicOfficeNamesAsync()
    {
        var response = await _http.GetAsync($"{_apiBaseUrl}/api/Offices");
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.EnumerateArray()
            .Select(item => item.GetProperty("name").GetString() ?? string.Empty)
            .ToList();
    }

    private static OfficeState ParseOffice(JsonElement item) => new(
        Guid.Parse(item.GetProperty("id").GetString() ?? string.Empty),
        item.GetProperty("name").GetString() ?? string.Empty,
        item.GetProperty("city").GetString() ?? string.Empty,
        item.GetProperty("address").GetString() ?? string.Empty,
        item.GetProperty("latitude").GetDouble(),
        item.GetProperty("longitude").GetDouble(),
        item.GetProperty("isActive").GetBoolean());

    public void Dispose() => _http.Dispose();
}
