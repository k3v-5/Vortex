using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace Vortex.Infrastructure.Storage;

/// <summary>
/// Stream wrapper that computes SHA-256 incrementally as data is read.
/// Memory-efficient: requires 0 byte allocations for the full payload.
/// </summary>
public sealed class HashingReadStream : Stream
{
    private readonly Stream _inner;
    private readonly IncrementalHash _hasher;
    private long _bytesReadTotal;

    public HashingReadStream(Stream inner)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _hasher = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
    }

    public long BytesReadTotal => _bytesReadTotal;

    public string GetSha256HashHex()
    {
        byte[] hash = _hasher.GetHashAndReset();
        return Convert.ToHexString(hash).ToLowerInvariant();
    }

    public override bool CanRead => _inner.CanRead;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => _inner.Length;
    public override long Position
    {
        get => _inner.Position;
        set => throw new NotSupportedException();
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        int bytesRead = _inner.Read(buffer, offset, count);
        if (bytesRead > 0)
        {
            _hasher.AppendData(buffer, offset, bytesRead);
            _bytesReadTotal += bytesRead;
        }
        return bytesRead;
    }

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        int bytesRead = await _inner.ReadAsync(buffer, cancellationToken);
        if (bytesRead > 0)
        {
            _hasher.AppendData(buffer.Span[..bytesRead]);
            _bytesReadTotal += bytesRead;
        }
        return bytesRead;
    }

    public override async Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        int bytesRead = await _inner.ReadAsync(buffer, offset, count, cancellationToken);
        if (bytesRead > 0)
        {
            _hasher.AppendData(buffer, offset, bytesRead);
            _bytesReadTotal += bytesRead;
        }
        return bytesRead;
    }

    public override void Flush() => _inner.Flush();
    public override Task FlushAsync(CancellationToken cancellationToken) => _inner.FlushAsync(cancellationToken);
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _hasher.Dispose();
            _inner.Dispose();
        }
        base.Dispose(disposing);
    }
}
