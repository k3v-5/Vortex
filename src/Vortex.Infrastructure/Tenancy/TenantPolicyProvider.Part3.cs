using Microsoft.Extensions.DependencyInjection;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;

namespace Vortex.Infrastructure.Tenancy;

public partial class TenantPolicyProvider
{
    private TPolicy? ResolvePolicyPart3<TPolicy>(int companyId) where TPolicy : class
    {
        if (typeof(TPolicy) == typeof(IToolEquipmentPolicy))
            return ResolvePolicy<TPolicy, StrictProfileToolEquipmentPolicy, DefaultToolEquipmentPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IVacationIncidentPolicy))
            return ResolvePolicy<TPolicy, StrictProfileVacationIncidentPolicy, DefaultVacationIncidentPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPersonalLoanPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePersonalLoanPolicy, DefaultPersonalLoanPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IInternationalDispatchPolicy))
            return ResolvePolicy<TPolicy, StrictProfileInternationalDispatchPolicy, DefaultInternationalDispatchPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFreightOrderPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFreightOrderPolicy, DefaultFreightOrderPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICartaPorte31Policy))
            return ResolvePolicy<TPolicy, StrictProfileCartaPorte31Policy, DefaultCartaPorte31Policy>(companyId);

        if (typeof(TPolicy) == typeof(ITripProfitabilityPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripProfitabilityPolicy, DefaultTripProfitabilityPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IExtraordinaryExpensePolicy))
            return ResolvePolicy<TPolicy, StrictProfileExtraordinaryExpensePolicy, DefaultExtraordinaryExpensePolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITripDispatchPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripDispatchPolicy, DefaultTripDispatchPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFuelAndDieselPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFuelAndDieselPolicy, DefaultFuelAndDieselPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IDriverSettlementPayrollPolicy))
            return ResolvePolicy<TPolicy, StrictProfileDriverSettlementPayrollPolicy, DefaultDriverSettlementPayrollPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICommercialPricingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCommercialPricingPolicy, DefaultCommercialPricingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFreightBillingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFreightBillingPolicy, DefaultFreightBillingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICreditNoteAndRepPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCreditNoteAndRepPolicy, DefaultCreditNoteAndRepPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IVendorAccountsPayablePolicy))
            return ResolvePolicy<TPolicy, StrictProfileVendorAccountsPayablePolicy, DefaultVendorAccountsPayablePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IGeneralLedgerPolicy))
            return ResolvePolicy<TPolicy, StrictProfileGeneralLedgerPolicy, DefaultGeneralLedgerPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISubcontractorCarrierPolicy))
            return ResolvePolicy<TPolicy, StrictProfileSubcontractorCarrierPolicy, DefaultSubcontractorCarrierPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITollAuditPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTollAuditPolicy, DefaultTollAuditPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IRoutePlanningPolicy))
            return ResolvePolicy<TPolicy, StrictProfileRoutePlanningPolicy, DefaultRoutePlanningPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IYardManagementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileYardManagementPolicy, DefaultYardManagementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPhysicalInspectionPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePhysicalInspectionPolicy, DefaultPhysicalInspectionPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPayrollEnginePolicy))
            return ResolvePolicy<TPolicy, StrictProfilePayrollEnginePolicy, DefaultPayrollEnginePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IWorkshopManagementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileWorkshopManagementPolicy, DefaultWorkshopManagementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IProcurementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileProcurementPolicy, DefaultProcurementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITravelExpensePolicy))
            return ResolvePolicy<TPolicy, StrictProfileTravelExpensePolicy, DefaultTravelExpensePolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITripSettlementAdvancedPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripSettlementAdvancedPolicy, DefaultTripSettlementAdvancedPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITripTrackingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripTrackingPolicy, DefaultTripTrackingPolicy>(companyId);

        return null;
    }
}
