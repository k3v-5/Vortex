using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.CommercialAgreements;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    private CommercialAgreementsCoreService? _agreementsCoreService;

    private CommercialAgreementsCoreService AgreementsCoreOps =>
        _agreementsCoreService ??= new CommercialAgreementsCoreService(_dbContext, _tenantPolicyProvider, _logger);

    public Task<Result<List<CommercialFreightAgreementDto>>> GetAgreementsAsync(
        int companyId, string? status = null, CancellationToken cancellationToken = default) =>
        AgreementsCoreOps.GetAgreementsAsync(companyId, status, cancellationToken);

    public Task<Result<CommercialFreightAgreementDto>> GetAgreementByIdAsync(
        int companyId, int agreementId, CancellationToken cancellationToken = default) =>
        AgreementsCoreOps.GetAgreementByIdAsync(companyId, agreementId, cancellationToken);

    public Task<Result<CommercialFreightAgreementDto>> CreateAgreementAsync(
        int companyId, CreateCommercialFreightAgreementRequest request, CancellationToken cancellationToken = default) =>
        AgreementsCoreOps.CreateAgreementAsync(companyId, request, cancellationToken);
}
