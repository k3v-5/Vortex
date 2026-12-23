using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using Vortex.Application.Features.Distribution.Dtos;
using Vortex.Application.Features.Distribution.Services;
using Vortex.Application.Tenancy;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Data;

namespace Vortex.Infrastructure.Services;

public partial class DealerNetworkAndPricingService : IDealerNetworkAndPricingService
{
    private readonly VortexDbContext _dbContext;
    private readonly ITenantPolicyProvider _policyProvider;
    private readonly IValidator<CreateAutomotiveDealerRequest> _dealerValidator;
    private readonly IValidator<CreateDealerClientRelationshipRequest> _relationshipValidator;
    private readonly IValidator<RegisterDealerTransitUnitRequest> _transitValidator;
    private readonly IValidator<CreateFreightOrderPricingRequest> _pricingValidator;
    private readonly IValidator<ModifyFreightOrderPricingRequest> _modifyPricingValidator;
    private readonly IValidator<CreateCommercialAgreementPricingRequest> _agreementValidator;
    private readonly IValidator<CreateDirectPaymentAgreementRequest> _directPaymentValidator;
    private readonly IValidator<CreateLogisticsProjectRequest> _projectValidator;
    private readonly IValidator<CreateDistributionPlacementOrderRequest> _placementValidator;

    public DealerNetworkAndPricingService(
        VortexDbContext dbContext,
        ITenantPolicyProvider policyProvider,
        IValidator<CreateAutomotiveDealerRequest> dealerValidator,
        IValidator<CreateDealerClientRelationshipRequest> relationshipValidator,
        IValidator<RegisterDealerTransitUnitRequest> transitValidator,
        IValidator<CreateFreightOrderPricingRequest> pricingValidator,
        IValidator<ModifyFreightOrderPricingRequest> modifyPricingValidator,
        IValidator<CreateCommercialAgreementPricingRequest> agreementValidator,
        IValidator<CreateDirectPaymentAgreementRequest> directPaymentValidator,
        IValidator<CreateLogisticsProjectRequest> projectValidator,
        IValidator<CreateDistributionPlacementOrderRequest> placementValidator)
    {
        _dbContext = dbContext;
        _policyProvider = policyProvider;
        _dealerValidator = dealerValidator;
        _relationshipValidator = relationshipValidator;
        _transitValidator = transitValidator;
        _pricingValidator = pricingValidator;
        _modifyPricingValidator = modifyPricingValidator;
        _agreementValidator = agreementValidator;
        _directPaymentValidator = directPaymentValidator;
        _projectValidator = projectValidator;
        _placementValidator = placementValidator;
    }

    public async Task<DealerNetworkKpisDto> GetKpisAsync(int companyId, CancellationToken ct = default)
    {

        var totalDealers = await _dbContext.AutomotiveDealers
            .CountAsync(d => (companyId == 0 || d.CompanyId == companyId) && !d.IsDeleted, ct);

        var activeAgreements = await _dbContext.CommercialAgreementPricings
            .CountAsync(a => (companyId == 0 || a.CompanyId == companyId) && a.IsActive && !a.IsDeleted, ct);

        var inTransitUnits = await _dbContext.DealerTransitUnits
            .CountAsync(u => (companyId == 0 || u.CompanyId == companyId) && u.TransitStatus == "EN_TRANSITO" && !u.IsDeleted, ct);

        var modifiedPricing = await _dbContext.FreightOrderPricingHistories
            .CountAsync(h => (companyId == 0 || h.CompanyId == companyId) && !h.IsDeleted, ct);

        var activeProjects = await _dbContext.LogisticsProjects
            .CountAsync(p => (companyId == 0 || p.CompanyId == companyId) && p.ProjectStatus == "ACTIVO" && !p.IsDeleted, ct);

        var placedOrders = await _dbContext.DistributionPlacementOrders
            .CountAsync(o => (companyId == 0 || o.CompanyId == companyId) && !o.IsDeleted, ct);

        var agreedRatesSum = await _dbContext.CommercialAgreementPricings
            .Where(a => (companyId == 0 || a.CompanyId == companyId) && a.IsActive && !a.IsDeleted)
            .SumAsync(a => a.AgreedBaseRateMxn, ct);

        var pricedOrdersSum = await _dbContext.FreightOrderPricings
            .Where(p => (companyId == 0 || p.CompanyId == companyId) && !p.IsDeleted)
            .SumAsync(p => p.TotalAmountMxn, ct);

        return new DealerNetworkKpisDto(
            totalDealers,
            activeAgreements,
            inTransitUnits,
            modifiedPricing,
            activeProjects,
            placedOrders,
            agreedRatesSum,
            pricedOrdersSum
        );
    }
}
