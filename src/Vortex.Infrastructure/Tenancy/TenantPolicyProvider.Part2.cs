using Microsoft.Extensions.DependencyInjection;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;

namespace Vortex.Infrastructure.Tenancy;

public partial class TenantPolicyProvider
{
    private TPolicy? ResolvePolicyPart2<TPolicy>(int companyId) where TPolicy : class
    {
        if (typeof(TPolicy) == typeof(ITripAdvancePolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripAdvancePolicy, DefaultTripAdvancePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IReeferColdChainPolicy))
            return ResolvePolicy<TPolicy, StrictProfileReeferColdChainPolicy, DefaultReeferColdChainPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IDriverSettlementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileDriverSettlementPolicy, DefaultDriverSettlementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICargoInsurancePolicy))
            return ResolvePolicy<TPolicy, StrictProfileCargoInsurancePolicy, DefaultCargoInsurancePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IInternationalDrayagePolicy))
            return ResolvePolicy<TPolicy, StrictProfileInternationalDrayagePolicy, DefaultInternationalDrayagePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IThirdPartyCarrierPolicy))
            return ResolvePolicy<TPolicy, StrictProfileThirdPartyCarrierPolicy, DefaultThirdPartyCarrierPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICartaPorteAddendaPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCartaPorteAddendaPolicy, DefaultCartaPorteAddendaPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IWarehouseInventoryPolicy))
            return ResolvePolicy<TPolicy, StrictProfileWarehouseInventoryPolicy, DefaultWarehouseInventoryPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IVendorContraReceiptPolicy))
            return ResolvePolicy<TPolicy, StrictProfileVendorContraReceiptPolicy, DefaultVendorContraReceiptPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFirstMilePickupPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFirstMilePickupPolicy, DefaultFirstMilePickupPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IOccupationalHealthPolicy))
            return ResolvePolicy<TPolicy, StrictProfileOccupationalHealthPolicy, DefaultOccupationalHealthPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IEnvironmentalEmissionsPolicy))
            return ResolvePolicy<TPolicy, StrictProfileEnvironmentalEmissionsPolicy, DefaultEnvironmentalEmissionsPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IAdvancedTireRfidPolicy))
            return ResolvePolicy<TPolicy, StrictProfileAdvancedTireRfidPolicy, DefaultAdvancedTireRfidPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITripOperationalIncidentPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripOperationalIncidentPolicy, DefaultTripOperationalIncidentPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IMobileTelephonyPolicy))
            return ResolvePolicy<TPolicy, StrictProfileMobileTelephonyPolicy, DefaultMobileTelephonyPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IYardOperationsPolicy))
            return ResolvePolicy<TPolicy, StrictProfileYardOperationsPolicy, DefaultYardOperationsPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITollAndTagPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTollAndTagPolicy, DefaultTollAndTagPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IEmployeeSavingsPolicy))
            return ResolvePolicy<TPolicy, StrictProfileEmployeeSavingsPolicy, DefaultEmployeeSavingsPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IYardTireManagementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileYardTireManagementPolicy, DefaultYardTireManagementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPreTripInspectionPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePreTripInspectionPolicy, DefaultPreTripInspectionPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPettyCashPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePettyCashPolicy, DefaultPettyCashPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IHumanResourcesPolicy))
            return ResolvePolicy<TPolicy, StrictProfileHumanResourcesPolicy, DefaultHumanResourcesPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISeverancePolicy))
            return ResolvePolicy<TPolicy, StrictProfileSeverancePolicy, DefaultSeverancePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IDiningPolicy))
            return ResolvePolicy<TPolicy, StrictProfileDiningPolicy, DefaultDiningPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IUniformPolicy))
            return ResolvePolicy<TPolicy, StrictProfileUniformPolicy, DefaultUniformPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITrainingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTrainingPolicy, DefaultTrainingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISocialSecurityPolicy))
            return ResolvePolicy<TPolicy, StrictProfileSocialSecurityPolicy, DefaultSocialSecurityPolicy>(companyId);

        return null;
    }
}
