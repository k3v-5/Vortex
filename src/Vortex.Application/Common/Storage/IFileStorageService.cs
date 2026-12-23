using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Vortex.Application.Common.Storage;

/// <summary>
/// Result of a file upload operation including streaming SHA-256 validation.
/// </summary>
public sealed record FileUploadResult(
    string Bucket,
    string ObjectKey,
    string ContentType,
    long SizeBytes,
    string Sha256Hash,
    string LocationUrl);

/// <summary>
/// Enterprise object storage abstraction (SeaweedFS S3-compatible, AWS S3, Cloudflare R2).
/// Supports streaming uploads, pre-signed URLs, SHA-256 integrity verification, and low-cardinality metrics.
/// </summary>
public interface IFileStorageService
{
    /// <summary>
    /// Uploads content using streaming SHA-256 calculation.
    /// </summary>
    Task<FileUploadResult> UploadAsync(
        string bucket,
        string objectKey,
        Stream content,
        string contentType,
        IDictionary<string, string>? metadata = null,
        CancellationToken ct = default);

    /// <summary>
    /// Downloads object stream. Returns null if not found.
    /// </summary>
    Task<Stream?> DownloadAsync(
        string bucket,
        string objectKey,
        CancellationToken ct = default);

    /// <summary>
    /// Generates a presigned URL for direct secure access.
    /// </summary>
    Task<string> GeneratePresignedUrlAsync(
        string bucket,
        string objectKey,
        TimeSpan expiration,
        string httpMethod = "GET",
        CancellationToken ct = default);

    /// <summary>
    /// Deletes an object.
    /// </summary>
    Task DeleteAsync(
        string bucket,
        string objectKey,
        CancellationToken ct = default);

    /// <summary>
    /// Checks if an object exists.
    /// </summary>
    Task<bool> ExistsAsync(
        string bucket,
        string objectKey,
        CancellationToken ct = default);
}
