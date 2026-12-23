using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

// ─── L1040: brwReporteBandejaCorreo.aspx ───

public record MailInboxReportItemLegacyDto(
    int EmailId,
    int MailBoxId,
    string SenderEmail,
    string RecipientEmail,
    string Subject,
    string BodyPreview,
    DateTime ReceivedDateUtc,
    bool HasAttachments,
    bool IsRead,
    DateTime? ReadAtUtc,
    string? ReadBy,
    string AttachmentFileName,
    string StatusCode,
    string RowColorHex);

public record MailInboxReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int UnreadCount,
    int WithAttachmentsCount,
    IReadOnlyList<MailInboxReportItemLegacyDto> Items);

public record MailInboxAttachmentDispatchResultLegacyDto(
    int EmailId,
    string AttachmentFileName,
    string AttachmentFileType,
    long AttachmentFileSize,
    int? InvoiceId,
    bool MarkedAsRead,
    string Message);

// ─── L1041 & L1042: brwReporteBitacorasSinLlegadaReal.aspx / brwReporteBitacorasSinSalidaReal.aspx ───

public record TripLogsPendingRealEventResultLegacyDto(
    int CompanyId,
    string MissingEventType,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    int LoadingCount,
    int UnloadingCount,
    int TotalCount,
    IReadOnlyList<TripLogTrackingHistoryLegacyDto> Items);

public record RecordTripLogRealTimestampLegacyRequest(
    int CompanyId,
    int TrackingId,
    string EventType,
    DateTime EventTimestampUtc,
    decimal? OdometerKm,
    string? User);

// ─── L1043 & L1044: brwReporteCajadeAhorroAportaciones.aspx / brwReporteCajadeAhorroPrestamos.aspx ───

public record SavingsContributionReportItemLegacyDto(
    int ContributionId,
    string ContributionFolio,
    int SavingsAccountId,
    int EmployeeId,
    string EmployeeFullName,
    string AccountNumber,
    string ContributionType,
    decimal ContributionAmount,
    DateTime ContributionDateUtc,
    string PaymentModule,
    string Status);

public record SavingsContributionsReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal TotalContributionAmount,
    int TotalCount,
    IReadOnlyList<SavingsContributionReportItemLegacyDto> Items);

public record SavingsLoanReportItemLegacyDto(
    int LoanId,
    string LoanFolio,
    int SavingsAccountId,
    int EmployeeId,
    string EmployeeFullName,
    string LoanType,
    decimal PrincipalAmount,
    decimal TotalInterestAmount,
    decimal TotalAmountPayable,
    decimal InstallmentAmount,
    decimal TotalAmountPaid,
    decimal OutstandingBalance,
    DateTime LoanDateUtc,
    string DeductionPeriodicity,
    string Status);

public record SavingsLoansReportResultLegacyDto(
    int CompanyId,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal TotalPrincipalAmount,
    decimal TotalInstallmentAmount,
    decimal TotalOutstandingBalance,
    int TotalCount,
    IReadOnlyList<SavingsLoanReportItemLegacyDto> Items);

// ─── L1045: brwReporteCalculo2021.aspx ───

public record OperatorAnnualTaxCalculationItemLegacyDto(
    int AdjustmentId,
    string AdjustmentFolio,
    int FiscalYear,
    int EmployeeId,
    string EmployeeNumber,
    string EmployeeFullName,
    string Rfc,
    decimal TotalTaxableEarningsMxn,
    decimal TotalIsrWithheldDuringYearMxn,
    decimal CalculatedAnnualIsrMxn,
    decimal BalanceInFavorMxn,
    decimal BalancePayableMxn,
    string Status);

public record OperatorAnnualTaxCalculationReportResultLegacyDto(
    int CompanyId,
    int? FiscalYear,
    string QueryToken,
    decimal TotalTaxableEarningsMxn,
    decimal TotalCalculatedAnnualIsrMxn,
    decimal TotalBalanceInFavorMxn,
    decimal TotalBalancePayableMxn,
    int TotalCount,
    IReadOnlyList<OperatorAnnualTaxCalculationItemLegacyDto> Items);

public record SaveOperatorAnnualTaxCalculationsLegacyRequest(
    int CompanyId,
    IReadOnlyList<int> AdjustmentIds,
    string QueryToken,
    string? User);

public record SaveOperatorAnnualTaxCalculationsResultLegacyDto(
    int SavedCount,
    string QueryToken,
    string Message);
