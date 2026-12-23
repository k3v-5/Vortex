using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Vortex.Application.Features.CommercialPricing.DTOs;
using Vortex.Application.Features.CommercialPricing.Services;
using Vortex.Application.Tenancy;
using Vortex.Common.Results;
using Vortex.Domain.Entities;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class PricingMatrixAndCustomerAgreementService : IPricingMatrixAndCustomerAgreementService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantContext _tenantContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateOrUpdateCommercialPricingParameterPayload> _paramValidator;
    private readonly IValidator<CreateOrUpdateCommercialPricingRateMatrixPayload> _rateValidator;
    private readonly IValidator<CreateOrUpdateCommercialCustomerAgreementPayload> _agreementValidator;
    private readonly IValidator<AddVehicleCategoryRatePayload> _vehicleRateValidator;
    private readonly IValidator<RegisterCommercialCustomerIncidentPayload> _incidentValidator;
    private readonly IValidator<ConfigureCommercialPricingAuthorizationPayload> _authValidator;
    private readonly IValidator<QuoteCalculationRequestPayload> _quoteValidator;
    private readonly ILogger<PricingMatrixAndCustomerAgreementService> _logger;

    public PricingMatrixAndCustomerAgreementService(
        VortexDbContext dbContext,
        ITenantContext tenantContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateOrUpdateCommercialPricingParameterPayload> paramValidator,
        IValidator<CreateOrUpdateCommercialPricingRateMatrixPayload> rateValidator,
        IValidator<CreateOrUpdateCommercialCustomerAgreementPayload> agreementValidator,
        IValidator<AddVehicleCategoryRatePayload> vehicleRateValidator,
        IValidator<RegisterCommercialCustomerIncidentPayload> incidentValidator,
        IValidator<ConfigureCommercialPricingAuthorizationPayload> authValidator,
        IValidator<QuoteCalculationRequestPayload> quoteValidator,
        ILogger<PricingMatrixAndCustomerAgreementService> logger)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _tenantContext = tenantContext ?? throw new ArgumentNullException(nameof(tenantContext));
        _policyProvider = policyProvider ?? throw new ArgumentNullException(nameof(policyProvider));
        _paramValidator = paramValidator ?? throw new ArgumentNullException(nameof(paramValidator));
        _rateValidator = rateValidator ?? throw new ArgumentNullException(nameof(rateValidator));
        _agreementValidator = agreementValidator ?? throw new ArgumentNullException(nameof(agreementValidator));
        _vehicleRateValidator = vehicleRateValidator ?? throw new ArgumentNullException(nameof(vehicleRateValidator));
        _incidentValidator = incidentValidator ?? throw new ArgumentNullException(nameof(incidentValidator));
        _authValidator = authValidator ?? throw new ArgumentNullException(nameof(authValidator));
        _quoteValidator = quoteValidator ?? throw new ArgumentNullException(nameof(quoteValidator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<Result<CommercialPricingSummaryDto>> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var totalActiveParams = await _dbContext.CommercialPricingParameters
                .CountAsync(p => p.IsActive, cancellationToken);

            var totalRates = await _dbContext.CommercialPricingRateMatrices
                .CountAsync(r => r.IsActive, cancellationToken);

            var totalAgreements = await _dbContext.CommercialCustomerAgreements
                .CountAsync(a => a.Status == "ACTIVO", cancellationToken);

            var openIncidents = await _dbContext.CommercialCustomerIncidents
                .Where(i => i.Status == "ABIERTO" || i.Status == "EN_DICTAMEN")
                .ToListAsync(cancellationToken);

            var totalClaimAmount = openIncidents.Sum(i => i.ClaimAmount);

            var avgPricePerKm = await _dbContext.CommercialPricingRateMatrices
                .Where(r => r.IsActive)
                .Select(r => (decimal?)r.PricePerKm)
                .AverageAsync(cancellationToken) ?? 28.50m;

            return Result<CommercialPricingSummaryDto>.Success(new CommercialPricingSummaryDto(
                totalActiveParams,
                totalRates,
                totalAgreements,
                openIncidents.Count,
                totalClaimAmount,
                Math.Round(avgPricePerKm, 2)
            ));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener resumen de pricing comercial.");
            return Result<CommercialPricingSummaryDto>.Failure("No fue posible obtener el resumen ejecutivo de pricing comercial.");
        }
    }
}
