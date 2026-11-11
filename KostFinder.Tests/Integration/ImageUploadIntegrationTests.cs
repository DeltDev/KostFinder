using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using FluentAssertions;
using KostFinder.Application.DTOs.Files;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SkiaSharp;

namespace KostFinder.Tests.Integration;

/// <summary>
///     Boots the real API host (middleware, authentication, static files) against a throwaway SQLite
///     database and a temporary storage directory, and exercises the image upload contract end to end.
/// </summary>
[TestFixture]
public class ImageUploadIntegrationTests
{
    private const string TestScheme = "IntegrationTest";
    private const string TestUserId = "3f1a1e42-0000-4000-8000-000000000001";

    private string _workingDirectory = null!;
    private WebApplicationFactory<Program> _factory = null!;

    [SetUp]
    public void SetUp()
    {
        _workingDirectory = Path.Combine(Path.GetTempPath(), "kostfinder-integration", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_workingDirectory);

        _factory = new KostFinderApiFactory(_workingDirectory, authenticateRequests: true);
    }

    [TearDown]
    public void TearDown()
    {
        _factory.Dispose();

        if (Directory.Exists(_workingDirectory))
        {
            Directory.Delete(_workingDirectory, recursive: true);
        }
    }

    [Test]
    public async Task UploadImageAsync_ValidJpeg_ReturnsCreatedWithPublicUrl()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "photo.jpg", "image/jpeg");

        // Act
        var response = await client.PostAsync("/api/storage/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var storedFile = (await response.Content.ReadFromJsonAsync<StoredFileDto>())!;
        storedFile.Url.Should().MatchRegex("^/images/kosts/[0-9a-f]{32}\\.webp$");
        storedFile.FileName.Should().EndWith(".webp");
        storedFile.SizeBytes.Should().BePositive();
        response.Headers.Location!.ToString().Should().Be(storedFile.Url);
    }

    [Test]
    public async Task GetStoredImage_AfterUpload_ServesWebpFromPublicUrl()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "photo.jpg", "image/jpeg");
        var uploadResponse = await client.PostAsync("/api/storage/images", content);
        uploadResponse.EnsureSuccessStatusCode();
        var storedFile = (await uploadResponse.Content.ReadFromJsonAsync<StoredFileDto>())!;

        // Act
        var imageResponse = await client.GetAsync(storedFile.Url);

        // Assert
        imageResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        imageResponse.Content.Headers.ContentType!.MediaType.Should().Be("image/webp");

        var bytes = await imageResponse.Content.ReadAsByteArrayAsync();
        bytes.Should().HaveCount((int)storedFile.SizeBytes);
        System.Text.Encoding.ASCII.GetString(bytes, 0, 4).Should().Be("RIFF");
        System.Text.Encoding.ASCII.GetString(bytes, 8, 4).Should().Be("WEBP");
    }

    [Test]
    public async Task UploadImageAsync_RoomsCategory_StoresUnderRoomsFolder()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "room.jpg", "image/jpeg", category: "rooms");

        // Act
        var response = await client.PostAsync("/api/storage/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var storedFile = (await response.Content.ReadFromJsonAsync<StoredFileDto>())!;
        storedFile.Url.Should().StartWith("/images/rooms/");
        File.Exists(Path.Combine(_workingDirectory, "Storage", "Images", "rooms", storedFile.FileName))
            .Should().BeTrue();
    }

    [Test]
    public async Task UploadImageAsync_CategoryOmitted_StoresUnderKostsFolder()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "photo.jpg", "image/jpeg");

        // Act
        var response = await client.PostAsync("/api/storage/images", content);

        // Assert
        var storedFile = (await response.Content.ReadFromJsonAsync<StoredFileDto>())!;
        storedFile.Url.Should().StartWith("/images/kosts/");
        File.Exists(Path.Combine(_workingDirectory, "Storage", "Images", "kosts", storedFile.FileName))
            .Should().BeTrue();
    }

    [Test]
    public async Task UploadImageAsync_NotAuthenticated_ReturnsUnauthorized()
    {
        // Arrange
        using var anonymousFactory = new KostFinderApiFactory(_workingDirectory, authenticateRequests: false);
        using var client = anonymousFactory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "photo.jpg", "image/jpeg");

        // Act
        var response = await client.PostAsync("/api/storage/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        Directory.Exists(Path.Combine(_workingDirectory, "Storage", "Images", "kosts"))
            .Should().BeFalse();
    }

    [Test]
    public async Task UploadImageAsync_NoFile_ReturnsBadRequest()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = new MultipartFormDataContent();

        // Act
        var response = await client.PostAsync("/api/storage/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task UploadImageAsync_ContentIsNotAnImage_ReturnsBadRequestAndStoresNothing()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent("not an image"u8.ToArray(), "evil.jpg", "image/jpeg");

        // Act
        var response = await client.PostAsync("/api/storage/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var storedFiles = Directory.Exists(Path.Combine(_workingDirectory, "Storage", "Images", "kosts"))
            ? Directory.GetFiles(Path.Combine(_workingDirectory, "Storage", "Images", "kosts"))
            : [];
        storedFiles.Should().BeEmpty();
    }

    [Test]
    public async Task UploadImageAsync_BodyLargerThanFileLimit_ReturnsBadRequestAndStoresNothing()
    {
        // Arrange
        // TestServer does not enforce Kestrel's request body size feature, so the service-level size
        // check answers here. The 413 early rejection is asserted against a real Kestrel host.
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(
            CreateJpeg().Concat(new byte[6 * 1024 * 1024]).ToArray(),
            "huge.jpg",
            "image/jpeg");

        // Act
        var response = await client.PostAsync("/api/storage/images", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var message = await response.Content.ReadAsStringAsync();
        message.Should().Contain("exceeds the maximum allowed size");

        var storedFiles = Directory.Exists(Path.Combine(_workingDirectory, "Storage", "Images", "kosts"))
            ? Directory.GetFiles(Path.Combine(_workingDirectory, "Storage", "Images", "kosts"))
            : [];
        storedFiles.Should().BeEmpty();
    }

    private static MultipartFormDataContent CreateMultipartContent(
        byte[] bytes,
        string fileName,
        string contentType,
        string? category = null)
    {
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        content.Add(fileContent, "file", fileName);

        if (category is not null)
        {
            content.Add(new StringContent(category), "category");
        }

        return content;
    }

    private static byte[] CreateJpeg(int width = 64, int height = 48)
    {
        using var bitmap = new SKBitmap(new SKImageInfo(width, height, SKColorType.Rgba8888, SKAlphaType.Premul));

        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.CornflowerBlue);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, 90)
                         ?? throw new InvalidOperationException("Could not encode the test image as JPEG.");

        return data.ToArray();
    }

    /// <summary>
    ///     Hosts the API with an isolated database and storage directory. Authentication is satisfied by a
    ///     test scheme so the tests can assert on authorization without minting real JWTs.
    /// </summary>
    private sealed class KostFinderApiFactory : WebApplicationFactory<Program>
    {
        private readonly bool _authenticateRequests;
        private readonly string _workingDirectory;

        public KostFinderApiFactory(string workingDirectory, bool authenticateRequests)
        {
            _workingDirectory = workingDirectory;
            _authenticateRequests = authenticateRequests;
        }

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment(Environments.Development);

            builder.UseSetting(
                "ConnectionStrings:DefaultConnection",
                $"Data Source={Path.Combine(_workingDirectory, "kostfinder.db")}");

            builder.UseSetting(
                "FileStorage:RootPath",
                Path.Combine(_workingDirectory, "Storage", "Images"));

            builder.UseSetting("FileStorage:RequestPath", "/images");

            builder.ConfigureServices(services =>
            {
                if (!_authenticateRequests)
                {
                    return;
                }

                services
                    .AddAuthentication(options =>
                    {
                        options.DefaultAuthenticateScheme = TestScheme;
                        options.DefaultChallengeScheme = TestScheme;
                    })
                    .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(TestScheme, _ => { });
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            if (!disposing)
            {
                return;
            }

            // The SQLite pool keeps the database file open, so clear the temp database before deletion.
            var databasePath = Path.Combine(_workingDirectory, "kostfinder.db");
            Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();

            foreach (var file in new[] { databasePath, databasePath + "-wal", databasePath + "-shm" })
            {
                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }
        }
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            var identity = new ClaimsIdentity(
                [
                    new Claim(ClaimTypes.NameIdentifier, TestUserId),
                    new Claim(ClaimTypes.Email, "integration@kostfinder.test")
                ],
                TestScheme);

            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, TestScheme);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
