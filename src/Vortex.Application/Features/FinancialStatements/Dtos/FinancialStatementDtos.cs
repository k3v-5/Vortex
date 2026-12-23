using System;
using System.Collections.Generic;

namespace Vortex.Application.Features.FinancialStatements.Dtos;

public record FinancialStatementConfigurationDto(
    int Id,
    int CompanyId,
    string Name,
    string StatementType,
    string AccountantName,
    string ProfessionalLicense,
    string AuthorizerName,
    string AuthorizerPosition,
    string? ReportLegend,
    bool CompareAgainstBudget,
    string Status,
    string? ApprovalSealSha256,
    int SectionsCount,
    int MappedAccountsCount,
    DateTime CreatedAtUtc
);

public record CreateFinancialStatementConfigurationCommand(
    string Name,
    string StatementType,
    string AccountantName,
    string ProfessionalLicense,
    string AuthorizerName,
    string AuthorizerPosition,
    string? ReportLegend,
    bool CompareAgainstBudget
);

public record UpdateFinancialStatementConfigurationCommand(
    string Name,
    string AccountantName,
    string ProfessionalLicense,
    string AuthorizerName,
    string AuthorizerPosition,
    string? ReportLegend,
    bool CompareAgainstBudget,
    string Status
);

public record FinancialStatementSectionDto(
    int Id,
    int ConfigurationId,
    int? ParentSectionId,
    string Title,
    string SectionClassification,
    decimal OrderIndex,
    bool IsCalculatedTotal,
    string? CalculationFormula,
    bool ShowInSummary,
    int MappedAccountsCount
);

public record CreateFinancialStatementSectionCommand(
    int ConfigurationId,
    int? ParentSectionId,
    string Title,
    string SectionClassification,
    decimal OrderIndex,
    bool IsCalculatedTotal,
    string? CalculationFormula,
    bool ShowInSummary
);

public record FinancialStatementAccountMappingDto(
    int Id,
    int ConfigurationId,
    int SectionId,
    string SectionTitle,
    int AccountId,
    string AccountCode,
    string AccountName,
    int SignMultiplier,
    bool IsMajorAccount,
    string? SatGroupingCode
);

public record MapAccountToSectionCommand(
    int ConfigurationId,
    int SectionId,
    int AccountId,
    string AccountCode,
    string AccountName,
    int SignMultiplier,
    bool IsMajorAccount,
    string? SatGroupingCode
);

public record CompanyAccountingParameterDto(
    int Id,
    int CompanyId,
    string Grouping,
    string ParameterKey,
    string? PossibleValues,
    bool CaptureValueAllowed,
    bool ManualCaptureAllowed,
    string ParameterValue,
    bool RequiresAccountCode,
    int? AccountId,
    string? AccountCode,
    string? AccountName,
    string Description,
    string Status,
    DateTime? UpdatedAtUtc
);

public record UpdateCompanyAccountingParameterCommand(
    string ParameterValue,
    int? AccountId,
    string? AccountCode,
    string? AccountName,
    string Status
);

public record AccountingPeriodControlDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    string MonthName,
    string Status,
    DateTime? ClosedAtUtc,
    string? ClosedByUser,
    decimal TotalDebitsMxn,
    decimal TotalCreditsMxn,
    decimal NetIncomeMxn,
    string? ClosingHashSha256
);

public record CloseAccountingPeriodCommand(
    int FiscalYear,
    int FiscalMonth,
    string? AuthorizationTokenHmac
);

public record GenerateFinancialStatementReportQuery(
    int ConfigurationId,
    int FiscalYear,
    int FiscalMonth,
    string? CostCenterCode,
    bool IncludeComparisonWithBudget,
    string? ApprovalTokenHmac
);

public record FinancialStatementLineItemReportDto(
    string AccountCode,
    string AccountName,
    decimal CurrentMonthActualMxn,
    decimal CurrentMonthBudgetMxn,
    decimal CurrentMonthVarianceMxn,
    decimal CurrentMonthVariancePercent,
    decimal YearToDateActualMxn,
    decimal YearToDateBudgetMxn,
    decimal YearToDateVarianceMxn,
    decimal YearToDateVariancePercent
);

