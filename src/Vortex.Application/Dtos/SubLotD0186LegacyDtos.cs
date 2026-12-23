using System;

namespace Vortex.Application.Dtos;

public record SaveYardOriginDestinationLegacyRequest(
    int Id,
    int CompanyId,
    string Name,
    bool IsOrigin,
    bool IsDestination,
    string PostalCode,
    int CountryId,
    string? CountryName,
    int StateId,
    string? StateName,
    int MunicipalityId,
    string? MunicipalityName,
    decimal? Latitude,
    decimal? Longitude,
    string? Comments,
    bool ValidateSatPostalCode = true,
    string? User = null);

public record YardOriginDestinationLegacyDto(
    int Id,
    int CompanyId,
    string Name,
    bool IsOrigin,
    bool IsDestination,
    string PostalCode,
    int CountryId,
    string CountryName,
    int StateId,
    string StateName,
    int MunicipalityId,
    string MunicipalityName,
    decimal? Latitude,
    decimal? Longitude,
    string Comments,
    string Status,
    string Message);

public record SaveAgreementUnitCategoryPayLegacyRequest(
    int Id,
    int CompanyId,
    bool UsaPagoCategoria,
    int SalesAgreementId,
    string? AgreementName,
    int UnitCategoryId,
    string? UnitCategoryName,
    decimal OperatorPay,
    string? Currency,
    decimal ExchangeRate,
    decimal Reembark1OperatorPay = 0m,
    decimal Reembark2OperatorPay = 0m,
    bool HasExpeditedReturn = false,
    string? User = null);

public record AgreementUnitCategoryPayLegacyDto(
    int Id,
    int CompanyId,
    int SalesAgreementId,
    string AgreementName,
    int UnitCategoryId,
    string UnitCategoryName,
    decimal OperatorPay,
    string Currency,
    decimal ExchangeRate,
    decimal Reembark1OperatorPay,
    decimal Reembark2OperatorPay,
    bool HasExpeditedReturn,
    string Status,
    string Message);

public record SaveSavingsLoanManualPaymentLegacyRequest(
    int Id,
    int CompanyId,
    int LoanId,
    decimal PrincipalAmount,
    decimal InterestAmount,
    DateTime? PaymentDateUtc,
    DateTime? DepositDateUtc,
    string? DepositAccount,
    int? SettlementId = null,
    string? Notes = null,
    string? User = null);

public record SavingsLoanManualPaymentLegacyDto(
    int Id,
    int CompanyId,
    int LoanId,
    decimal PrincipalAmount,
    decimal InterestAmount,
    decimal TotalPaymentAmount,
    DateTime PaymentDateUtc,
    string PaymentModule,
    DateTime? DepositDateUtc,
    string DepositAccount,
    int? SettlementId,
    string Notes,
    string Status,
    string Message);

public record SaveSupplierPaymentReferenceLegacyRequest(
    int Id,
    int CompanyId,
    int BankAccountId,
    string OwnAccountCurrency,
    int SupplierId,
    bool HasBeneficiaryBankAccount,
    string? SupplierBankAccount,
    string PayableCurrency,
    decimal ExchangeRate,
    DateTime DepositDateUtc,
    DateTime BankMovementDateUtc,
    DateTime? AdvanceOrInvoiceDateUtc,
    bool PreventPriorDepositDates,
    bool EnforceExactDateMatch,
    string? PaymentReference,
    string? PolicyNumber,
    decimal DepositAmount,
    string? User = null);

public record DeleteSupplierPaymentReferenceLegacyRequest(
    int Id,
    int CompanyId,
    bool IsAccountingPeriodClosed,
    string? User = null);

public record ApplySupplierAdvanceReferenceLegacyRequest(
    int Id,
    int CompanyId,
    decimal DepositAmount,
    decimal AdvanceAmount,
    decimal AllowedMargin,
    bool EnforceMargin = true,
    string? User = null);

public record SupplierPaymentLayoutRefLegacyDto(
    int Id,
    int CompanyId,
    int BankAccountId,
    string OwnAccountCurrency,
    int SupplierId,
    string SupplierBankAccount,
    string PayableCurrency,
    decimal ExchangeRate,
    DateTime DepositDateUtc,
    DateTime BankMovementDateUtc,
    DateTime? AdvanceOrInvoiceDateUtc,
    string PaymentReference,
    string PolicyNumber,
    decimal DepositAmount,
    decimal AdvanceAmount,
    decimal AllowedMargin,
    bool IsAdvanceApplied,
    bool IsAccountingPeriodClosed,
    string Status,
    string Message);

public record SaveLegacyCountryRequest(
    int Id,
    int CompanyId,
    string Name,
    string Continent,
    string Code,
    string? User = null);

public record LegacyCountryDto(
    int Id,
    int CompanyId,
    string Name,
    string Continent,
    string Code,
    string Iso2Code,
    bool IsActive,
    string Message);
