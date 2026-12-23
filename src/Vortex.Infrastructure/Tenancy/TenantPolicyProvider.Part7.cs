using Microsoft.Extensions.DependencyInjection;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;

namespace Vortex.Infrastructure.Tenancy;

public partial class TenantPolicyProvider
{
    private TPolicy? ResolvePolicyPart7<TPolicy>(int companyId) where TPolicy : class
    {
        if (typeof(TPolicy) == typeof(ICrossBorderAndForeignTradePolicy))
            return ResolvePolicy<TPolicy, StrictProfileCrossBorderAndForeignTradePolicy, DefaultCrossBorderAndForeignTradePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFleetWarrantiesAndDealersPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFleetWarrantiesAndDealersPolicy, DefaultFleetWarrantiesAndDealersPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFleetEquipmentTaxonomyPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFleetEquipmentTaxonomyPolicy, DefaultFleetEquipmentTaxonomyPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IGeographicTerritorialPolicy))
            return ResolvePolicy<TPolicy, StrictProfileGeographicTerritorialPolicy, DefaultGeographicTerritorialPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IItAssetsPolicy))
            return ResolvePolicy<TPolicy, StrictProfileItAssetsPolicy, DefaultItAssetsPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IWorkforceAttendancePolicy))
            return ResolvePolicy<TPolicy, StrictProfileWorkforceAttendancePolicy, DefaultWorkforceAttendancePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IEquipmentChecklistPolicy))
            return ResolvePolicy<TPolicy, StrictProfileEquipmentChecklistPolicy, DefaultEquipmentChecklistPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IImssFiscalAuditPolicy))
            return ResolvePolicy<TPolicy, StrictProfileImssFiscalAuditPolicy, DefaultImssFiscalAuditPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IDealerNetworkAndPricingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileDealerNetworkAndPricingPolicy, DefaultDealerNetworkAndPricingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IProcurementPaymentPolicy))
            return ResolvePolicy<TPolicy, StrictProfileProcurementPaymentPolicy, DefaultProcurementPaymentPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IErpAccountingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileErpAccountingPolicy, DefaultErpAccountingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICorporateGovernancePolicy))
            return ResolvePolicy<TPolicy, StrictProfileCorporateGovernancePolicy, DefaultCorporateGovernancePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFreightCommercialPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFreightCommercialPolicy, DefaultFreightCommercialPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IExtraordinaryExpenseAuditPolicy))
            return ResolvePolicy<TPolicy, StrictProfileExtraordinaryExpenseAuditPolicy, DefaultExtraordinaryExpenseAuditPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IIndustrialFormulasWarehousePolicy))
            return ResolvePolicy<TPolicy, StrictProfileIndustrialFormulasWarehousePolicy, DefaultIndustrialFormulasWarehousePolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISpecializedDispatchPolicy))
            return ResolvePolicy<TPolicy, StrictProfileDispatchPolicy, DefaultSpecializedDispatchPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITireLifecyclePolicy))
            return ResolvePolicy<TPolicy, StrictProfileTireLifecyclePolicy, DefaultTireLifecyclePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IReportDistributionPolicy))
            return ResolvePolicy<TPolicy, StrictProfileReportDistributionPolicy, DefaultReportDistributionPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICustomerPortalTrackingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCustomerPortalTrackingPolicy, DefaultCustomerPortalTrackingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICommercialAgreementsPricingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCommercialAgreementsPricingPolicy, DefaultCommercialAgreementsPricingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISystemAdministrationPolicy))
            return ResolvePolicy<TPolicy, StrictProfileSystemAdministrationPolicy, DefaultSystemAdministrationPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IAdvancedBillingReconciliationPolicy))
            return ResolvePolicy<TPolicy, StrictProfileAdvancedBillingReconciliationPolicy, DefaultAdvancedBillingReconciliationPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IIndustrialMachineryWeighingPolicy))
            return ResolvePolicy<TPolicy, StrictProfileIndustrialMachineryWeighingPolicy, DefaultIndustrialMachineryWeighingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICommercialChannelsExecutivePolicy))
            return ResolvePolicy<TPolicy, StrictProfileCommercialChannelsExecutivePolicy, DefaultCommercialChannelsExecutivePolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFinalMonolithCompletionPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFinalMonolithCompletionPolicy, DefaultFinalMonolithCompletionPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISpecializedOperationsPayrollPolicy))
            return ResolvePolicy<TPolicy, SpecializedOperationsPayrollSpecializedPolicy, SpecializedOperationsPayrollStandardPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IBillingAndCartaPortePolicy))
            return ResolvePolicy<TPolicy, StrictProfileBillingAndCartaPortePolicy, DefaultBillingAndCartaPortePolicy>(companyId);

        if (typeof(TPolicy) == typeof(ITrailerAirBrakeAndSuspensionPolicy))
            return ResolvePolicy<TPolicy, StrictProfileTrailerAirBrakeAndSuspensionPolicy, DefaultTrailerAirBrakeAndSuspensionPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IIsoDocumentManagementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileIsoDocumentPolicy, DefaultIsoDocumentPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ICustomerPaymentApplicationPolicy))
            return ResolvePolicy<TPolicy, StrictProfileCustomerPaymentApplicationPolicy, DefaultCustomerPaymentApplicationPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IBankingAndReconciliationPolicy))
            return ResolvePolicy<TPolicy, StrictProfileBankingPolicy, DefaultBankingPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IFixedAssetManagementPolicy))
            return ResolvePolicy<TPolicy, StrictProfileFixedAssetPolicy, DefaultFixedAssetPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISpecializedPayrollPolicy))
            return ResolvePolicy<TPolicy, SpecializedPayrollSpecializedPolicy, SpecializedPayrollDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IPayrollIncidentsPolicy))
            return ResolvePolicy<TPolicy, PayrollIncidentsSpecializedPolicy, PayrollIncidentsDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(ISeveranceSettlementPolicy))
            return ResolvePolicy<TPolicy, SeveranceSettlementSpecializedPolicy, SeveranceSettlementDefaultPolicy>(companyId);

        if (typeof(TPolicy) == typeof(IEcmTelematicsAndGpsPolicy))
            return ResolvePolicy<TPolicy, EcmTelematicsAndGpsSpecializedPolicy, EcmTelematicsAndGpsDefaultPolicy>(companyId);

        return null;
    }
}
