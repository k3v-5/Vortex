using Vortex.Application.Features.Payroll;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Infrastructure.Services.Payroll;

namespace Vortex.Infrastructure.Services;

public partial class PayrollService
{
    private PayrollCatalogsService? _catalogsService;

    private PayrollCatalogsService CatalogsOps =>
        _catalogsService ??= new PayrollCatalogsService(
            _dbContext, _policyProvider, _tenantContext,
            _createPerceptionValidator, _createDeductionValidator, _simulationValidator);

    public Task<Result<PayrollEngineGrossNetSimulationResponse>> CalculateGrossNetAsync(
        PayrollEngineGrossNetSimulationRequest request, int? companyId = null, CancellationToken ct = default) =>
        CatalogsOps.CalculateGrossNetAsync(request, companyId, ct);

    public Task<Result<PayrollEnginePerceptionCatalogDto>> CreatePerceptionAsync(
        CreatePayrollEnginePerceptionRequest request, int? companyId = null, CancellationToken ct = default) =>
        CatalogsOps.CreatePerceptionAsync(request, companyId, ct);

    public Task<Result<IReadOnlyList<PayrollEnginePerceptionCatalogDto>>> GetPerceptionsAsync(
        int? companyId = null, CancellationToken ct = default) =>
        CatalogsOps.GetPerceptionsAsync(companyId, ct);

    public Task<Result<PayrollEngineDeductionCatalogDto>> CreateDeductionAsync(
        CreatePayrollEngineDeductionRequest request, int? companyId = null, CancellationToken ct = default) =>
        CatalogsOps.CreateDeductionAsync(request, companyId, ct);

    public Task<Result<IReadOnlyList<PayrollEngineDeductionCatalogDto>>> GetDeductionsAsync(
        int? companyId = null, CancellationToken ct = default) =>
        CatalogsOps.GetDeductionsAsync(companyId, ct);

    public Task<Result<PayrollEngineDashboardSummaryDto>> GetDashboardSummaryAsync(
        int? companyId = null, CancellationToken ct = default) =>
        CatalogsOps.GetDashboardSummaryAsync(companyId, ct);

    private static PayrollEnginePeriodDto MapToPeriodDto(PayrollEnginePeriod p) =>
        PayrollDtoMappers.MapToPeriodDto(p);

    private static PayrollEngineReceiptDto MapToReceiptDto(PayrollEngineReceipt r) =>
        PayrollDtoMappers.MapToReceiptDto(r);
}
