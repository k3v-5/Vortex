namespace Vortex.Application.Features.Credit.DTOs;

public record CustomerDto(
    int Id,
    int CompanyId,
    string CustomerCode,
    string LegalName,
    string TradeName,
    string ContactEmail,
    string ContactPhone,
    string CustomerType,
    bool IsActive,
    CustomerCreditProfileDto? CreditProfile,
    CustomerTaxProfileDto? TaxProfile);

public record CustomerCreditProfileDto(
    int Id,
    int CustomerId,
    decimal CreditLimit,
    int CreditDays,
    decimal CurrentBalance,
    decimal AvailableCredit,
    bool IsCreditBlocked,
    string? CreditBlockReason,
    int AllowGraceDays,
    bool RequiresCollectionReceipt,
    string? Notes);

public record CustomerTaxProfileDto(
    int Id,
    int CustomerId,
    string Rfc,
    string FiscalRegime,
    string FiscalPostalCode,
    string DefaultCfdiUsage,
    string StreetAddress,
    string City,
    string State,
    string Country);

public record CreateCustomerRequest(
    int CompanyId,
    string CustomerCode,
    string LegalName,
    string TradeName,
    string ContactEmail,
    string ContactPhone,
    string CustomerType,
    decimal CreditLimit,
    int CreditDays,
    string Rfc,
    string FiscalRegime,
    string FiscalPostalCode,
    string DefaultCfdiUsage,
    string StreetAddress,
    string City,
    string State,
    string Country = "MEX");

public record UpdateCreditProfileRequest(
    decimal CreditLimit,
    int CreditDays,
    int AllowGraceDays,
    bool RequiresCollectionReceipt,
    string? Notes);

public record ToggleCreditBlockRequest(
    bool IsBlocked,
    string Reason);

public record ApplyCustomerPaymentRequest(
    int CompanyId,
    int CustomerId,
    int InvoiceId,
    decimal AmountToApply,
    DateTime PaymentDateUtc,
    string PaymentMethodSat,
    string ReferenceOrTrackingKey,
    int? BankMovementId,
    decimal ExchangeRate = 1.0m,
    string? Notes = null);

public record CustomerPaymentApplicationDto(
    int Id,
    int CompanyId,
    int CustomerId,
    string CustomerName,
    int InvoiceId,
    string InvoiceFolio,
    string ApplicationFolio,
    DateTime PaymentDateUtc,
    decimal PreviousBalance,
    decimal AmountApplied,
    decimal RemainingBalance,
    int InstallmentNumber,
    string PaymentMethodSat,
    string ReferenceOrTrackingKey,
    string Status,
    string? Notes);

public record PendingCustomerInvoiceDto(
    int InvoiceId,
    string Folio,
    string Serie,
    DateTime IssueDateUtc,
    decimal Total,
    decimal PendingBalance,
    int DaysElapsed,
    int DaysOverdue,
    bool IsOverdue,
    string Status);

public record AgingSummaryKpiDto(
    decimal TotalPortfolioBalance,
    decimal TotalCurrentAmount,
    decimal TotalOverdueAmount,
    decimal Total1To30,
    decimal Total31To60,
    decimal Total61To90,
    decimal TotalOver90,
    int TotalCustomersCount,
    int BlockedCustomersCount,
    int TotalOverdueInvoicesCount);
