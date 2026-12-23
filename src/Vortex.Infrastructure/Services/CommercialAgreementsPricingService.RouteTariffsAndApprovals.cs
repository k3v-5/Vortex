using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.CommercialAgreements;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    private CommercialRouteTariffsService? _routeTariffsService;

    private CommercialRouteTariffsService RouteTariffsOps =>
        _routeTariffsService ??= new CommercialRouteTariffsService(_dbContext, _logger);

    public Task<Result<AgreementRouteTariffItemDto>> CreateAgreementRouteItemAsync(int companyId, CreateAgreementRouteTariffItemRequest request, CancellationToken cancellationToken = default) =>
        RouteTariffsOps.CreateAgreementRouteItemAsync(companyId, request, cancellationToken);

    public Task<Result<bool>> ProcessAgreementApprovalAsync(int companyId, ProcessAgreementApprovalRequest request, CancellationToken cancellationToken = default) =>
        RouteTariffsOps.ProcessAgreementApprovalAsync(companyId, request, cancellationToken);
}
