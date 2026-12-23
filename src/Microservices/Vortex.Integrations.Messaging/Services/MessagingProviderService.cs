using System.Collections.Concurrent;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Options;
using Vortex.Integrations.Messaging.Models;
using Vortex.Integrations.Messaging.Services.Adapters;

namespace Vortex.Integrations.Messaging.Services;

public sealed partial class MessagingProviderService
{
    public static readonly string[] SupportedProviders = ["WhatsAppCloud", "TwilioSms", "Simulator"];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { PropertyNameCaseInsensitive = true };

    [GeneratedRegex(@"^\+[1-9]\d{7,14}$", RegexOptions.Compiled)]
    private static partial Regex E164Regex();

    private readonly HttpClient _httpClient;
    private readonly IOptionsMonitor<IntegrationServiceOptions> _options;
    private readonly ConcurrentDictionary<string, MessagingDeliveryStatusDto> _statuses = new(StringComparer.OrdinalIgnoreCase);

    public MessagingProviderService(HttpClient httpClient, IOptionsMonitor<IntegrationServiceOptions> options)
    {
        _httpClient = httpClient;
        _options = options;
    }

    public static string? ValidateWhatsApp(WhatsAppSendRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.RecipientOrGroupId)) return "RecipientOrGroupId es obligatorio.";
        if (string.IsNullOrWhiteSpace(req.MessageText)) return "MessageText es obligatorio.";
        return null;
    }

    public static string? ValidateSms(SmsSendRequest req)
    {
        if (req.CompanyId <= 0) return "CompanyId debe ser mayor a cero.";
        if (string.IsNullOrWhiteSpace(req.PhoneNumberE164) || !E164Regex().IsMatch(req.PhoneNumberE164.Trim()))
            return "PhoneNumberE164 debe cumplir con el formato E.164 (ej. +525512345678).";
        if (string.IsNullOrWhiteSpace(req.MessageText)) return "MessageText es obligatorio.";
        return null;
    }

    public async Task<(int StatusCode, object Body)> SendWhatsAppAsync(WhatsAppSendRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
        {
            if (string.Equals(provider, "WhatsAppCloud", StringComparison.OrdinalIgnoreCase))
                return await SafelyCallAsync(() => WhatsAppCloudAdapter.SendAsync(_httpClient, opts, req, ct));
            return await ForwardAsync<WhatsAppSendRequest, MessagingDispatchResult>(opts, HttpMethod.Post, "/api/v1/messaging/whatsapp/send", req, ct);
        }

        string id = $"wamid.{Guid.NewGuid():N}";
        _statuses[id] = new MessagingDeliveryStatusDto(id, "WHATSAPP", "DELIVERED", DateTime.UtcNow, null);
        return (StatusCodes.Status200OK, new MessagingDispatchResult(id, "WHATSAPP", "QUEUED", req.RecipientOrGroupId.Trim(), DateTime.UtcNow, provider));
    }

    public async Task<(int StatusCode, object Body)> SendSmsAsync(SmsSendRequest req, CancellationToken ct)
    {
        var opts = _options.CurrentValue;
        string provider = ResolveProvider(req.Provider, opts);
        if (IsLiveMode(opts))
        {
            if (string.Equals(provider, "TwilioSms", StringComparison.OrdinalIgnoreCase))
                return await SafelyCallAsync(() => TwilioSmsAdapter.SendSmsAsync(_httpClient, opts, req, ct));
            return await ForwardAsync<SmsSendRequest, MessagingDispatchResult>(opts, HttpMethod.Post, "/api/v1/messaging/sms/send", req, ct);
        }

        string id = $"SM{Guid.NewGuid():N}"[..34];
        _statuses[id] = new MessagingDeliveryStatusDto(id, "SMS", "DELIVERED", DateTime.UtcNow, null);
        return (StatusCodes.Status200OK, new MessagingDispatchResult(id, "SMS", "QUEUED", req.PhoneNumberE164.Trim(), DateTime.UtcNow, provider));
    }

    public async Task<(int StatusCode, object Body)> GetStatusAsync(string messageId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(messageId))
            return (StatusCodes.Status400BadRequest, new { errorCode = "VALIDATION_ERROR", error = "messageId es obligatorio." });

        var opts = _options.CurrentValue;
        if (IsLiveMode(opts))
        {
            if (string.Equals(opts.DefaultProvider, "TwilioSms", StringComparison.OrdinalIgnoreCase) && messageId.Trim().StartsWith("SM", StringComparison.OrdinalIgnoreCase))
                return await SafelyCallAsync(() => TwilioSmsAdapter.GetStatusAsync(_httpClient, opts, messageId, ct));
            return await ForwardAsync<object, MessagingDeliveryStatusDto>(opts, HttpMethod.Get, $"/api/v1/messaging/status/{Uri.EscapeDataString(messageId.Trim())}", null, ct);
        }

        string id = messageId.Trim();
        var status = _statuses.GetValueOrDefault(id)
            ?? new MessagingDeliveryStatusDto(id, id.StartsWith("wamid.", StringComparison.OrdinalIgnoreCase) ? "WHATSAPP" : "SMS", "DELIVERED", DateTime.UtcNow, null);
        return (StatusCodes.Status200OK, status);
    }

    private async Task<(int StatusCode, object Body)> ForwardAsync<TReq, TResp>(
        IntegrationServiceOptions opts, HttpMethod method, string path, TReq? payload, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl))
            return (StatusCodes.Status503ServiceUnavailable, new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "LiveProviderBaseUrl no configurado para modo Live." });

        try
        {
            using var reqMsg = new HttpRequestMessage(method, opts.LiveProviderBaseUrl.TrimEnd('/') + path);
            if (!string.IsNullOrWhiteSpace(opts.LiveProviderApiKey))
                reqMsg.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opts.LiveProviderApiKey);
            if (payload is not null)
                reqMsg.Content = JsonContent.Create(payload, options: JsonOptions);

            using var resp = await _httpClient.SendAsync(reqMsg, ct);
            var raw = await resp.Content.ReadAsStringAsync(ct);
            if (!resp.IsSuccessStatusCode)
                return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });
            var parsed = JsonSerializer.Deserialize<TResp>(raw, JsonOptions);
            if (parsed is null)
                return (StatusCodes.Status502BadGateway, new { errorCode = "UPSTREAM_INVALID_RESPONSE", error = "Respuesta vacía del proveedor." });
            return (StatusCodes.Status200OK, parsed);
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
        {
            return (StatusCodes.Status503ServiceUnavailable, new { errorCode = "UPSTREAM_UNAVAILABLE", error = ex.Message });
        }
    }

    private static async Task<(int StatusCode, object Body)> SafelyCallAsync(Func<Task<(int StatusCode, object Body)>> call)
    {
        try
        {
            return await call();
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException or JsonException)
        {
            return (StatusCodes.Status503ServiceUnavailable, new { errorCode = "UPSTREAM_UNAVAILABLE", error = ex.Message });
        }
    }

    private static bool IsLiveMode(IntegrationServiceOptions opts) =>
        string.Equals(opts.Mode, "Live", StringComparison.OrdinalIgnoreCase);

    private static string ResolveProvider(string? requested, IntegrationServiceOptions opts) =>
        !string.IsNullOrWhiteSpace(requested) ? requested.Trim() : (string.IsNullOrWhiteSpace(opts.DefaultProvider) ? "Simulator" : opts.DefaultProvider.Trim());
}
