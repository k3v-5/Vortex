using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Vortex.Application.Common.Storage;
using Vortex.Infrastructure.Storage;
using Xunit;

namespace Vortex.Tests.Storage;

public class FileStorageServiceTests
{
    private readonly IFileStorageService _storageService;

    public FileStorageServiceTests()
    {
        _storageService = new InMemoryFileStorageService(NullLogger<InMemoryFileStorageService>.Instance);
    }

    [Fact]
    public async Task UploadAsync_CalculatesAccurateSha256_AndReturnsValidResult()
    {
        string bucket = "evidences";
        string objectKey = "inspection_report_001.pdf";
        byte[] payload = Encoding.UTF8.GetBytes("Vortex Enterprise Cold Chain Inspection Report Content 2026");
        string expectedSha256 = Convert.ToHexString(SHA256.HashData(payload)).ToLowerInvariant();

        using var stream = new MemoryStream(payload);
        var result = await _storageService.UploadAsync(bucket, objectKey, stream, "application/pdf");

        result.Should().NotBeNull();
        result.Bucket.Should().Be(bucket);
        result.ObjectKey.Should().Be(objectKey);
        result.ContentType.Should().Be("application/pdf");
        result.SizeBytes.Should().Be(payload.Length);
        result.Sha256Hash.Should().Be(expectedSha256);
        result.LocationUrl.Should().Be($"/api/v1/storage/{bucket}/{objectKey}");
    }

    [Fact]
    public async Task DownloadAsync_ReturnsOriginalContent_WhenObjectExists()
    {
        string bucket = "invoices";
        string objectKey = "cfdi_sat_uuid.xml";
        string xmlContent = "<cfdi:Comprobante Version=\"4.0\" Total=\"15000.00\" />";
        byte[] payload = Encoding.UTF8.GetBytes(xmlContent);

        using var uploadStream = new MemoryStream(payload);
        await _storageService.UploadAsync(bucket, objectKey, uploadStream, "application/xml");

        var downloadStream = await _storageService.DownloadAsync(bucket, objectKey);
        downloadStream.Should().NotBeNull();

        using var reader = new StreamReader(downloadStream!);
        string downloadedText = await reader.ReadToEndAsync();
        downloadedText.Should().Be(xmlContent);
    }

    [Fact]
    public async Task DownloadAsync_ReturnsNull_WhenObjectDoesNotExist()
    {
        var result = await _storageService.DownloadAsync("nonexistent-bucket", "missing-file.png");
        result.Should().BeNull();
    }

    [Fact]
    public async Task ExistsAsync_ReturnsTrueForExisting_AndFalseForNonExisting()
    {
        string bucket = "contracts";
        string key = "contract_client_42.pdf";
        byte[] data = new byte[] { 1, 2, 3, 4, 5 };

        using var stream = new MemoryStream(data);
        await _storageService.UploadAsync(bucket, key, stream, "application/pdf");

        bool exists = await _storageService.ExistsAsync(bucket, key);
        bool missingExists = await _storageService.ExistsAsync(bucket, "contract_client_99.pdf");

        exists.Should().BeTrue();
        missingExists.Should().BeFalse();
    }

    [Fact]
    public async Task DeleteAsync_EvictsObjectFromStorage()
    {
        string bucket = "temp";
        string key = "temp_scratch_data.zip";
        byte[] data = new byte[] { 10, 20, 30 };

        using var stream = new MemoryStream(data);
        await _storageService.UploadAsync(bucket, key, stream, "application/zip");

        (await _storageService.ExistsAsync(bucket, key)).Should().BeTrue();

        await _storageService.DeleteAsync(bucket, key);

        (await _storageService.ExistsAsync(bucket, key)).Should().BeFalse();
        (await _storageService.DownloadAsync(bucket, key)).Should().BeNull();
    }

    [Fact]
    public async Task GeneratePresignedUrlAsync_ReturnsSecureExpiringUrl()
    {
        string bucket = "evidences";
        string key = "fuel_voucher.jpg";

        string url = await _storageService.GeneratePresignedUrlAsync(bucket, key, TimeSpan.FromMinutes(30));

        url.Should().NotBeNullOrWhiteSpace();
        url.Should().Contain($"/api/v1/storage/{bucket}/{key}");
        url.Should().Contain("token=");
        url.Should().Contain("expires=");
    }

    [Fact]
    public async Task HashingReadStream_ComputesAccurateSha256_WithoutBufferingEntireStream()
    {
        byte[] testBytes = Encoding.UTF8.GetBytes("High-throughput streaming Integridad validation for Vortex Cloud Storage");
        string expectedHash = Convert.ToHexString(SHA256.HashData(testBytes)).ToLowerInvariant();

        using var sourceStream = new MemoryStream(testBytes);
        using var hashingStream = new HashingReadStream(sourceStream);
        using var destinationStream = new MemoryStream();

        await hashingStream.CopyToAsync(destinationStream);

        hashingStream.BytesReadTotal.Should().Be(testBytes.Length);
        hashingStream.GetSha256HashHex().Should().Be(expectedHash);
        destinationStream.ToArray().Should().BeEquivalentTo(testBytes);
    }
}
