using System.Buffers;
using KostFinder.Application.Common.Exceptions;
using KostFinder.Application.Configurations;
using KostFinder.Application.DTOs.Files;
using KostFinder.Application.Interfaces.Services;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace KostFinder.Infrastructure.Services;

/// <summary>
/// Stores images on the local file system under a unique GUID name and returns a public,
/// relative URL served by the API static files middleware.
/// </summary>
public sealed class LocalFileStorageService : IFileStorageService
{
    private const int CopyBufferSize = 81920;
    private const int SignatureLength = 12;

    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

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

        var category = ResolveCategory(request.Category);
        var format = ResolveFormat(request.OriginalFileName, request.ContentType);
        var maxFileSizeBytes = _options.MaxFileSizeBytes > 0
            ? _options.MaxFileSizeBytes
            : FileStorageOptions.DefaultMaxFileSizeBytes;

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
        var finalPath = Path.Combine(directory, baseName + ToExtension(format));

        try
        {
            long bytesWritten;
            await using (var target = new FileStream(
                             temporaryPath,
                             FileMode.CreateNew,
                             FileAccess.Write,
                             FileShare.None,
                             CopyBufferSize,
                             FileOptions.Asynchronous))
            {
                bytesWritten = await CopyWithLimitAsync(
                    request.Content, target, maxFileSizeBytes, cancellationToken);
            }

            if (bytesWritten == 0)
            {
                throw new UnsupportedFileTypeException("The uploaded file is empty.");
            }

            await ValidateSignatureAsync(temporaryPath, format, cancellationToken);

            File.Move(temporaryPath, finalPath);

            return new StoredFileDto(
                $"{_requestPath}/{category}/{baseName}{ToExtension(format)}",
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
        var extension = Path.GetExtension(originalFileName ?? string.Empty).ToLowerInvariant();

        if (!string.IsNullOrWhiteSpace(extension) && !_allowedExtensions.Contains(extension))
        {
            throw new UnsupportedFileTypeException(
                $"File extension '{extension}' is not allowed. Allowed extensions: {string.Join(", ", _allowedExtensions)}.");
        }

        var hasContentType = !string.IsNullOrWhiteSpace(contentType)
            && FormatsByContentType.TryGetValue(contentType.Trim(), out _);
        var contentTypeFormat = hasContentType ? FormatsByContentType[contentType!.Trim()] : default;

        var hasExtension = !string.IsNullOrWhiteSpace(extension)
            && FormatsByExtension.TryGetValue(extension, out _);
        var extensionFormat = hasExtension ? FormatsByExtension[extension] : default;

        if (!hasContentType && !hasExtension)
        {
            throw new UnsupportedFileTypeException("Only JPG, PNG and WebP images are supported.");
        }

        if (hasContentType && hasExtension && contentTypeFormat != extensionFormat)
        {
            throw new UnsupportedFileTypeException(
                "The file extension does not match the declared content type.");
        }

        return hasContentType ? contentTypeFormat : extensionFormat;
    }

    private static async Task<long> CopyWithLimitAsync(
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

            return totalBytes;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    private static async Task ValidateSignatureAsync(
        string path,
        ImageFormat format,
        CancellationToken cancellationToken)
    {
        var header = new byte[SignatureLength];
        int bytesRead;

        await using (var stream = new FileStream(
                         path,
                         FileMode.Open,
                         FileAccess.Read,
                         FileShare.Read,
                         SignatureLength,
                         FileOptions.Asynchronous))
        {
            bytesRead = await stream.ReadAsync(header.AsMemory(), cancellationToken);
        }

        if (!HasValidSignature(header.AsSpan(0, bytesRead), format))
        {
            throw new UnsupportedFileTypeException(
                $"The file content is not a valid {format.ToString().ToUpperInvariant()} image.");
        }
    }

    private static bool HasValidSignature(ReadOnlySpan<byte> header, ImageFormat format)
    {
        return format switch
        {
            ImageFormat.Jpeg => header.Length >= 3
                                && header[0] == 0xFF
                                && header[1] == 0xD8
                                && header[2] == 0xFF,
            ImageFormat.Png => header.Length >= PngSignature.Length
                               && header[..PngSignature.Length].SequenceEqual(PngSignature),
            ImageFormat.Webp => header.Length >= 12
                                && header[..4].SequenceEqual("RIFF"u8)
                                && header[8..12].SequenceEqual("WEBP"u8),
            _ => false
        };
    }

    private static string ToExtension(ImageFormat format)
    {
        return format switch
        {
            ImageFormat.Jpeg => ".jpg",
            ImageFormat.Png => ".png",
            ImageFormat.Webp => ".webp",
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, "Unsupported image format.")
        };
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

    private enum ImageFormat
    {
        Jpeg,
        Png,
        Webp
    }
}
