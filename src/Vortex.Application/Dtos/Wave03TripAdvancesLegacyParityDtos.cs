using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public sealed record ViaticosBalanceSummaryItemWave03Dto(
    int OperatorEmployeeId,
    string OperatorName,
    int AdvanceCount,
    decimal TotalAdvancedAmount,
    decimal TotalVoucheredAmount,
    decimal PendingBalanceAmount);

public sealed record ViaticosBalancesSummaryReportWave03Dto(
    int CompanyId,
    int OperatorCount,
    decimal GrandTotalAdvanced,
    decimal GrandTotalVouchered,
    decimal GrandPendingBalance,
    IReadOnlyList<ViaticosBalanceSummaryItemWave03Dto> Items);

public sealed record ViaticoVoucherReviewItemWave03Dto(
    int VoucherId,
    int TripAdvanceRequestId,
    string AdvanceFolio,
    string OperatorName,
    string ExpenseCategory,
    bool IsFiscalCfdi,
    string? CfdiUuid,
    string? VendorRfc,
    DateTime ExpenseDateUtc,
    decimal TotalAmount,
    bool IsDeductible);

public sealed record ViaticosVouchersReviewReportWave03Dto(
    int CompanyId,
    int TotalCount,
    decimal TotalAmount,
    decimal DeductibleAmount,
    IReadOnlyList<ViaticoVoucherReviewItemWave03Dto> Items);

public sealed record ConvertViaticosToAgreementWave03Request(
    int OperatorEmployeeId,
    string OperatorName,
    decimal Amount,
    int Installments = 4,
    string? PerformedBy = null);

public sealed record ConvertViaticosToAgreementWave03Response(
    int LoanId,
    string LoanFolio,
    decimal Amount,
    string Message);
