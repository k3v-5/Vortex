using Microsoft.Extensions.DependencyInjection;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;

namespace Vortex.Infrastructure.Tenancy;

public partial class TenantPolicyProvider
{
    private TPolicy? ResolvePolicyPart1<TPolicy>(int companyId) where TPolicy : class
    {
        if (typeof(TPolicy) == typeof(ITripValidationPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripValidationPolicy, DefaultTripValidationPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IWorkshopApprovalPolicy))
            return ResolvePolicy<TPolicy, StrictProfileWorkshopApprovalPolicy, DefaultWorkshopApprovalPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPurchaseApprovalPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePurchaseApprovalPolicy, DefaultPurchaseApprovalPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IBillingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileBillingPolicy, DefaultBillingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPayrollPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePayrollPolicy, DefaultPayrollPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFleetEnterprisePolicy))
            return ResolvePolicy<TPolicy, StrictProfileFleetEnterprisePolicy, DefaultFleetEnterprisePolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITripSettlementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTripSettlementPolicy, DefaultTripSettlementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITreasuryPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTreasuryPolicy, DefaultTreasuryPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICustomerCreditPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCustomerCreditPolicy, DefaultCustomerCreditPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITelemetryMonitoringPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTelemetryMonitoringPolicy, DefaultTelemetryMonitoringPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IBorderCrossingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileBorderCrossingPolicy, DefaultBorderCrossingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISecurityEscortAndRiskPolicy))
            return ResolvePolicy<TPolicy, StrictProfileSecurityEscortPolicy, DefaultSecurityEscortPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IAccountsPayableAndVendorPolicy))
            return ResolvePolicy<TPolicy, StrictProfileAccountsPayablePolicy, DefaultAccountsPayablePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IBankReconciliationAndCashFlowPolicy))
            return ResolvePolicy<TPolicy, StrictProfileBankReconciliationPolicy, DefaultBankReconciliationPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFixedAssetAndTirePolicy))
            return ResolvePolicy<TPolicy, StrictProfileFixedAssetAndTirePolicy, DefaultFixedAssetAndTirePolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICommercialPricingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCommercialPricingPolicy, DefaultCommercialPricingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPayrollExecutionPolicy))
            return ResolvePolicy<TPolicy, StrictProfilePayrollExecutionPolicy, DefaultPayrollExecutionPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IYardAndGatePolicy))
            return ResolvePolicy<TPolicy, StrictProfileYardAndGatePolicy, DefaultYardAndGatePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IVendorPortalPolicy))
            return ResolvePolicy<TPolicy, StrictProfileVendorPortalPolicy, DefaultVendorPortalPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IAccountingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileAccountingPolicy, DefaultAccountingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFiscalAuditPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFiscalAuditPolicy, DefaultFiscalAuditPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IExecutiveBiPolicy))
            return ResolvePolicy<TPolicy, StrictProfileExecutiveBiPolicy, DefaultExecutiveBiPolicy>(companyId);

        if (typeof(TPolicy) == typeof(INormativeCompliancePolicy))
            return ResolvePolicy<TPolicy, StrictProfileNormativeCompliancePolicy, DefaultNormativeCompliancePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFuelManagementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFuelManagementPolicy, DefaultFuelManagementPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITollAndManeuverPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTollAndManeuverPolicy, DefaultTollAndManeuverPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPredictiveMaintenancePolicy))
            return ResolvePolicy<TPolicy, StrictProfilePredictiveMaintenancePolicy, DefaultPredictiveMaintenancePolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITireManagementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTireManagementPolicy, DefaultTireManagementPolicy>(companyId);

        return null;
    }
}
