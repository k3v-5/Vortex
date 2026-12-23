using Microsoft.Extensions.DependencyInjection;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;

namespace Vortex.Infrastructure.Tenancy;

public partial class TenantPolicyProvider
{
    private TPolicy? ResolvePolicyPart6<TPolicy>(int companyId) where TPolicy : class
    {
        if (typeof(TPolicy) == typeof(ITireLifecycleAndRetreadPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTireLifecycleAndRetreadPolicy, DefaultTireLifecycleAndRetreadPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPricingMatrixAndCustomerAgreementPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePricingMatrixAndCustomerAgreementPolicy, DefaultPricingMatrixAndCustomerAgreementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICommercialPricingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCommercialPricingPolicy, DefaultCommercialPricingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITelecomAndMobileDevicePolicy))
            return ResolvePolicy<TPolicy, StrictProfileTelecomAndMobileDevicePolicy, DefaultTelecomAndMobileDevicePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFleetTeamAndCrewPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFleetTeamAndCrewPolicy, DefaultFleetTeamAndCrewPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISavingsAndLoansPolicy))
            return ResolvePolicy<TPolicy, StrictProfileSavingsAndLoansPolicy, DefaultSavingsAndLoansPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISupplierProcurementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileSupplierProcurementPolicy, DefaultSupplierProcurementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITripLogisticsPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripLogisticsPolicy, DefaultTripLogisticsPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IImssAffiliationPolicy))
            return ResolvePolicy<TPolicy, StrictProfileImssAffiliationPolicy, DefaultImssAffiliationPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IExpenseVoucherAuditPolicy))
            return ResolvePolicy<TPolicy, StrictProfileExpenseVoucherAuditPolicy, DefaultExpenseVoucherAuditPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFuelDieselPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFuelDieselPolicy, DefaultFuelDieselPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IAdvancedBillingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileAdvancedBillingPolicy, DefaultAdvancedBillingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITerminalYardControlPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTerminalYardControlPolicy, DefaultTerminalYardControlPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICommercialPortalPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCommercialPortalPolicy, DefaultCommercialPortalPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IAdvancedFreightOrderPolicy))
            return ResolvePolicy<TPolicy, StrictProfileAdvancedFreightOrderPolicy, DefaultAdvancedFreightOrderPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPayrollCompensationPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePayrollCompensationPolicy, DefaultPayrollCompensationPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPayrollRunPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePayrollRunPolicy, DefaultPayrollRunPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITreasuryReconciliationPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTreasuryReconciliationPolicy, DefaultTreasuryReconciliationPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IOccupationalHealthAndQualityPolicy))
            return ResolvePolicy<TPolicy, StrictProfileOccupationalHealthAndQualityPolicy, DefaultOccupationalHealthAndQualityPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IIsoQualityAndCompliancePolicy))
            return ResolvePolicy<TPolicy, StrictProfileIsoQualityAndCompliancePolicy, DefaultIsoQualityAndCompliancePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IImssIdseAndUserSecurityPolicy))
            return ResolvePolicy<TPolicy, StrictProfileImssIdseAndUserSecurityPolicy, DefaultImssIdseAndUserSecurityPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IBillingAndSatPaymentPolicy))
            return ResolvePolicy<TPolicy, StrictProfileBillingAndSatPaymentPolicy, DefaultBillingAndSatPaymentPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IWorkshopAndWarehousePolicy))
            return ResolvePolicy<TPolicy, StrictProfileWorkshopAndWarehousePolicy, DefaultWorkshopAndWarehousePolicy>(companyId);

        if (typeof(TPolicy) == typeof(ILoadPlanningAndLogisticsPolicy))
            return ResolvePolicy<TPolicy, StrictProfileLoadPlanningAndLogisticsPolicy, DefaultLoadPlanningAndLogisticsPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICostAccountingAndBudgetPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCostAccountingAndBudgetPolicy, DefaultCostAccountingAndBudgetPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITrafficControlAndTripTrackingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTrafficControlAndTripTrackingPolicy, DefaultTrafficControlAndTripTrackingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICorporateSecurityAndUserCredentialsPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCorporateSecurityAndUserCredentialsPolicy, DefaultCorporateSecurityAndUserCredentialsPolicy>(companyId);

        return null;
    }
}
