using Microsoft.AspNetCore.Routing;

namespace Vortex.Api.Endpoints.Security;

public static partial class CorporateGovernanceEndpoints
{
    private static void MapCorporateGovernanceLegacyParityGroups(RouteGroupBuilder corporateGovernanceGroup)
    {
        MapChecklistsLegacyParity(corporateGovernanceGroup);
        MapChecklistItemsLegacyParity(corporateGovernanceGroup);
        MapDepartmentsLegacyParity(corporateGovernanceGroup);
        MapGruposEmpresaYAdjuntosLegacyParity(corporateGovernanceGroup);
        MapSystemStartupMessagesLegacyParity(corporateGovernanceGroup);
        MapSystemNavigationMenuLegacyParity(corporateGovernanceGroup);
        MapD0187LegacyParity(corporateGovernanceGroup);
        MapJobPositionsLegacyParity(corporateGovernanceGroup);
        MapPersonnelRequisitionLegacyParity(corporateGovernanceGroup);
        MapChecklistSectionsLegacyParity(corporateGovernanceGroup);
        MapD01107CompanyGroupTypesLegacyParity(corporateGovernanceGroup);
        MapD01108TaxAndAttachmentsLegacyParity(corporateGovernanceGroup);
        MapD01124ToolAccessoriesLegacyParity(corporateGovernanceGroup);
        MapD01127AuthorizationsLegacyParity(corporateGovernanceGroup);
        MapD01128PurchaseOrdersLegacyParity(corporateGovernanceGroup);
        MapD01131SystemHelpLegacyParity(corporateGovernanceGroup);
        MapD01135HolidayCalendarLegacyParity(corporateGovernanceGroup);
        MapD01136FileMetadataVaultLegacyParity(corporateGovernanceGroup);
        MapD01137HighwayTollBoothsLegacyParity(corporateGovernanceGroup);
        MapD01139PreCoolingAndDockLegacyParity(corporateGovernanceGroup);
        MapD01142IaveTollReconciliationLegacyParity(corporateGovernanceGroup);
        MapD01143IaveInvoiceExcelLegacyParity(corporateGovernanceGroup);
        MapD01144WhatsAppRuleConfigLegacyParity(corporateGovernanceGroup);
        MapD01145DynamicColsAndCompanyConfigLegacyParity(corporateGovernanceGroup);
        MapD01146TemplatesAndBusinessRulesLegacyParity(corporateGovernanceGroup);
        MapD01147DownloadFileNameAndMixtureLegacyParity(corporateGovernanceGroup);
        MapD01148WarehouseReceiptAndTransferLegacyParity(corporateGovernanceGroup);
        MapD01150BatchCxpAccountingLegacyParity(corporateGovernanceGroup);
        MapD01151WarehouseCriticalsAndVendorPortalLegacyParity(corporateGovernanceGroup);
        MapD01152ApiFilesDownloadQueueLegacyParity(corporateGovernanceGroup);
        MapD01153TripAssignmentDetailLegacyParity(corporateGovernanceGroup);
        MapD01154WarehouseAndUniformReturnsLegacyParity(corporateGovernanceGroup);
        MapD01156EcmTelemetryHistoryLegacyParity(corporateGovernanceGroup);
        MapD01157EdiOrdersAndCompaniesLegacyParity(corporateGovernanceGroup);
        MapD01158WarehouseEntriesLegacyParity(corporateGovernanceGroup);
        MapD01159VendorComplianceLegacyParity(corporateGovernanceGroup);
        MapD01160WarehouseRecoveryAndDynamicChartsLegacyParity(corporateGovernanceGroup);
        MapD01161KpiGroupsAndGpsPositionsLegacyParity(corporateGovernanceGroup);
        MapD01162TraceabilityViaticosAndWarehouseEntriesLegacyParity(corporateGovernanceGroup);
        MapD01164WarehouseKardexLegacyParity(corporateGovernanceGroup);
        MapD01165CarrierRigVinLinksLegacyParity(corporateGovernanceGroup);
        MapD01167ModulesAndPageVisitsLegacyParity(corporateGovernanceGroup);
        MapD01168FerryTicketLegacyParity(corporateGovernanceGroup);
        MapD01169AssignmentOrderAndColdChainLegacyParity(corporateGovernanceGroup);
        MapD01170PurchaseOrderMonitorLegacyParity(corporateGovernanceGroup);
        MapD01170VendorInvoiceMonitorLegacyParity(corporateGovernanceGroup);
        MapD01173ConsolidationsAndNettingLegacyParity(corporateGovernanceGroup);
        MapD01176NotificationsAndPoAuthLegacyParity(corporateGovernanceGroup);
        MapD01177VendorPoBrowseLegacyParity(corporateGovernanceGroup);
        MapD01178AccountingParamsAndPoReportLegacyParity(corporateGovernanceGroup);
        MapD01179RequisitionLinesLegacyParity(corporateGovernanceGroup);
        MapD01181UserGroupPermissionsLegacyParity(corporateGovernanceGroup);
        MapD01200LoanReturnsReportLegacyParity(corporateGovernanceGroup);
    }
}
