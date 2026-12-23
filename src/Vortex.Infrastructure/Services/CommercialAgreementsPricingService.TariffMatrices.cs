using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.CommercialAgreements;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    private CommercialTariffMatricesService? _tariffMatricesService;

    private CommercialTariffMatricesService TariffMatricesOps =>
        _tariffMatricesService ??= new CommercialTariffMatricesService(_dbContext, _logger);

    public Task<Result<List<DynamicKmTariffMatrixDto>>> GetKmTariffMatrixAsync(int companyId, string? vehicleType = null, CancellationToken cancellationToken = default) =>
        TariffMatricesOps.GetKmTariffMatrixAsync(companyId, vehicleType, cancellationToken);

    public Task<Result<DynamicKmTariffMatrixDto>> UpdateKmTariffAsync(int companyId, UpsertDynamicKmTariffRequest request, CancellationToken cancellationToken = default) =>
        TariffMatricesOps.UpdateKmTariffAsync(companyId, request, cancellationToken);

    public Task<Result<List<ManueverChargeTariffDto>>> GetManueverTariffsAsync(int companyId, CancellationToken cancellationToken = default) =>
        TariffMatricesOps.GetManueverTariffsAsync(companyId, cancellationToken);

    public Task<Result<ManueverChargeTariffDto>> UpdateManueverTariffAsync(int companyId, UpsertManueverChargeTariffRequest request, CancellationToken cancellationToken = default) =>
        TariffMatricesOps.UpdateManueverTariffAsync(companyId, request, cancellationToken);
}
