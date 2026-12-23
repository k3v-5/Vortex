using Microsoft.Extensions.DependencyInjection;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;

namespace Vortex.Infrastructure.Tenancy;

public partial class TenantPolicyProvider
{
    private TPolicy? ResolvePolicyPart4<TPolicy>(int companyId) where TPolicy : class
    {
        if (typeof(TPolicy) == typeof(IPodControlPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePodControlPolicy, DefaultPodControlPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICollectionsAndAgingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCollectionsAndAgingPolicy, DefaultCollectionsAndAgingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IVendorInvoicingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileVendorInvoicingPolicy, DefaultVendorInvoicingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IBankingTreasuryPolicy))
            return ResolvePolicy<TPolicy, StrictProfileBankingTreasuryPolicy, DefaultBankingTreasuryPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFuelDieselAuditPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFuelDieselAuditPolicy, DefaultFuelDieselAuditPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITireLifecycleTelemetryPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTireLifecycleTelemetryPolicy, DefaultTireLifecycleTelemetryPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IWorkshopExternalServicesPolicy))
            return ResolvePolicy<TPolicy, StrictProfileWorkshopExternalServicesPolicy, DefaultWorkshopExternalServicesPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICustomerAgreementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCustomerAgreementPolicy, DefaultCustomerAgreementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IShippingOrderPolicy))
            return ResolvePolicy<TPolicy, StrictProfileShippingOrderPolicy, DefaultShippingOrderPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IRouteOperationPolicy))
            return ResolvePolicy<TPolicy, StrictProfileRouteOperationPolicy, DefaultRouteOperationPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITrailerMaintenancePolicy))
            return ResolvePolicy<TPolicy, StrictProfileTrailerMaintenancePolicy, DefaultTrailerMaintenancePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IBulkFuelStoragePolicy))
            return ResolvePolicy<TPolicy, StrictProfileBulkFuelStoragePolicy, DefaultBulkFuelStoragePolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICarHaulerPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCarHaulerPolicy, DefaultCarHaulerPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ILegalDebtCollectionPolicy))
            return ResolvePolicy<TPolicy, StrictProfileLegalDebtCollectionPolicy, DefaultLegalDebtCollectionPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IDriverShiftAndAvailabilityPolicy))
            return ResolvePolicy<TPolicy, StrictProfileDriverShiftAndAvailabilityPolicy, DefaultDriverShiftAndAvailabilityPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITripCashAdvanceDisbursementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripCashAdvanceDisbursementPolicy, DefaultTripCashAdvanceDisbursementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITripInTransitAuditPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripInTransitAuditPolicy, DefaultTripInTransitAuditPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPartnerSettlementPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePartnerSettlementPolicy, DefaultPartnerSettlementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFinancialFactoringPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFinancialFactoringPolicy, DefaultFinancialFactoringPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IDirectDepositReimbursementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileDirectDepositReimbursementPolicy, DefaultDirectDepositReimbursementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFuelCardAndDieselVoucherPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFuelCardAndDieselVoucherPolicy, DefaultFuelCardAndDieselVoucherPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITollBoothAndIavePolicy))
            return ResolvePolicy<TPolicy, StrictProfileTollBoothPolicy, DefaultTollBoothPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFleetAccessoryAndEquipmentPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFleetAccessoryPolicy, DefaultFleetAccessoryPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IWarehouseInventoryPolicy))
            return ResolvePolicy<TPolicy, StrictProfileWarehouseInventoryPolicy, DefaultWarehouseInventoryPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITrailerInterchangePolicy))
            return ResolvePolicy<TPolicy, StrictProfileTrailerInterchangePolicy, DefaultTrailerInterchangePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IAccountingBudgetAndXmlLedgerPolicy))
            return ResolvePolicy<TPolicy, StrictProfileAccountingBudgetAndXmlLedgerPolicy, DefaultAccountingBudgetAndXmlLedgerPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IOperationalExpenseVerificationPolicy))
            return ResolvePolicy<TPolicy, OperationalExpenseVerificationSpecializedPolicy, OperationalExpenseVerificationStandardPolicy>(companyId);

        return null;
    }
}
