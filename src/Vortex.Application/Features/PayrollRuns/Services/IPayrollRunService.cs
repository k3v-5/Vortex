using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.PayrollRuns.DTOs;
using Vortex.Common.Results;

namespace Vortex.Application.Features.PayrollRuns.Services;

public interface IPayrollRunService
{
    Task<Result<PayrollRunKpiSummary>> GetKpiSummaryAsync(int companyId, CancellationToken ct = default);

    Task<Result<PayrollRunHeaderDto>> CreatePayrollRunAsync(int companyId, CreatePayrollRunRequest request, CancellationToken ct = default);

    Task<Result<PayrollRunHeaderDto>> CalculatePayrollRunAsync(int companyId, CalculatePayrollRunRequest request, CancellationToken ct = default);

    Task<Result<PayrollRunHeaderDto>> AuthorizePayrollRunAsync(int companyId, AuthorizePayrollRunRequest request, CancellationToken ct = default);

    Task<Result<PayrollRunHeaderDto>> DispersePayrollRunAsync(int companyId, DispersePayrollRunRequest request, CancellationToken ct = default);

    Task<Result<PayrollRunReceiptDto>> StampReceiptCfdiAsync(int companyId, int receiptId, CancellationToken ct = default);

    Task<PagedResult<PayrollRunHeaderDto>> GetPayrollRunsPagedAsync(int companyId, int page, int pageSize, CancellationToken ct = default);

    Task<PagedResult<PayrollRunReceiptDto>> GetReceiptsByRunPagedAsync(int companyId, int runHeaderId, int page, int pageSize, CancellationToken ct = default);

    Task<Result<List<PayrollImssVariabilityRecordDto>>> CalculateVariabilityAsync(int companyId, CalculateVariabilityRequest request, CancellationToken ct = default);

    Task<PagedResult<PayrollImssVariabilityRecordDto>> GetVariabilityRecordsPagedAsync(int companyId, int fiscalYear, int biMonth, int page, int pageSize, CancellationToken ct = default);

    Task<Result<int>> ImportSuaConfrontaAsync(int companyId, ImportSuaConfrontaRequest request, CancellationToken ct = default);

    Task<PagedResult<PayrollSuaInfonavitConfrontaDto>> GetConfrontaPagedAsync(int companyId, int fiscalYear, int month, int page, int pageSize, CancellationToken ct = default);

    Task<Result<StatePayrollTaxConfigDto>> UpdateStateTaxConfigAsync(int companyId, UpsertStateTaxConfigRequest request, CancellationToken ct = default);

    Task<List<StatePayrollTaxConfigDto>> GetStateTaxConfigsAsync(int companyId, CancellationToken ct = default);

    Task<Result<CrossBorderPayrollBatchDto>> GenerateCrossBorderBatchAsync(int companyId, GenerateCrossBorderBatchRequest request, CancellationToken ct = default);

    Task<PagedResult<CrossBorderPayrollBatchDto>> GetCrossBorderBatchesPagedAsync(int companyId, int page, int pageSize, CancellationToken ct = default);

    Task<Result<OperatorSalaryBandCategoryDto>> UpdateOperatorSalaryBandAsync(int companyId, UpsertOperatorSalaryBandRequest request, CancellationToken ct = default);

    Task<List<OperatorSalaryBandCategoryDto>> GetOperatorSalaryBandsAsync(int companyId, CancellationToken ct = default);

    Task<Result<IReadOnlyList<OperatorSalaryClassificationTierDto>>> GetOperatorSalaryClassificationTiersAsync(int companyId, int? tabulatorId = null, CancellationToken ct = default);

    Task<Result<OperatorSalaryClassificationTierDto>> CreateOperatorSalaryClassificationTierAsync(int companyId, CreateOperatorSalaryClassificationTierRequest request, CancellationToken ct = default);

    Task<Result<string>> DeleteOperatorSalaryClassificationTierAsync(int companyId, int id, string? user, CancellationToken ct = default);

    Task<List<PayrollCostCenterItemDto>> GetCostCenterDistributionAsync(int companyId, CancellationToken ct = default);
}
