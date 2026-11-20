using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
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

    public async Task<string> LoginAsync(TestUser user)
    {
        var response = await _http.PostAsJsonAsync(
            _apiBaseUrl + "/api/Auth/login",
            new { email = user.Email, password = user.Password });

        response.EnsureSuccessStatusCode();
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        return body?.AccessToken ?? throw new InvalidOperationException("Login response contained no access token.");
    }

    public void Authenticate(string accessToken) =>
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

    public void Dispose() => _http.Dispose();

    private sealed record LoginResponse([property: JsonPropertyName("accessToken")] string AccessToken);
}
