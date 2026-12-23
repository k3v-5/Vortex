using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.BankReconciliation.DTOs;

public record BankStatementItemDto(
    int Id,
    int CompanyId,
    int BankAccountId,
    string BankAccountAlias,
    DateTime OperationDateUtc,
    DateTime ValueDateUtc,
    string BankReference,
    string SpeiTrackingKey,
    string CheckNumber,
    string TransactionCode,
    string MovementType,
    string Concept,
    string DetailedDescription,
    string CounterpartyName,
    string CounterpartyRfc,
    decimal Amount,
    decimal RunningBalance,
    string Currency,
    string Status,
    int? BankReconciliationRecordId,
    int? MatchedBankMovementId,
    DateTime? MatchedAtUtc,
    string MatchedBy,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateBankStatementItemRequest
{
    public int BankAccountId { get; init; }
    public string BankAccountAlias { get; init; } = string.Empty;
    public DateTime OperationDateUtc { get; init; } = DateTime.UtcNow;
    public DateTime ValueDateUtc { get; init; } = DateTime.UtcNow;
    public string BankReference { get; init; } = string.Empty;
    public string SpeiTrackingKey { get; init; } = string.Empty;
    public string CheckNumber { get; init; } = string.Empty;
    public string TransactionCode { get; init; } = "TFR";
    public string MovementType { get; init; } = "ABONO";
    public string Concept { get; init; } = string.Empty;
    public string DetailedDescription { get; init; } = string.Empty;
    public string CounterpartyName { get; init; } = string.Empty;
    public string CounterpartyRfc { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public decimal RunningBalance { get; init; }
    public string Currency { get; init; } = "MXN";
    public string Notes { get; init; } = string.Empty;
}

public record BankReconciliationMatchDto(
    int Id,
    int BankReconciliationRecordId,
    int BankStatementItemId,
    int BankMovementId,
    decimal StatementAmount,
    decimal BookAmount,
    decimal VarianceAmount,
    string MatchType,
    string Status,
    string MatchReason,
    string AuthorizedBy,
    DateTime CreatedAtUtc
);

public record BankReconciliationRecordDto(
    int Id,
    int CompanyId,
    string Folio,
    int BankAccountId,
    string BankAccountAlias,
    int PeriodYear,
    int PeriodMonth,
    DateTime PeriodStartDateUtc,
    DateTime PeriodEndDateUtc,
    decimal InitialBookBalance,
    decimal FinalBookBalance,
    decimal InitialStatementBalance,
    decimal FinalStatementBalance,
    int TotalStatementItemsCount,
    int ReconciledItemsCount,
    int PendingItemsCount,
    decimal ReconciledDebitsAmount,
    decimal ReconciledCreditsAmount,
    decimal OutstandingDepositsInTransit,
    decimal OutstandingChecksInTransit,
    decimal UnreconciledBankCharges,
    decimal DifferenceAmount,
    string Status,
    DateTime? ClosedAtUtc,
    string ClosedBy,
    string AuditNotes,
    List<BankReconciliationMatchDto> Matches,
    DateTime CreatedAtUtc
);

public record CreateBankReconciliationRecordRequest
{
    public int BankAccountId { get; init; }
    public string BankAccountAlias { get; init; } = string.Empty;
    public int PeriodYear { get; init; } = DateTime.UtcNow.Year;
    public int PeriodMonth { get; init; } = DateTime.UtcNow.Month;
    public decimal InitialBookBalance { get; init; }
    public decimal FinalBookBalance { get; init; }
    public decimal InitialStatementBalance { get; init; }
    public decimal FinalStatementBalance { get; init; }
    public string AuditNotes { get; init; } = string.Empty;
}

public record AutoMatchReconciliationResultDto(
    int TotalProcessedCount,
    int MatchedCount,
    int UnmatchedCount,
    decimal TotalMatchedAmountMxn,
    List<BankReconciliationMatchDto> Matches,
    string PolicyApplied
);

public record ManualMatchReconciliationRequest
{
    public int BankStatementItemId { get; init; }
    public int BankMovementId { get; init; }
    public string MatchReason { get; init; } = string.Empty;
    public string AuthorizedBy { get; init; } = string.Empty;
}

public record CloseBankReconciliationRequest
{
    public string ClosedBy { get; init; } = string.Empty;
    public string AuditNotes { get; init; } = string.Empty;
}

public record CashFlowForecastItemDto(
    int Id,
    int CompanyId,
    int BankAccountId,
    string BankAccountAlias,
    DateTime ForecastDateUtc,
    int ForecastWeekNumber,
    int ForecastYear,
    string FlowType,
    string Category,
    string Concept,
    decimal ProjectedAmountMxn,
    decimal ActualExecutedAmountMxn,
    decimal VarianceMxn,
    string CertaintyLevel,
    string Status,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateCashFlowForecastItemRequest
{
    public int BankAccountId { get; init; }
    public string BankAccountAlias { get; init; } = string.Empty;
    public DateTime ForecastDateUtc { get; init; } = DateTime.UtcNow;
    public string FlowType { get; init; } = "INGRESO";
    public string Category { get; init; } = "COBRANZA_CLIENTES_FLETES";
    public string Concept { get; init; } = string.Empty;
    public decimal ProjectedAmountMxn { get; init; }
    public string CertaintyLevel { get; init; } = "ALTO";
    public string Notes { get; init; } = string.Empty;
}

public record WeeklyCashFlowSummaryDto(
    int WeekNumber,
    DateTime WeekStartDateUtc,
    DateTime WeekEndDateUtc,
    decimal ProjectedInflowsMxn,
    decimal ProjectedOutflowsMxn,
    decimal NetOperatingFlowMxn,
    decimal ProjectedEndingBalanceMxn,
    string LiquidityStatus,
    string AlertMessage
);

public record CashFlowForecastProjectionDto(
    decimal CurrentOperatingBalanceMxn,
    decimal MinimumRequiredReserveMxn,
    decimal TotalProjectedInflowsMxn,
    decimal TotalProjectedOutflowsMxn,
    decimal FinalProjectedBalanceMxn,
    string GlobalLiquidityStatus,
    string LiquidityAlertMessage,
    List<WeeklyCashFlowSummaryDto> WeeklyBreakdown,
    List<CashFlowForecastItemDto> ForecastItems
);

public record BankReconciliationDashboardSummaryDto(
    int TotalPendingStatementItemsCount,
    decimal TotalPendingStatementAmountMxn,
    int ActiveReconciliationRecordsCount,
    decimal CurrentConsolidatedBankBalanceMxn,
    decimal CurrentConsolidatedBookBalanceMxn,
    decimal TotalReconciliationDifferenceMxn,
    decimal CurrentCashReserveMxn,
    string CashFlowLiquidityStatus,
    List<BankReconciliationRecordDto> RecentReconciliations,
    List<BankStatementItemDto> RecentStatementItems,
    List<CashFlowForecastItemDto> UpcomingForecastItems
);
