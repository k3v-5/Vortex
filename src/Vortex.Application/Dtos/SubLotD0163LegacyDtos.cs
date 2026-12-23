using System.Collections.Generic;

namespace Vortex.Application.Dtos;

public record SettlementCommentLegacyDto(
    int Id,
    int CompanyId,
    string Description,
    string Status);

public record SaveSettlementCommentLegacyRequest(
    int? Id,
    int CompanyId,
    string Description,
    string? Status);

public record SettlementBonusBenefitRuleLegacyDto(
    int Id,
    int CompanyId,
    int? SalaryTabulatorCatalogId,
    int? WorkerEmployeeId,
    int BenefitConceptId,
    string BenefitConceptName,
    decimal PercentageOfSalary,
    decimal FixedAmount,
    bool IsActive);

public record SaveSettlementBonusBenefitRuleLegacyRequest(
    int? Id,
    int CompanyId,
    int? SalaryTabulatorCatalogId,
    int? WorkerEmployeeId,
    int BenefitConceptId,
    string BenefitConceptName,
    decimal PercentageOfSalary,
    decimal FixedAmount);

public record SettlementExpenseConceptV9LegacyDto(
    int Id,
    int CompanyId,
    string Code,
    string Concept,
    string? AccountingAccount,
    string? AccountingConcept,
    string WorkerAccountType,
    bool IsPerception,
    bool IsFiscal,
    bool IsAdvance,
    bool IsExpense,
    bool IsLoan,
    bool IsBonus,
    bool IsDeduction,
    bool IsSystemConcept,
    bool IsActive);

public record SaveSettlementExpenseConceptV9LegacyRequest(
    int? Id,
    int CompanyId,
    string Code,
    string Concept,
    string? AccountingAccount,
    string? AccountingConcept,
    string? WorkerAccountType,
    bool IsPerception,
    bool IsFiscal,
    bool IsAdvance,
    bool IsExpense,
    bool IsLoan,
    bool IsBonus,
    bool IsDeduction,
    string? User);

public record SettlementConceptRuleLegacyDto(
    int Id,
    int CompanyId,
    int SettlementExpenseConceptCatalogItemId,
    string RuleCode,
    string RuleDescription,
    string CalculationScope,
    bool IsActive);

public record SaveSettlementConceptRuleLegacyRequest(
    int? Id,
    int CompanyId,
    int SettlementExpenseConceptCatalogItemId,
    string RuleCode,
    string RuleDescription,
    string? CalculationScope);

public record NationalSettlementLegacyPreviewRequest(
    int CompanyId,
    int OperatorId,
    int? SecondOperatorId,
    List<int> BitacoraIds,
    string? OdometerYieldRule,
    int? SalaryTabulatorId);

public record NationalSettlementLegacyPreviewResult(
    int CompanyId,
    int OperatorId,
    int? SecondOperatorId,
    decimal FreightTotalAmount,
    decimal PerceptionsOP1,
    decimal DeductionsOP1,
    decimal AdvancesOP1,
    decimal ExpensesOP1,
    decimal CreditExpensesOP1,
    decimal TotalOP1,
    decimal TotalOP1Fiscal,
    decimal TotalOP1NonFiscal,
    decimal TotalOP2,
    decimal TotalOP2Fiscal,
    decimal TotalOP2NonFiscal);

public record SaveNationalSettlementLegacyRequest(
    int CompanyId,
    int OperatorId,
    int? SecondOperatorId,
    List<int> BitacoraIds,
    string? OdometerYieldRule,
    int? SalaryTabulatorId,
    string? Notes,
    string? User);

public record NationalSettlementLegacyResult(
    int SettlementId,
    string Folio,
    decimal NetPayableAmount,
    string Message);

public record B1SettlementLegacyPreviewRequest(
    int CompanyId,
    int OperatorId,
    int? SecondOperatorId,
    List<int> BitacoraIds,
    decimal WeeklyExchangeRate,
    List<string> OdometerRulesActive,
    bool IsReembarque,
    bool TwinInvoicesStamped,
    bool HasEcm);

public record B1SettlementLegacyPreviewResult(
    int CompanyId,
    int OperatorId,
    int? SecondOperatorId,
    decimal FreightTotalAmount,
    decimal TotalOP1Mxn,
    decimal TotalOP1Usd,
    decimal TotalOP2Mxn,
    decimal TotalOP2Usd,
    decimal WeeklyExchangeRate);

public record SaveB1SettlementLegacyRequest(
    int CompanyId,
    int OperatorId,
    int? SecondOperatorId,
    List<int> BitacoraIds,
    decimal WeeklyExchangeRate,
    List<string> OdometerRulesActive,
    bool IsReembarque,
    bool TwinInvoicesStamped,
    bool HasEcm,
    string? Notes,
    string? User);

public record B1SettlementLegacyResult(
    int SettlementId,
    string Folio,
    decimal NetPayableAmountMxn,
    decimal NetPayableAmountUsd,
    string Message);
