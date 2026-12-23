using Microsoft.Extensions.DependencyInjection;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;

namespace Vortex.Infrastructure.Tenancy;

public partial class TenantPolicyProvider
{
    private TPolicy? ResolvePolicyPart5<TPolicy>(int companyId) where TPolicy : class
    {
        if (typeof(TPolicy) == typeof(IFinancialStatementPolicy))
            return ResolvePolicy<TPolicy, FinancialStatementSpecializedPolicy, FinancialStatementDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IServiceDeskPolicy))
            return ResolvePolicy<TPolicy, ServiceDeskStrictPolicy, ServiceDeskDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IOperatorTripSettlementPolicy))
            return ResolvePolicy<TPolicy, OperatorTripSettlementStrictPolicy, OperatorTripSettlementDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IProfitSharingPolicy))
            return ResolvePolicy<TPolicy, ProfitSharingStrictPolicy, ProfitSharingDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IWorkforcePolicy))
            return ResolvePolicy<TPolicy, WorkforceStrictPolicy, WorkforceDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IOperatorCompensationPolicy))
            return ResolvePolicy<TPolicy, OperatorCompensationStrictPolicy, OperatorCompensationDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICommercialCrmPolicy))
            return ResolvePolicy<TPolicy, CommercialCrmStrictPolicy, CommercialCrmDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IAdvancedInventoryPolicy))
            return ResolvePolicy<TPolicy, AdvancedInventoryStrictPolicy, AdvancedInventoryDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IYardYmsPolicy))
            return ResolvePolicy<TPolicy, StrictProfileYardYmsPolicy, DefaultYardYmsPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFleetPreventiveMaintenancePolicy))
            return ResolvePolicy<TPolicy, StrictProfileFleetPreventiveMaintenancePolicy, DefaultFleetPreventiveMaintenancePolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICfdiCartaPortePolicy))
            return ResolvePolicy<TPolicy, StrictProfileCfdiCartaPortePolicy, DefaultCfdiCartaPortePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPartnerTripTreasurySettlementPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePartnerTripTreasurySettlementPolicy, DefaultPartnerTripTreasurySettlementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IBeneficiaryMasterPolicy))
            return ResolvePolicy<TPolicy, StrictProfileBeneficiaryMasterPolicy, DefaultBeneficiaryMasterPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IVendorPayableMatchingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileVendorPayableMatchingPolicy, DefaultVendorPayableMatchingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IShippingOrderPricingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileShippingOrderPricingPolicy, DefaultShippingOrderPricingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IWarehousePartsRequisitionPolicy))
            return ResolvePolicy<TPolicy, StrictProfileWarehousePartsRequisitionPolicy, DefaultWarehousePartsRequisitionPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IProcurementApprovalPolicy))
            return ResolvePolicy<TPolicy, StrictProfileProcurementApprovalPolicy, DefaultProcurementApprovalPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IElectronicAccountingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileElectronicAccountingPolicy, DefaultElectronicAccountingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IOperationalTripLogPolicy))
            return ResolvePolicy<TPolicy, StrictProfileOperationalTripLogPolicy, DefaultOperationalTripLogPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IDriverTravelExpensePolicy))
            return ResolvePolicy<TPolicy, StrictProfileDriverTravelExpensePolicy, DefaultDriverTravelExpensePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IYardDockGateControlPolicy))
            return ResolvePolicy<TPolicy, StrictProfileYardDockGateControlPolicy, DefaultYardDockGateControlPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPodDocumentControlPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePodDocumentControlPolicy, DefaultPodDocumentControlPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IDistributionNetworkPolicy))
            return ResolvePolicy<TPolicy, StrictProfileDistributionNetworkPolicy, DefaultDistributionNetworkPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFixedAssetsPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFixedAssetsPolicy, DefaultFixedAssetsPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPettyCashAndExpensesPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePettyCashAndExpensesPolicy, DefaultPettyCashAndExpensesPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IHighwaySegmentPolicy))
            return ResolvePolicy<TPolicy, StrictProfileHighwaySegmentPolicy, DefaultHighwaySegmentPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IIntermodalAndCrossBorderPolicy))
            return ResolvePolicy<TPolicy, StrictProfileIntermodalAndCrossBorderPolicy, DefaultIntermodalAndCrossBorderPolicy>(companyId);

        return null;
    }
}