public record FinancialStatementSectionReportDto(
    int SectionId,
    string SectionTitle,
    string SectionClassification,
    decimal OrderIndex,
    bool IsCalculatedTotal,
    decimal SectionTotalCurrentMonthMxn,
    decimal SectionTotalYearToDateMxn,
    List<FinancialStatementLineItemReportDto> LineItems
);

public record FinancialStatementReportResultDto(
    int ConfigurationId,
    string StatementName,
    string StatementType,
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    string PeriodLabel,
    string AccountantName,
    string ProfessionalLicense,
    string AuthorizerName,
    string AuthorizerPosition,
    string? ReportLegend,
    decimal TotalRevenuesMxn,
    decimal TotalCostOfSalesMxn,
    decimal GrossProfitMxn,
    decimal TotalOperatingExpensesMxn,
    decimal OperatingIncomeMxn,
    decimal NetIncomeMxn,
    decimal TotalAssetsMxn,
    decimal TotalLiabilitiesMxn,
    decimal TotalEquityMxn,
    bool IsBalanced,
    string? ApprovalSealSha256,
    List<FinancialStatementSectionReportDto> Sections
);

public record GenerateTrialBalanceReportQuery(
    int FiscalYear,
    int FiscalMonth,
    string? StartAccountCode,
    string? EndAccountCode,
    int? MaxAccountLevel,
    bool OnlyAccountsWithMovements
);

public record TrialBalanceLineItemDto(
    string AccountCode,
    string AccountName,
    string SatGroupingCode,
    int AccountLevel,
    string Nature,
    decimal InitialBalanceMxn,
    decimal DebitMxn,
    decimal CreditMxn,
    decimal FinalBalanceMxn
);

public record TrialBalanceReportResultDto(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    decimal TotalInitialBalanceMxn,
    decimal TotalDebitsMxn,
    decimal TotalCreditsMxn,
    decimal TotalFinalBalanceMxn,
    bool IsBalanced,
    List<TrialBalanceLineItemDto> Items
);

public record AccountingAuxiliaryLedgerQuery(
    string StartAccountCode,
    string EndAccountCode,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    string? BeneficiaryName,
    string? Reference,
    string? PolicyType,
    bool OnlyFiscal
);

public record AccountingAuxiliaryLedgerLineDto(
    int Id,
    int JournalEntryId,
    string JournalEntryFolio,
    string JournalEntryType,
    DateTime EntryDateUtc,
    string AccountCode,
    string AccountName,
    string? BeneficiaryName,
    string? Reference,
    string Concept,
    decimal DebitMxn,
    decimal CreditMxn,
    decimal RunningBalanceMxn,
    bool IsFiscal,
    string? CfdiUuid
);

public record AccountingAuxiliaryLedgerResultDto(
    string StartAccountCode,
    string EndAccountCode,
    DateTime StartDateUtc,
    DateTime EndDateUtc,
    decimal TotalInitialBalanceMxn,
    decimal TotalDebitsMxn,
    decimal TotalCreditsMxn,
    decimal TotalFinalBalanceMxn,
    List<AccountingAuxiliaryLedgerLineDto> Entries
);

public record TransferPolicyDetailMovementCommand(
    int SourceMovementId,
    string SourceAccountCode,
    string TargetAccountCode,
    decimal AmountMxn,
    string ReclassificationReason,
    string? AuthorizationTokenHmac
);

public record FinancialStatementKpisDto(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    decimal NetRevenueMxn,
    decimal GrossMarginPercent,
    decimal OperatingMarginPercent,
    decimal NetIncomeMxn,
    decimal TotalAssetsMxn,
    decimal TotalLiabilitiesMxn,
    decimal TotalEquityMxn,
    decimal CurrentRatio,
    int OpenPeriodsCount,
    int ClosedPeriodsCount,
    bool IsFiscalTrialBalanced
);

public record GeneralBalanceAccountItemDto(
    int Id,
    int CompanyId,
    string Name,
    string Group1,
    string Group2,
    string Group3,
    int SumaResta,
    int Order,
    string Status,
    DateTime CreatedAtUtc
);

public record SaveGeneralBalanceItemCommand(
    int? Id,
    string Name,
    string Group1,
    string Group2,
    string? Group3,
    int SumaResta,
    int Order = 0
);
