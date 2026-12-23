using System.Text.RegularExpressions;

namespace Vortex.Application.Common.Integrations;

public enum IntegrationServiceMode
{
    InProcessSimulator = 0,
    HttpMicroservice = 1,
    Disabled = 2
}

public static partial class IntegrationSchemaHelper
{
    private static readonly int[] ClabeWeights = [3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7, 1, 3, 7];

    [GeneratedRegex(@"^\d{18}$", RegexOptions.Compiled)]
    private static partial Regex ClabeRegex();

    [GeneratedRegex(@"^\+[1-9]\d{7,14}$", RegexOptions.Compiled)]
    private static partial Regex E164PhoneRegex();

    [GeneratedRegex(@"^[A-HJ-NPR-Z0-9]{17}$", RegexOptions.Compiled)]
    private static partial Regex VinRegex();

    [GeneratedRegex(@"^[A-Za-z0-9\-_]{6,40}$", RegexOptions.Compiled)]
    private static partial Regex TrackingKeyRegex();

    public static bool IsValidMexicanClabe(string? clabe)
    {
        if (string.IsNullOrWhiteSpace(clabe))
            return false;

        var trimmed = clabe.Trim();
        if (!ClabeRegex().IsMatch(trimmed))
            return false;

        int sum = 0;
        for (int i = 0; i < 17; i++)
        {
            int digit = trimmed[i] - '0';
            sum += (digit * ClabeWeights[i]) % 10;
        }

        int checkDigit = (10 - (sum % 10)) % 10;
        return checkDigit == (trimmed[17] - '0');
    }

    public static bool IsValidE164Phone(string? phone) =>
        !string.IsNullOrWhiteSpace(phone) && E164PhoneRegex().IsMatch(phone.Trim());

    public static bool IsValidLatLon(double latitude, double longitude) =>
        !double.IsNaN(latitude) && !double.IsInfinity(latitude) &&
        !double.IsNaN(longitude) && !double.IsInfinity(longitude) &&
        latitude is >= -90.0 and <= 90.0 &&
        longitude is >= -180.0 and <= 180.0;

    public static bool IsValidVin(string? vin) =>
        !string.IsNullOrWhiteSpace(vin) && VinRegex().IsMatch(vin.Trim().ToUpperInvariant());

    public static bool IsValidTrackingKey(string? trackingKey) =>
        !string.IsNullOrWhiteSpace(trackingKey) && TrackingKeyRegex().IsMatch(trackingKey.Trim());
}

// ---------------------------------------------------------------------------
// 1. Telemetry (GPS / ECM / AVL)
// ---------------------------------------------------------------------------
public sealed record TelemetrySyncRequest(
    int CompanyId,
    DateTime FromUtc,
    DateTime ToUtc,
    string? UnitCode = null,
    string? Provider = null);

public sealed record TelemetryUnitPositionDto(
    string UnitCode,
    string Provider,
    double Latitude,
    double Longitude,
    double SpeedKmh,
    double HeadingDegrees,
    double OdometerKm,
    double FuelLevelPercent,
    double? EngineRpm,
    double? CoolantTempC,
    bool IgnitionOn,
    DateTime FixTimestampUtc,
    string? AlertCode = null);

public sealed record TelemetrySyncResult(
    string Provider,
    int CompanyId,
    DateTime SyncedAtUtc,
    IReadOnlyList<TelemetryUnitPositionDto> Positions);

public sealed record TelemetryWebhookPingRequest(
    int CompanyId,
    string UnitCode,
    string Provider,
    double Latitude,
    double Longitude,
    double SpeedKmh,
    double OdometerKm,
    double FuelLevelPercent,
    DateTime FixTimestampUtc,
    string? AlertCode = null);

public sealed record TelemetryWebhookAckDto(
    bool Accepted,
    string CorrelationId,
    string UnitCode,
    DateTime ReceivedAtUtc);

// ---------------------------------------------------------------------------
// 2. Tolls / Tags (IAVE / TeleVia / PASE / Capufe)
// ---------------------------------------------------------------------------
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

// ---------------------------------------------------------------------------
// 3. Banking (SPEI / Banxico / CEP)
// ---------------------------------------------------------------------------
public sealed record SpeiCepVerifyRequest(
    int CompanyId,
    DateTime OperationDate,
    string TrackingKey,
    string IssuingBankCode,
    string ReceivingBankCode,
    string BeneficiaryAccountOrClabe,
    decimal AmountMxn,
    string? Provider = null);

public sealed record SpeiCepVerifyResult(
    bool IsValid,
    string CepStatus,
    string TrackingKey,
    string? DigitalStamp,
    string? PaymentChain,
    DateTime? CreditedAtUtc,
    string Provider);

public sealed record SpeiDisbursementRequest(
    int CompanyId,
    string ReferenceCode,
    string BeneficiaryName,
    string BeneficiaryRfc,
    string BeneficiaryClabe,
    decimal AmountMxn,
    string Concept,
    string? Provider = null);

public sealed record SpeiDisbursementResult(
    string TrackingKey,
    string Status,
    string Provider,
    decimal AmountMxn,
    DateTime RequestedAtUtc);

public sealed record BankStatementParseRequest(
    int CompanyId,
    string BankCode,
    string AccountNumber,
    string Format,
    string RawContent,
    string? Provider = null);

public sealed record BankStatementEntryDto(
    DateTime ValueDate,
    string Reference,
    string Description,
    decimal CreditAmount,
    decimal DebitAmount,
    decimal RunningBalance,
    string? TrackingKey = null);

public sealed record BankStatementParseResult(
    string BankCode,
    string AccountNumber,
    int EntriesParsed,
    decimal TotalCredits,
    decimal TotalDebits,
    IReadOnlyList<BankStatementEntryDto> Entries);

// ---------------------------------------------------------------------------
// 4. Fuel Cards (Edenred / Efectivale / SiVale)
// ---------------------------------------------------------------------------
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
