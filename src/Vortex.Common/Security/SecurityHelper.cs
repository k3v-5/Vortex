using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;

namespace Vortex.Common.Security;

public static class SecurityHelper
{
    private static readonly JavaScriptEncoder JsEncoder = JavaScriptEncoder.Default;
    private static readonly HtmlEncoder HtmlEncoderInstance = HtmlEncoder.Default;

        public static string EncodeForJavaScript(string? input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        return JsEncoder.Encode(input);
    }

        public static string EncodeForHtml(string? input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        return HtmlEncoderInstance.Encode(input);
    }

        public static string ComputeSha256Hash(string input)
    {
        ArgumentNullException.ThrowIfNull(input);
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

        public static string MaskSensitiveData(string? value, int visiblePrefix = 2, int visibleSuffix = 2)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        if (value.Length <= visiblePrefix + visibleSuffix)
            return new string('*', value.Length);

        var prefix = value[..visiblePrefix];
        var suffix = value[^visibleSuffix..];
        var maskedPart = new string('*', value.Length - visiblePrefix - visibleSuffix);

        return $"{prefix}{maskedPart}{suffix}";
    }

        public static string SanitizeFileName(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName)) return "archivo";
        char[] crossPlatformInvalids = ['\\', '/', ':', '*', '?', '"', '<', '>', '|'];
        var invalids = Path.GetInvalidFileNameChars().Concat(crossPlatformInvalids).ToHashSet();
        var sb = new StringBuilder();
        foreach (var c in fileName)
        {
            sb.Append(invalids.Contains(c) ? '_' : c);
        }
        return sb.ToString();
    }
}
