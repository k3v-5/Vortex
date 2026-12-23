using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface IFuelDieselAuditService
{
    Task<Result<FuelDieselDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);
    Task<Result<List<FuelVoucherSummaryDto>>> GetFuelVouchersAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<FuelVoucherSummaryDto>> GetFuelVoucherByIdAsync(int id, CancellationToken ct = default);
    Task<Result<FuelVoucherSummaryDto>> CreateFuelVoucherAsync(CreateFuelVoucherRequest request, CancellationToken ct = default);
    Task<Result<List<FuelDispensationSummaryDto>>> GetFuelDispensationsAsync(int companyId, string? status = null, CancellationToken ct = default);
    Task<Result<FuelDispensationSummaryDto>> CreateFuelDispensationAsync(RegisterFuelDispensationRequest request, CancellationToken ct = default);
    Task<Result<List<FuelEcmPerformanceAuditDto>>> GetEcmAuditsAsync(int companyId, bool? onlyAnomalies = null, CancellationToken ct = default);
    Task<Result<FuelEcmPerformanceAuditDto>> AuditEcmPerformanceAsync(AuditEcmPerformanceRequest request, CancellationToken ct = default);
    Task<Result<FuelEcmPerformanceAuditDto>> InvestigateFuelAnomalyAsync(InvestigateFuelAnomalyRequest request, CancellationToken ct = default);
    Task<Result<FuelReconciliationResultDto>> ReconcileFuelWithVendorInvoiceAsync(ReconcileFuelWithVendorInvoiceRequest request, CancellationToken ct = default);
    Task<Result<List<ExternalFuelCardTransactionDto>>> GetExternalCardTransactionsAsync(int companyId, CancellationToken ct = default);
    Task<Result<int>> ImportExternalCardBatchAsync(ImportExternalCardBatchRequest request, CancellationToken ct = default);
    Task<Result<List<FuelTerminalPricingDto>>> GetTerminalPricingsAsync(int companyId, CancellationToken ct = default);
    Task<Result<FuelTerminalPricingDto>> UpdateTerminalPricingAsync(UpsertFuelPricingRequest request, CancellationToken ct = default);
}
