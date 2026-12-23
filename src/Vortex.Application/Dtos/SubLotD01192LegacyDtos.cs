using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── L1034: brwReporteAplicacionCobranza.aspx ───

public record CollectionApplicationReportItemLegacyDto(
    int ApplicationId,
    int ItemId,
    int DepositId,
    string ApplicationFolio,
    DateTime ApplicationDateUtc,
    int ClientId,
    string ClientName,
    string BankName,
    string InvoiceSerie,
    string InvoiceFolio,
    string FiscalUuid,
    decimal PaidAmount,
    string Currency,
    string Status);

public record CollectionApplicationReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal TotalPaidAmount,
    int TotalCount,
    IReadOnlyList<CollectionApplicationReportItemLegacyDto> Items);

// ─── L1035: brwReporteAplicacionPagos.aspx ───

public record PaymentApplicationDetailReportItemLegacyDto(
    int ApplicationId,
    int ItemId,
    int DepositId,
    string DepositFolio,
    string ApplicationFolio,
    DateTime ApplicationDateUtc,
    DateTime DepositDateUtc,
    int ClientId,
    string ClientName,
    string BankAccount,
    string InvoiceFolio,
    string FiscalUuid,
    string ComplementUuid,
    int InstallmentNumber,
    decimal PriorBalance,
    decimal PaidAmount,
    decimal RemainingBalance,
    decimal Vat16Base,
    decimal Vat16Amount,
    string Status);

public record PaymentApplicationDetailReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal TotalPaidAmount,
    decimal TotalRemainingBalance,
    int TotalCount,
    IReadOnlyList<PaymentApplicationDetailReportItemLegacyDto> Items);

// ─── L1036: brwReporteApoyos.aspx ───

public record OperatorEconomicSupportReportItemLegacyDto(
    int SupportId,
    string SupportCode,
    int WorkerId,
    string WorkerFullName,
    string SupportType,
    decimal TotalAmountApproved,
    decimal MonthlyRecoveryAmount,
    decimal RecoveredAmount,
    decimal BalanceDue,
    bool IsNonRefundable,
    DateTime ApprovalDateUtc,
    string ApprovedBy,
    string Status);

public record OperatorEconomicSupportReportResultLegacyDto(
    int CompanyId,
    bool OnlyWithRecoveredAmount,
    decimal TotalApproved,
    decimal TotalMonthlyRecovery,
    decimal TotalRecovered,
    decimal TotalBalanceDue,
    int TotalCount,
    IReadOnlyList<OperatorEconomicSupportReportItemLegacyDto> Items);

public record GenerateEconomicSupportDirectDepositsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> SupportIds,
    string? OwnBankAccount,
    string? User);

public record GeneratedEconomicSupportDepositItemLegacyDto(
    int SupportId,
    string SupportCode,
    int DirectDepositRequestId,
    string DepositToken,
    string BeneficiaryName,
    decimal Amount);

public record GenerateEconomicSupportDirectDepositsResultLegacyDto(
    int ScheduledCount,
    decimal TotalScheduledAmount,
    string Message,
    IReadOnlyList<GeneratedEconomicSupportDepositItemLegacyDto> Items);

// ─── L1037: brwReporteAutorizacionAnticipoProveedor.aspx ───

public record VendorAdvanceAuthorizationReportItemLegacyDto(
    int AdvanceId,
    string AdvanceNumber,
    int VendorId,
    string VendorBusinessName,
    int? AssignmentOrderId,
    string? TripFolio,
    string BankName,
    string Clabe,
    decimal Amount,
    string Currency,
    string AuthorizationStatus,
    string? AuthorizedBy,
    DateTime? AuthorizedAtUtc,
    DateTime CreatedAtUtc);

public record VendorAdvanceAuthorizationReportResultLegacyDto(
    int CompanyId,
    decimal TotalAmount,
    int PendingCount,
    int AuthorizedCount,
    IReadOnlyList<VendorAdvanceAuthorizationReportItemLegacyDto> Items);

public record BatchAuthorizeVendorAdvancesLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> AdvanceIds,
    string? User);

public record BatchAuthorizeVendorAdvancesResultLegacyDto(
    int AuthorizedCount,
    decimal TotalAuthorizedAmount,
    string Message);

// ─── L1038 & L1039: brwReporteBalanzaComprobacion.aspx / brwReporteBalanzaFiscal.aspx ───

public record LegacyTrialBalanceAccountLookupDto(
    int AccountId,
    string AccountNumber,
    string AccountName,
    int Level,
    string Nature,
    bool IsAffectable,
    string SatGroupingCode);

public record LegacyTrialBalanceRowDto(
    int AccountId,
    string AccountNumber,
    string AccountName,
    string SatGroupingCode,
    int Level,
    string Nature,
    bool IsAffectable,
    decimal InitialBalance,
    decimal InitialDebit,
    decimal InitialCredit,
    decimal PeriodDebit,
    decimal PeriodCredit,
    decimal EndingDebit,
    decimal EndingCredit,
    decimal EndingBalance);

public record LegacyTrialBalanceReportResultDto(
    int CompanyId,
    string ReportMode,
    bool IsExtraordinaryPeriod,
    int? FiscalYear,
    int? PeriodNumber,
    DateTime? StartDateUtc,
    DateTime? EndDateUtc,
    string VoucherStatusFilter,
    bool OnlyAccountsWithMovement,
    bool IncludeInitialBalances,
    decimal TotalInitialBalance,
    decimal TotalPeriodDebit,
    decimal TotalPeriodCredit,
    decimal TotalEndingBalance,
    bool IsBalanced,
    int TotalRows,
    IReadOnlyList<LegacyTrialBalanceRowDto> Rows);

public record LegacyTrialBalanceXmlExportDto(
    int CompanyId,
    int FiscalYear,
    int PeriodNumber,
    string SendType,
    string FileName,
    string XmlContent,
    int AccountCount,
    decimal TotalPeriodDebit,
    decimal TotalPeriodCredit);
