using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.CommercialAgreements;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    private CommercialClausesService? _clausesService;

    private CommercialClausesService ClausesOps =>
        _clausesService ??= new CommercialClausesService(_dbContext, _logger);

    public Task<Result<List<FreightQuoteClauseDto>>> GetClausesAsync(
        int companyId, CancellationToken cancellationToken = default) =>
        ClausesOps.GetClausesAsync(companyId, cancellationToken);

    public Task<Result<List<PricingSystemParameterDto>>> GetSystemParametersAsync(
        int companyId, CancellationToken cancellationToken = default) =>
        ClausesOps.GetSystemParametersAsync(companyId, cancellationToken);

    public Task<Result<bool>> SendQuoteEmailAsync(
        int companyId, SendQuoteEmailRequest request, CancellationToken cancellationToken = default) =>
        ClausesOps.SendQuoteEmailAsync(companyId, request, cancellationToken);
}
