using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Vortex.Common.Results;
using Vortex.Application.Features.CommercialPricing.DTOs;

namespace Vortex.Application.Features.CommercialPricing.Services;

public interface IPricingMatrixAndCustomerAgreementService
{
    Task<Result<List<CommercialPricingParameterDto>>> GetParametersAsync(string? search = null, CancellationToken cancellationToken = default);
    Task<Result<CommercialPricingParameterDto>> GetParameterByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<CommercialPricingParameterDto>> CreateOrUpdateParameterAsync(CreateOrUpdateCommercialPricingParameterPayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<List<CommercialPricingRateMatrixDto>>> GetRateMatricesAsync(string? travelType = null, string? cargoType = null, CancellationToken cancellationToken = default);
    Task<Result<CommercialPricingRateMatrixDto>> CreateOrUpdateRateMatrixAsync(CreateOrUpdateCommercialPricingRateMatrixPayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<List<CommercialCustomerAgreementDto>>> GetAgreementsAsync(string? status = null, string? customerSearch = null, CancellationToken cancellationToken = default);
    Task<Result<CommercialCustomerAgreementDto>> GetAgreementByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Result<CommercialCustomerAgreementDto>> CreateOrUpdateAgreementAsync(CreateOrUpdateCommercialCustomerAgreementPayload payload, string user, CancellationToken cancellationToken = default);
    Task<Result<CommercialAgreementVehicleCategoryRateDto>> CreateVehicleCategoryRateAsync(AddVehicleCategoryRatePayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<List<CommercialCustomerIncidentDto>>> GetIncidentsAsync(string? status = null, string? customerSearch = null, CancellationToken cancellationToken = default);
    Task<Result<CommercialCustomerIncidentDto>> CreateIncidentAsync(RegisterCommercialCustomerIncidentPayload payload, string user, CancellationToken cancellationToken = default);
    Task<Result<CommercialCustomerIncidentDto>> ResolveIncidentAsync(ResolveCommercialCustomerIncidentPayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<List<CommercialPricingAuthorizationDto>>> GetAuthorizationsAsync(CancellationToken cancellationToken = default);
    Task<Result<CommercialPricingAuthorizationDto>> ConfigureAuthorizationAsync(ConfigureCommercialPricingAuthorizationPayload payload, string user, CancellationToken cancellationToken = default);

    Task<Result<QuoteCalculationResultDto>> CalculateQuoteAsync(QuoteCalculationRequestPayload payload, CancellationToken cancellationToken = default);
    Task<Result<CommercialPricingSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default);
}
