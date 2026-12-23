using Vortex.Application.Features.CommercialAgreementsPricing.Dtos;
using Vortex.Common.Results;
using Vortex.Infrastructure.Services.CommercialAgreements;

namespace Vortex.Infrastructure.Services;

public partial class CommercialAgreementsPricingService
{
    private CommercialQuotesService? _quotesService;

    private CommercialQuotesService QuotesOps =>
        _quotesService ??= new CommercialQuotesService(_dbContext, _tenantPolicyProvider, _logger);

    public Task<Result<List<FreightPricingQuoteDto>>> GetQuotesAsync(int companyId, string? status = null, CancellationToken cancellationToken = default) =>
        QuotesOps.GetQuotesAsync(companyId, status, cancellationToken);

    public Task<Result<FreightPricingQuoteDto>> GetQuoteByIdAsync(int companyId, int quoteId, CancellationToken cancellationToken = default) =>
        QuotesOps.GetQuoteByIdAsync(companyId, quoteId, cancellationToken);

    public Task<Result<FreightPricingQuoteDto>> CreateQuoteAsync(int companyId, CreateFreightPricingQuoteRequest request, CancellationToken cancellationToken = default) =>
        QuotesOps.CreateQuoteAsync(companyId, request, cancellationToken);

    public Task<Result<bool>> AcceptQuoteAsync(int companyId, int quoteId, string user, CancellationToken cancellationToken = default) =>
        QuotesOps.AcceptQuoteAsync(companyId, quoteId, user, cancellationToken);

    public Task<Result<bool>> RejectQuoteAsync(int companyId, int quoteId, string reason, string user, CancellationToken cancellationToken = default) =>
        QuotesOps.RejectQuoteAsync(companyId, quoteId, reason, user, cancellationToken);
}
