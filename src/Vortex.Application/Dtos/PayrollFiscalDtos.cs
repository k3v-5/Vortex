using System;
using System.Collections.Generic;

namespace Vortex.Application.Dtos
{
    public record TaxWithholdingBracketDto(
        int Id,
        int CompanyId,
        int FiscalYear,
        string BracketType,
        string Periodicity,
        decimal LowerLimit,
        decimal UpperLimit,
        decimal FixedFee,
        decimal OverLimitPercentage,
        decimal EmploymentSubsidyAmount,
        bool IsActive,
        string Notes
    );

    public record UpsertTaxBracketRequest(
        int FiscalYear,
        string BracketType,
        string Periodicity,
        decimal LowerLimit,
        decimal UpperLimit,
        decimal FixedFee,
        decimal OverLimitPercentage,
        decimal EmploymentSubsidyAmount,
        string? Notes
    );

    public record SocialSecurityRateDto(
        int Id,
        int CompanyId,
        int FiscalYear,
        string InsuranceBranchCode,
        string InsuranceBranchName,
        decimal EmployerRatePercentage,
        decimal EmployeeRatePercentage,
        decimal TotalRatePercentage,
        decimal ExemptUmasThreshold,
        bool AppliesRiskClass,
        string RiskClassLevel,
        decimal RiskPremiumRate,
        DateTime EffectiveDateUtc,
        bool IsActive
    );

    public record UpdateSocialSecurityRateRequest(
        decimal EmployerRatePercentage,
        decimal EmployeeRatePercentage,
        decimal RiskPremiumRate
    );

    public record CanacarTariffDto(
        int Id,
        int CompanyId,
        int FiscalYear,
        string OperatorCategoryCode,
        string OperatorCategoryName,
        decimal BaseAgreedSbcDaily,
        decimal PerKmCompensationRate,
        decimal LocalTripFactorBonus,
        decimal UmasCapMultiplier,
        string AgreementOfficialFolio
    );

    public record StatutoryReferenceDto(
        int Id,
        int CompanyId,
        int FiscalYear,
        string ReferenceTypeCode,
        string ReferenceName,
        decimal DailyAmount,
        decimal MonthlyAmount,
        decimal AnnualAmount,
        DateTime EffectiveDateUtc,
        string PublishedGazetteOfficialSource
    );

    public record UpsertStatutoryReferenceRequest(
        int FiscalYear,
        string ReferenceTypeCode,
        string ReferenceName,
        decimal DailyAmount,
        decimal MonthlyAmount,
        decimal AnnualAmount,
        DateTime EffectiveDateUtc
    );

    public record SeniorityFactorDto(
        int Id,
        int SeniorityYears,
        int VacationDays,
        decimal VacationPremiumPercentage,
        int YearEndBonusDays,
        decimal IntegrationFactor,
        int FiscalYear
    );

    public record BimonthlyVariableSbcDto(
        int Id,
        int CompanyId,
        int FiscalYear,
        int BimesterNumber,
        string BimesterName,
        int EmployeeId,
        string EmployeeNumber,
        string EmployeeFullName,
        string JobTitle,
        string SocialSecurityNumberNss,
        decimal FixedDailyWage,
        decimal TotalVariablePerceptionsInBimester,
        int DaysWorkedInBimester,
        decimal DailyVariableSbc,
        decimal IntegrationFactorApplied,
        decimal PreviousIntegratedSbc,
        decimal NewIntegratedSbc,
        DateTime EffectiveDateFromUtc,
        string Status,
        string Notes
    );

    public record CalculateBimonthlyVariabilityRequest(
        int FiscalYear,
        int BimesterNumber,
        List<int>? EmployeeIds
    );

    public record ApplyBimonthlySbcRequest(
        List<int> BimesterRecordIds,
        string? CryptoToken
    );

    public record SuaMovementDto(
        int Id,
        int CompanyId,
        string MovementBatchFolio,
        int EmployeeId,
        string SocialSecurityNumberNss,
        string Curp,
        string Rfc,
        string EmployeeFullName,
        string MovementTypeCode,
        string MovementTypeDescription,
        DateTime MovementDateUtc,
        decimal IntegratedDailySalarySbc,
        string SeparationReasonCode,
        string ExportStatus,
        DateTime? ExportedAtUtc,
        string? ExportedByUser,
        string FormattedSuaLayoutLine
    );

    public record GenerateSuaMovementBatchRequest(
        string MovementTypeCode, 
        List<int> EmployeeIds,
        DateTime MovementDateUtc,
        string? SeparationReasonCode,
        string? CryptoToken
    );

    public record SuaBatchExportResultDto(
        string MovementBatchFolio,
        int TotalMovements,
        DateTime ExportDateUtc,
        string LayoutPlainTextContent
    );

    public record SalaryCalculatorRequest(
        decimal GrossSalary,
        string Periodicity, 
        int SeniorityYears,
        bool CalculateGrossUp,
        decimal TargetNetSalary,
        int CompanyId
    );

    public record ImssBranchBreakdownDto(
        string BranchCode,
        string BranchName,
        decimal EmployerAmount,
        decimal EmployeeAmount
    );

    public record SalaryCalculationBreakdownDto(
        decimal GrossSalary,
        decimal NetSalary,
        decimal IsrCalculated,
        decimal EmploymentSubsidy,
        decimal NetIsrWithholding,
        decimal ImssEmployeeDeduction,
        decimal ImssEmployerObligation,
        decimal IntegratedDailySalarySbc,
        decimal IntegrationFactor,
        List<ImssBranchBreakdownDto> ImssBranches
    );

    public record PayrollFiscalKpiSummaryDto(
        decimal CurrentUmaDaily,
        decimal CurrentUmiDaily,
        decimal MinimumWageGeneral,
        decimal MinimumWageBorder,
        int TotalTaxBracketsConfigured,
        decimal ImssAverageEmployerRate,
        int WorkersWithBimonthlyVariability,
        int PendingSuaMovementsCount
    );
}
