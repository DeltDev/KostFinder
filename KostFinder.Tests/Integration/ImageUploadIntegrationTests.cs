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
using Microsoft.Extensions.DependencyInjection.Extensions;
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
    private const string KostUploadRoute = "/api/images/kosts";
    private const string RoomUploadRoute = "/api/images/rooms";
    private const string ReviewUploadRoute = "/api/images/reviews";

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
    public async Task UploadKostImageAsync_ValidJpeg_ReturnsCreatedWithStoredWebpFile()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "photo.jpg", "image/jpeg");

        // Act
        var response = await client.PostAsync(KostUploadRoute, content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var storedFile = (await response.Content.ReadFromJsonAsync<StoredFileDto>())!;
        storedFile.Url.Should().MatchRegex("^/images/temp/kosts/[0-9a-f]{32}\\.webp$");
        storedFile.FileName.Should().MatchRegex("^[0-9a-f]{32}\\.webp$");
        storedFile.SizeBytes.Should().BePositive();
        response.Headers.Location!.ToString().Should().Be(storedFile.Url);
        storedFile.ThumbnailUrl.Should().MatchRegex("^/images/temp/kosts/[0-9a-f]{32}_thumb\\.webp$");
        storedFile.ThumbnailFileName.Should().MatchRegex("^[0-9a-f]{32}_thumb\\.webp$");
        storedFile.ThumbnailSizeBytes.Should().BePositive();

        // The stored artifact is a real .webp file under the temporary kost folder.
        var storedDirectory = KostStorageDirectory();
        var storedPath = Path.Combine(storedDirectory, storedFile.FileName);
        File.Exists(storedPath).Should().BeTrue();
        System.Text.Encoding.ASCII
            .GetString(await File.ReadAllBytesAsync(storedPath), 8, 4)
            .Should().Be("WEBP");
        Directory.GetFiles(storedDirectory).Should().HaveCount(2);
        Directory.GetFiles(storedDirectory, "*.tmp").Should().BeEmpty();
        Directory.GetFiles(storedDirectory, "*.staging").Should().BeEmpty();
    }

    [Test]
    public async Task GetStoredImage_AfterUpload_ServesWebpFromPublicUrl()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "photo.jpg", "image/jpeg");
        var uploadResponse = await client.PostAsync(KostUploadRoute, content);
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
    public async Task GetStoredThumbnail_AfterUpload_ServesSmallerWebpFromPublicUrl()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(1600, 1200), "photo.jpg", "image/jpeg");
        var uploadResponse = await client.PostAsync(KostUploadRoute, content);
        uploadResponse.EnsureSuccessStatusCode();
        var storedFile = (await uploadResponse.Content.ReadFromJsonAsync<StoredFileDto>())!;

        // Act
        var thumbnailResponse = await client.GetAsync(storedFile.ThumbnailUrl);

        // Assert
        thumbnailResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        thumbnailResponse.Content.Headers.ContentType!.MediaType.Should().Be("image/webp");

        var thumbnailBytes = await thumbnailResponse.Content.ReadAsByteArrayAsync();
        thumbnailBytes.Should().HaveCount((int)storedFile.ThumbnailSizeBytes);
        thumbnailBytes.Should().HaveCountLessThan((int)storedFile.SizeBytes);
        System.Text.Encoding.ASCII.GetString(thumbnailBytes, 0, 4).Should().Be("RIFF");
        System.Text.Encoding.ASCII.GetString(thumbnailBytes, 8, 4).Should().Be("WEBP");

        using var thumbnail = SKCodec.Create(
            Path.Combine(KostStorageDirectory(), storedFile.ThumbnailFileName));
        thumbnail!.Info.Width.Should().Be(320);
        thumbnail.Info.Height.Should().Be(240);
    }

    [Test]
    public async Task GetStoredImage_UnknownImageName_ReturnsNotFound()
    {
        // Arrange
        using var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync($"/images/temp/kosts/{Guid.NewGuid():N}.webp");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task GetStoredImage_FileNameIsNotAStoredImageName_ReturnsNotFound()
    {
        // Arrange
        using var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/images/temp/kosts/appsettings.webp");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Test]
    public async Task UploadRoomImageAsync_ValidJpeg_StoresUnderTemporaryRoomsFolder()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "room.jpg", "image/jpeg");

        // Act
        var response = await client.PostAsync(RoomUploadRoute, content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var storedFile = (await response.Content.ReadFromJsonAsync<StoredFileDto>())!;
        storedFile.Url.Should().StartWith("/images/temp/rooms/");
        storedFile.FileName.Should().EndWith(".webp");

        var roomDirectory = Path.Combine(
            _workingDirectory, "Storage", "Images", "temp", "rooms");
        File.Exists(Path.Combine(roomDirectory, storedFile.FileName)).Should().BeTrue();
        File.Exists(Path.Combine(roomDirectory, storedFile.ThumbnailFileName)).Should().BeTrue();
        Directory.GetFiles(roomDirectory).Should().HaveCount(2);
    }

    [Test]
    public async Task UploadKostImageAsync_NotAuthenticated_ReturnsUnauthorized()
    {
        // Arrange
        using var anonymousFactory = new KostFinderApiFactory(_workingDirectory, authenticateRequests: false);
        using var client = anonymousFactory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "photo.jpg", "image/jpeg");

        // Act
        var response = await client.PostAsync(KostUploadRoute, content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        // The seeded photos are promoted out of the temporary folder, so an unauthorized upload leaves it empty.
        var storedDirectory = KostStorageDirectory();
        var storedFiles = Directory.Exists(storedDirectory)
            ? Directory.GetFiles(storedDirectory)
            : [];
        storedFiles.Should().BeEmpty();
    }

    [Test]
    public async Task UploadReviewImageAsync_ValidJpeg_StoresUnderTemporaryReviewsFolder()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "bathroom.jpg", "image/jpeg");

        // Act
        var response = await client.PostAsync(ReviewUploadRoute, content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var storedFile = (await response.Content.ReadFromJsonAsync<StoredFileDto>())!;
        storedFile.Url.Should().MatchRegex("^/images/temp/reviews/[0-9a-f]{32}\\.webp$");
        storedFile.ThumbnailUrl.Should().MatchRegex("^/images/temp/reviews/[0-9a-f]{32}_thumb\\.webp$");
        response.Headers.Location!.ToString().Should().Be(storedFile.Url);

        var storedDirectory = ReviewStorageDirectory();
        File.Exists(Path.Combine(storedDirectory, storedFile.FileName)).Should().BeTrue();
        File.Exists(Path.Combine(storedDirectory, storedFile.ThumbnailFileName)).Should().BeTrue();
        Directory.GetFiles(storedDirectory).Should().HaveCount(2);
    }

    [Test]
    public async Task UploadReviewImageAsync_NoFile_ReturnsBadRequest()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = new MultipartFormDataContent();

        // Act
        var response = await client.PostAsync(ReviewUploadRoute, content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task UploadReviewImageAsync_NotAuthenticated_ReturnsUnauthorized()
    {
        // Arrange
        using var anonymousFactory = new KostFinderApiFactory(_workingDirectory, authenticateRequests: false);
        using var client = anonymousFactory.CreateClient();
        using var content = CreateMultipartContent(CreateJpeg(), "bathroom.jpg", "image/jpeg");

        // Act
        var response = await client.PostAsync(ReviewUploadRoute, content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        Directory.Exists(ReviewStorageDirectory()).Should().BeFalse();
    }

    [Test]
    public async Task UploadKostImageAsync_NoFile_ReturnsBadRequest()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = new MultipartFormDataContent();

        // Act
        var response = await client.PostAsync(KostUploadRoute, content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Test]
    public async Task UploadKostImageAsync_ContentIsNotAnImage_ReturnsBadRequestAndStoresNothing()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent("not an image"u8.ToArray(), "evil.jpg", "image/jpeg");

        // Act
        var response = await client.PostAsync(KostUploadRoute, content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var storedDirectory = KostStorageDirectory();
        var storedFiles = Directory.Exists(storedDirectory)
            ? Directory.GetFiles(storedDirectory)
            : [];
        storedFiles.Should().BeEmpty();
    }

    [Test]
    public async Task UploadKostImageAsync_BodyLargerThanRequestLimit_ReturnsPayloadTooLarge()
    {
        // Arrange
        using var client = _factory.CreateClient();
        using var content = CreateMultipartContent(
            CreateJpeg().Concat(new byte[6 * 1024 * 1024]).ToArray(),
            "huge.jpg",
            "image/jpeg");

        // Act
        var response = await client.PostAsync(KostUploadRoute, content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.RequestEntityTooLarge);

        var message = await response.Content.ReadAsStringAsync();
        message.Should().Contain("exceeds the maximum allowed size");

        var storedDirectory = KostStorageDirectory();
        var storedFiles = Directory.Exists(storedDirectory)
            ? Directory.GetFiles(storedDirectory)
            : [];
        storedFiles.Should().BeEmpty();
    }

    [Test]
    public async Task GetSwaggerDocument_DescribesBothUploadEndpointsWithMultipartBody()
    {
        // Arrange
        using var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var document = await response.Content.ReadAsStringAsync();
        document.Should().Contain("\"/api/images/kosts\"");
        document.Should().Contain("\"/api/images/rooms\"");
        document.Should().Contain("\"/api/images/reviews\"");
        document.Should().Contain("multipart/form-data");
        document.Should().Contain("\"413\"");
        document.Should().Contain("\"401\"");
    }

    private string KostStorageDirectory() =>
        Path.Combine(_workingDirectory, "Storage", "Images", "temp", "kosts");

    private string ReviewStorageDirectory() =>
        Path.Combine(_workingDirectory, "Storage", "Images", "temp", "reviews");


    private static MultipartFormDataContent CreateMultipartContent(
        byte[] bytes,
        string fileName,
        string contentType)
    {
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
        content.Add(fileContent, "file", fileName);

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
                // Seeding downloads the default kost photos; serve them locally so the tests never depend on the network.
                services.RemoveAll<HttpClient>();
                services.AddTransient(_ => new HttpClient(new StubSeedImageHandler()));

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

    /// <summary>
    ///     Answers the seed-photo downloads with a locally generated JPEG, keeping the seeding run off the network.
    /// </summary>
    private sealed class StubSeedImageHandler : HttpMessageHandler
    {
        private readonly byte[] _image = CreateJpeg();

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var content = new ByteArrayContent(_image);
            content.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = content });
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
                    new Claim(ClaimTypes.Email, "integration@kostfinder.test"),
                    new Claim(ClaimTypes.Role, "KostOwner"),
                    new Claim(ClaimTypes.Role, "User")
                ],
                TestScheme);

            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, TestScheme);

            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
