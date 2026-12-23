using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Util;
using Microsoft.Extensions.Logging;
using Vortex.Application.Common.Storage;
using Vortex.Application.Observability;

namespace Vortex.Infrastructure.Storage;

/// <summary>
/// S3-compatible enterprise file storage implementation.
/// Backed by SeaweedFS S3 (local/staging) or AWS S3 / Cloudflare R2 (production).
/// </summary>
public class S3FileStorageService : IFileStorageService
{
    private readonly IAmazonS3 _s3Client;
    private readonly ILogger<S3FileStorageService> _logger;
    private readonly HashSet<string> _verifiedBuckets = new(StringComparer.OrdinalIgnoreCase);
    private readonly SemaphoreSlim _bucketLock = new(1, 1);

    public S3FileStorageService(IAmazonS3 s3Client, ILogger<S3FileStorageService> logger)
    {
        _s3Client = s3Client ?? throw new ArgumentNullException(nameof(s3Client));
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
        ValidateBucketAndKey(bucket, objectKey);
        if (content == null) throw new ArgumentNullException(nameof(content));

        await EnsureBucketExistsAsync(bucket, ct);

        using var hashingStream = new HashingReadStream(content);

        var putRequest = new PutObjectRequest
        {
            BucketName = bucket.ToLowerInvariant(),
            Key = objectKey,
            InputStream = hashingStream,
            ContentType = string.IsNullOrWhiteSpace(contentType) ? "application/octet-stream" : contentType,
            AutoCloseStream = false
        };

        if (metadata != null)
        {
            foreach (var kvp in metadata)
            {
                putRequest.Metadata[kvp.Key] = kvp.Value;
            }
        }

        try
        {
            await _s3Client.PutObjectAsync(putRequest, ct);

            string hashHex = hashingStream.GetSha256HashHex();
            long sizeBytes = hashingStream.BytesReadTotal;

            VortexMetrics.RecordStorageOperation("upload", "success");
            _logger.LogInformation("Uploaded S3 object {ObjectKey} to {Bucket} ({SizeBytes} bytes, Integridad: {Hash})",
                objectKey, bucket, sizeBytes, hashHex);

            string locationUrl = $"/api/v1/storage/{bucket}/{objectKey}";
            return new FileUploadResult(bucket, objectKey, contentType, sizeBytes, hashHex, locationUrl);
        }
        catch (Exception ex)
        {
            VortexMetrics.RecordStorageOperation("upload", "error");
            _logger.LogError(ex, "Failed to upload S3 object {ObjectKey} to bucket {Bucket}.", objectKey, bucket);
            throw;
        }
    }

    public async Task<Stream?> DownloadAsync(
        string bucket,
        string objectKey,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(bucket) || string.IsNullOrWhiteSpace(objectKey) || IsUnsafePath(objectKey)) return null;

