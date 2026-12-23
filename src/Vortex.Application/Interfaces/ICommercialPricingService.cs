using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Application.Dtos;
using Vortex.Common.Results;

namespace Vortex.Application.Interfaces;

public interface ICommercialPricingService
{
    Task<CommercialPricingSummaryKpiDto> GetSummaryAsync(int? companyId = null, CancellationToken cancellationToken = default);

    Task<List<CommercialPricingQuotationDto>> GetQuotationsAsync(
        int? companyId = null,
        string? filtro = null,
        string? customerCode = null,
        string? status = null,
        CancellationToken cancellationToken = default);

    Task<Result<CommercialPricingQuotationDto>> GetQuotationByIdAsync(int id, int? companyId = null, CancellationToken cancellationToken = default);

    Task<Result<CommercialPricingQuotationDto>> CreateQuotationAsync(CreateCommercialPricingQuotationDto dto, CancellationToken cancellationToken = default);

    Task<Result<RoutePricingCalculationResultDto>> CalculateRouteQuoteAsync(CalculateRoutePricingQuoteDto dto, CancellationToken cancellationToken = default);

    Task<Result<CommercialPricingQuotationDto>> AuthorizeQuotationAsync(AuthorizeCommercialQuotationDto dto, CancellationToken cancellationToken = default);

    Task<Result<CommercialPricingQuotationDto>> RejectQuotationAsync(RejectCommercialQuotationDto dto, CancellationToken cancellationToken = default);

    Task<Result<CommercialPricingQuotationDto>> ConvertToAgreementAsync(ConvertToCommercialAgreementDto dto, CancellationToken cancellationToken = default);

    Task<List<PricingRatePerKilometerConfigDto>> GetRateConfigsAsync(int? companyId = null, bool activeOnly = true, CancellationToken cancellationToken = default);

    Task<Result<PricingRatePerKilometerConfigDto>> CreateRateConfigAsync(CreatePricingRateConfigDto dto, CancellationToken cancellationToken = default);

    Task<List<CommercialManeuverRateDto>> GetManeuverRatesAsync(int? companyId = null, bool activeOnly = true, CancellationToken cancellationToken = default);

    Task<Result<CommercialManeuverRateDto>> CreateManeuverRateAsync(CreateCommercialManeuverRateDto dto, CancellationToken cancellationToken = default);

    Task<List<CommercialQuotationTemplateClauseDto>> GetTemplateClausesAsync(int? companyId = null, CancellationToken cancellationToken = default);

    Task<Result<CommercialQuotationTemplateClauseDto>> CreateTemplateClauseAsync(CreateQuotationClauseDto dto, CancellationToken cancellationToken = default);
}
