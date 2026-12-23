namespace Vortex.Integrations.Fuel.Models;

public sealed class IntegrationServiceOptions
{
    public string ServiceName { get; set; } = "Vortex.Integrations.Fuel";
    public string Mode { get; set; } = "Simulator";
    public string DefaultProvider { get; set; } = "Simulator";
    public string ServiceKeyHeader { get; set; } = "X-Vortex-Service-Key";
    public string ServiceKey { get; set; } = string.Empty;
    public string LiveProviderBaseUrl { get; set; } = string.Empty;
    public string LiveProviderApiKey { get; set; } = string.Empty;
    public string AuthHeaderName { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 15;
}

public sealed record FuelTransactionsSyncRequest(
    int CompanyId,
    DateTime FromUtc,
    DateTime ToUtc,
    string? CardNumber = null,
    string? Provider = null);

public sealed record FuelTransactionItemDto(
    string ExternalTransactionId,
    string CardNumber,
    string Provider,
    string StationCode,
    string StationName,
    string FuelType,
    decimal Liters,
    decimal UnitPriceMxn,
    decimal TotalAmountMxn,
    decimal OdometerKm,
    DateTime TransactionTimestampUtc,
    string? UnitCode = null);

public sealed record FuelTransactionsSyncResult(
    string Provider,
    int CompanyId,
    decimal TotalLiters,
    decimal TotalAmountMxn,
    IReadOnlyList<FuelTransactionItemDto> Transactions);

public sealed record FuelCardAuthorizeRequest(
    int CompanyId,
    string CardNumber,
    string UnitCode,
    decimal MaxAmountMxn,
    decimal MaxLiters,
    string? DriverCode = null,
    string? Provider = null);

public sealed record FuelCardAuthorizeResult(
    string AuthorizationCode,
    bool Approved,
    string Status,
    decimal AuthorizedLimitMxn,
    DateTime ExpiresAtUtc,
    string Provider);

public sealed record FuelCardBalanceDto(
    string CardNumber,
    string Provider,
    string Status,
    decimal AvailableBalanceMxn,
    decimal DailyLimitMxn,
    DateTime CheckedAtUtc);