        try
        {
            var request = new GetObjectRequest
            {
                BucketName = bucket.ToLowerInvariant(),
                Key = objectKey
            };

            var response = await _s3Client.GetObjectAsync(request, ct);
            VortexMetrics.RecordStorageOperation("download", "success");
            return response.ResponseStream;
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound || ex.ErrorCode == "NoSuchKey")
        {
            VortexMetrics.RecordStorageOperation("download", "not_found");
            return null;
        }
        catch (Exception ex)
        {
            VortexMetrics.RecordStorageOperation("download", "error");
            _logger.LogError(ex, "Failed to download S3 object {ObjectKey} from bucket {Bucket}.", objectKey, bucket);
            throw;
        }
    }

    public async Task<string> GeneratePresignedUrlAsync(
        string bucket,
        string objectKey,
        TimeSpan expiration,
        string httpMethod = "GET",
        CancellationToken ct = default)
    {
        ValidateBucketAndKey(bucket, objectKey);
        if (expiration <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(expiration), "Expiration must be positive.");
        var verb = string.Equals(httpMethod, "PUT", StringComparison.OrdinalIgnoreCase)
            ? HttpVerb.PUT
            : HttpVerb.GET;

        var request = new GetPreSignedUrlRequest
        {
            BucketName = bucket.ToLowerInvariant(),
            Key = objectKey,
            Expires = DateTime.UtcNow.Add(expiration),
            Verb = verb
        };

        try
        {
            string url = await _s3Client.GetPreSignedURLAsync(request);
            VortexMetrics.RecordStorageOperation("presign", "success");
            return url;
        }
        catch (Exception ex)
        {
            VortexMetrics.RecordStorageOperation("presign", "error");
            _logger.LogError(ex, "Failed to generate presigned URL for {ObjectKey} in bucket {Bucket}.", objectKey, bucket);
            throw;
        }
    }

    public async Task DeleteAsync(
        string bucket,
        string objectKey,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(bucket) || string.IsNullOrWhiteSpace(objectKey)) return;
        ValidateBucketAndKey(bucket, objectKey);

        try
        {
            var request = new DeleteObjectRequest
            {
                BucketName = bucket.ToLowerInvariant(),
                Key = objectKey
            };

            await _s3Client.DeleteObjectAsync(request, ct);
            VortexMetrics.RecordStorageOperation("delete", "success");
        }
        catch (Exception ex)
        {
            VortexMetrics.RecordStorageOperation("delete", "error");
            _logger.LogError(ex, "Failed to delete S3 object {ObjectKey} in bucket {Bucket}.", objectKey, bucket);
            throw;
        }
    }

    public async Task<bool> ExistsAsync(
        string bucket,
        string objectKey,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(bucket) || string.IsNullOrWhiteSpace(objectKey) || IsUnsafePath(objectKey)) return false;

        try
        {
            var request = new GetObjectMetadataRequest
            {
                BucketName = bucket.ToLowerInvariant(),
                Key = objectKey
            };

            await _s3Client.GetObjectMetadataAsync(request, ct);
            VortexMetrics.RecordStorageOperation("exists", "hit");
            return true;
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound || ex.ErrorCode == "NoSuchKey")
        {
            VortexMetrics.RecordStorageOperation("exists", "miss");
            return false;
        }
        catch (Exception ex)
        {
            VortexMetrics.RecordStorageOperation("exists", "error");
            _logger.LogError(ex, "Failed to check metadata for S3 object {ObjectKey} in bucket {Bucket}.", objectKey, bucket);
            throw;
        }
    }

    private async Task EnsureBucketExistsAsync(string bucket, CancellationToken ct)
    {
        string normalized = bucket.ToLowerInvariant();
        if (_verifiedBuckets.Contains(normalized)) return;

        await _bucketLock.WaitAsync(ct);
        try
        {
            if (_verifiedBuckets.Contains(normalized)) return;

            bool exists = await AmazonS3Util.DoesS3BucketExistV2Async(_s3Client, normalized);
            if (!exists)
            {
                try
                {
                    await _s3Client.PutBucketAsync(new PutBucketRequest { BucketName = normalized }, ct);
                    _logger.LogInformation("Created new S3 bucket: {Bucket}", normalized);
                }
                catch (AmazonS3Exception ex) when (ex.ErrorCode is "BucketAlreadyOwnedByYou" or "BucketAlreadyExists")
                {
                    // Concurrent creation succeeded on another node
                }
            }

            _verifiedBuckets.Add(normalized);
        }
        catch (Exception ex)
        {
            VortexMetrics.RecordStorageOperation("bucket_init", "error");
            _logger.LogError(ex, "Failed to verify/create S3 bucket {Bucket}.", normalized);
            throw;
        }
        finally
        {
            _bucketLock.Release();
        }
    }

    private static void ValidateBucketAndKey(string bucket, string objectKey)
    {
        if (string.IsNullOrWhiteSpace(bucket))
            throw new ArgumentException("Bucket cannot be empty.", nameof(bucket));
        if (string.IsNullOrWhiteSpace(objectKey) || IsUnsafePath(objectKey))
            throw new ArgumentException("Object key is empty or contains invalid path segments.", nameof(objectKey));
    }

    private static bool IsUnsafePath(string key)
        => key.Contains("..", StringComparison.Ordinal) || key.Contains('\\') || key.IndexOf('\0') >= 0;
}
