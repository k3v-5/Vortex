namespace Vortex.Application.Features.Treasury.DTOs;

public record BankAccountSummaryDto(
    int Id,
    int CompanyId,
    string BankName,
    string AccountNumber,
    string Clabe,
    string Currency,
    string Alias,
    string AccountType,
    decimal CurrentBalance,
    bool IsActive,
    string? AccountingAccountCode,
    DateTime CreatedAtUtc);

public record BankAccountDetailDto(
    int Id,
    int CompanyId,
    string BankName,
    string AccountNumber,
    string Clabe,
    string Currency,
    string Alias,
    string AccountType,
    decimal CurrentBalance,
    bool IsActive,
    string? AccountingAccountCode,
    string? ComplementaryAccountCode,
    string FormatCheckNumber,
    bool AllowDirectPayments,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record CreateBankAccountRequest(
    int CompanyId,
    string BankName,
    string AccountNumber,
    string Clabe,
    string Alias,
    string AccountType = "CHEQUES",
    string Currency = "MXN",
    decimal InitialBalance = 0m,
    string AccountingAccountCode = "1120-001-0001");

public record BankMovementSummaryDto(
    int Id,
    int CompanyId,
    int BankAccountId,
    string MovementFolio,
    string MovementType,
    string Category,
    decimal Amount,
    string Currency,
    DateTime MovementDateUtc,
    string Status,
    string Concept,
    string ReferenceNumber,
    string? BeneficiaryOrClientName,
    string? BeneficiaryRfc,
    bool IsReconciled,
    DateTime CreatedAtUtc);

public record BankMovementDetailDto(
    int Id,
    int CompanyId,
    int BankAccountId,
    string MovementFolio,
    string MovementType,
    string Category,
    decimal Amount,
    string Currency,
    decimal ExchangeRate,
    DateTime MovementDateUtc,
    string Status,
    string Concept,
    string ReferenceNumber,
    string? BeneficiaryOrClientName,
    string? BeneficiaryRfc,
    int? RelatedInvoiceId,
    int? RelatedTripSettlementId,
    bool IsReconciled,
    DateTime? ReconciledAtUtc,
    string? ReconciledBy,
    string? BankStatementFolio,
    string? ReconciliationNotes,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record CreateBankMovementRequest(
    int CompanyId,
    int BankAccountId,
    string MovementType,
    string Category,
    decimal Amount,
    string Concept,
    string ReferenceNumber,
    string? BeneficiaryOrClientName = null,
    string? BeneficiaryRfc = null,
    int? RelatedInvoiceId = null,
    int? RelatedTripSettlementId = null,
    DateTime? MovementDateUtc = null);

public record ReconcileBankMovementRequest(
    string BankStatementFolio,
    DateTime BankStatementDateUtc,
    string? Notes = null);

public record PaymentComplementSummaryDto(
    int Id,
    int CompanyId,
    string Folio,
    string Series,
    DateTime PaymentDateUtc,
    string PaymentForm,
    string Currency,
    decimal TotalAmountPaid,
    string Status,
    string ClientRfc,
    string ClientBusinessName,
    string? SatUuid,
    DateTime? StampedAtUtc,
    int RelatedDocumentsCount,
    DateTime CreatedAtUtc);

public record PaymentComplementItemDto(
    int Id,
    int RelatedInvoiceId,
    string RelatedInvoiceUuid,
    string RelatedInvoiceFolio,
    int InstallmentNumber,
    decimal PreviousBalanceAmount,
    decimal PaidAmount,
    decimal OutstandingBalanceAmount);

public record PaymentComplementStampDto(
    string SatUuid,
    DateTime StampedAtUtc,
    string SatCertificateNumber,
    string CfdiStamp,
    string SatStamp,
    string OriginalString,
    string QrCode,
    string PacProvider);

public record PaymentComplementDetailDto(
    int Id,
    int CompanyId,
    string Folio,
    string Series,
    int? BankMovementId,
    DateTime PaymentDateUtc,
    string PaymentForm,
    string Currency,
    decimal TotalAmountPaid,
    string Status,
    int ClientId,
    string ClientRfc,
    string ClientBusinessName,
    string ClientTaxRegime,
    string ClientPostalCode,
    PaymentComplementStampDto? Stamp,
    IReadOnlyList<PaymentComplementItemDto> RelatedDocuments,
    DateTime CreatedAtUtc,
    string CreatedBy);

public record PaymentComplementDocItemRequest(
    int RelatedInvoiceId,
    int InstallmentNumber,
    decimal PreviousBalanceAmount,
    decimal PaidAmount);

public record CreatePaymentComplementRequest(
    int CompanyId,
    int ClientId,
    string ClientRfc,
    string ClientBusinessName,
    string PaymentForm = "03",
    string Currency = "MXN",
    int? BankMovementId = null,
    DateTime? PaymentDateUtc = null,
    List<PaymentComplementDocItemRequest>? RelatedDocuments = null);

public record TreasuryHealthDto(
    bool IsHealthy,
    decimal UnreconciledAmount,
    int PendingMovementsCount,
    string Status,
    string Message);
