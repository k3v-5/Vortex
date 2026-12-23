using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Features.CommercialPricing.DTOs;
using Vortex.Common.Results;
using Vortex.Domain.Policies;

namespace Vortex.Application.Features.CommercialPricing.Interfaces;

public interface ICommercialPricingService
{
    Task<Result<List<CommercialAgreementDto>>> GetAgreementsAsync(int companyId, CancellationToken ct = default);
    Task<Result<CommercialAgreementDto>> GetAgreementByIdAsync(int id, int companyId, CancellationToken ct = default);
    Task<Result<CommercialAgreementDto>> CreateAgreementAsync(int companyId, CreateCommercialAgreementDto dto, string user, CancellationToken ct = default);
    Task<Result<List<RouteRateItemDto>>> GetRoutesAsync(int companyId, int? agreementId = null, CancellationToken ct = default);
    Task<Result<RouteRateItemDto>> CreateRouteAsync(int companyId, CreateRouteRateItemDto dto, string user, CancellationToken ct = default);
    Task<Result<FreightQuotationResult>> CalculateQuoteAsync(int companyId, CommercialQuotationInputDto dto, CancellationToken ct = default);
    Task<Result<RouteRateItemDto>> AuthorizeRouteRateAsync(int id, int companyId, string user, string notes, CancellationToken ct = default);
    Task<Result<CommercialPricingDashboardSummaryDto>> GetDashboardSummaryAsync(int companyId, CancellationToken ct = default);
}
