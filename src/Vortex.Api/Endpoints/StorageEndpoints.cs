using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Vortex.Application.Common.Storage;
using Vortex.Application.Tenancy;

namespace Vortex.Api.Endpoints;

public sealed record PresignedUrlRequestDto(
    string Bucket,
    string ObjectKey,
    int ExpirationMinutes = 15,
    string? HttpMethod = "GET");

/// <summary>
/// Endpoints for secure multi-tenant enterprise object storage (SeaweedFS S3 / AWS S3).
/// Enforces authorization, tenant prefix scoping ({companyId}/), anti-traversal, MIME + magic-byte validation, and presigned expiration bounds.
/// </summary>
public static partial class StorageEndpoints
{
    private const long MaxFileSizeBytes = 50 * 1024 * 1024;
    private const int MinPresignMinutes = 1;
    private const int MaxPresignMinutes = 60;

    private static readonly HashSet<string> AllowedExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".xml", ".png", ".jpg", ".jpeg", ".zip", ".csv", ".xlsx"
    };

    private static readonly Dictionary<string, string[]> AllowedMimePrefixesByExtension = new(StringComparer.OrdinalIgnoreCase)
    {
        [".pdf"] = new[] { "application/pdf" },
        [".xml"] = new[] { "application/xml", "text/xml" },
        [".png"] = new[] { "image/png" },
        [".jpg"] = new[] { "image/jpeg", "image/jpg" },
        [".jpeg"] = new[] { "image/jpeg", "image/jpg" },
        [".zip"] = new[] { "application/zip", "application/x-zip-compressed" },
        [".csv"] = new[] { "text/csv", "application/csv", "text/plain" },
        [".xlsx"] = new[] { "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/zip" }
    };

    [GeneratedRegex("^[a-z0-9][a-z0-9-]{1,61}[a-z0-9]$", RegexOptions.Compiled)]
    private static partial Regex BucketNameRegex();

    public static IEndpointRouteBuilder MapStorageEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/storage")
            .RequireAuthorization()
            .WithTags("Storage");

        group.MapPost("/upload", async (
            IFormFile file,
            string? bucket,
            string? prefix,
            IFileStorageService storage,
            ICurrentUserContext userContext,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            if (ResolveTenantCompanyId(userContext, httpContext) is not int companyId)
                return Results.Forbid();

            if (file == null || file.Length == 0)
                return Results.BadRequest(new { error = "No file was uploaded." });

            if (file.Length > MaxFileSizeBytes)
                return Results.BadRequest(new { error = "File size exceeds 50MB limit." });

            string targetBucket = string.IsNullOrWhiteSpace(bucket) ? "documents" : bucket.Trim().ToLowerInvariant();
            if (!BucketNameRegex().IsMatch(targetBucket))
                return Results.BadRequest(new { error = "Invalid bucket name." });

            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrWhiteSpace(ext) || !AllowedExtensions.Contains(ext))
                return Results.BadRequest(new { error = $"Unsupported file extension '{ext}'." });

            if (!IsAllowedMimeType(ext, file.ContentType))
                return Results.BadRequest(new { error = $"Unsupported MIME type '{file.ContentType}' for '{ext}'." });

            string? sanitizedPrefixError = ValidateAndNormalizePrefix(prefix, companyId, out string cleanPrefix);
            if (sanitizedPrefixError != null)
                return Results.BadRequest(new { error = sanitizedPrefixError });

            string safeBaseName = SanitizeFileName(Path.GetFileNameWithoutExtension(file.FileName));
            string objectKey = $"{companyId}/{cleanPrefix}{Guid.NewGuid():N}_{safeBaseName}{ext.ToLowerInvariant()}";

            await using var rawStream = file.OpenReadStream();
            (Stream uploadStream, bool magicValid) = await ValidateMagicBytesAndResetAsync(rawStream, ext, ct);
            try
            {
                if (!magicValid)
                    return Results.BadRequest(new { error = $"File content signature does not match extension '{ext}'." });

                var result = await storage.UploadAsync(targetBucket, objectKey, uploadStream, file.ContentType, ct: ct);
                return Results.Ok(result);
            }
            finally
            {
                if (!ReferenceEquals(uploadStream, rawStream))
                    await uploadStream.DisposeAsync();
            }
        })
        .DisableAntiforgery();

        group.MapGet("/{bucket}/{*key}", async (
            string bucket,
            string key,
            IFileStorageService storage,
            ICurrentUserContext userContext,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            if (ResolveTenantCompanyId(userContext, httpContext) is not int companyId)
                return Results.Forbid();

            if (!ValidateBucketAndKey(bucket, key, out string normalizedBucket, out string normalizedKey, out string? error))
                return Results.BadRequest(new { error });

            if (!IsTenantScopedKey(normalizedKey, companyId))
                return Results.Json(new { error = "Access denied: key is outside tenant scope." }, statusCode: StatusCodes.Status403Forbidden);

            var stream = await storage.DownloadAsync(normalizedBucket, normalizedKey, ct);
            if (stream == null)
                return Results.NotFound(new { error = "File not found." });

            return Results.File(stream, GetContentType(normalizedKey));
        });

        group.MapPost("/presigned-url", async (
            PresignedUrlRequestDto request,
            IFileStorageService storage,
            ICurrentUserContext userContext,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            if (ResolveTenantCompanyId(userContext, httpContext) is not int companyId)
                return Results.Forbid();

            if (request == null)
                return Results.BadRequest(new { error = "Bucket and ObjectKey are required." });

            if (!ValidateBucketAndKey(request.Bucket, request.ObjectKey, out string normalizedBucket, out string normalizedKey, out string? error))
                return Results.BadRequest(new { error = error ?? "Bucket and ObjectKey are required." });

            if (!IsTenantScopedKey(normalizedKey, companyId))
                return Results.Json(new { error = "Access denied: key is outside tenant scope." }, statusCode: StatusCodes.Status403Forbidden);

            if (request.ExpirationMinutes < MinPresignMinutes || request.ExpirationMinutes > MaxPresignMinutes)
                return Results.BadRequest(new { error = $"ExpirationMinutes must be between {MinPresignMinutes} and {MaxPresignMinutes}." });

            string method = string.IsNullOrWhiteSpace(request.HttpMethod) ? "GET" : request.HttpMethod.Trim().ToUpperInvariant();
            if (method is not ("GET" or "PUT"))
                return Results.BadRequest(new { error = "HttpMethod must be GET or PUT." });

            var expiration = TimeSpan.FromMinutes(request.ExpirationMinutes);
            var url = await storage.GeneratePresignedUrlAsync(normalizedBucket, normalizedKey, expiration, method, ct);
            return Results.Ok(new { url });
        });

        group.MapDelete("/{bucket}/{*key}", async (
            string bucket,
            string key,
            IFileStorageService storage,
            ICurrentUserContext userContext,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            if (ResolveTenantCompanyId(userContext, httpContext) is not int companyId)
                return Results.Forbid();

            if (!ValidateBucketAndKey(bucket, key, out string normalizedBucket, out string normalizedKey, out string? error))
                return Results.BadRequest(new { error });

            if (!IsTenantScopedKey(normalizedKey, companyId))
                return Results.Json(new { error = "Access denied: key is outside tenant scope." }, statusCode: StatusCodes.Status403Forbidden);

            await storage.DeleteAsync(normalizedBucket, normalizedKey, ct);
            return Results.NoContent();
        });

        return app;
    }

    private static int? ResolveTenantCompanyId(ICurrentUserContext userContext, HttpContext httpContext)
    {
        if (userContext.CompanyId is > 0) return userContext.CompanyId.Value;

        if (int.TryParse(httpContext.User.FindFirst("company_id")?.Value, out int claimCompanyId) && claimCompanyId > 0)
            return claimCompanyId;

        return null;
    }

    private static bool ValidateBucketAndKey(
        string? bucket,
        string? key,
        out string normalizedBucket,
        out string normalizedKey,
        out string? error)
    {
        normalizedBucket = (bucket ?? string.Empty).Trim().ToLowerInvariant();
        normalizedKey = (key ?? string.Empty).Trim().TrimStart('/');
        error = null;

        if (!BucketNameRegex().IsMatch(normalizedBucket))
        {
            error = "Invalid bucket name.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(normalizedKey) || HasUnsafePathSegments(normalizedKey))
        {
            error = "Invalid object key or path traversal detected.";
            return false;
        }

        return true;
    }

    private static string? ValidateAndNormalizePrefix(string? rawPrefix, int companyId, out string cleanPrefix)
    {
        cleanPrefix = string.Empty;
        if (string.IsNullOrWhiteSpace(rawPrefix)) return null;

        string trimmed = rawPrefix.Trim().Trim('/');
        if (HasUnsafePathSegments(trimmed))
            return "Invalid prefix: path traversal is not allowed.";

        string ownPrefix = $"{companyId}/";
        if (trimmed.Equals(companyId.ToString(), StringComparison.Ordinal))
        {
            cleanPrefix = string.Empty;
            return null;
        }

        if (trimmed.StartsWith(ownPrefix, StringComparison.Ordinal))
        {
            trimmed = trimmed[ownPrefix.Length..];
        }

        cleanPrefix = string.IsNullOrEmpty(trimmed) ? string.Empty : trimmed + "/";
        return null;
    }

    private static bool IsTenantScopedKey(string normalizedKey, int companyId)
        => normalizedKey.StartsWith($"{companyId}/", StringComparison.Ordinal);

    private static bool HasUnsafePathSegments(string path)
    {
        if (path.Contains('\\') || path.IndexOf('\0') >= 0 || path.Any(char.IsControl))
            return true;

        var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        return segments.Any(s => s == "." || s == "..");
    }

    private static string SanitizeFileName(string name)
    {
        var chars = name.Select(c => char.IsLetterOrDigit(c) || c is '-' or '_' or '.' ? c : '_').ToArray();
        var cleaned = new string(chars).Trim('_');
        return string.IsNullOrWhiteSpace(cleaned) ? "file" : cleaned;
    }

    private static bool IsAllowedMimeType(string ext, string? contentType)
    {
        if (string.IsNullOrWhiteSpace(contentType)) return false;
        string mediaType = contentType.Split(';')[0].Trim();
        if (!AllowedMimePrefixesByExtension.TryGetValue(ext, out var allowed))
            return false;

        return allowed.Any(a => string.Equals(a, mediaType, StringComparison.OrdinalIgnoreCase));
    }

    private static async Task<(Stream Stream, bool Valid)> ValidateMagicBytesAndResetAsync(Stream rawStream, string ext, CancellationToken ct)
    {
        Stream workingStream = rawStream;
        if (!workingStream.CanSeek)
        {
            var ms = new MemoryStream();
            await rawStream.CopyToAsync(ms, ct);
            ms.Position = 0;
            workingStream = ms;
        }

        byte[] header = new byte[512];
        int read = await workingStream.ReadAsync(header.AsMemory(0, header.Length), ct);
        workingStream.Position = 0;

        bool valid = MatchesSignature(ext, header.AsSpan(0, read));
        return (workingStream, valid);
    }

    private static bool MatchesSignature(string ext, ReadOnlySpan<byte> header)
    {
        if (header.Length == 0) return false;

        return ext.ToLowerInvariant() switch
        {
            ".pdf" => header.Length >= 4 && header[0] == 0x25 && header[1] == 0x50 && header[2] == 0x44 && header[3] == 0x46,
            ".png" => header.Length >= 8 && header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47
                      && header[4] == 0x0D && header[5] == 0x0A && header[6] == 0x1A && header[7] == 0x0A,
            ".jpg" or ".jpeg" => header.Length >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".zip" or ".xlsx" => header.Length >= 4 && header[0] == 0x50 && header[1] == 0x4B
                                 && ((header[2] == 0x03 && header[3] == 0x04)
                                     || (header[2] == 0x05 && header[3] == 0x06)
                                     || (header[2] == 0x07 && header[3] == 0x08)),
            ".xml" => StartsWithXmlOpenTag(header),
            ".csv" => !header.Contains((byte)0x00),
            _ => false
        };
    }

    private static bool StartsWithXmlOpenTag(ReadOnlySpan<byte> header)
    {
        int i = 0;
        if (header.Length >= 3 && header[0] == 0xEF && header[1] == 0xBB && header[2] == 0xBF) i = 3;
        while (i < header.Length && header[i] is (byte)' ' or (byte)'\t' or (byte)'\r' or (byte)'\n') i++;
        return i < header.Length && header[i] == (byte)'<';
    }

    private static string GetContentType(string key)
    {
        var ext = Path.GetExtension(key).ToLowerInvariant();
        return ext switch
        {
            ".pdf" => "application/pdf",
            ".xml" => "application/xml",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".zip" => "application/zip",
            ".csv" => "text/csv",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            _ => "application/octet-stream"
        };
    }
}
