using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Vortex.Api.Endpoints.Accounting;
using Vortex.Api.Endpoints.Analytics;
using Vortex.Api.Endpoints.Billing;
using Vortex.Api.Endpoints.BorderCrossing;
using Vortex.Api.Endpoints.Commercial;
using Vortex.Api.Endpoints.Credit;
using Vortex.Api.Endpoints.Fleet;
using Vortex.Api.Endpoints.Operations;
using Vortex.Api.Endpoints.ScreenControl;
using Vortex.Api.Endpoints.Payroll;
using Vortex.Api.Endpoints.Procurement;
using Vortex.Api.Endpoints.Security;
using Vortex.Api.Endpoints.Settlement;
using Vortex.Api.Endpoints.Treasury;
using Vortex.Api.Endpoints.Views;
using Vortex.Api.Endpoints.Workshop;

namespace Vortex.Api.Endpoints;

public static class VortexEndpointRouteBuilderExtensions
{
    public static IEndpointRouteBuilder MapVortexModularEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapAuthEndpoints();
        var authorizedApi = app.MapGroup(string.Empty).RequireAuthorization();
authorizedApi.MapNavigationEndpoints();
authorizedApi.MapModularEngineEndpoints();
authorizedApi.MapAssignmentOrdersEndpoints();
authorizedApi.MapWorkOrdersEndpoints();
authorizedApi.MapPurchaseOrdersEndpoints();
authorizedApi.MapInvoicesEndpoints();
authorizedApi.MapPacEmulatorEndpoints();
authorizedApi.MapPayrollEndpoints();
authorizedApi.MapViewsEndpoints();
authorizedApi.MapFleetUnitsEndpoints();
authorizedApi.MapEnterpriseCompaniesEndpoints();
authorizedApi.MapTripSettlementEndpoints();
authorizedApi.MapTreasuryEndpoints();
authorizedApi.MapCustomerCreditEndpoints();
authorizedApi.MapFleetTrackingEndpoints();
authorizedApi.MapBorderCrossingEndpoints();
authorizedApi.MapSecurityEscortEndpoints();
authorizedApi.MapAccountsPayableEndpoints();
authorizedApi.MapBankReconciliationEndpoints();
authorizedApi.MapFixedAssetsAndTiresEndpoints();
authorizedApi.MapCommercialPricingEndpoints();
authorizedApi.MapPayrollExecutionEndpoints();
authorizedApi.MapYardManagementEndpoints();
authorizedApi.MapVendorPortalEndpoints();
authorizedApi.MapAccountingEndpoints();
authorizedApi.MapFiscalAuditEndpoints();
authorizedApi.MapExecutiveBiEndpoints();
authorizedApi.MapNormativeComplianceEndpoints();
authorizedApi.MapFuelManagementEndpoints();
authorizedApi.MapTollsAndManeuversEndpoints();
authorizedApi.MapPredictiveMaintenanceEndpoints();
authorizedApi.MapTiresEndpoints();
authorizedApi.MapTripAdvanceEndpoints();
authorizedApi.MapReeferColdChainEndpoints();
authorizedApi.MapDriverSettlementEndpoints();
authorizedApi.MapCargoInsuranceEndpoints();
authorizedApi.MapInternationalDrayageEndpoints();
authorizedApi.MapThirdPartyCarrierEndpoints();
authorizedApi.MapCartaPorteAddendaEndpoints();
authorizedApi.MapWarehouseInventoryEndpoints();
authorizedApi.MapVendorContraReceiptsEndpoints();
authorizedApi.MapFirstMilePickupEndpoints();
authorizedApi.MapOccupationalHealthEndpoints();
authorizedApi.MapEnvironmentalEmissionsEndpoints();
authorizedApi.MapAdvancedTiresEndpoints();
authorizedApi.MapTripIncidentsEndpoints();
authorizedApi.MapMobileTelephonyEndpoints();
authorizedApi.MapYardOperationsEndpoints();
authorizedApi.MapTollsAndTagsEndpoints();
authorizedApi.MapEmployeeSavingsEndpoints();

authorizedApi.MapYardTiresEndpoints();
authorizedApi.MapPreTripInspectionsEndpoints();
authorizedApi.MapPettyCashEndpoints();
authorizedApi.MapHumanResourcesEndpoints();
authorizedApi.MapEmployeeSeveranceEndpoints();
authorizedApi.MapEmployeeDiningEndpoints();
authorizedApi.MapEmployeeUniformsEndpoints();

authorizedApi.MapEmployeeTrainingEndpoints();
authorizedApi.MapEmployeeSocialSecurityEndpoints();
authorizedApi.MapEmployeeToolEquipmentEndpoints();
authorizedApi.MapEmployeeVacationsEndpoints();
authorizedApi.MapEmployeePersonalLoansEndpoints();

authorizedApi.MapInternationalDispatchEndpoints();
authorizedApi.MapFreightOrdersEndpoints();
authorizedApi.MapCartaPorte31Endpoints();
authorizedApi.MapTripCostsEndpoints();
authorizedApi.MapExtraordinaryExpensesEndpoints();

authorizedApi.MapTripDispatchEndpoints();
authorizedApi.MapFuelAndDieselEndpoints();
authorizedApi.MapDriverSettlementPayrollEndpoints();
authorizedApi.MapCommercialPricingQuotationsEndpoints();
authorizedApi.MapFreightBillingEndpoints();

authorizedApi.MapCreditNotesRepEndpoints();
authorizedApi.MapVendorAccountsPayableEndpoints();
authorizedApi.MapGeneralLedgerEndpoints();
authorizedApi.MapSubcontractorCarriersEndpoints();
authorizedApi.MapTollAuditEndpoints();

authorizedApi.MapRoutePlanningEndpoints();
authorizedApi.MapYardManagementSystemEndpoints();
authorizedApi.MapPhysicalMechanicalInspectionsEndpoints();
authorizedApi.MapPayrollEngineEndpoints();
authorizedApi.MapWorkshopManagementEndpoints();

authorizedApi.MapProcurementEndpoints();
authorizedApi.MapTravelExpensesEndpoints();
authorizedApi.MapTripSettlementAdvancedEndpoints();
authorizedApi.MapTripTrackingEndpoints();
authorizedApi.MapProofOfDeliveryEndpoints();

authorizedApi.MapCollectionsAndAgingEndpoints();
authorizedApi.MapVendorInvoicingEndpoints();
authorizedApi.MapBankingTreasuryEndpoints();
authorizedApi.MapFuelDieselAuditEndpoints();
authorizedApi.MapTireLifecycleTelemetryEndpoints();

authorizedApi.MapWorkshopExternalServicesEndpoints();
authorizedApi.MapCustomerAgreementsEndpoints();
authorizedApi.MapShippingOrdersEndpoints();
authorizedApi.MapOperationalRoutesEndpoints();
authorizedApi.MapTrailerMaintenanceEndpoints();

authorizedApi.MapBulkFuelStorageEndpoints();
authorizedApi.MapCarHaulerEndpoints();
authorizedApi.MapLegalDebtCollectionEndpoints();
authorizedApi.MapDriverAvailabilityEndpoints();
authorizedApi.MapTripCashAdvancesEndpoints();

authorizedApi.MapTripTransitAuditEndpoints();
authorizedApi.MapPartnerSettlementEndpoints();
authorizedApi.MapFinancialFactoringEndpoints();
authorizedApi.MapDirectDepositReimbursementsEndpoints();
authorizedApi.MapFuelCardsVouchersEndpoints();

authorizedApi.MapTollBoothsEndpoints();
authorizedApi.MapFleetAccessoriesEndpoints();
authorizedApi.MapWarehouseOperationsEndpoints();
authorizedApi.MapBillingCfdiEndpoints();
authorizedApi.MapTrailerAirBrakesEndpoints();

authorizedApi.MapIsoQualityDocumentsEndpoints();
authorizedApi.MapCustomerPaymentApplicationsEndpoints();
authorizedApi.MapTrailerInterchangeEndpoints();
authorizedApi.MapAccountingBudgetLedgerEndpoints();
authorizedApi.MapBankingTreasuryReconciliationEndpoints();

authorizedApi.MapFixedAssetsDepreciationEndpoints();
authorizedApi.MapSpecializedPayrollEndpoints();
authorizedApi.MapPayrollFiscalEndpoints();
authorizedApi.MapSpecializedOperationsPayrollEndpoints();
authorizedApi.MapPayrollIncidentsEndpoints();

authorizedApi.MapSeveranceSettlementsEndpoints();
authorizedApi.MapSavingsCafeteriaEndpoints();
authorizedApi.MapEcmTelematicsEndpoints();
authorizedApi.MapOperationalExpenseVerificationEndpoints();
authorizedApi.MapFinancialStatementsEndpoints();

authorizedApi.MapServiceDeskEndpoints();
authorizedApi.MapOperatorTripSettlementsEndpoints();
authorizedApi.MapProfitSharingEndpoints();
authorizedApi.MapWorkforceEndpoints();
authorizedApi.MapOperatorCompensationEndpoints();

authorizedApi.MapCommercialCrmEndpoints();
authorizedApi.MapAdvancedInventoryEndpoints();
authorizedApi.MapYardManagementYmsEndpoints();
authorizedApi.MapFleetPreventiveMaintenanceEndpoints();
authorizedApi.MapCfdiCartaPorteEndpoints();

authorizedApi.MapTripSettlementsEndpoints();
authorizedApi.MapBeneficiaryMasterEndpoints();
authorizedApi.MapVendorAccountsPayableMatchingEndpoints();
authorizedApi.MapShippingOrdersSpecializedEndpoints();
authorizedApi.MapWarehousePartsRequisitionEndpoints();

authorizedApi.MapProcurementWorkflowEndpoints();
authorizedApi.MapElectronicAccountingEndpoints();
authorizedApi.MapOperationalTrackingEndpoints();
authorizedApi.MapDriverExpensesEndpoints();
authorizedApi.MapYardDockGateControlEndpoints();


authorizedApi.MapPodDocumentControlEndpoints();
authorizedApi.MapDistributionNetworkEndpoints();
authorizedApi.MapFixedAssetsEndpoints();
authorizedApi.MapOperationalCashEndpoints();
authorizedApi.MapRouteHighwayEndpoints();


authorizedApi.MapIntermodalEndpoints();
authorizedApi.MapFleetTiresEndpoints();
authorizedApi.MapPricingAgreementsEndpoints();


authorizedApi.MapTelecomEndpoints();
authorizedApi.MapFleetTeamsEndpoints();

authorizedApi.MapSavingsAndLoansEndpoints();
authorizedApi.MapProcurementSuppliersEndpoints();
authorizedApi.MapTripLogisticsEndpoints();
authorizedApi.MapImssAffiliationEndpoints();
authorizedApi.MapTravelExpenseAuditEndpoints();

authorizedApi.MapFuelDieselEndpoints();
authorizedApi.MapAdvancedBillingEndpoints();
authorizedApi.MapTerminalYardControlEndpoints();
authorizedApi.MapCommercialPortalEndpoints();
authorizedApi.MapAdvancedFreightOrdersEndpoints();

authorizedApi.MapPayrollCompensationEndpoints();
authorizedApi.MapPayrollRunsEndpoints();
authorizedApi.MapTreasuryReconciliationEndpoints();
authorizedApi.MapOccupationalHealthQualityEndpoints();
authorizedApi.MapIsoQualityComplianceEndpoints();
authorizedApi.MapImssIdseSecurityEndpoints();
authorizedApi.MapBillingSatEndpoints();
authorizedApi.MapWorkshopWarehouseEndpoints();
authorizedApi.MapLoadPlanningAndLogisticsEndpoints();
authorizedApi.MapCostAccountingBudgetEndpoints();
authorizedApi.MapTrafficControlTripTrackingEndpoints();
authorizedApi.MapCorporateSecurityCredentialsEndpoints();
authorizedApi.MapCrossBorderForeignTradeEndpoints();
authorizedApi.MapFleetWarrantiesDealersEndpoints();
authorizedApi.MapFleetEquipmentTaxonomyEndpoints();
authorizedApi.MapGeographicTerritoryEndpoints();
authorizedApi.MapItAssetsEndpoints();
authorizedApi.MapWorkforceAttendanceEndpoints();
authorizedApi.MapEquipmentChecklistsEndpoints();
authorizedApi.MapImssFiscalConfrontaEndpoints();

authorizedApi.MapDealerNetworkEndpoints();
authorizedApi.MapProcurementPaymentsEndpoints();
authorizedApi.MapErpAccountingEndpoints();
authorizedApi.MapCorporateGovernanceEndpoints();
authorizedApi.MapFreightCommercialAgreementsEndpoints();

authorizedApi.MapExtraordinaryExpensesAuditEndpoints();
authorizedApi.MapIndustrialFormulasWarehouseEndpoints();
authorizedApi.MapSpecializedDispatchEndpoints();
authorizedApi.MapTireLifecycleEndpoints();
authorizedApi.MapAutomatedReportsBiEndpoints();

authorizedApi.MapCustomerPortalTrackingEndpoints();
authorizedApi.MapCommercialAgreementsPricingEndpoints();
authorizedApi.MapSystemAdministrationEndpoints();
authorizedApi.MapAdvancedBillingReconciliationEndpoints();
authorizedApi.MapIndustrialMachineryEndpoints();
authorizedApi.MapCommercialChannelsEndpoints();
authorizedApi.MapOperationsComplianceEndpoints();
authorizedApi.MapScreenControlEndpoints();

        return app;
    }
}
