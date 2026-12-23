using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;

namespace Vortex.Application.Interfaces
{
    public interface IPayrollFiscalService
    {
        Task<PayrollFiscalKpiSummaryDto> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);

        Task<List<TaxWithholdingBracketDto>> GetTaxBracketsAsync(int companyId, int fiscalYear, string? bracketType, string? periodicity, CancellationToken ct = default);
        Task<TaxWithholdingBracketDto> UpsertTaxBracketAsync(int companyId, UpsertTaxBracketRequest request, string? user, CancellationToken ct = default);

        Task<List<SocialSecurityRateDto>> GetSocialSecurityRatesAsync(int companyId, int fiscalYear, CancellationToken ct = default);
        Task<SocialSecurityRateDto> UpdateSocialSecurityRateAsync(int companyId, int rateId, UpdateSocialSecurityRateRequest request, string? user, CancellationToken ct = default);

        Task<List<CanacarTariffDto>> GetCanacarTariffsAsync(int companyId, int fiscalYear, CancellationToken ct = default);

        Task<List<StatutoryReferenceDto>> GetStatutoryReferencesAsync(int companyId, int fiscalYear, CancellationToken ct = default);
        Task<StatutoryReferenceDto> UpsertStatutoryReferenceAsync(int companyId, UpsertStatutoryReferenceRequest request, string? user, CancellationToken ct = default);

        Task<List<SeniorityFactorDto>> GetSeniorityFactorsAsync(int companyId, int fiscalYear, CancellationToken ct = default);

        Task<List<BimonthlyVariableSbcDto>> GetBimonthlyVariabilityRecordsAsync(int companyId, int fiscalYear, int? bimesterNumber, CancellationToken ct = default);
        Task<List<BimonthlyVariableSbcDto>> CalculateBimonthlyVariabilityAsync(int companyId, CalculateBimonthlyVariabilityRequest request, string? user, CancellationToken ct = default);
        Task<int> ApplyBimonthlySbcAsync(int companyId, ApplyBimonthlySbcRequest request, string? user, CancellationToken ct = default);

        Task<List<SuaMovementDto>> GetSuaMovementsAsync(int companyId, string? movementTypeCode, string? exportStatus, CancellationToken ct = default);
        Task<SuaBatchExportResultDto> GenerateSuaMovementBatchAsync(int companyId, GenerateSuaMovementBatchRequest request, string? user, CancellationToken ct = default);

        Task<SalaryCalculationBreakdownDto> CalculateSalaryTaxesAsync(SalaryCalculatorRequest request, CancellationToken ct = default);

        Task<SeniorityTableInfoLegacyDto> GetSeniorityTableInfoLegacyAsync(int companyId, DateTime hireDate, DateTime calcDate, CancellationToken ct = default);
        Task<PeriodTypeInfoLegacyDto> GetPeriodTypeInfoLegacyAsync(int companyId, string periodType, DateTime calcDate, CancellationToken ct = default);
        Task<SalaryCalculatorLegacyResultDto> SimulateSalaryCalculatorLegacyAsync(SalaryCalculatorLegacyRequest request, CancellationToken ct = default);

        Task<List<TaxWithholdingBracketDto>> SeedDefaultFiscalTablesAsync(int companyId, int fiscalYear, CancellationToken ct = default);
    }
}
