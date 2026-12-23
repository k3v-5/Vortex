using System;
using System.Security.Cryptography;
using System.Text;

namespace Vortex.Common.Security;

public static class AuditDigestHelper
{
    public static string ComputeHexLower(string payload) =>
        ComputeHexLower(Encoding.UTF8.GetBytes(payload));

    public static string ComputeHexLower(byte[] data) =>
        Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();

    public static string ComputeHexUpper(string payload) =>
        ComputeHexUpper(Encoding.UTF8.GetBytes(payload));

    public static string ComputeHexUpper(byte[] data) =>
        Convert.ToHexString(SHA256.HashData(data));

    public static string ComputeBase64(string payload) =>
        ComputeBase64(Encoding.UTF8.GetBytes(payload));

    public static string ComputeBase64(byte[] data) =>
        Convert.ToBase64String(SHA256.HashData(data));
}
