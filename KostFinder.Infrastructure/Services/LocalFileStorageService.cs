using System.Buffers;
using KostFinder.Application.Common.Exceptions;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using SkiaSharp;

namespace KostFinder.Infrastructure.Services;

public sealed class LocalFileStorageService : IFileStorageService
{
    private const int CopyBufferSize = 81920;
    private const string WebpExtension = ".webp";

    private static readonly Dictionary<string, string> SupportedCategories = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Kosts"] = "Kosts",
        ["Rooms"] = "Rooms"
    };

    private static readonly Dictionary<string, ImageFormat> FormatsByContentType = new(StringComparer.OrdinalIgnoreCase)
    {
        ["image/jpeg"] = ImageFormat.Jpeg,
        ["image/jpg"] = ImageFormat.Jpeg,
        ["image/png"] = ImageFormat.Png,
        ["image/webp"] = ImageFormat.Webp
    };

    private static readonly Dictionary<string, ImageFormat> FormatsByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = ImageFormat.Jpeg,
        [".jpeg"] = ImageFormat.Jpeg,
        [".png"] = ImageFormat.Png,
        [".webp"] = ImageFormat.Webp
    };

    private static readonly Dictionary<SKEncodedImageFormat, ImageFormat> FormatsByEncodedFormat = new()
    {
        [SKEncodedImageFormat.Jpeg] = ImageFormat.Jpeg,
        [SKEncodedImageFormat.Png] = ImageFormat.Png,
        [SKEncodedImageFormat.Webp] = ImageFormat.Webp
    };

    private readonly FileStorageOptions _options;
    private readonly string _rootPath;
    private readonly string _requestPath;
    private readonly HashSet<string> _allowedExtensions;

    public LocalFileStorageService(IOptions<FileStorageOptions> options, IHostEnvironment environment)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(environment);

        _options = options.Value;

        var configuredRootPath = string.IsNullOrWhiteSpace(_options.RootPath)
            ? FileStorageOptions.DefaultRootPath
            : _options.RootPath;

        _rootPath = Path.IsPathRooted(configuredRootPath)
            ? Path.GetFullPath(configuredRootPath)
            : Path.GetFullPath(Path.Combine(environment.ContentRootPath, configuredRootPath));

        var configuredRequestPath = string.IsNullOrWhiteSpace(_options.RequestPath)
            ? FileStorageOptions.DefaultRequestPath
            : _options.RequestPath;

        _requestPath = "/" + configuredRequestPath.Trim('/');

        _allowedExtensions = new HashSet<string>(
            _options.AllowedExtensions is { Length: > 0 }
                ? _options.AllowedExtensions
                : [".jpg", ".jpeg", ".png", ".webp"],
            StringComparer.OrdinalIgnoreCase);
    }

    public async Task<StoredFileDto> SaveFileAsync(FileUploadRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Content);

        cancellationToken.ThrowIfCancellationRequested();

        var category = ResolveCategory(request.Category);
        var format = ResolveFormat(request.OriginalFileName, request.ContentType);

        var maxFileSizeBytes = _options.MaxFileSizeBytes > 0
            ? _options.MaxFileSizeBytes
            : FileStorageOptions.DefaultMaxFileSizeBytes;

        var webpQuality = _options.WebpQuality is >= 1 and <= 100
            ? _options.WebpQuality
            : FileStorageOptions.DefaultWebpQuality;

        var maxImageDimension = _options.MaxImageDimension > 0
            ? _options.MaxImageDimension
            : FileStorageOptions.DefaultMaxImageDimension;

        var maxSourceDimension = _options.MaxSourceDimension > 0
            ? _options.MaxSourceDimension
            : FileStorageOptions.DefaultMaxSourceDimension;

        if (request.Content.CanSeek && request.Content.Length == 0)
        {
            throw new UnsupportedFileTypeException("The uploaded file is empty.");
        }

        if (request.Content.CanSeek && request.Content.Length > maxFileSizeBytes)
        {
            throw new FileSizeExceededException(
                $"The uploaded file exceeds the maximum allowed size of {maxFileSizeBytes} bytes.");
        }

        var directory = Path.Combine(_rootPath, category);
        Directory.CreateDirectory(directory);

        var baseName = Guid.NewGuid().ToString("N");
        var temporaryPath = Path.Combine(directory, $"{baseName}.tmp");
        var finalPath = Path.Combine(directory, baseName + WebpExtension);

        try
        {
            await using var upload = new MemoryStream();
            await CopyWithLimitAsync(request.Content, upload, maxFileSizeBytes, cancellationToken);

            if (upload.Length == 0)
            {
                throw new UnsupportedFileTypeException("The uploaded file is empty.");
            }

            var bytesWritten = WriteWebp(
                upload,
                format,
                temporaryPath,
                webpQuality,
                maxImageDimension,
                maxSourceDimension,
                cancellationToken);

            File.Move(temporaryPath, finalPath);

            return new StoredFileDto(
                $"{_requestPath}/{category}/{baseName}{WebpExtension}",
                Path.GetFileName(finalPath),
                bytesWritten);
        }
        catch
        {
            TryDelete(temporaryPath);
            throw;
        }
    }

    private static string ResolveCategory(string? category)
    {
        if (!string.IsNullOrWhiteSpace(category)
            && SupportedCategories.TryGetValue(category.Trim(), out var resolvedCategory))
        {
            return resolvedCategory;
        }

        throw new InvalidStorageCategoryException(
            $"Unsupported storage category '{category}'. Allowed categories: Kosts, Rooms.");
    }

    private ImageFormat ResolveFormat(string? originalFileName, string? contentType)
    {
        var extension = Path.GetExtension(originalFileName ?? string.Empty);

        if (string.IsNullOrEmpty(extension))
        {
            throw new UnsupportedFileTypeException(
                "The uploaded file must have a .jpg, .jpeg, .png or .webp extension.");
        }

        if (!_allowedExtensions.Contains(extension))
        {
            throw new UnsupportedFileTypeException(
                $"File extension '{extension}' is not allowed. Allowed extensions: "
                + string.Join(", ", _allowedExtensions.OrderBy(ext => ext, StringComparer.OrdinalIgnoreCase)) + ".");
        }

        if (!FormatsByExtension.TryGetValue(extension, out var formatByExtension))
        {
            throw new UnsupportedFileTypeException("Only JPG, PNG and WebP images are supported.");
        }

        if (!string.IsNullOrWhiteSpace(contentType)
            && (!FormatsByContentType.TryGetValue(contentType, out var formatByContentType)
                || formatByContentType != formatByExtension))
        {
            throw new UnsupportedFileTypeException(
                "The file extension does not match the declared content type.");
        }

        return formatByExtension;
    }

    private static async Task CopyWithLimitAsync(
        Stream source,
        Stream destination,
        long maxFileSizeBytes,
        CancellationToken cancellationToken)
    {
        var buffer = ArrayPool<byte>.Shared.Rent(CopyBufferSize);
        try
        {
            long totalBytes = 0;
            int bytesRead;

            while ((bytesRead = await source.ReadAsync(
                       buffer.AsMemory(0, CopyBufferSize), cancellationToken)) > 0)
            {
                totalBytes += bytesRead;

                if (totalBytes > maxFileSizeBytes)
                {
                    throw new FileSizeExceededException(
                        $"The uploaded file exceeds the maximum allowed size of {maxFileSizeBytes} bytes.");
                }

                await destination.WriteAsync(
                    buffer.AsMemory(0, bytesRead), cancellationToken);
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    /// <summary>
    /// Decodes the upload, downscales it when needed and writes it to <paramref name="destinationPath"/>
    /// as a lossy WebP. Returns the encoded size in bytes.
    /// </summary>
    private static long WriteWebp(
        MemoryStream source,
        ImageFormat format,
        string destinationPath,
        int webpQuality,
        int maxImageDimension,
        int maxSourceDimension,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        source.Position = 0;

        using var codec = SKCodec.Create(source)
                          ?? throw new UnsupportedFileTypeException("The file content is not a valid image.");

        if (!FormatsByEncodedFormat.TryGetValue(codec.EncodedFormat, out var detectedFormat)
            || detectedFormat != format)
        {
            throw new UnsupportedFileTypeException(
                $"The file content is not a valid {format.ToString().ToUpperInvariant()} image.");
        }

        var sourceInfo = codec.Info;
        if (sourceInfo.Width > maxSourceDimension || sourceInfo.Height > maxSourceDimension)
        {
            throw new UnsupportedFileTypeException(
                $"The image dimensions exceed the maximum allowed size of {maxSourceDimension} pixels per side.");
        }

        using var decoded = SKBitmap.Decode(codec)
                            ?? throw new UnsupportedFileTypeException(
                                "The file content could not be decoded as an image.");

        using var bitmap = ScaleToFit(decoded, maxImageDimension);
        using var pixels = bitmap.PeekPixels()
                           ?? throw new UnsupportedFileTypeException(
                               "The file content could not be decoded as an image.");

        using var encoded = SKWebpEncoder.Encode(
                                pixels,
                                new SKWebpEncoderOptions(SKWebpEncoderCompression.Lossy, webpQuality))
                            ?? throw new InvalidOperationException(
                                "The image could not be encoded as WebP.");

        cancellationToken.ThrowIfCancellationRequested();

        using (var target = new FileStream(
                   destinationPath,
                   FileMode.CreateNew,
                   FileAccess.Write,
                   FileShare.None,
                   CopyBufferSize,
                   FileOptions.Asynchronous))
        {
            encoded.SaveTo(target);
        }

        return encoded.Size;
    }

    /// <summary>
    /// Returns a bitmap whose longest edge is at most <paramref name="maxDimension"/>.
    /// The caller owns the returned bitmap.
    /// </summary>
    private static SKBitmap ScaleToFit(SKBitmap source, int maxDimension)
    {
        var longestEdge = Math.Max(source.Width, source.Height);

        if (longestEdge <= maxDimension)
        {
            return source.Copy() ?? throw new UnsupportedFileTypeException(
                "The file content could not be decoded as an image.");
        }

        var scale = (double)maxDimension / longestEdge;
        var width = Math.Max(1, (int)Math.Round(source.Width * scale));
        var height = Math.Max(1, (int)Math.Round(source.Height * scale));

        return source.Resize(
                   new SKImageInfo(width, height, source.ColorType, source.AlphaType),
                   new SKSamplingOptions(SKCubicResampler.Mitchell))
               ?? throw new InvalidOperationException("The image could not be resized.");
    }

    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (IOException)
        {
            // Best-effort cleanup: a leftover temp file must not mask the original failure.
        }
        catch (UnauthorizedAccessException)
        {
            // Best-effort cleanup: a leftover temp file must not mask the original failure.
        }
    }
}
