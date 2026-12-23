namespace Vortex.Application.Features.CostAccountingAndBudget.DTOs;

public record CostAccountingKpiDto(
    int TotalActiveCostCenters,
    decimal TotalAnnualBudgetMxn,
    decimal TotalExecutedBudgetMxn,
    decimal BudgetExecutionPercentage,
    decimal NetCashFlowForecastMxn,
    decimal AverageLiquidityRatio,
    int PendingPaymentCommitments,
    int PendingCollectionCommitments
);

public record CostCenterDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Description,
    int? BusinessUnitId,
    string BusinessUnitName,
    string Address,
    string CostType,
    string Status,
    bool IsActive,
    DateTime CreatedAtUtc
);

public record CreateCostCenterRequest(
    int CompanyId,
    string Code,
    string Name,
    string Description,
    int? BusinessUnitId,
    string BusinessUnitName,
    string Address,
    string CostType
);

public record UpdateCostCenterRequest(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Description,
    int? BusinessUnitId,
    string BusinessUnitName,
    string Address,
    string CostType,
    string Status,
    bool IsActive
);

public record AnnualBudgetDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int AccountId,
    string AccountCode,
    string AccountDescription,
    int? CostCenterId,
    string CostCenterCode,
    decimal January,
    decimal February,
    decimal March,
    decimal April,
    decimal May,
    decimal June,
    decimal July,
    decimal August,
    decimal September,
    decimal October,
    decimal November,
    decimal December,
    decimal TotalAnnualBudget,
    decimal TotalExecutedAmount,
    decimal ExecutionVariancePercentage,
    string Status,
    string Observations,
    DateTime CreatedAtUtc
);

public record CreateAnnualBudgetRequest(
    int CompanyId,
    int FiscalYear,
    int AccountId,
    string AccountCode,
    string AccountDescription,
    int? CostCenterId,
    string CostCenterCode,
    decimal January,
    decimal February,
    decimal March,
    decimal April,
    decimal May,
    decimal June,
    decimal July,
    decimal August,
    decimal September,
    decimal October,
    decimal November,
    decimal December,
    string Observations
);

public record BudgetOperationalGoalDto(
    int Id,
    int CompanyId,
    int FiscalYear,
    int ConceptId,
    string ConceptCode,
    string ConceptName,
    string UnitOfMeasure,
    string TargetCategory,
    decimal JanuaryTarget,
    decimal FebruaryTarget,
    decimal MarchTarget,
    decimal AprilTarget,
    decimal MayTarget,
    decimal JuneTarget,
    decimal JulyTarget,
    decimal AugustTarget,
    decimal SeptemberTarget,
    decimal OctoberTarget,
    decimal NovemberTarget,
    decimal DecemberTarget,
    decimal AnnualTargetTotal,
    decimal AchievedActualTotal,
    decimal CompliancePercentage,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateBudgetGoalRequest(
    int CompanyId,
    int FiscalYear,
    int ConceptId,
    string ConceptCode,
    string ConceptName,
    string UnitOfMeasure,
    string TargetCategory,
    decimal JanuaryTarget,
    decimal FebruaryTarget,
    decimal MarchTarget,
    decimal AprilTarget,
    decimal MayTarget,
    decimal JuneTarget,
    decimal JulyTarget,
    decimal AugustTarget,
    decimal SeptemberTarget,
    decimal OctoberTarget,
    decimal NovemberTarget,
    decimal DecemberTarget
);

public record FinancialRatioAnalysisDto(
    int Id,
    int CompanyId,
    string FiscalPeriod,
    decimal LiquidityRatio,
    decimal AcidTestRatio,
    decimal WorkingCapital,
    decimal DebtToEquityRatio,
    decimal OperatingMarginPercentage,
    decimal NetMarginPercentage,
    decimal ReturnOnAssetsRoa,
    decimal ReturnOnEquityRoe,
    DateTime CalculatedAtUtc,
    string EvaluatorUser,
    string FinancialHealthGrade,
    string ExecutiveSummaryNotes
);

public record CalculateFinancialRatiosRequest(
    int CompanyId,
    string FiscalPeriod,
    decimal CurrentAssets,
    decimal CurrentLiabilities,
    decimal InventoryAmount,
    decimal TotalLiabilities,
    decimal StockholdersEquity,
    decimal NetSales,
    decimal OperatingIncome,
    decimal NetIncome,
    decimal TotalAssets,
    string EvaluatorUser,
    string ExecutiveSummaryNotes
);

public record CashFlowForecastScheduleDto(
    int Id,
    int CompanyId,
    string ForecastFolio,
    string ForecastType,
    int PartnerId,
    string PartnerName,
    string InvoiceNumber,
    string InvoiceFiscalUuid,
    DateTime DueDateUtc,
    DateTime ForecastedPaymentDateUtc,
    DateTime? ActualPaymentDateUtc,
    decimal ExpectedAmount,
    decimal ActualReceivedAmount,
    string Currency,
    decimal VarianceAmount,
    int ProbabilityPercentage,
    string Status,
    string Notes,
    DateTime CreatedAtUtc
);

public record CreateCashFlowForecastRequest(
    int CompanyId,
    string ForecastType,
    int PartnerId,
    string PartnerName,
    string InvoiceNumber,
    string InvoiceFiscalUuid,
    DateTime DueDateUtc,
    DateTime ForecastedPaymentDateUtc,
    decimal ExpectedAmount,
    string Currency,
    int ProbabilityPercentage,
    string Notes
);

public record ReconcileCashFlowForecastRequest(
    int ForecastId,
    int CompanyId,
    decimal ActualReceivedAmount,
    DateTime PaymentDateUtc,
    string Notes
);

public record TaxFuelIepsCostParameterDto(
    int Id,
    int CompanyId,
    int FuelTypeId,
    string FuelTypeDescription,
    DateTime DecreeDateUtc,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    decimal IncentiveAmountPerLiter,
    decimal QuotaAmountPerLiter,
    decimal NetEffectiveFuelTaxPerLiter,
    string LegalDecreeReference,
    string Observations,
    string Status,
    DateTime CreatedAtUtc
);

public record CreateTaxFuelIepsCostParameterRequest(
    int CompanyId,
    int FuelTypeId,
    string FuelTypeDescription,
    DateTime DecreeDateUtc,
    DateTime EffectiveStartDateUtc,
    DateTime EffectiveEndDateUtc,
    decimal IncentiveAmountPerLiter,
    decimal QuotaAmountPerLiter,
    string LegalDecreeReference,
    string Observations
);


public record SaveLegacyCostCenterRequest(
    int Id,
    string? CostType,
    string? Code,
    string Name,
    string? Description,
    string? User
);

public record SaveLegacySimpleCostCenterRequest(
    int Id,
    string CostCenterCode,
    string Description,
    string? User
);

public record LegacyCostCenterResultDto(
    int Id,
    int CompanyId,
    string Code,
    string Name,
    string Description,
    string CostType,
    bool IsActive,
    string Message
);
