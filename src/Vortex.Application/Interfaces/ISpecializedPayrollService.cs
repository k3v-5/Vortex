using System.Collections.Generic;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ISpecializedPayrollService
{
    Task<Result<SpecializedPayrollKpiSummaryDto>> GetDashboardKpiSummaryAsync(int companyId);

    Task<Result<IReadOnlyList<YearEndBonusCalculationDto>>> GetYearEndBonusRecordsAsync(int companyId, int fiscalYear);
    Task<Result<IReadOnlyList<YearEndBonusCalculationDto>>> CalculateYearEndBonusBatchAsync(int companyId, CalculateYearEndBonusRequest request, string user);
    Task<Result<YearEndBonusCalculationDto>> AdjustYearEndBonusRecordAsync(int companyId, AdjustYearEndBonusRecordRequest request, string user);
    Task<Result<int>> DisburseYearEndBonusBatchAsync(int companyId, DisburseYearEndBonusBatchRequest request, string user);

    Task<Result<IReadOnlyList<PtuProfitSharingCalculationDto>>> GetPtuRecordsAsync(int companyId, int fiscalYear);
    Task<Result<IReadOnlyList<PtuProfitSharingCalculationDto>>> CalculatePtuBatchAsync(int companyId, CalculatePtuBatchRequest request, string user);
    Task<Result<PtuProfitSharingCalculationDto>> AdjustPtuRecordAsync(int companyId, AdjustPtuRecordRequest request, string user);
    Task<Result<int>> DisbursePtuBatchAsync(int companyId, DisbursePtuBatchRequest request, string user);

    Task<Result<IReadOnlyList<EmployeeCourtOrderedAlimonyDto>>> GetCourtOrderedAlimoniesAsync(int companyId);
    Task<Result<EmployeeCourtOrderedAlimonyDto>> CreateCourtOrderedAlimonyAsync(int companyId, RegisterCourtOrderedAlimonyRequest request, string user);
    Task<Result<EmployeeCourtOrderedAlimonyDto>> UpdateCourtOrderedAlimonyStatusAsync(int companyId, UpdateCourtOrderedAlimonyStatusRequest request, string user);

    Task<Result<IReadOnlyList<EmployeeFonacotCreditDto>>> GetFonacotCreditsAsync(int companyId);
    Task<Result<EmployeeFonacotCreditDto>> CreateFonacotCreditAsync(int companyId, RegisterFonacotCreditRequest request, string user);
    Task<Result<IReadOnlyList<FonacotLayoutBatchImportDto>>> GetFonacotLayoutImportsAsync(int companyId);
    Task<Result<FonacotLayoutBatchImportDto>> ImportFonacotLayoutBatchAsync(int companyId, ImportFonacotLayoutBatchRequest request, string user);

    Task<Result<IReadOnlyList<PayrollLaborLiabilityProvisionRuleDto>>> GetPayrollProvisionRulesAsync(int companyId);
    Task<Result<PayrollLaborLiabilityProvisionRuleDto>> CreatePayrollProvisionRuleAsync(int companyId, CreatePayrollProvisionRuleRequest request, string user);

    Task<Result<IReadOnlyList<StatePayrollTaxRateConfigurationDto>>> GetStateTaxRatesAsync(int companyId);
    Task<Result<StatePayrollTaxRateConfigurationDto>> UpdateStateTaxRateAsync(int companyId, UpsertStatePayrollTaxRateRequest request, string user);

    Task<Result<IReadOnlyList<AlimonyTreasuryDepositItemDto>>> ListAlimonyTreasuryItemsLegacyAsync(AlimonyTreasuryFilterDto filter);
    Task<Result<AlimonyTreasuryDepositItemDto>> StageAlimonyTreasuryDepositLegacyAsync(StageAlimonyTreasuryDepositRequest request);
    Task<Result<IReadOnlyList<TreasuryLayoutBankAccountLookupDto>>> GetAlimonyCompanyBankAccountsLegacyAsync(int companyId);
    Task<Result<GenerateAlimonyTreasuryLayoutResultDto>> GenerateAlimonyTreasuryLayoutLegacyAsync(GenerateAlimonyTreasuryLayoutRequest request);
    Task<Result<SaveAlimonyTreasuryReferencesResultDto>> SaveAlimonyTreasuryReferencesLegacyAsync(SaveAlimonyTreasuryReferencesRequest request);
    Task<Result<string>> DeleteAlimonyTreasuryDepositLegacyAsync(int companyId, int depositId, string user);
    Task<Result<string>> DeleteAlimonyTreasuryReferenceLegacyAsync(int companyId, int depositId, string user);
}
