namespace Vortex.Integrations.Tolls.Models;

public sealed class IntegrationServiceOptions
{
    public string ServiceName { get; set; } = "Vortex.Integrations.Tolls";
    public string Mode { get; set; } = "Simulator";
    public string DefaultProvider { get; set; } = "Simulator";
    public string ServiceKeyHeader { get; set; } = "X-Vortex-Service-Key";
    public string ServiceKey { get; set; } = string.Empty;
    public string LiveProviderBaseUrl { get; set; } = string.Empty;
    public string LiveProviderApiKey { get; set; } = string.Empty;
    public string AuthHeaderName { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 15;
}

public sealed record TollCrossingsSyncRequest(
    int CompanyId,
    DateTime FromUtc,
    DateTime ToUtc,
    string? TagNumber = null,
    string? Provider = null);

public sealed record TollCrossingRecordDto(
    string ExternalCrossingId,
    string TagNumber,
    string Provider,
    string TollBoothCode,
    string TollBoothName,
    string HighwayName,
    decimal AmountMxn,
    decimal TaxMxn,
    int Axles,
    DateTime CrossingTimestampUtc,
    string? UnitCode = null);

public sealed record TollCrossingsSyncResult(
    string Provider,
    int CompanyId,
    DateTime SyncedAtUtc,
    decimal TotalAmountMxn,
    IReadOnlyList<TollCrossingRecordDto> Crossings);

public sealed record TollDisputeRequest(
    int CompanyId,
    string ExternalCrossingId,
    string TagNumber,
    string ReasonCode,
    string Description,
    decimal ClaimedAmountMxn,
    string? Provider = null);

public sealed record TollDisputeResult(
    string DisputeFolio,
    string Status,
    string Provider,
    DateTime SubmittedAtUtc);

public sealed record TollTagBalanceDto(
    string TagNumber,
    string Provider,
    string Status,
    decimal BalanceMxn,
    decimal CreditLimitMxn,
    DateTime CheckedAtUtc);
