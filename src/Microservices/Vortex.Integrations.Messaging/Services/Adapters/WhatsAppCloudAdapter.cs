using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Vortex.Integrations.Messaging.Models;

namespace Vortex.Integrations.Messaging.Services.Adapters;

/// <summary>
/// Meta WhatsApp Business Cloud API adapter (POST /{version}/{phoneNumberId}/messages).
/// Uses IntegrationServiceOptions.AccountId (Phone-Number-ID) and LiveProviderApiKey (Access Token).
/// </summary>
public static class WhatsAppCloudAdapter
{
    private const string DefaultBaseUrl = "https://graph.facebook.com";

    public static async Task<(int StatusCode, object Body)> SendAsync(
        HttpClient httpClient,
        IntegrationServiceOptions opts,
        WhatsAppSendRequest req,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(opts.AccountId) || string.IsNullOrWhiteSpace(opts.LiveProviderApiKey))
            return (StatusCodes.Status503ServiceUnavailable,
                new { errorCode = "LIVE_PROVIDER_NOT_CONFIGURED", error = "AccountId (Phone-Number-ID) y LiveProviderApiKey son obligatorios para WhatsApp Cloud API." });

        string baseUrl = string.IsNullOrWhiteSpace(opts.LiveProviderBaseUrl) ? DefaultBaseUrl : opts.LiveProviderBaseUrl.TrimEnd('/');
        string version = string.IsNullOrWhiteSpace(opts.GraphApiVersion) ? "v22.0" : opts.GraphApiVersion.Trim();
        string url = $"{baseUrl}/{version}/{Uri.EscapeDataString(opts.AccountId.Trim())}/messages";
        string toNormalized = req.RecipientOrGroupId.Trim().TrimStart('+').Replace(" ", string.Empty).Replace("-", string.Empty);

        object payload = !string.IsNullOrWhiteSpace(req.TemplateName)
            ? new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = toNormalized,
                type = "template",
                template = new
                {
                    name = req.TemplateName.Trim(),
                    language = new { code = "es_MX" },
                    components = BuildTemplateComponents(req.TemplateParameters)
                }
            }
            : new
            {
                messaging_product = "whatsapp",
                recipient_type = "individual",
                to = toNormalized,
                type = "text",
                text = new { preview_url = false, body = req.MessageText }
            };

        using var httpReq = new HttpRequestMessage(HttpMethod.Post, url);
        httpReq.Headers.Authorization = new AuthenticationHeaderValue("Bearer", opts.LiveProviderApiKey.Trim());
        httpReq.Content = JsonContent.Create(payload);

        using var resp = await httpClient.SendAsync(httpReq, ct);
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            return ((int)resp.StatusCode, new { errorCode = "UPSTREAM_ERROR", error = raw });

        string messageId = ParseMessageId(raw);
        return (StatusCodes.Status200OK, new MessagingDispatchResult(messageId, "WHATSAPP", "QUEUED", toNormalized, DateTime.UtcNow, "WhatsAppCloud"));
    }

    public static string ParseMessageId(string json)
    {
        using var doc = JsonDocument.Parse(json);
        if (doc.RootElement.TryGetProperty("messages", out var msgs)
            && msgs.ValueKind == JsonValueKind.Array
            && msgs.GetArrayLength() > 0
            && msgs[0].TryGetProperty("id", out var id))
            return id.GetString() ?? string.Empty;
        return string.Empty;
    }

    private static object[] BuildTemplateComponents(IReadOnlyDictionary<string, string>? parameters)
    {
        if (parameters is null || parameters.Count == 0) return Array.Empty<object>();
        return
        [
            new
            {
                type = "body",
                parameters = parameters.Values.Select(v => new { type = "text", text = v }).ToArray()
            }
        ];
    }
}
