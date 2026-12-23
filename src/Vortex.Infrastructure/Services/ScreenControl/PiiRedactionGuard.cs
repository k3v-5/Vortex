using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Vortex.Application.Features.ScreenControl;
using Vortex.Application.Features.ScreenControl.DTOs;

namespace Vortex.Infrastructure.Services.ScreenControl;

/// <summary>
/// Redacts sensitive Mexican fiscal/personal identifiers (CURP, RFC, CLABE, NSS, MX phones, cards, emails, JWTs, CSD keys, secrets)
/// prior to returning RAG fragments or forwarding prompts to external LLM providers.
/// </summary>
public sealed class PiiRedactionGuard : IPiiRedactionGuard
{
    private static readonly Regex PemPrivateKeyRegex = new(
        @"-----BEGIN [A-Z0-9 ]*PRIVATE KEY-----[\s\S]*?-----END [A-Z0-9 ]*PRIVATE KEY-----",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex CsdCredentialRegex = new(
        @"(?i)\b(csdPassphrase|csd_?passphrase|csdPassword|csd_?password|csdKey|csd_?key|llavePrivada|llave_privada|privateKey|private_key|claveCsd|clave_csd|keyPassword|key_password)\s*[:=]\s*[^\s,;]+",
        RegexOptions.Compiled);

    private static readonly Regex CsdKeyPathRegex = new(
        @"(?i)(?:[A-Z]:\\|(?<![:/])/|\\|\.\.?[/\\]|[^\s,;""'()=<>/\\]+[/\\])[^\s,;""'()=<>]*\.key\b",
        RegexOptions.Compiled);

    private static readonly Regex ClabeFormattedOrCompactRegex = new(
        @"(?<!\d)(?:\d[-\s]?){17}\d(?!\d)",
        RegexOptions.Compiled);

    private static readonly Regex ClabeContextRegex = new(
        @"(?i)\b(?:clabe|cuenta\s+clabe|interbancaria)\s*[:=#-]?\s*$",
        RegexOptions.Compiled);

    private static readonly Regex NssFormattedOrCompactRegex = new(
        @"(?<!\d-)(?<!\d)(?:\d[-\s]?){10}\d(?!\d)(?!-\d)",
        RegexOptions.Compiled);

    private static readonly Regex NssContextRegex = new(
        @"(?i)\b(?:nss|imss|seguro\s+social|afiliaci[oó]n)\s*[:=#-]?\s*$",
        RegexOptions.Compiled);

    private static readonly Regex MxPhoneFormattedRegex = new(
        @"(?<!\d)(?:\+?52\s*1?\s*[-\s.]*)?(?:\(\d{2,3}\)\s*[-\s.]*|\d{2,3}[-\s.])\d{3,4}[-\s.]\d{4}(?!\d)",
        RegexOptions.Compiled);

    private static readonly Regex MxPhoneIntlOrContextRegex = new(
        @"(?i)(\b(?:tel(?:[eé]fono)?|cel(?:ular)?|whatsapp|m[oó]vil|phone)\s*[:=#-]?\s*)(?:\+?52\s*1?\s*)?\d{10}\b",
        RegexOptions.Compiled);

    private static readonly Regex MxPhonePlus52CompactRegex = new(
        @"(?<!\d)\+?52\s*1?\s*\d{10}(?!\d)",
        RegexOptions.Compiled);

    private static readonly (string Category, Regex Pattern, string Replacement)[] StandardRules =
    [
        ("CURP", new Regex(@"\b[A-Z]{4}\d{6}[HM][A-Z]{5}[0-9A-Z]\d\b", RegexOptions.Compiled | RegexOptions.IgnoreCase), "[CURP_REDACTADA]"),
        ("RFC", new Regex(@"\b[A-Z&Ñ]{3,4}\d{6}[A-Z0-9]{3}\b", RegexOptions.Compiled | RegexOptions.IgnoreCase), "[RFC_REDACTADO]"),
        ("TARJETA", new Regex(@"\b(?:\d{4}[-\s]?){3}\d{4}\b", RegexOptions.Compiled), "[TARJETA_REDACTADA]"),
        ("EMAIL", new Regex(@"\b[A-Z0-9._%+-]+@[A-Z0-9.-]+\.[A-Z]{2,}\b", RegexOptions.Compiled | RegexOptions.IgnoreCase), "[CORREO_REDACTADO]"),
        ("TOKEN", new Regex(@"\beyJ[A-Za-z0-9_-]{8,}\.[A-Za-z0-9_-]{8,}\.[A-Za-z0-9_-]{6,}\b", RegexOptions.Compiled), "[TOKEN_REDACTADO]"),
        ("SECRETO", new Regex(@"(?i)\b(password|passwd|apikey|api_key|secret)\s*[:=]\s*[^\s,;]+", RegexOptions.Compiled), "$1=[SECRETO_REDACTADO]")
    ];

    public PiiRedactionResult Redact(string? input)
    {
        if (string.IsNullOrEmpty(input))
            return new PiiRedactionResult(string.Empty, 0, Array.Empty<string>());

        string current = input;
        int totalCount = 0;
        var categories = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        current = ApplySimpleRule(current, PemPrivateKeyRegex, "[CLAVE_CSD_REDACTADA]", "CLAVE_CSD", ref totalCount, categories);
        current = ApplySimpleRule(current, CsdCredentialRegex, "$1=[CLAVE_CSD_REDACTADA]", "CLAVE_CSD", ref totalCount, categories);
        current = ApplySimpleRule(current, CsdKeyPathRegex, "[CLAVE_CSD_REDACTADA]", "CLAVE_CSD", ref totalCount, categories);

        current = ApplyConditionalDigits(current, ClabeFormattedOrCompactRegex, IsValidClabeOrContext, "[CLABE_REDACTADA]", "CLABE", ref totalCount, categories);

        foreach (var (category, pattern, replacement) in StandardRules)
        {
            current = ApplySimpleRule(current, pattern, replacement, category, ref totalCount, categories);
        }

        current = ApplyConditionalDigits(current, NssFormattedOrCompactRegex, IsValidNssOrContext, "[NSS_REDACTADO]", "NSS", ref totalCount, categories);
        current = ApplySimpleRule(current, MxPhoneIntlOrContextRegex, "$1[TELEFONO_REDACTADO]", "TELEFONO", ref totalCount, categories);
        current = ApplySimpleRule(current, MxPhonePlus52CompactRegex, "[TELEFONO_REDACTADO]", "TELEFONO", ref totalCount, categories);
        current = ApplyConditionalPhone(current, MxPhoneFormattedRegex, "[TELEFONO_REDACTADO]", "TELEFONO", ref totalCount, categories);

        return new PiiRedactionResult(current, totalCount, new List<string>(categories));
    }

    private static string ApplySimpleRule(
        string text, Regex pattern, string replacement, string category, ref int totalCount, HashSet<string> categories)
    {
        int matches = pattern.Matches(text).Count;
        if (matches <= 0) return text;
        totalCount += matches;
        categories.Add(category);
        return pattern.Replace(text, replacement);
    }

    private static string ApplyConditionalDigits(
        string text, Regex pattern, Func<string, string, int, bool> predicate, string replacement, string category,
        ref int totalCount, HashSet<string> categories)
    {
        int localCount = 0;
        string result = pattern.Replace(text, match =>
        {
            if (!predicate(text, match.Value, match.Index))
                return match.Value;
            localCount++;
            return replacement;
        });

        if (localCount > 0)
        {
            totalCount += localCount;
            categories.Add(category);
        }
        return result;
    }

    private static string ApplyConditionalPhone(
        string text, Regex pattern, string replacement, string category, ref int totalCount, HashSet<string> categories)
    {
        int localCount = 0;
        string result = pattern.Replace(text, match =>
        {
            int digitCount = 0;
            foreach (char ch in match.Value)
                if (char.IsDigit(ch)) digitCount++;
            if (digitCount is not (10 or 12 or 13))
                return match.Value;
            localCount++;
            return replacement;
        });

        if (localCount > 0)
        {
            totalCount += localCount;
            categories.Add(category);
        }
        return result;
    }

    private static bool IsValidClabeOrContext(string fullText, string rawMatch, int index)
    {
        string digits = ExtractDigits(rawMatch);
        if (digits.Length != 18) return false;
        return HasPrecedingContext(fullText, index, ClabeContextRegex) || IsValidBanxicoClabe(digits);
    }

    private static bool IsValidNssOrContext(string fullText, string rawMatch, int index)
    {
        string digits = ExtractDigits(rawMatch);
        if (digits.Length != 11) return false;
        return HasPrecedingContext(fullText, index, NssContextRegex) || IsValidImssNss(digits);
    }

    private static string ExtractDigits(string raw)
    {
        var sb = new StringBuilder(raw.Length);
        foreach (char ch in raw)
            if (char.IsDigit(ch)) sb.Append(ch);
        return sb.ToString();
    }

    private static bool HasPrecedingContext(string fullText, int index, Regex contextRegex)
    {
        if (index <= 0) return false;
        int start = Math.Max(0, index - 40);
        string prefix = fullText.Substring(start, index - start);
        return contextRegex.IsMatch(prefix);
    }

    private static bool IsValidBanxicoClabe(string digits)
    {
        if (digits.Length != 18) return false;
        ReadOnlySpan<int> weights = [3, 7, 1];
        int sum = 0;
        for (int i = 0; i < 17; i++)
        {
            int d = digits[i] - '0';
            if (d < 0 || d > 9) return false;
            sum += (d * weights[i % 3]) % 10;
        }
        int expectedCheck = (10 - (sum % 10)) % 10;
        return expectedCheck == (digits[17] - '0');
    }

    private static bool IsValidImssNss(string digits)
    {
        if (digits.Length != 11) return false;
        int sum = 0;
        for (int i = 0; i < 10; i++)
        {
            int d = digits[i] - '0';
            if (d < 0 || d > 9) return false;
            int prod = d * ((i % 2 == 0) ? 1 : 2);
            if (prod >= 10) prod = (prod / 10) + (prod % 10);
            sum += prod;
        }
        int expectedCheck = (10 - (sum % 10)) % 10;
        return expectedCheck == (digits[10] - '0');
    }
}
