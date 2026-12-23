namespace Vortex.Integrations.Edi.Models;

public sealed class IntegrationServiceOptions
{
    public string ServiceName { get; set; } = "Vortex.Integrations.Edi";
    public string Mode { get; set; } = "Simulator";
    public string DefaultProvider { get; set; } = "Simulator";
    public string ServiceKeyHeader { get; set; } = "X-Vortex-Service-Key";
    public string ServiceKey { get; set; } = string.Empty;
    public string LiveProviderBaseUrl { get; set; } = string.Empty;
    public string LiveProviderApiKey { get; set; } = string.Empty;
    public string SenderQualifier { get; set; } = "ZZ";
    public string SenderId { get; set; } = "VORTEXERP";
    public string ReceiverQualifier { get; set; } = "ZZ";
    public int TimeoutSeconds { get; set; } = 15;
}

public sealed record EdiOutboundDispatchRequest(
    int CompanyId,
    string TradingPartnerCode,
    string TransactionSet,
    string ControlNumber,
    string? ShipmentReference,
    IReadOnlyList<string> VinsOrItems,
    string? RawPayload = null,
    string? Provider = null);

public sealed record EdiOutboundDispatchResult(
    string BatchId,
    string Status,
    string TransactionSet,
    string GeneratedPayload,
    DateTime DispatchedAtUtc,
    string Provider);

public sealed record EdiInboundParseRequest(
    int CompanyId,
    string TradingPartnerCode,
    string TransactionSet,
    string RawPayload,
    string? Provider = null);

public sealed record EdiParsedSegmentDto(
    string SegmentId,
    string ReferenceId,
    string StatusCode,
    string Description,
    DateTime EventTimestampUtc);

public sealed record EdiInboundParseResult(
    string BatchId,
    string TransactionSet,
    bool IsSchemaValid,
    int SegmentsParsed,
    IReadOnlyList<EdiParsedSegmentDto> Segments,
    string Provider);

public sealed record EdiBatchStatusDto(
    string BatchId,
    string Status,
    string TradingPartnerCode,
    string TransactionSet,
    int AcceptedCount,
    int RejectedCount,
    DateTime LastUpdatedAtUtc);
