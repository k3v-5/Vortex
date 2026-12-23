namespace Vortex.Integrations.Banking.Models;

public sealed class IntegrationServiceOptions
{
    public string ServiceName { get; set; } = "Vortex.Integrations.Banking";
    public string Mode { get; set; } = "Simulator";
    public string DefaultProvider { get; set; } = "Simulator";
    public string ServiceKeyHeader { get; set; } = "X-Vortex-Service-Key";
    public string ServiceKey { get; set; } = string.Empty;
    public string LiveProviderBaseUrl { get; set; } = string.Empty;
    public string LiveProviderApiKey { get; set; } = string.Empty;
    public string CompanyCode { get; set; } = string.Empty;
    public string IssuingBankCode { get; set; } = string.Empty;
    public string PrivateKeyPem { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 15;
}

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
