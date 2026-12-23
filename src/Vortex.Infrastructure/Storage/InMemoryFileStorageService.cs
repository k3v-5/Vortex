using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Storage;
using Vortex.Application.Observability;

namespace Vortex.Infrastructure.Storage;

/// <summary>
/// In-Memory implementation of IFileStorageService for testing, local offline development,
/// and environments without a running SeaweedFS / S3 service.
/// </summary>
public class InMemoryFileStorageService : IFileStorageService
{
    private sealed record StoredObject(
        byte[] Content,
        string ContentType,
        string Sha256Hash,
        Dictionary<string, string> Metadata,
        DateTime UploadedAtUtc);

    private readonly ConcurrentDictionary<(string Bucket, string Key), StoredObject> _store = new();
    private readonly ILogger<InMemoryFileStorageService> _logger;

    public InMemoryFileStorageService(ILogger<InMemoryFileStorageService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<FileUploadResult> UploadAsync(
        string bucket,
        string objectKey,
        Stream content,
        string contentType,
        IDictionary<string, string>? metadata = null,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(bucket)) throw new ArgumentException("Bucket cannot be empty.", nameof(bucket));
        if (string.IsNullOrWhiteSpace(objectKey)) throw new ArgumentException("Object key cannot be empty.", nameof(objectKey));
        if (content == null) throw new ArgumentNullException(nameof(content));

        using var memoryStream = new MemoryStream();
        using var hashingStream = new HashingReadStream(content);
        await hashingStream.CopyToAsync(memoryStream, ct);

        string hashHex = hashingStream.GetSha256HashHex();
        byte[] payload = memoryStream.ToArray();

        var metaDict = metadata != null
            ? new Dictionary<string, string>(metadata, StringComparer.OrdinalIgnoreCase)
            : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        var stored = new StoredObject(payload, contentType, hashHex, metaDict, DateTime.UtcNow);
        _store[(bucket.ToLowerInvariant(), objectKey)] = stored;

        VortexMetrics.RecordStorageOperation("upload", "success");
        _logger.LogInformation("Uploaded object {ObjectKey} to memory bucket {Bucket} (Integridad: {Hash})", objectKey, bucket, hashHex);

        string locationUrl = $"/api/v1/storage/{bucket}/{objectKey}";
        return new FileUploadResult(bucket, objectKey, contentType, payload.Length, hashHex, locationUrl);
    }

    public Task<Stream?> DownloadAsync(
        string bucket,
        string objectKey,
        CancellationToken ct = default)
    {
        if (_store.TryGetValue((bucket.ToLowerInvariant(), objectKey), out var stored))
        {
            VortexMetrics.RecordStorageOperation("download", "success");
            return Task.FromResult<Stream?>(new MemoryStream(stored.Content, writable: false));
        }

        VortexMetrics.RecordStorageOperation("download", "not_found");
        return Task.FromResult<Stream?>(null);
    }

    public Task<string> GeneratePresignedUrlAsync(
        string bucket,
        string objectKey,
        TimeSpan expiration,
        string httpMethod = "GET",
        CancellationToken ct = default)
    {
        string token = Convert.ToHexString(Guid.NewGuid().ToByteArray()).ToLowerInvariant();
        string url = $"/api/v1/storage/{bucket}/{objectKey}?token={token}&expires={DateTimeOffset.UtcNow.Add(expiration).ToUnixTimeSeconds()}";
        VortexMetrics.RecordStorageOperation("presign", "success");
        return Task.FromResult(url);
    }

    public Task DeleteAsync(
        string bucket,
        string objectKey,
        CancellationToken ct = default)
    {
        _store.TryRemove((bucket.ToLowerInvariant(), objectKey), out _);
        VortexMetrics.RecordStorageOperation("delete", "success");
        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(
        string bucket,
        string objectKey,
        CancellationToken ct = default)
    {
        bool exists = _store.ContainsKey((bucket.ToLowerInvariant(), objectKey));
        VortexMetrics.RecordStorageOperation("exists", exists ? "hit" : "miss");
        return Task.FromResult(exists);
    }
}
