using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Vortex.Integrations.Messaging.Models;

namespace Vortex.Integrations.Messaging.Services.Adapters;

/// <summary>
/// Twilio Messaging REST API adapter (2010-04-01 Messages.json).
/// Uses AccountId (Account SID), LiveProviderApiKey (Auth Token), and SenderId (From E.164).
/// </summary>
public static class TwilioSmsAdapter
{
    private const string DefaultBaseUrl = "https://api.twilio.com";

    public static async Task<(int StatusCode, object Body)> SendSmsAsync(
        HttpClient httpClient,
        IntegrationServiceOptions opts,
        SmsSendRequest req,
        CancellationToken ct)
    {
        string fromNumber = !string.IsNullOrWhiteSpace(req.SenderId) ? req.SenderId.Trim() : opts.SenderId.Trim();
        if (string.IsNullOrWhiteSpace(opts.AccountId) || string.IsNullOrWhiteSpace(opts.LiveProviderApiKey) || string.IsNullOrWhiteSpace(fromNumber))
            return (StatusCodes.Status503ServiceUnavailable,
                new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "AccountId, LiveProviderApiKey y SenderId son obligatorios para Twilio SMS." });

        string baseUrl = string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl) ? DefaultBaseUrl : opts.LiveProviderBaseUrl.TrimEnd('/');
        string url = $"{baseUrl}/2010-04-01/Accounts/{Uri.EscapeDataString(opts.AccountId.Trim())}/Messages.json";

        using var httpReq = new HttpRequestMessage(HttpMethod.Post, url);
        ApplyBasicAuth(httpReq, opts.AccountId.Trim(), opts.LiveProviderApiKey.Trim());
        httpReq.Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["To"] = req.PhoneNumberE164.Trim(),
            ["From"] = fromNumber,
            ["Body"] = req.MessageText
        });

        using var resp = await httpClient.SendAsync(httpReq, ct);
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });

        var (sid, status) = ParseMessage(raw);
        return (StatusCodes.Status200OK, new MessagingDispatchResult(sid, "SMS", status.ToUpperInvariant(), req.PhoneNumberE164.Trim(), DateTime.UtcNow, "TwilioSms"));
    }

    public static async Task<(int StatusCode, object Body)> GetStatusAsync(
        HttpClient httpClient,
        IntegrationServiceOptions opts,
        string messageId,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.AccountId) || string.IsNullOrWhiteSpace(opts.LiveProviderApiKey))
            return (StatusCodes.Status503ServiceUnavailable,
                new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "AccountId y LiveProviderApiKey son obligatorios para Twilio SMS." });

        string baseUrl = string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl) ? DefaultBaseUrl : opts.LiveProviderBaseUrl.TrimEnd('/');
        string url = $"{baseUrl}/2010-04-01/Accounts/{Uri.EscapeDataString(opts.AccountId.Trim())}/Messages/{Uri.EscapeDataString(messageId.Trim())}.json";

        using var httpReq = new HttpRequestMessage(HttpMethod.Get, url);
        ApplyBasicAuth(httpReq, opts.AccountId.Trim(), opts.LiveProviderApiKey.Trim());

        using var resp = await httpClient.SendAsync(httpReq, ct);
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });

        using var doc = JsonDocument.Parse(raw);
        string status = doc.RootElement.TryGetProperty("status", out var st) ? (st.GetString() ?? "unknown") : "unknown";
        string? errMsg = doc.RootElement.TryGetProperty("error_message", out var em) && em.ValueKind == JsonValueKind.String ? em.GetString() : null;
        return (StatusCodes.Status200OK, new MessagingDeliveryStatusDto(messageId.Trim(), "SMS", status.ToUpperInvariant(), DateTime.UtcNow, errMsg));
    }

    public static (string Sid, string Status) ParseMessage(string json)
    {
        using var doc = JsonDocument.Parse(json);
        string sid = doc.RootElement.TryGetProperty("sid", out var s) ? (s.GetString() ?? string.Empty) : string.Empty;
        string status = doc.RootElement.TryGetProperty("status", out var st) ? (st.GetString() ?? "queued") : "queued";
        return (sid, status);
    }

    private static void ApplyBasicAuth(HttpRequestMessage req, string sid, string token)
    {
        string basic = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{sid}:{token}"));
        req.Headers.Authorization = new AuthenticationHeaderValue("Basic", basic);
    }
}
