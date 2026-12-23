using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IAccountingBudgetAndXmlLedgerService
{
    Task<Result<AccountingBudgetAndXmlLedgerSummaryDto>> GetSummaryAsync(int companyId, CancellationToken ct = default);

    Task<PagedResult<AccountingAnnualBudgetDto>> GetAnnualBudgetsAsync(int companyId, int page, int pageSize, int? fiscalYear = null, string? search = null, CancellationToken ct = default);
    Task<Result<AccountingAnnualBudgetDto>> CreateAnnualBudgetAsync(CreateAccountingAnnualBudgetDto dto, CancellationToken ct = default);

    Task<PagedResult<AccountingPeriodBalanceRecordDto>> GetPeriodBalancesAsync(int companyId, int page, int pageSize, int? fiscalYear = null, int? fiscalMonth = null, CancellationToken ct = default);
    Task<Result<AccountingPeriodBalanceRecordDto>> UpdatePeriodBalanceAsync(CreateOrUpdatePeriodBalanceDto dto, CancellationToken ct = default);

    Task<PagedResult<CompanyAccountingParameterRecordDto>> GetAccountingParametersAsync(int companyId, int page, int pageSize, CancellationToken ct = default);
    Task<Result<CompanyAccountingParameterRecordDto>> UpdateAccountingParameterAsync(UpsertCompanyAccountingParameterDto dto, CancellationToken ct = default);

    Task<PagedResult<EmployerContributionAccountMappingDto>> GetContributionMappingsAsync(int companyId, int page, int pageSize, CancellationToken ct = default);
    Task<Result<EmployerContributionAccountMappingDto>> CreateContributionMappingAsync(CreateEmployerContributionMappingDto dto, CancellationToken ct = default);

    Task<PagedResult<SatElectronicAccountingXmlSubmissionDto>> GetSatXmlSubmissionsAsync(int companyId, int page, int pageSize, string? documentType = null, CancellationToken ct = default);
    Task<Result<SatElectronicAccountingXmlSubmissionDto>> GenerateSatXmlSubmissionAsync(GenerateSatElectronicXmlDto dto, CancellationToken ct = default);

    Task<PagedResult<JournalPolicyRegenerationBatchDto>> GetRegenerationBatchesAsync(int companyId, int page, int pageSize, string? operationType = null, CancellationToken ct = default);
    Task<Result<JournalPolicyRegenerationBatchDto>> ProcessPolicyRegenerationBatchAsync(ExecutePolicyRegenerationBatchDto dto, CancellationToken ct = default);

    // Sub-lot D-01.189: L1017 brwRegeneraPoliza.aspx
    Task<Result<PolicyRegenerationOriginLegacyDto>> GetPolicyRegenerationOriginLegacyAsync(int companyId, int voucherId, CancellationToken ct = default);
    Task<Result<PolicyPeriodOpenStatusLegacyDto>> ValidatePolicyPeriodOpenLegacyAsync(int companyId, int voucherId, CancellationToken ct = default);
    Task<Result<ExecutePolicyRegenerationResultLegacyDto>> ExecutePolicyRegenerationLegacyAsync(ExecutePolicyRegenerationLegacyRequest request, CancellationToken ct = default);
}
