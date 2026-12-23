using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Storage;
using Vortex.Application.Observability;

namespace Vortex.Infrastructure.Storage;

/// <summary>
/// Persistent host-filesystem implementation of IFileStorageService.
/// Enforces strict bucket/key validation, anti-traversal confinement, atomic temp-file writes,
/// streaming SHA-256 verification, and .meta.json sidecar persistence without external S3 dependencies.
/// </summary>
public sealed partial class LocalFileStorageService : IFileStorageService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = false };

    private readonly string _basePath;
    private readonly ILogger<LocalFileStorageService> _logger;

    [GeneratedRegex("^[a-z0-9][a-z0-9-]{1,61}[a-z0-9]$", RegexOptions.Compiled)]
    private static partial Regex BucketNameRegex();

    private sealed record StoredFileMetadata(
        string ContentType,
        long SizeBytes,
        string Sha256Hash,
        Dictionary<string, string> Metadata,
        DateTime UploadedAtUtc);

    public LocalFileStorageService(IConfiguration configuration, ILogger<LocalFileStorageService> logger)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        string configuredPath = configuration["ObjectStorage:LocalBasePath"]
            ?? Environment.GetEnvironmentVariable("OBJECT_STORAGE_LOCAL_BASE_PATH")
            ?? Environment.GetEnvironmentVariable("LOCAL_STORAGE_PATH")
            ?? "./data/storage";

        _basePath = Path.GetFullPath(configuredPath);
        Directory.CreateDirectory(_basePath);
    }

    public async Task<FileUploadResult> UploadAsync(
        string bucket,
        string objectKey,
        Stream content,
        string contentType,
        IDictionary<string, string>? metadata = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        var (normalizedBucket, normalizedKey, targetPath) = ResolveSafePaths(bucket, objectKey);

        string? directory = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string effectiveContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType.Trim();
        string tempFilePath = $"{targetPath}.{Guid.NewGuid():N}.tmp";

        try
        {
            string hashHex;
            long sizeBytes;

            using (var hashingStream = new HashingReadStream(content))
            {
                await using (var fs = new FileStream(tempFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
                {
                    await hashingStream.CopyToAsync(fs, ct);
                    await fs.FlushAsync(ct);
                }

                hashHex = hashingStream.GetSha256HashHex();
                sizeBytes = hashingStream.BytesReadTotal;
            }

            File.Move(tempFilePath, targetPath, overwrite: true);

            var metaDict = metadata != null
                ? new Dictionary<string, string>(metadata, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var sidecar = new StoredFileMetadata(effectiveContentType, sizeBytes, hashHex, metaDict, DateTime.UtcNow);
            string sidecarPath = $"{targetPath}.meta.json";
            string sidecarTempPath = $"{sidecarPath}.{Guid.NewGuid():N}.tmp";
            byte[] sidecarBytes = JsonSerializer.SerializeToUtf8Bytes(sidecar, JsonOptions);
            await File.WriteAllBytesAsync(sidecarTempPath, sidecarBytes, ct);
            File.Move(sidecarTempPath, sidecarPath, overwrite: true);

            VortexMetrics.RecordStorageOperation("upload", "success");
            _logger.LogInformation("Uploaded local file {ObjectKey} to bucket {Bucket} ({SizeBytes} bytes, SHA256={Hash}).",
                normalizedKey, normalizedBucket, sizeBytes, hashHex);

            string locationUrl = $"/api/v1/storage/{normalizedBucket}/{normalizedKey}";
            return new FileUploadResult(normalizedBucket, normalizedKey, effectiveContentType, sizeBytes, hashHex, locationUrl);
        }
        catch (Exception ex)
        {
            CleanupTempFile(tempFilePath);
            VortexMetrics.RecordStorageOperation("upload", "error");
            _logger.LogError(ex, "Failed to upload local file {ObjectKey} to bucket {Bucket}.", normalizedKey, normalizedBucket);
            throw;
        }
    }

    public Task<Stream?> DownloadAsync(string bucket, string objectKey, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (!TryResolveSafePaths(bucket, objectKey, out _, out _, out string targetPath) || !File.Exists(targetPath))
        {
            VortexMetrics.RecordStorageOperation("download", "not_found");
            return Task.FromResult<Stream?>(null);
        }

        VortexMetrics.RecordStorageOperation("download", "success");
        Stream stream = new FileStream(targetPath, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, useAsync: true);
        return Task.FromResult<Stream?>(stream);
    }

    public Task<string> GeneratePresignedUrlAsync(
        string bucket,
        string objectKey,
        TimeSpan expiration,
        string httpMethod = "GET",
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (expiration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(expiration), "Expiration must be positive.");

        var (normalizedBucket, normalizedKey, _) = ResolveSafePaths(bucket, objectKey);
        string token = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
        long expires = DateTimeOffset.UtcNow.Add(expiration).ToUnixTimeSeconds();
        string url = $"/api/v1/storage/{normalizedBucket}/{normalizedKey}?token={token}&expires={expires}";

        VortexMetrics.RecordStorageOperation("presign", "success");
        return Task.FromResult(url);
    }

    public Task DeleteAsync(string bucket, string objectKey, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (string.IsNullOrWhiteSpace(bucket) || string.IsNullOrWhiteSpace(objectKey))
        {
            return Task.CompletedTask;
        }

        var (_, _, targetPath) = ResolveSafePaths(bucket, objectKey);
        if (File.Exists(targetPath))
        {
            File.Delete(targetPath);
        }

        string sidecarPath = $"{targetPath}.meta.json";
        if (File.Exists(sidecarPath))
        {
            File.Delete(sidecarPath);
        }

        VortexMetrics.RecordStorageOperation("delete", "success");
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string bucket, string objectKey, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        if (!TryResolveSafePaths(bucket, objectKey, out _, out _, out string targetPath))
        {
            VortexMetrics.RecordStorageOperation("exists", "miss");
            return Task.FromResult(false);
        }

        bool exists = File.Exists(targetPath);
        VortexMetrics.RecordStorageOperation("exists", exists ? "hit" : "miss");
        return Task.FromResult(exists);
    }

    private (string Bucket, string Key, string TargetPath) ResolveSafePaths(string bucket, string objectKey)
    {
        if (!TryResolveSafePaths(bucket, objectKey, out string normalizedBucket, out string normalizedKey, out string targetPath))
        {
            throw new ArgumentException("Bucket or object key is empty or contains invalid path segments.");
        }

        return (normalizedBucket, normalizedKey, targetPath);
    }

    private bool TryResolveSafePaths(
        string? bucket,
        string? objectKey,
        out string normalizedBucket,
        out string normalizedKey,
        out string targetPath)
    {
        normalizedBucket = (bucket ?? string.Empty).Trim().ToLowerInvariant();
        normalizedKey = (objectKey ?? string.Empty).Trim().TrimStart('/');
        targetPath = string.Empty;

        if (!BucketNameRegex().IsMatch(normalizedBucket))
            return false;

        if (string.IsNullOrWhiteSpace(normalizedKey) || HasUnsafePathSegments(normalizedKey))
            return false;

        string bucketRoot = Path.GetFullPath(Path.Combine(_basePath, normalizedBucket));
        string baseWithSep = _basePath.EndsWith(Path.DirectorySeparatorChar)
            ? _basePath
            : _basePath + Path.DirectorySeparatorChar;
        if (!bucketRoot.StartsWith(baseWithSep, StringComparison.OrdinalIgnoreCase))
            return false;

        string[] segments = normalizedKey.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (segments.Length == 0)
            return false;

        string candidate = Path.GetFullPath(Path.Combine(new[] { bucketRoot }.Concat(segments).ToArray()));
        string bucketRootWithSep = bucketRoot.EndsWith(Path.DirectorySeparatorChar)
            ? bucketRoot
            : bucketRoot + Path.DirectorySeparatorChar;

        if (!candidate.StartsWith(bucketRootWithSep, StringComparison.OrdinalIgnoreCase))
            return false;

        targetPath = candidate;
        return true;
    }

    private static bool HasUnsafePathSegments(string key)
    {
        if (key.Contains("..", StringComparison.Ordinal) ||
            key.Contains('\\') ||
            key.IndexOf('\0') >= 0 ||
            key.Any(char.IsControl))
        {
            return true;
        }

        return key.Split('/', StringSplitOptions.RemoveEmptyEntries)
            .Any(s => s == "." || s == "..");
    }

    private void CleanupTempFile(string tempFilePath)
    {
        try
        {
            if (File.Exists(tempFilePath))
            {
                File.Delete(tempFilePath);
            }
        }
        catch (IOException ex)
        {
            _logger.LogWarning(ex, "Could not clean up temporary upload file {TempPath}.", tempFilePath);
        }
    }
}
