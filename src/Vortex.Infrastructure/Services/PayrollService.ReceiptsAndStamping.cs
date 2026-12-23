using Vortex.Application.Features.Payroll;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.Payroll;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    private PayrollReceiptsService? _receiptsService;

    private PayrollReceiptsService ReceiptsOps =>
        _receiptsService ??= new PayrollReceiptsService(
            _dbContext, _policyProvider, _tenantContext, _calculateReceiptValidator);

    public Task<Result<PayrollEngineReceiptDto>> CalculateAndSaveReceiptAsync(
        CalculatePayrollEngineReceiptRequest request, int? companyId = null, CancellationToken ct = default) =>
        ReceiptsOps.CalculateAndSaveReceiptAsync(request, companyId, ct);

    public Task<Result<IReadOnlyList<PayrollEngineReceiptDto>>> GetReceiptsByPeriodAsync(
        int periodId, int? companyId = null, CancellationToken ct = default) =>
        ReceiptsOps.GetReceiptsByPeriodAsync(periodId, companyId, ct);

    public Task<Result<PayrollEngineReceiptDto>> GetReceiptByIdAsync(
        int id, int? companyId = null, CancellationToken ct = default) =>
        ReceiptsOps.GetReceiptByIdAsync(id, companyId, ct);

    public Task<Result<StampPayrollEngineReceiptResponse>> StampReceiptAsync(
        int receiptId, int? companyId = null, CancellationToken ct = default) =>
        ReceiptsOps.StampReceiptAsync(receiptId, companyId, ct);

    public Task<Result<int>> StampAllReceiptsInPeriodAsync(
        int periodId, int? companyId = null, CancellationToken ct = default) =>
        ReceiptsOps.StampAllReceiptsInPeriodAsync(periodId, companyId, ct);
}
