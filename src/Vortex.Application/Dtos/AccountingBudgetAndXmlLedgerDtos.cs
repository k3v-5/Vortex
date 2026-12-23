using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record AccountingBudgetAndXmlLedgerSummaryDto(
    int CompanyId,
    decimal TotalAnnualBudgetAllocated,
    decimal TotalBudgetExecutedYtd,
    decimal GlobalExecutionPercentage,
    int OpenFiscalPeriodsCount,
    int ClosedFiscalPeriodsCount,
    int SatXmlSubmissionsCount,
    int PolicyRegenerationBatchesCount,
    string ActiveTenantPolicyName
);

public record AccountingAnnualBudgetDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int AccountId,
    string AccountCode,
    string AccountName,
    string CostCenterCode,
    decimal JanuaryBudget,
    decimal FebruaryBudget,
    decimal MarchBudget,
    decimal AprilBudget,
    decimal MayBudget,
    decimal JuneBudget,
    decimal JulyBudget,
    decimal AugustBudget,
    decimal SeptemberBudget,
    decimal OctoberBudget,
    decimal NovemberBudget,
    decimal DecemberBudget,
    decimal TotalAnnualBudget,
    decimal ExecutedAmountYtd,
    decimal RemainingBudgetAmount,
    decimal ExecutionPercentage,
    string Status,
    string? Notes,
    DateTime CreatedAtUtc
);

public record CreateAccountingAnnualBudgetDto(
    int CompanyId,
    int FiscalYear,
    int AccountId,
    string AccountCode,
    string AccountName,
    string CostCenterCode,
    decimal MonthlyBaseBudget,
    decimal ExecutedAmountYtd,
    string? Notes
);

public record AccountingPeriodBalanceRecordDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    int AccountId,
    string AccountCode,
    string AccountName,
    string SatGroupCode,
    decimal OpeningBalance,
    decimal TotalDebits,
    decimal TotalCredits,
    decimal ClosingBalance,
    bool IsFiscalReconciled,
    string PeriodLockStatus,
    string LockedModulesList,
    DateTime CreatedAtUtc
);

public record CreateOrUpdatePeriodBalanceDto(
    int CompanyId,
    int FiscalYear,
    int FiscalMonth,
    int AccountId,
    string AccountCode,
    string AccountName,
    string SatGroupCode,
    decimal OpeningBalance,
    decimal TotalDebits,
    decimal TotalCredits,
    string PeriodLockStatus,
    string LockedModulesList,
    string? AuthorizedBySupervisor
);

public record CompanyAccountingParameterRecordDto(
    int Id,
    int CompanyId,
    string ParameterGroup,
    string ParameterKey,
    string ParameterValue,
    string? PossibleValues,
    bool RequiresAccountingAccount,
    int? LinkedAccountId,
    string? LinkedAccountCode,
    string Description,
    bool AllowManualOverride,
    bool IsActive
);

public record UpsertCompanyAccountingParameterDto(
    int CompanyId,
    string ParameterGroup,
    string ParameterKey,
    string ParameterValue,
    string? LinkedAccountCode,
    string Description,
    bool AllowManualOverride
);

public record EmployerContributionAccountMappingDto(
    int Id,
    int CompanyId,
    string PayrollConceptCode,
    string ContributionName,
    string DebitAccountCode,
    string CreditAccountCode,
    decimal ContributionRatePercentage,
    bool IsActive,
    string? Notes
);

public record CreateEmployerContributionMappingDto(
    int CompanyId,
    string PayrollConceptCode,
    string ContributionName,
    string DebitAccountCode,
    string CreditAccountCode,
    decimal ContributionRatePercentage,
    string? Notes
);

public record SatElectronicAccountingXmlSubmissionDto(
    int Id,
    int CompanyId,
    string SubmissionFolio,
    string Rfc,
    int FiscalYear,
    int FiscalMonth,
    string DocumentType,
    string SendType,
    string RequestType,
    string? OrderNumber,
    string? ProcedureNumber,
    string SchemaVersion,
    int TotalAccountsOrPolicies,
    string XmlPayloadHashSha256,
    string XmlContentPreview,
    string SatDigitalSeal,
    string Status,
    DateTime CreatedAtUtc
);

public record GenerateSatElectronicXmlDto(
    int CompanyId,
    string Rfc,
    int FiscalYear,
    int FiscalMonth,
    string DocumentType,
    string SendType,
    string RequestType,
    string? OrderNumber,
    string? ProcedureNumber,
    int TotalAccountsOrPolicies
);

public record JournalPolicyRegenerationBatchDto(
    int Id,
    int CompanyId,
    string BatchFolio,
    string OperationType,
    string SourceModule,
    int FiscalYear,
    int FiscalMonth,
    int TotalPoliciesProcessed,
    decimal TotalDebitsAmount,
    decimal TotalCreditsAmount,
    bool IsBalanced,
    int ValidationErrorsCount,
    string ExecutionLog,
    string IntegritySignatureSha256,
    string Status,
    DateTime CreatedAtUtc
);

public record ExecutePolicyRegenerationBatchDto(
    int CompanyId,
    string OperationType,
    string SourceModule,
    int FiscalYear,
    int FiscalMonth,
    int TotalPoliciesProcessed,
    decimal TotalDebitsAmount,
    decimal TotalCreditsAmount,
    string? ExecutionNotes
);
