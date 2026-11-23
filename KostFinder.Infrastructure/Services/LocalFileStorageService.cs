using System.Buffers;
using System.Collections.Concurrent;
using KostFinder.Application.Common.Helpers;
using KostFinder.Application.Common.Result;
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

    /// <summary>Folder under the storage root that holds the uploaded images, one subfolder per category.</summary>
    private const string StorageSubfolderName = "temp";

    /// <summary>Spool folder next to the storage root; partially written uploads never live inside the root.</summary>
    private const string SpoolDirectoryName = "tmp";
    private const string StagingFileExtension = ".staging";
    private const string ThumbnailSuffix = "_thumb";

    /// <summary>
    /// Sizes of the two files produced from a single upload.
    /// </summary>
    private readonly record struct EncodedSizes(long SizeBytes, long ThumbnailSizeBytes);

    private enum ImageFormat
    {
        Jpeg,
        Png,
        Webp
    }

    /// <summary>
    /// One gate per stored photo. Publishing a replacement renames the image and its thumbnail inside the
    /// gate, and serving a photo takes the same gate, so a reader never observes a half-swapped pair.
    /// </summary>
    private readonly ConcurrentDictionary<string, SemaphoreSlim> _photoGates = new(
        StringComparer.OrdinalIgnoreCase
    );

    /// <summary>
    ///     Returns the gate that guards one stored photo and its thumbnail. The thumbnail name resolves to the
    ///     same gate as the image it belongs to.
    /// </summary>
    internal SemaphoreSlim PhotoGateFor(string category, string fileName)
    {
        var baseName = Path.GetFileNameWithoutExtension(fileName ?? string.Empty);
        if (baseName.EndsWith(ThumbnailSuffix, StringComparison.Ordinal))
        {
            baseName = baseName[..^ThumbnailSuffix.Length];
        }

        return _photoGates.GetOrAdd($"{category}/{baseName}", _ => new SemaphoreSlim(1, 1));
    }

    private static readonly Dictionary<string, string> SupportedCategories = new(
        StringComparer.OrdinalIgnoreCase
    )
    {
        ["kosts"] = "kosts",
        ["rooms"] = "rooms",
        ["reviews"] = "reviews",
    };

    private static readonly Dictionary<string, ImageFormat> FormatsByContentType = new(
        StringComparer.OrdinalIgnoreCase
    )
    {
        ["image/jpeg"] = ImageFormat.Jpeg,
        ["image/jpg"] = ImageFormat.Jpeg,
        ["image/png"] = ImageFormat.Png,
        ["image/webp"] = ImageFormat.Webp,
    };

    private static readonly Dictionary<string, ImageFormat> FormatsByExtension = new(
        StringComparer.OrdinalIgnoreCase
    )
    {
        [".jpg"] = ImageFormat.Jpeg,
        [".jpeg"] = ImageFormat.Jpeg,
        [".png"] = ImageFormat.Png,
        [".webp"] = ImageFormat.Webp,
    };

    private static readonly Dictionary<SKEncodedImageFormat, ImageFormat> FormatsByEncodedFormat =
        new()
        {
            [SKEncodedImageFormat.Jpeg] = ImageFormat.Jpeg,
            [SKEncodedImageFormat.Png] = ImageFormat.Png,
            [SKEncodedImageFormat.Webp] = ImageFormat.Webp,
        };

    private readonly FileStorageOptions _options;
    private readonly string _rootPath;
    private readonly string _spoolPath;
    private readonly string _requestPath;
    private readonly HashSet<string> _allowedExtensions;

    public LocalFileStorageService(
        IOptions<FileStorageOptions> options,
        IHostEnvironment environment
    )
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(environment);

        _options = options.Value;

        var configuredRootPath = string.IsNullOrWhiteSpace(_options.RootPath)
            ? FileStorageOptions.Defaults.RootPath
            : _options.RootPath;

        _rootPath = Path.IsPathRooted(configuredRootPath)
            ? Path.GetFullPath(configuredRootPath)
            : Path.GetFullPath(Path.Combine(environment.ContentRootPath, configuredRootPath));

        // Spooled uploads live next to the served root, never inside it, so a partially written
        // file is never reachable through the static files middleware.
        _spoolPath = Path.Combine(
            Path.GetDirectoryName(_rootPath) ?? _rootPath,
            SpoolDirectoryName
        );

        var configuredRequestPath = string.IsNullOrWhiteSpace(_options.RequestPath)
            ? FileStorageOptions.Defaults.RequestPath
            : _options.RequestPath;

        _requestPath = "/" + configuredRequestPath.Trim('/');

        _allowedExtensions = new HashSet<string>(
            _options.AllowedExtensions is { Length: > 0 }
                ? _options.AllowedExtensions
                : [".jpg", ".jpeg", ".png", ".webp"],
            StringComparer.OrdinalIgnoreCase
        );
    }

    public async Task<ServiceResult<StoredFileDto>> SaveFileAsync(
        FileUploadRequest request,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Content);

        cancellationToken.ThrowIfCancellationRequested();

        var category = ResolveCategory(request.Category);
        if (!category.IsSuccess)
        {
            return Failure(category.Message!);
        }

        var format = ResolveFormat(request.OriginalFileName, request.ContentType);
        if (!format.IsSuccess)
        {
            return Failure(format.Message!);
        }

        var maxFileSizeBytes =
            _options.MaxFileSizeBytes > 0
                ? _options.MaxFileSizeBytes
                : FileStorageOptions.Defaults.MaxFileSizeBytes;

        var webpQuality = _options.WebpQuality is >= 1 and <= 100
            ? _options.WebpQuality
            : FileStorageOptions.Defaults.WebpQuality;

        var maxImageDimension =
            _options.MaxImageDimension > 0
                ? _options.MaxImageDimension
                : FileStorageOptions.Defaults.MaxImageDimension;

        var maxSourceDimension =
            _options.MaxSourceDimension > 0
                ? _options.MaxSourceDimension
                : FileStorageOptions.Defaults.MaxSourceDimension;

        var thumbnailQuality = _options.ThumbnailWebpQuality is >= 1 and <= 100
            ? _options.ThumbnailWebpQuality
            : FileStorageOptions.Defaults.ThumbnailWebpQuality;

        var thumbnailMaxDimension =
            _options.ThumbnailMaxDimension > 0
                ? _options.ThumbnailMaxDimension
                : FileStorageOptions.Defaults.ThumbnailMaxDimension;

        switch (request.Content.CanSeek)
        {
            case true when request.Content.Length == 0:
                return Failure("The uploaded file is empty.");
            case true when request.Content.Length > maxFileSizeBytes:
                return Failure(SizeExceededMessage(maxFileSizeBytes));
        }

        var directory = Path.Combine(_rootPath, StorageSubfolderName, category.Data!);
        Directory.CreateDirectory(directory);
        Directory.CreateDirectory(_spoolPath);

        var baseName = Guid.NewGuid().ToString("N");
        var uploadPath = Path.Combine(_spoolPath, $"{baseName}.upload");
        var imageName = baseName + WebpExtension;
        var thumbnailName = baseName + ThumbnailSuffix + WebpExtension;

        // The encoded WebP is staged in the spool folder and published into the category folder under its
        // final .webp name, so a reader never sees a partially written image.
        var stagedImagePath = Path.Combine(_spoolPath, imageName + StagingFileExtension);
        var stagedThumbnailPath = Path.Combine(_spoolPath, thumbnailName + StagingFileExtension);
        var storedImagePath = Path.Combine(directory, imageName);
        var storedThumbnailPath = Path.Combine(directory, thumbnailName);

        try
        {
            // Every upload is spooled to a temporary file first; it is the only source used for
            // decoding, so the WebP conversion always runs against the bytes actually received.
            var copiedBytes = await CopyWithLimitAsync(
                request.Content,
                uploadPath,
                maxFileSizeBytes,
                cancellationToken
            );

            if (copiedBytes < 0)
            {
                return Failure(SizeExceededMessage(maxFileSizeBytes));
            }

            if (copiedBytes == 0)
            {
                return Failure("The uploaded file is empty.");
            }

            var bytesWritten = await ConvertToWebpAsync(
                uploadPath,
                stagedImagePath,
                stagedThumbnailPath,
                format.Data,
                webpQuality,
                thumbnailQuality,
                maxImageDimension,
                thumbnailMaxDimension,
                maxSourceDimension,
                cancellationToken
            );

            if (!bytesWritten.IsSuccess)
            {
                TryDelete(stagedImagePath);
                TryDelete(stagedThumbnailPath);
                return Failure(bytesWritten.Message!);
            }

            File.Move(stagedImagePath, storedImagePath);
            File.Move(stagedThumbnailPath, storedThumbnailPath);

            return ServiceResult<StoredFileDto>.Success(
                new StoredFileDto(
                    $"{_requestPath}/{StorageSubfolderName}/{category.Data}/{imageName}",
                    imageName,
                    bytesWritten.Data.SizeBytes,
                    $"{_requestPath}/{StorageSubfolderName}/{category.Data}/{thumbnailName}",
                    thumbnailName,
                    bytesWritten.Data.ThumbnailSizeBytes
                )
            );
        }
        finally
        {
            TryDelete(uploadPath);
            TryDelete(stagedImagePath);
            TryDelete(stagedThumbnailPath);
        }
    }

    public async Task<ServiceResult<StoredFileDto>> ReplaceFileAsync(
        FileUploadRequest request,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.Content);

        cancellationToken.ThrowIfCancellationRequested();

        var category = ResolveCategory(request.Category);
        if (!category.IsSuccess)
        {
            return Failure(category.Message!);
        }

        var imageName = Path.GetFileName(fileName ?? string.Empty);
        if (
            !ImagePathValidatorHelper.IsStrictStoredWebpFileName(
                imageName,
                requireThumbnail: false
            )
        )
        {
            return Failure($"'{fileName}' is not a valid image name.");
        }

        var directory = Path.Combine(_rootPath, StorageSubfolderName, category.Data!);
        var baseName = imageName[..^WebpExtension.Length];
        var thumbnailName = baseName + ThumbnailSuffix + WebpExtension;
        var targetImagePath = Path.Combine(directory, imageName);
        var targetThumbnailPath = Path.Combine(directory, thumbnailName);

        // The new pair is fully encoded before anything is published, so the swap is the only critical part.
        var stored = await SaveFileAsync(request, cancellationToken);
        if (!stored.IsSuccess)
        {
            return stored;
        }

        var newImagePath = Path.Combine(directory, stored.Data!.FileName);
        var newThumbnailPath = Path.Combine(directory, stored.Data.ThumbnailFileName);

        var gate = PhotoGateFor(category.Data!, imageName);
        await gate.WaitAsync(cancellationToken);
        try
        {
            // A replacement only makes sense for an image that is already stored with its thumbnail.
            if (!File.Exists(targetImagePath) || !File.Exists(targetThumbnailPath))
            {
                return Failure(
                    $"The image '{imageName}' was not found.",
                    ServiceErrorType.NotFound
                );
            }

            // Renaming the freshly stored pair onto the existing names keeps the previous URLs valid. Both
            // renames run inside the photo gate, so readers of this photo wait for the whole pair.
            File.Move(newImagePath, targetImagePath, overwrite: true);
            File.Move(newThumbnailPath, targetThumbnailPath, overwrite: true);
        }
        finally
        {
            TryDelete(newImagePath);
            TryDelete(newThumbnailPath);
            gate.Release();
        }

        return ServiceResult<StoredFileDto>.Success(
            new StoredFileDto(
                $"{_requestPath}/{StorageSubfolderName}/{category.Data}/{imageName}",
                imageName,
                stored.Data.SizeBytes,
                $"{_requestPath}/{StorageSubfolderName}/{category.Data}/{thumbnailName}",
                thumbnailName,
                stored.Data.ThumbnailSizeBytes
            )
        );
    }

    private static ServiceResult<StoredFileDto> Failure(
        string message,
        ServiceErrorType errorType = ServiceErrorType.Validation
    ) => ServiceResult<StoredFileDto>.Failure(message, errorType);

    public async Task<ServiceResult<StoredImageDto>> GetImageAsync(
        string category,
        string fileName,
        CancellationToken cancellationToken = default
    )
    {
        var resolvedCategory = ResolveCategory(category);
        if (!resolvedCategory.IsSuccess)
        {
            return ServiceResult<StoredImageDto>.Failure(
                resolvedCategory.Message!,
                ServiceErrorType.Validation
            );
        }

        var imageName = Path.GetFileName(fileName ?? string.Empty);
        if (!ImagePathValidatorHelper.IsStrictStoredWebpFileName(imageName))
        {
            return ServiceResult<StoredImageDto>.Failure(
                $"'{fileName}' is not a valid image name.",
                ServiceErrorType.Validation
            );
        }

        var storedPath = Path.Combine(
            _rootPath,
            StorageSubfolderName,
            resolvedCategory.Data!,
            imageName
        );

        // The photo gate keeps a read from landing between the two renames of a replacement.
        var gate = PhotoGateFor(resolvedCategory.Data!, imageName);
        await gate.WaitAsync(cancellationToken);
        try
        {
            if (!File.Exists(storedPath))
            {
                return ServiceResult<StoredImageDto>.Failure(
                    $"The image '{imageName}' was not found.",
                    ServiceErrorType.NotFound
                );
            }

            var content = await ReadWebpAsync(storedPath, cancellationToken);
            if (content is null)
            {
                return ServiceResult<StoredImageDto>.Failure(
                    "The stored image is not a readable WebP file.",
                    ServiceErrorType.Validation);
            }

            return ServiceResult<StoredImageDto>.Success(new StoredImageDto(content, "image/webp"));
        }
        finally
        {
            gate.Release();
        }
    }

    public Task<bool> ImageExistsAsync(
        string category,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var resolvedCategory = ResolveCategory(category);
        if (!resolvedCategory.IsSuccess)
        {
            return Task.FromResult(false);
        }

        var imageName = Path.GetFileName(fileName ?? string.Empty);
        if (!ImagePathValidatorHelper.IsStrictStoredWebpFileName(imageName))
        {
            return Task.FromResult(false);
        }

        var storedPath = Path.Combine(
            _rootPath,
            StorageSubfolderName,
            resolvedCategory.Data!,
            imageName);

        return Task.FromResult(File.Exists(storedPath));
    }

    public Task<ServiceResult<IReadOnlyList<ImagePathPairDto>>> PromoteTempImagesAsync(
        string category,
        IReadOnlyList<ImagePathPairDto> images,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(images);
        cancellationToken.ThrowIfCancellationRequested();

        var resolvedCategory = ResolveCategory(category);
        if (!resolvedCategory.IsSuccess)
        {
            return Task.FromResult(
                ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                    resolvedCategory.Message!,
                    ServiceErrorType.Validation
                )
            );
        }

        if (images.Count == 0)
        {
            return Task.FromResult(
                ServiceResult<IReadOnlyList<ImagePathPairDto>>.Success(
                    Array.Empty<ImagePathPairDto>()
                )
            );
        }

        var categoryName = resolvedCategory.Data!;
        var tempPrefix = $"{_requestPath}/{StorageSubfolderName}/{categoryName}/";
        var permanentPrefix = $"{_requestPath}/{categoryName}/";
        var tempDirectory = Path.Combine(_rootPath, StorageSubfolderName, categoryName);
        var permanentDirectory = Path.Combine(_rootPath, categoryName);

        var promotedPairs = new List<ImagePathPairDto>(images.Count);
        var pendingMoves = new List<(string SourcePath, string DestPath)>();
        var scheduledSources = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var pair in images)
        {
            var resolvedImage = ResolvePromotionPath(
                pair.ImagePath,
                isThumbnail: false,
                tempPrefix,
                permanentPrefix,
                tempDirectory,
                permanentDirectory,
                pendingMoves,
                scheduledSources
            );
            if (!resolvedImage.IsSuccess)
            {
                return Task.FromResult(
                    ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                        resolvedImage.Message!,
                        ServiceErrorType.Validation
                    )
                );
            }

            var resolvedThumbnail = ResolvePromotionPath(
                pair.ThumbnailPath,
                isThumbnail: true,
                tempPrefix,
                permanentPrefix,
                tempDirectory,
                permanentDirectory,
                pendingMoves,
                scheduledSources
            );
            if (!resolvedThumbnail.IsSuccess)
            {
                return Task.FromResult(
                    ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                        resolvedThumbnail.Message!,
                        ServiceErrorType.Validation
                    )
                );
            }

            promotedPairs.Add(new ImagePathPairDto(resolvedImage.Data!, resolvedThumbnail.Data!));
        }

        if (pendingMoves.Count > 0)
        {
            Directory.CreateDirectory(permanentDirectory);
            var completedMoves = new List<(string SourcePath, string DestPath)>(pendingMoves.Count);

            try
            {
                foreach (var (sourcePath, destPath) in pendingMoves)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    File.Move(sourcePath, destPath, overwrite: true);
                    completedMoves.Add((sourcePath, destPath));
                }
            }
            catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
            {
                // The scheduled cleanup can prune a temporary image between the existence check and the
                // move. The upload is simply gone, so the caller can answer with a fresh upload instead
                // of the request failing with a server error.
                RollBackMoves(completedMoves);

                return Task.FromResult(
                    ServiceResult<IReadOnlyList<ImagePathPairDto>>.Failure(
                        "A temporary image was removed before it could be stored. Upload the photo again.",
                        ServiceErrorType.Validation
                    )
                );
            }
            catch
            {
                RollBackMoves(completedMoves);
                throw;
            }
        }

        return Task.FromResult(
            ServiceResult<IReadOnlyList<ImagePathPairDto>>.Success(promotedPairs)
        );
    }

    public Task<ServiceResult<int>> RestoreTempImagesAsync(
        string category,
        IEnumerable<string> permanentPaths,
        CancellationToken cancellationToken = default
    )
    {
        ArgumentNullException.ThrowIfNull(permanentPaths);
        cancellationToken.ThrowIfCancellationRequested();

        var resolvedCategory = ResolveCategory(category);
        if (!resolvedCategory.IsSuccess)
        {
            return Task.FromResult(
                ServiceResult<int>.Failure(resolvedCategory.Message!, ServiceErrorType.Validation)
            );
        }

        var categoryName = resolvedCategory.Data!;
        var permanentPrefix = $"{_requestPath}/{categoryName}/";
        var tempDirectory = Path.Combine(_rootPath, StorageSubfolderName, categoryName);
        var permanentDirectory = Path.Combine(_rootPath, categoryName);

        var restoredCount = 0;
        foreach (var permanentPath in permanentPaths)
        {
            cancellationToken.ThrowIfCancellationRequested();

            // Promotion keeps the file name, so the permanent name is also the name it had in staging.
            var fileName = ImagePathValidatorHelper.ExtractStrictStoredWebpFileName(
                permanentPath,
                permanentPrefix
            );
            if (fileName is null)
            {
                continue;
            }

            var sourcePath = Path.Combine(permanentDirectory, fileName);
            if (!File.Exists(sourcePath))
            {
                continue;
            }

            try
            {
                Directory.CreateDirectory(tempDirectory);
                TryMoveBack(sourcePath, Path.Combine(tempDirectory, fileName));

                // A failed move leaves the file where it was, so the source is the proof it moved.
                if (!File.Exists(sourcePath))
                {
                    restoredCount++;
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        return Task.FromResult(ServiceResult<int>.Success(restoredCount));
    }

    private static ServiceResult<string> ResolvePromotionPath(
        string? rawPath,
        bool isThumbnail,
        string tempPrefix,
        string permanentPrefix,
        string tempDirectory,
        string permanentDirectory,
        List<(string SourcePath, string DestPath)> pendingMoves,
        HashSet<string> scheduledSources
    )
    {
        var tempFileName = ImagePathValidatorHelper.ExtractStrictStoredWebpFileName(
            rawPath,
            tempPrefix,
            requireThumbnail: isThumbnail
        );
        if (tempFileName is not null)
        {
            var normalizedFileName = tempFileName.ToLowerInvariant();
            var sourcePath = Path.Combine(tempDirectory, normalizedFileName);
            if (!File.Exists(sourcePath))
            {
                return ServiceResult<string>.Failure(
                    $"Temporary image '{rawPath?.Trim()}' was not found.",
                    ServiceErrorType.Validation
                );
            }

            if (scheduledSources.Add(sourcePath))
            {
                pendingMoves.Add(
                    (sourcePath, Path.Combine(permanentDirectory, normalizedFileName))
                );
            }

            return ServiceResult<string>.Success($"{permanentPrefix}{normalizedFileName}");
        }

        var permanentFileName = ImagePathValidatorHelper.ExtractStrictStoredWebpFileName(
            rawPath,
            permanentPrefix,
            requireThumbnail: isThumbnail
        );
        if (permanentFileName is not null)
        {
            return ServiceResult<string>.Success(
                $"{permanentPrefix}{permanentFileName.ToLowerInvariant()}"
            );
        }

        if (!string.IsNullOrWhiteSpace(rawPath) &&
            (rawPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
             rawPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase)))
        {
            return ServiceResult<string>.Success(rawPath.Trim());
        }

        return ServiceResult<string>.Failure(
            $"Image path '{rawPath?.Trim()}' is not a valid path under '{tempPrefix}' or '{permanentPrefix}'.",
            ServiceErrorType.Validation
        );
    }

    private static void TryMoveBack(string destPath, string sourcePath)
    {
        try
        {
            if (File.Exists(destPath))
            {
                File.Move(destPath, sourcePath, overwrite: true);
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    /// <summary>
    ///     Undoes the moves that already happened, newest first, so a failed promotion leaves the
    ///     images where they were.
    /// </summary>
    private static void RollBackMoves(List<(string SourcePath, string DestPath)> completedMoves)
    {
        for (var i = completedMoves.Count - 1; i >= 0; i--)
        {
            var (sourcePath, destPath) = completedMoves[i];
            TryMoveBack(destPath, sourcePath);
        }
    }

    /// <summary>
    /// Reads a stored `.webp` file, proves its content is WebP and returns those bytes for delivery.
    /// Returns <c>null</c> when the file is not a readable WebP image.
    /// </summary>
    private static async Task<byte[]?> ReadWebpAsync(
        string storedPath,
        CancellationToken cancellationToken
    )
    {
        // The stored bytes are read first: an SKCodec created from a stream owns and closes that stream,
        // so validation runs against a copy of the content instead of the file handle.
        var content = await File.ReadAllBytesAsync(storedPath, cancellationToken);

        using var data = SKData.CreateCopy(content);
        using var codec = SKCodec.Create(data);

        return codec is not null && codec.EncodedFormat == SKEncodedImageFormat.Webp
            ? content
            : null;
    }

    private static string SizeExceededMessage(long maxFileSizeBytes) =>
        $"The uploaded file exceeds the maximum allowed size of {maxFileSizeBytes} bytes.";

    private static ServiceResult<string> ResolveCategory(string? category)
    {
        if (
            !string.IsNullOrWhiteSpace(category)
            && SupportedCategories.TryGetValue(category.Trim(), out var resolvedCategory)
        )
        {
            return ServiceResult<string>.Success(resolvedCategory);
        }

        return ServiceResult<string>.Failure(
            $"Unsupported storage category '{category}'. Allowed categories: kosts, rooms, reviews.",
            ServiceErrorType.Validation
        );
    }

    private ServiceResult<ImageFormat> ResolveFormat(string? originalFileName, string? contentType)
    {
        var extension = Path.GetExtension(originalFileName ?? string.Empty);

        if (string.IsNullOrEmpty(extension))
        {
            return ServiceResult<ImageFormat>.Failure(
                "The uploaded file must have a .jpg, .jpeg, .png or .webp extension.",
                ServiceErrorType.Validation
            );
        }

        if (!_allowedExtensions.Contains(extension))
        {
            return ServiceResult<ImageFormat>.Failure(
                $"File extension '{extension}' is not allowed. Allowed extensions: "
                    + string.Join(
                        ", ",
                        _allowedExtensions.OrderBy(ext => ext, StringComparer.OrdinalIgnoreCase)
                    )
                    + ".",
                ServiceErrorType.Validation
            );
        }

        if (!FormatsByExtension.TryGetValue(extension, out var formatByExtension))
        {
            return ServiceResult<ImageFormat>.Failure(
                "Only JPG, PNG and WebP images are supported.",
                ServiceErrorType.Validation
            );
        }

        if (
            !string.IsNullOrWhiteSpace(contentType)
            && (
                !FormatsByContentType.TryGetValue(contentType, out var formatByContentType)
                || formatByContentType != formatByExtension
            )
        )
        {
            return ServiceResult<ImageFormat>.Failure(
                "The file extension does not match the declared content type.",
                ServiceErrorType.Validation
            );
        }

        return ServiceResult<ImageFormat>.Success(formatByExtension);
    }

    /// <summary>
    /// Spools <paramref name="source"/> into <paramref name="destinationPath"/> while enforcing the size limit.
    /// Returns the number of bytes copied, or <c>-1</c> when the limit is exceeded.
    /// </summary>
    private static async Task<long> CopyWithLimitAsync(
        Stream source,
        string destinationPath,
        long maxFileSizeBytes,
        CancellationToken cancellationToken
    )
    {
        var buffer = ArrayPool<byte>.Shared.Rent(CopyBufferSize);
        try
        {
            long totalBytes = 0;
            int bytesRead;

            await using var destination = new FileStream(
                destinationPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                CopyBufferSize,
                FileOptions.Asynchronous
            );

            while (
                (
                    bytesRead = await source.ReadAsync(
                        buffer.AsMemory(0, CopyBufferSize),
                        cancellationToken
                    )
                ) > 0
            )
            {
                totalBytes += bytesRead;

                if (totalBytes > maxFileSizeBytes)
                {
                    return -1;
                }

                await destination.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken);
            }

            return totalBytes;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }
    }

    /// <summary>
    /// Decodes the spooled upload at <paramref name="sourcePath"/>, then writes two lossy WebP files from the
    /// same decoded bitmap: the image, downscaled to <paramref name="maxImageDimension"/>, and its thumbnail,
    /// downscaled to <paramref name="thumbnailMaxDimension"/>. Both written files are decoded back to prove
    /// the stored bytes really are readable WebP images.
    /// </summary>
    private static async Task<ServiceResult<EncodedSizes>> ConvertToWebpAsync(
        string sourcePath,
        string destinationPath,
        string thumbnailDestinationPath,
        ImageFormat format,
        int webpQuality,
        int thumbnailQuality,
        int maxImageDimension,
        int thumbnailMaxDimension,
        int maxSourceDimension,
        CancellationToken cancellationToken
    )
    {
        cancellationToken.ThrowIfCancellationRequested();

        await using var source = new FileStream(
            sourcePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            CopyBufferSize,
            FileOptions.Asynchronous
        );

        using var codec = SKCodec.Create(source);
        if (codec is null)
        {
            return ServiceResult<EncodedSizes>.Failure(
                "The file content is not a valid image.",
                ServiceErrorType.Validation
            );
        }

        if (
            !FormatsByEncodedFormat.TryGetValue(codec.EncodedFormat, out var detectedFormat)
            || detectedFormat != format
        )
        {
            return ServiceResult<EncodedSizes>.Failure(
                $"The file content is not a valid {format.ToString().ToUpperInvariant()} image.",
                ServiceErrorType.Validation
            );
        }

        var sourceInfo = codec.Info;
        if (sourceInfo.Width > maxSourceDimension || sourceInfo.Height > maxSourceDimension)
        {
            return ServiceResult<EncodedSizes>.Failure(
                $"The image dimensions exceed the maximum allowed size of {maxSourceDimension} pixels per side.",
                ServiceErrorType.Validation
            );
        }

        using var decoded = SKBitmap.Decode(codec);
        if (decoded is null)
        {
            return ServiceResult<EncodedSizes>.Failure(
                "The file content could not be decoded as an image.",
                ServiceErrorType.Validation
            );
        }

        cancellationToken.ThrowIfCancellationRequested();

        var sizeBytes = await WriteWebpAsync(
            decoded,
            destinationPath,
            maxImageDimension,
            webpQuality,
            cancellationToken
        );

        if (sizeBytes is null)
        {
            return ServiceResult<EncodedSizes>.Failure(
                "The uploaded image could not be converted to a valid WebP file.",
                ServiceErrorType.Validation
            );
        }

        var thumbnailSizeBytes = await WriteWebpAsync(
            decoded,
            thumbnailDestinationPath,
            thumbnailMaxDimension,
            thumbnailQuality,
            cancellationToken
        );

        if (thumbnailSizeBytes is null)
        {
            return ServiceResult<EncodedSizes>.Failure(
                "The thumbnail could not be generated as a valid WebP file.",
                ServiceErrorType.Validation
            );
        }

        return ServiceResult<EncodedSizes>.Success(
            new EncodedSizes(sizeBytes.Value, thumbnailSizeBytes.Value)
        );
    }

    /// <summary>
    /// Resizes <paramref name="source"/> so its longest edge is at most <paramref name="maxDimension"/>, writes
    /// it to <paramref name="destinationPath"/> as lossy WebP and decodes the result back. Returns the encoded
    /// size in bytes, or <c>null</c> when the written file is not a readable WebP image.
    /// </summary>
    private static async Task<long?> WriteWebpAsync(
        SKBitmap source,
        string destinationPath,
        int maxDimension,
        int quality,
        CancellationToken cancellationToken
    )
    {
        using var bitmap =
            ScaleToFit(source, maxDimension)
            ?? throw new InvalidOperationException("The image could not be resized.");

        using var pixels =
            bitmap.PeekPixels()
            ?? throw new InvalidOperationException("The image could not be decoded.");

        using var encoded =
            SKWebpEncoder.Encode(
                pixels,
                new SKWebpEncoderOptions(SKWebpEncoderCompression.Lossy, quality)
            ) ?? throw new InvalidOperationException("The image could not be encoded as WebP.");

        cancellationToken.ThrowIfCancellationRequested();

        await using (
            var target = new FileStream(
                destinationPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None,
                CopyBufferSize,
                FileOptions.Asynchronous
            )
        )
        {
            encoded.SaveTo(target);
            await target.FlushAsync(cancellationToken);
        }

        return IsReadableWebp(destinationPath) ? encoded.Size : null;
    }

    private static bool IsReadableWebp(string path)
    {
        using var stored = new FileStream(
            path,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            CopyBufferSize,
            FileOptions.SequentialScan
        );

        using var storedCodec = SKCodec.Create(stored);

        return storedCodec is not null && storedCodec.EncodedFormat == SKEncodedImageFormat.Webp;
    }

    /// <summary>
    /// Returns a bitmap whose longest edge is at most <paramref name="maxDimension"/>.
    /// The caller owns the returned bitmap.
    /// </summary>
    private static SKBitmap? ScaleToFit(SKBitmap source, int maxDimension)
    {
        var longestEdge = Math.Max(source.Width, source.Height);

        if (longestEdge <= maxDimension)
        {
            return source.Copy();
        }

        var scale = (double)maxDimension / longestEdge;
        var width = Math.Max(1, (int)Math.Round(source.Width * scale));
        var height = Math.Max(1, (int)Math.Round(source.Height * scale));

        return source.Resize(
            new SKImageInfo(width, height, source.ColorType, source.AlphaType),
            new SKSamplingOptions(SKCubicResampler.Mitchell)
        );
    }

    /// <summary>
    /// Best-effort removal of a partially written temporary file. The caught I/O errors are
    /// intentionally swallowed: a leftover temp file must not replace the failure returned to the caller.
    /// </summary>
    private static void TryDelete(string path)
    {
        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }

    /// <inheritdoc />
    public Task<ServiceResult<int>> CleanupExpiredTempFilesAsync(
        IReadOnlyCollection<string> referencedPaths,
        TimeSpan? olderThan = null,
        CancellationToken cancellationToken = default
    )
    {
        var cutoffUtc = DateTime.UtcNow - RetentionOrDefault(olderThan);
        var referenced = ToReferenceSet(referencedPaths);
        var deletedCount = 0;

        // 1. Clean temporary image subfolders: _rootPath/temp/{category}/*
        var tempRoot = Path.Combine(_rootPath, StorageSubfolderName);
        if (Directory.Exists(tempRoot))
        {
            try
            {
                foreach (var categoryDir in Directory.EnumerateDirectories(tempRoot))
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    deletedCount += DeleteExpiredFilesInDirectory(
                        categoryDir,
                        cutoffUtc,
                        referenced,
                        cancellationToken
                    );
                }
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
        }

        // 2. Clean spool folder: _spoolPath/*
        if (Directory.Exists(_spoolPath))
        {
            deletedCount += DeleteExpiredFilesInDirectory(
                _spoolPath,
                cutoffUtc,
                referenced,
                cancellationToken
            );
        }

        return Task.FromResult(ServiceResult<int>.Success(deletedCount));
    }

    /// <inheritdoc />
    public Task<ServiceResult<int>> CleanupOrphanedPermanentFilesAsync(
        IReadOnlyCollection<string> referencedPaths,
        TimeSpan? olderThan = null,
        CancellationToken cancellationToken = default
    )
    {
        var cutoffUtc = DateTime.UtcNow - RetentionOrDefault(olderThan);
        var referenced = ToReferenceSet(referencedPaths);
        var deletedCount = 0;

        foreach (var category in SupportedCategories.Values)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var categoryDirectory = Path.Combine(_rootPath, category);
            if (!Directory.Exists(categoryDirectory))
            {
                continue;
            }

            deletedCount += DeleteExpiredFilesInDirectory(
                categoryDirectory,
                cutoffUtc,
                referenced,
                cancellationToken
            );
        }

        return Task.FromResult(ServiceResult<int>.Success(deletedCount));
    }

    private TimeSpan RetentionOrDefault(TimeSpan? olderThan) =>
        olderThan
        ?? TimeSpan.FromHours(
            _options.TempFileRetentionHours > 0
                ? _options.TempFileRetentionHours
                : FileStorageOptions.Defaults.TempFileRetentionHours
        );

    private static HashSet<string> ToReferenceSet(IReadOnlyCollection<string>? referencedPaths) =>
        referencedPaths is null
            ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            : new HashSet<string>(referencedPaths, StringComparer.OrdinalIgnoreCase);

    /// <summary>
    ///     Public request path of a stored file, e.g. <c>/images/temp/kosts/{name}.webp</c>. The database
    ///     stores its image paths in this form, so a file on disk can be matched against them.
    /// </summary>
    private string ToRequestPath(string fullPath) =>
        $"{_requestPath}/{Path.GetRelativePath(_rootPath, fullPath).Replace('\\', '/')}";

    public Task<ServiceResult<int>> DeleteStoredFilesAsync(
        IEnumerable<string> relativePaths,
        CancellationToken cancellationToken = default
    )
    {
        if (relativePaths is null)
        {
            return Task.FromResult(ServiceResult<int>.Success(0));
        }

        var deletedCount = 0;
        foreach (var relativePath in relativePaths)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(relativePath))
            {
                continue;
            }

            var cleanPath = relativePath.Trim();
            string subPath;
            if (cleanPath.StartsWith(_requestPath, StringComparison.OrdinalIgnoreCase))
            {
                subPath = cleanPath.Substring(_requestPath.Length).TrimStart('/', '\\');
            }
            else
            {
                subPath = cleanPath.TrimStart('/', '\\');
            }

            var fullPath = Path.GetFullPath(Path.Combine(_rootPath, subPath));

            // Guard against directory traversal
            if (!fullPath.StartsWith(_rootPath, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            var fileName = Path.GetFileName(fullPath);
            if (string.IsNullOrEmpty(fileName) || fileName.StartsWith('.'))
            {
                continue;
            }

            if (File.Exists(fullPath))
            {
                try
                {
                    File.Delete(fullPath);
                    deletedCount++;
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }

        return Task.FromResult(ServiceResult<int>.Success(deletedCount));
    }

    private int DeleteExpiredFilesInDirectory(
        string directoryPath,
        DateTime cutoffUtc,
        HashSet<string> referencedPaths,
        CancellationToken cancellationToken
    )
    {
        var deletedCount = 0;

        try
        {
            var dirInfo = new DirectoryInfo(directoryPath);
            foreach (var file in dirInfo.EnumerateFiles("*", SearchOption.TopDirectoryOnly))
            {
                cancellationToken.ThrowIfCancellationRequested();

                // Never delete .gitkeep or other hidden dotfiles
                if (file.Name.StartsWith('.'))
                {
                    continue;
                }

                // A file a stored row still points at is live data; the clock alone may not remove it.
                if (referencedPaths.Contains(ToRequestPath(file.FullName)))
                {
                    continue;
                }

                if (file.LastWriteTimeUtc < cutoffUtc)
                {
                    try
                    {
                        file.Delete();
                        deletedCount++;
                    }
                    catch (IOException) { }
                    catch (UnauthorizedAccessException) { }
                }
            }
        }
        catch (DirectoryNotFoundException) { }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }

        return deletedCount;
    }
}
