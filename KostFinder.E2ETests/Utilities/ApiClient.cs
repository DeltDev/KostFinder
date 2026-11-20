using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using KostFinder.E2ETests.Models;

namespace KostFinder.E2ETests.Utilities;

public sealed record StoredFile(string Url, string ThumbnailUrl, string FileName);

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
public sealed class ApiClient : IDisposable
{
    private readonly HttpClient _http;
    private readonly string _apiBaseUrl;

    public ApiClient(string apiBaseUrl)
    {
        _apiBaseUrl = apiBaseUrl.TrimEnd('/');
        _http = new HttpClient();
    }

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
            root.GetProperty("refreshToken").GetString() ?? string.Empty,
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
        foreach (var item in document.RootElement.GetProperty("items").EnumerateArray())
        {
            var candidate = item.GetProperty("email").GetString();
            if (string.Equals(candidate, email, StringComparison.OrdinalIgnoreCase))
            {
                return Guid.Parse(item.GetProperty("id").GetString() ?? string.Empty);
            }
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
        foreach (var item in document.RootElement.GetProperty("items").EnumerateArray())
        {
            var candidate = item.GetProperty("name").GetString();
            if (string.Equals(candidate, name, StringComparison.OrdinalIgnoreCase))
            {
                return Guid.Parse(item.GetProperty("id").GetString() ?? string.Empty);
            }
        }

        return null;
    }

    public async Task<Guid?> FindRoomIdByNameAsync(Guid kostId, string roomName)
    {
        var response = await _http.GetAsync($"{_apiBaseUrl}/api/kosts/{kostId}");
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        foreach (var room in document.RootElement.GetProperty("rooms").EnumerateArray())
        {
            var candidate = room.GetProperty("name").GetString();
            if (string.Equals(candidate, roomName, StringComparison.OrdinalIgnoreCase))
            {
                return Guid.Parse(room.GetProperty("id").GetString() ?? string.Empty);
            }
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

    public void Dispose() => _http.Dispose();
}
