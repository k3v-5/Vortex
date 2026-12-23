namespace Vortex.Integrations.Messaging.Models;

public sealed class IntegrationServiceOptions
{
    public string ServiceName { get; set; } = "Vortex.Integrations.Messaging";
    public string Mode { get; set; } = "Simulator";
    public string DefaultProvider { get; set; } = "Simulator";
    public string ServiceKeyHeader { get; set; } = "X-Vortex-Service-Key";
    public string ServiceKey { get; set; } = string.Empty;
    public string LiveProviderBaseUrl { get; set; } = string.Empty;
    public string LiveProviderApiKey { get; set; } = string.Empty;
    public string AccountId { get; set; } = string.Empty;
    public string SenderId { get; set; } = string.Empty;
    public string GraphApiVersion { get; set; } = "v22.0";
    public int TimeoutSeconds { get; set; } = 15;
}

public sealed record WhatsAppSendRequest(
    int CompanyId,
    string RecipientOrGroupId,
    string MessageText,
    string? TemplateName = null,
    IReadOnlyDictionary<string, string>? TemplateParameters = null,
    string? Provider = null);

public sealed record SmsSendRequest(
    int CompanyId,
    string PhoneNumberE164,
    string MessageText,
    string? SenderId = null,
    string? Provider = null);

public sealed record MessagingDispatchResult(
    string MessageId,
    string Channel,
    string Status,
    string Recipient,
    DateTime QueuedAtUtc,
    string Provider);

public sealed record MessagingDeliveryStatusDto(
    string MessageId,
    string Channel,
    string Status,
    DateTime UpdatedAtUtc,
    string? FailureReason = null);
