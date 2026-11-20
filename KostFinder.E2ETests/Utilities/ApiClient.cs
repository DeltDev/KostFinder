using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using KostFinder.E2ETests.Models;

namespace KostFinder.E2ETests.Utilities;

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

    public void Dispose() => _http.Dispose();
}
