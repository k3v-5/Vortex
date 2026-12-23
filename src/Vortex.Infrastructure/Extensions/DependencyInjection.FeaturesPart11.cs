using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Infrastructure;

public static class DependencyInjectionFeaturesPart11
{
    public static IServiceCollection AddFeatureServicesPart11(this IServiceCollection services)
    {
        // D-01.146 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCompanyEmailTemplateLegacyRequest>, Vortex.Application.Validators.SaveCompanyEmailTemplateLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveManualBeneficiaryEmailTemplateLegacyRequest>, Vortex.Application.Validators.SaveManualBeneficiaryEmailTemplateLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCompanyPdfTemplateSelectionLegacyRequest>, Vortex.Application.Validators.SaveCompanyPdfTemplateSelectionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertCompanyReshipmentRuleLegacyRequest>, Vortex.Application.Validators.UpsertCompanyReshipmentRuleLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleCompanyReshipmentRuleLegacyRequest>, Vortex.Application.Validators.ToggleCompanyReshipmentRuleLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertCompanyBusinessRuleLegacyRequest>, Vortex.Application.Validators.UpsertCompanyBusinessRuleLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleCompanyBusinessRuleLegacyRequest>, Vortex.Application.Validators.ToggleCompanyBusinessRuleLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveDynamicWebControlRuleLegacyRequest>, Vortex.Application.Validators.SaveDynamicWebControlRuleLegacyRequestValidator>();

        // D-01.147 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveUserDynamicWebControlRuleLegacyRequest>, Vortex.Application.Validators.SaveUserDynamicWebControlRuleLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCompanyDownloadFileNamePolicyLegacyRequest>, Vortex.Application.Validators.SaveCompanyDownloadFileNamePolicyLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmFuelChargeLegacyRequest>, Vortex.Application.Validators.ConfirmFuelChargeLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertWorkshopAppointmentConfirmationLegacyRequest>, Vortex.Application.Validators.UpsertWorkshopAppointmentConfirmationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ProcessWorkshopAppointmentConfirmationsLegacyRequest>, Vortex.Application.Validators.ProcessWorkshopAppointmentConfirmationsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertMixturePreparationLegacyRequest>, Vortex.Application.Validators.UpsertMixturePreparationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.FinalizeMixturePreparationLegacyRequest>, Vortex.Application.Validators.FinalizeMixturePreparationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSupplierPaymentConfirmationLegacyRequest>, Vortex.Application.Validators.UpsertSupplierPaymentConfirmationLegacyRequestValidator>();

        // D-01.148 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertWarehouseItemReceiptLegacyRequest>, Vortex.Application.Validators.UpsertWarehouseItemReceiptLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmWarehouseItemReceiptsBatchLegacyRequest>, Vortex.Application.Validators.ConfirmWarehouseItemReceiptsBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertWorkshopPartReceiptLegacyRequest>, Vortex.Application.Validators.UpsertWorkshopPartReceiptLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmWorkshopPartReceiptsBatchLegacyRequest>, Vortex.Application.Validators.ConfirmWorkshopPartReceiptsBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertCafeteriaTicketLegacyRequest>, Vortex.Application.Validators.UpsertCafeteriaTicketLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmCafeteriaTicketsBatchLegacyRequest>, Vortex.Application.Validators.ConfirmCafeteriaTicketsBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertInterWarehouseTransferLegacyRequest>, Vortex.Application.Validators.UpsertInterWarehouseTransferLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmInterWarehouseTransferLegacyRequest>, Vortex.Application.Validators.ConfirmInterWarehouseTransferLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSelfConsumptionFuelTransferLegacyRequest>, Vortex.Application.Validators.UpsertSelfConsumptionFuelTransferLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmSelfConsumptionFuelTransferLegacyRequest>, Vortex.Application.Validators.ConfirmSelfConsumptionFuelTransferLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertElectronicAccountingTrialBalanceLineLegacyRequest>, Vortex.Application.Validators.UpsertElectronicAccountingTrialBalanceLineLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateElectronicAccountingTrialBalanceFileLegacyRequest>, Vortex.Application.Validators.GenerateElectronicAccountingTrialBalanceFileLegacyRequestValidator>();

        // D-01.149 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertElectronicAccountingFiscalPeriodLegacyRequest>, Vortex.Application.Validators.UpsertElectronicAccountingFiscalPeriodLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertElectronicAccountingChartAccountLegacyRequest>, Vortex.Application.Validators.UpsertElectronicAccountingChartAccountLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateElectronicAccountingChartXmlLegacyRequest>, Vortex.Application.Validators.GenerateElectronicAccountingChartXmlLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateAndSaveTrialBalanceXmlLegacyRequest>, Vortex.Application.Validators.GenerateAndSaveTrialBalanceXmlLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertElectronicAccountingPolicyHeaderLegacyRequest>, Vortex.Application.Validators.UpsertElectronicAccountingPolicyHeaderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddElectronicAccountingPolicyEntryLegacyRequest>, Vortex.Application.Validators.AddElectronicAccountingPolicyEntryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateElectronicAccountingPolicyXmlLegacyRequest>, Vortex.Application.Validators.GenerateElectronicAccountingPolicyXmlLegacyRequestValidator>();

        // D-01.150 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertBatchCxpQueueItemLegacyRequest>, Vortex.Application.Validators.UpsertBatchCxpQueueItemLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ProcessBatchCxpAccountingLegacyRequest>, Vortex.Application.Validators.ProcessBatchCxpAccountingLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCrmContactDirectoryLegacyRequest>, Vortex.Application.Validators.SaveCrmContactDirectoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateCrmContactTaskOrNoteLegacyRequest>, Vortex.Application.Validators.CreateCrmContactTaskOrNoteLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CloseCrmContactTaskLegacyRequest>, Vortex.Application.Validators.CloseCrmContactTaskLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertVendorInvoiceReceiptVoucherLegacyRequest>, Vortex.Application.Validators.UpsertVendorInvoiceReceiptVoucherLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterYardGateCheckInLegacyRequest>, Vortex.Application.Validators.RegisterYardGateCheckInLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterYardGateCheckOutLegacyRequest>, Vortex.Application.Validators.RegisterYardGateCheckOutLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddAgreementRouteSegmentLegacyRequest>, Vortex.Application.Validators.AddAgreementRouteSegmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReorderAgreementRouteSegmentLegacyRequest>, Vortex.Application.Validators.ReorderAgreementRouteSegmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertAllyCarrierAgreementLegacyRequest>, Vortex.Application.Validators.UpsertAllyCarrierAgreementLegacyRequestValidator>();

        // D-01.151 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCommercialSalesAgreementBrowseLegacyRequest>, Vortex.Application.Validators.SaveCommercialSalesAgreementBrowseLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteCommercialSalesAgreementBrowseLegacyRequest>, Vortex.Application.Validators.DeleteCommercialSalesAgreementBrowseLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertVehicleRouteTariffConfigLegacyRequest>, Vortex.Application.Validators.UpsertVehicleRouteTariffConfigLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BulkUpdateVehicleRouteTariffLegacyRequest>, Vortex.Application.Validators.BulkUpdateVehicleRouteTariffLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveFreightCostQuotationLegacyRequest>, Vortex.Application.Validators.SaveFreightCostQuotationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddFreightCostQuotationSegmentLegacyRequest>, Vortex.Application.Validators.AddFreightCostQuotationSegmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCrmSalesQuotationLegacyRequest>, Vortex.Application.Validators.SaveCrmSalesQuotationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddCrmSalesQuotationLineLegacyRequest>, Vortex.Application.Validators.AddCrmSalesQuotationLineLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertWarehouseCriticalStockItemLegacyRequest>, Vortex.Application.Validators.UpsertWarehouseCriticalStockItemLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertVendorPortalAccountLegacyRequest>, Vortex.Application.Validators.UpsertVendorPortalAccountLegacyRequestValidator>();

        // D-01.152 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSatellitePatrimonialCustodyLegacyRequest>, Vortex.Application.Validators.UpsertSatellitePatrimonialCustodyLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterVehicleTransitDamageLegacyRequest>, Vortex.Application.Validators.RegisterVehicleTransitDamageLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateVehicleDamageCommentLegacyRequest>, Vortex.Application.Validators.UpdateVehicleDamageCommentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCrmExecutiveDashboardGoalLegacyRequest>, Vortex.Application.Validators.SaveCrmExecutiveDashboardGoalLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateTreasuryDirectDepositLegacyRequest>, Vortex.Application.Validators.CreateTreasuryDirectDepositLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ExecuteTreasuryDirectDepositPaymentLegacyRequest>, Vortex.Application.Validators.ExecuteTreasuryDirectDepositPaymentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterDirectDepositBankReferenceLegacyRequest>, Vortex.Application.Validators.RegisterDirectDepositBankReferenceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.QueueApiFileDownloadLegacyRequest>, Vortex.Application.Validators.QueueApiFileDownloadLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SubmitSatBulkDownloadLegacyRequest>, Vortex.Application.Validators.SubmitSatBulkDownloadLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CompleteSatBulkDownloadLegacyRequest>, Vortex.Application.Validators.CompleteSatBulkDownloadLegacyRequestValidator>();

        // D-01.153 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTripAssignmentDetailLegacyRequest>, Vortex.Application.Validators.UpsertTripAssignmentDetailLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertContainerSizeCatalogLegacyRequest>, Vortex.Application.Validators.UpsertContainerSizeCatalogLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertAuxiliaryAccountingLedgerEntryLegacyRequest>, Vortex.Application.Validators.UpsertAuxiliaryAccountingLedgerEntryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CalculateSavingsFundAmortizationLegacyRequest>, Vortex.Application.Validators.CalculateSavingsFundAmortizationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertVoucherOriginDrilldownLegacyRequest>, Vortex.Application.Validators.UpsertVoucherOriginDrilldownLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertPettyCashReplenishmentMovementLegacyRequest>, Vortex.Application.Validators.UpsertPettyCashReplenishmentMovementLegacyRequestValidator>();

        // D-01.154 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTripRouteDetailLegacyRequest>, Vortex.Application.Validators.UpsertTripRouteDetailLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertClientDepositReturnLegacyRequest>, Vortex.Application.Validators.UpsertClientDepositReturnLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelClientDepositReturnsLegacyRequest>, Vortex.Application.Validators.CancelClientDepositReturnsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SubmitWarehouseSupplierReturnLegacyRequest>, Vortex.Application.Validators.SubmitWarehouseSupplierReturnLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertEmployeeUniformTerminationReturnLegacyRequest>, Vortex.Application.Validators.UpsertEmployeeUniformTerminationReturnLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertPneumaticAirLeakDiagnosticLegacyRequest>, Vortex.Application.Validators.UpsertPneumaticAirLeakDiagnosticLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertInsuranceAdjusterDictamenLegacyRequest>, Vortex.Application.Validators.UpsertInsuranceAdjusterDictamenLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertWarehouseEntryPendingReturnLegacyRequest>, Vortex.Application.Validators.UpsertWarehouseEntryPendingReturnLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertUvaVerificationDictamenLegacyRequest>, Vortex.Application.Validators.UpsertUvaVerificationDictamenLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterYardFuelDispenserAuditLegacyRequest>, Vortex.Application.Validators.RegisterYardFuelDispenserAuditLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignCarrierToDispersionOrdersLegacyRequest>, Vortex.Application.Validators.AssignCarrierToDispersionOrdersLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTripDispersionOrderLegacyRequest>, Vortex.Application.Validators.UpsertTripDispersionOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertFleetUnitMonitoringLegacyRequest>, Vortex.Application.Validators.UpsertFleetUnitMonitoringLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateUnitAvailabilityZonesBatchLegacyRequest>, Vortex.Application.Validators.UpdateUnitAvailabilityZonesBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateUnitAvailabilityCommentsBatchLegacyRequest>, Vortex.Application.Validators.UpdateUnitAvailabilityCommentsBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterUnitAvailabilityFollowUpLegacyRequest>, Vortex.Application.Validators.RegisterUnitAvailabilityFollowUpLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveUnitAvailabilityFollowUpWindowConfigLegacyRequest>, Vortex.Application.Validators.SaveUnitAvailabilityFollowUpWindowConfigLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertOwnerPayDispatchOrderLegacyRequest>, Vortex.Application.Validators.UpsertOwnerPayDispatchOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ExecuteOwnerPayTripDispatchLegacyRequest>, Vortex.Application.Validators.ExecuteOwnerPayTripDispatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ClearOwnerDispatchComponentLegacyRequest>, Vortex.Application.Validators.ClearOwnerDispatchComponentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTripAttachmentDossierLegacyRequest>, Vortex.Application.Validators.UpsertTripAttachmentDossierLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTripDispatchDocumentPacketLegacyRequest>, Vortex.Application.Validators.UpsertTripDispatchDocumentPacketLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ApproveDispatchDocumentPacketLegacyRequest>, Vortex.Application.Validators.ApproveDispatchDocumentPacketLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertOperatorUniformEndowmentLegacyRequest>, Vortex.Application.Validators.UpsertOperatorUniformEndowmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordEcmHistoryPositionLegacyRequest>, Vortex.Application.Validators.RecordEcmHistoryPositionLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertExternalEdiOrderLegacyRequest>, Vortex.Application.Validators.UpsertExternalEdiOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeExternalEdiOrderLegacyRequest>, Vortex.Application.Validators.AuthorizeExternalEdiOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RejectExternalEdiOrderLegacyRequest>, Vortex.Application.Validators.RejectExternalEdiOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordPettyCashStatementMovementLegacyRequest>, Vortex.Application.Validators.RecordPettyCashStatementMovementLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCrmExecutiveLegacyRequest>, Vortex.Application.Validators.SaveCrmExecutiveLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignCompanyToCrmExecutiveLegacyRequest>, Vortex.Application.Validators.AssignCompanyToCrmExecutiveLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordUnlinkedAuditedExpenseLegacyRequest>, Vortex.Application.Validators.RecordUnlinkedAuditedExpenseLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertPendingOrderForMassDeleteLegacyRequest>, Vortex.Application.Validators.UpsertPendingOrderForMassDeleteLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.MassDeletePendingOrdersLegacyRequest>, Vortex.Application.Validators.MassDeletePendingOrdersLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertCompanyFiscalProfileLegacyRequest>, Vortex.Application.Validators.UpsertCompanyFiscalProfileLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCrmCompanyDirectoryLegacyRequest>, Vortex.Application.Validators.SaveCrmCompanyDirectoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertWarehousePurchaseEntryLegacyRequest>, Vortex.Application.Validators.UpsertWarehousePurchaseEntryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSettlementReceiptEmailLegacyRequest>, Vortex.Application.Validators.UpsertSettlementReceiptEmailLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendSettlementReceiptsEmailLegacyRequest>, Vortex.Application.Validators.SendSettlementReceiptsEmailLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertPermitCarrierEquipmentLegacyRequest>, Vortex.Application.Validators.UpsertPermitCarrierEquipmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertCostCenterSpecificationLegacyRequest>, Vortex.Application.Validators.UpsertCostCenterSpecificationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertIncomeStatementLineLegacyRequest>, Vortex.Application.Validators.UpsertIncomeStatementLineLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertVendorComplianceDocumentLegacyRequest>, Vortex.Application.Validators.UpsertVendorComplianceDocumentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.VerifyVendorComplianceDocumentLegacyRequest>, Vortex.Application.Validators.VerifyVendorComplianceDocumentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertPendingVinBillingItemLegacyRequest>, Vortex.Application.Validators.UpsertPendingVinBillingItemLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GeneratePreInvoiceFromPendingVinsLegacyRequest>, Vortex.Application.Validators.GeneratePreInvoiceFromPendingVinsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecalculatePendingVinTariffsLegacyRequest>, Vortex.Application.Validators.RecalculatePendingVinTariffsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertPendingStampPreInvoiceLegacyRequest>, Vortex.Application.Validators.UpsertPendingStampPreInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AttachSupportToPendingStampPreInvoiceLegacyRequest>, Vortex.Application.Validators.AttachSupportToPendingStampPreInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSettlementCfdiReportItemLegacyRequest>, Vortex.Application.Validators.UpsertSettlementCfdiReportItemLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.StampSettlementCfdiLegacyRequest>, Vortex.Application.Validators.StampSettlementCfdiLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelSettlementCfdiLegacyRequest>, Vortex.Application.Validators.CancelSettlementCfdiLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertWeeklyCashFlowForecastLegacyRequest>, Vortex.Application.Validators.UpsertWeeklyCashFlowForecastLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertExtraordinaryExpenseApprovalLegacyRequest>, Vortex.Application.Validators.UpsertExtraordinaryExpenseApprovalLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeExtraordinaryExpensesBatchLegacyRequest>, Vortex.Application.Validators.AuthorizeExtraordinaryExpensesBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertWarehouseRecoveryEntryLegacyRequest>, Vortex.Application.Validators.UpsertWarehouseRecoveryEntryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertExtraordinaryExpenseForReceiptLegacyRequest>, Vortex.Application.Validators.UpsertExtraordinaryExpenseForReceiptLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateExtraordinaryExpenseReceiptLegacyRequest>, Vortex.Application.Validators.GenerateExtraordinaryExpenseReceiptLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveDynamicReportChartConfigLegacyRequest>, Vortex.Application.Validators.SaveDynamicReportChartConfigLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertExecutiveKpiChartSeriesLegacyRequest>, Vortex.Application.Validators.UpsertExecutiveKpiChartSeriesLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignKpiChartsToUserLegacyRequest>, Vortex.Application.Validators.AssignKpiChartsToUserLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnassignKpiChartsFromUserLegacyRequest>, Vortex.Application.Validators.UnassignKpiChartsFromUserLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveKpiChartGroupPermissionLegacyRequest>, Vortex.Application.Validators.SaveKpiChartGroupPermissionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertAssignedToolLoanLegacyRequest>, Vortex.Application.Validators.UpsertAssignedToolLoanLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReturnAssignedToolLegacyRequest>, Vortex.Application.Validators.ReturnAssignedToolLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTripLogTrackingHistoryLegacyRequest>, Vortex.Application.Validators.UpsertTripLogTrackingHistoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertYardMovementHistoryLegacyRequest>, Vortex.Application.Validators.UpsertYardMovementHistoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordGpsUnitPositionLegacyRequest>, Vortex.Application.Validators.RecordGpsUnitPositionLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertUnitTraceabilityMovementLegacyRequest>, Vortex.Application.Validators.UpsertUnitTraceabilityMovementLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertUnitAccessoryHistoryLegacyRequest>, Vortex.Application.Validators.UpsertUnitAccessoryHistoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTravelExpenseReceiptHistoryLegacyRequest>, Vortex.Application.Validators.UpsertTravelExpenseReceiptHistoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertWarehouseStockEntryHistoryLegacyRequest>, Vortex.Application.Validators.UpsertWarehouseStockEntryHistoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTrailerSuspensionHistoryLegacyRequest>, Vortex.Application.Validators.UpsertTrailerSuspensionHistoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertHomeOfficeRequestLegacyRequest>, Vortex.Application.Validators.UpsertHomeOfficeRequestLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ProcessHomeOfficeAuthorizationLegacyRequest>, Vortex.Application.Validators.ProcessHomeOfficeAuthorizationLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertOvertimeAuthorizationLegacyRequest>, Vortex.Application.Validators.UpsertOvertimeAuthorizationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ProcessOvertimeAuthorizationLegacyRequest>, Vortex.Application.Validators.ProcessOvertimeAuthorizationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertInsuranceIndemnityRecoveryLegacyRequest>, Vortex.Application.Validators.UpsertInsuranceIndemnityRecoveryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTravelExpenseInformativeReportLegacyRequest>, Vortex.Application.Validators.UpsertTravelExpenseInformativeReportLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertCtpatSecurityInspectionLegacyRequest>, Vortex.Application.Validators.UpsertCtpatSecurityInspectionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertNom068PhysicalMechanicalInspectionLegacyRequest>, Vortex.Application.Validators.UpsertNom068PhysicalMechanicalInspectionLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTrailerAirBrakeInspectionLegacyRequest>, Vortex.Application.Validators.UpsertTrailerAirBrakeInspectionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertChecklistInspectionSummaryLegacyRequest>, Vortex.Application.Validators.UpsertChecklistInspectionSummaryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertPreTripInspectionFollowUpLegacyRequest>, Vortex.Application.Validators.UpsertPreTripInspectionFollowUpLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertReeferThermographInventoryLegacyRequest>, Vortex.Application.Validators.UpsertReeferThermographInventoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertYardUniformInventoryLegacyRequest>, Vortex.Application.Validators.UpsertYardUniformInventoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordWarehouseProductKardexLegacyRequest>, Vortex.Application.Validators.RecordWarehouseProductKardexLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertInvoiceStartDateReleaseLegacyRequest>, Vortex.Application.Validators.UpsertInvoiceStartDateReleaseLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertGeneralLedgerMayorEntryLegacyRequest>, Vortex.Application.Validators.UpsertGeneralLedgerMayorEntryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertCarrierRigVinLegacyRequest>, Vortex.Application.Validators.UpsertCarrierRigVinLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertDriverTripSettlementControlLegacyRequest>, Vortex.Application.Validators.UpsertDriverTripSettlementControlLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertPriorSettlementBalanceLegacyRequest>, Vortex.Application.Validators.UpsertPriorSettlementBalanceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSettlementFuelBonusAuditLegacyRequest>, Vortex.Application.Validators.UpsertSettlementFuelBonusAuditLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveTeamDriverSettlementCalculationLegacyRequest>, Vortex.Application.Validators.SaveTeamDriverSettlementCalculationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSettlementDeductionDetailLegacyRequest>, Vortex.Application.Validators.UpsertSettlementDeductionDetailLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTripSettlementMarginBiLegacyRequest>, Vortex.Application.Validators.UpsertTripSettlementMarginBiLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertOperatorSettlementSummaryLegacyRequest>, Vortex.Application.Validators.UpsertOperatorSettlementSummaryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSettlementPayrollSatReceiptLegacyRequest>, Vortex.Application.Validators.UpsertSettlementPayrollSatReceiptLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertOperatorSettlementRouteLegLegacyRequest>, Vortex.Application.Validators.UpsertOperatorSettlementRouteLegLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSystemModuleCatalogLegacyRequest>, Vortex.Application.Validators.UpsertSystemModuleCatalogLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSatArt69BBlacklistEntryLegacyRequest>, Vortex.Application.Validators.UpsertSatArt69BBlacklistEntryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTireTreadInventoryLegacyRequest>, Vortex.Application.Validators.UpsertTireTreadInventoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertBiometricAttendancePunchLegacyRequest>, Vortex.Application.Validators.UpsertBiometricAttendancePunchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordSystemPageAccessAuditLegacyRequest>, Vortex.Application.Validators.RecordSystemPageAccessAuditLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertTrailerMaintenanceOrderBrowserRequest>, Vortex.Application.Validators.UpsertTrailerMaintenanceOrderBrowserRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertDealerNetworkGeoMapLegacyRequest>, Vortex.Application.Validators.UpsertDealerNetworkGeoMapLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertLocalityGeoMapLegacyRequest>, Vortex.Application.Validators.UpsertLocalityGeoMapLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddPreBitacoraRouteSegmentLegacyRequest>, Vortex.Application.Validators.AddPreBitacoraRouteSegmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePreBitacoraFerryTicketLegacyRequest>, Vortex.Application.Validators.SavePreBitacoraFerryTicketLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertSatDownloadedVoucherMetadataLegacyRequest>, Vortex.Application.Validators.UpsertSatDownloadedVoucherMetadataLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveExecutiveKpiMetricTargetLegacyRequest>, Vortex.Application.Validators.SaveExecutiveKpiMetricTargetLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.ReassignImportedInvoiceClientLegacyRequest>, Vortex.Application.Validators.ReassignImportedInvoiceClientLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertLogisticsTripTrackingLegacyRequest>, Vortex.Application.Validators.UpsertLogisticsTripTrackingLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReopenLogisticsTripLegacyRequest>, Vortex.Application.Validators.ReopenLogisticsTripLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdatePermisionarioEquipmentLegacyRequest>, Vortex.Application.Validators.UpdatePermisionarioEquipmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveAssignmentOrderContainerEditLegacyRequest>, Vortex.Application.Validators.SaveAssignmentOrderContainerEditLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveAssignmentRouteDeviationLegacyRequest>, Vortex.Application.Validators.SaveAssignmentRouteDeviationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordColdChainTemperatureLegacyRequest>, Vortex.Application.Validators.RecordColdChainTemperatureLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordCfdiStampingAttemptLegacyRequest>, Vortex.Application.Validators.RecordCfdiStampingAttemptLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePendingDeliverySupportDocLegacyRequest>, Vortex.Application.Validators.SavePendingDeliverySupportDocLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveFleetWarrantyClaimLegacyRequest>, Vortex.Application.Validators.SaveFleetWarrantyClaimLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePurchaseOrderMonitorLegacyRequest>, Vortex.Application.Validators.SavePurchaseOrderMonitorLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveYardServiceMonitorLegacyRequest>, Vortex.Application.Validators.SaveYardServiceMonitorLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveVendorInvoiceStatusMonitorLegacyRequest>, Vortex.Application.Validators.SaveVendorInvoiceStatusMonitorLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePettyCashMovementAuthLegacyRequest>, Vortex.Application.Validators.SavePettyCashMovementAuthLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchPettyCashDecisionLegacyRequest>, Vortex.Application.Validators.BatchPettyCashDecisionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePettyCashVoucherClearanceLegacyRequest>, Vortex.Application.Validators.SavePettyCashVoucherClearanceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ExecutePettyCashClearanceActionLegacyRequest>, Vortex.Application.Validators.ExecutePettyCashClearanceActionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePettyCashDeliveryConfirmationLegacyRequest>, Vortex.Application.Validators.SavePettyCashDeliveryConfirmationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePettyCashReplenishmentHistoryLegacyRequest>, Vortex.Application.Validators.SavePettyCashReplenishmentHistoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePettyCashReplenishmentQueueLegacyRequest>, Vortex.Application.Validators.SavePettyCashReplenishmentQueueLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GeneratePettyCashReplenishmentBatchLegacyRequest>, Vortex.Application.Validators.GeneratePettyCashReplenishmentBatchLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePettyCashReplenishmentRequestLegacyRequest>, Vortex.Application.Validators.SavePettyCashReplenishmentRequestLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SubmitPettyCashReplenishmentRequestsLegacyRequest>, Vortex.Application.Validators.SubmitPettyCashReplenishmentRequestsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePettyCashReplenishmentReleaseLegacyRequest>, Vortex.Application.Validators.SavePettyCashReplenishmentReleaseLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveBankLedgerMovementLegacyRequest>, Vortex.Application.Validators.SaveBankLedgerMovementLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AttachBankStatementPdfLegacyRequest>, Vortex.Application.Validators.AttachBankStatementPdfLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveInternalYardHostlerMovementLegacyRequest>, Vortex.Application.Validators.SaveInternalYardHostlerMovementLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveInternationalTransferLegLegacyRequest>, Vortex.Application.Validators.SaveInternationalTransferLegLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveWorkshopMasterBitacoraRecordLegacyRequest>, Vortex.Application.Validators.SaveWorkshopMasterBitacoraRecordLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveOpenMaintenanceOrderMonitorLegacyRequest>, Vortex.Application.Validators.SaveOpenMaintenanceOrderMonitorLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveVinTripConsolidationMonitorLegacyRequest>, Vortex.Application.Validators.SaveVinTripConsolidationMonitorLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateClientVendorNettingHeaderLegacyRequest>, Vortex.Application.Validators.CreateClientVendorNettingHeaderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddClientVendorNettingLineLegacyRequest>, Vortex.Application.Validators.AddClientVendorNettingLineLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CalculatePayrollSalarySimulationLegacyRequest>, Vortex.Application.Validators.CalculatePayrollSalarySimulationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollReceiptCostCenterLegacyRequest>, Vortex.Application.Validators.SavePayrollReceiptCostCenterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchAssignReceiptCostCenterLegacyRequest>, Vortex.Application.Validators.BatchAssignReceiptCostCenterLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollSeveranceRayaLineLegacyRequest>, Vortex.Application.Validators.SavePayrollSeveranceRayaLineLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollSeveranceEmployerObligationLegacyRequest>, Vortex.Application.Validators.SavePayrollSeveranceEmployerObligationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollSeveranceConceptByDeptPeriodLegacyRequest>, Vortex.Application.Validators.SavePayrollSeveranceConceptByDeptPeriodLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollSeveranceConceptByDateLegacyRequest>, Vortex.Application.Validators.SavePayrollSeveranceConceptByDateLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollRegularListaRayaLineLegacyRequest>, Vortex.Application.Validators.SavePayrollRegularListaRayaLineLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollProvisionReportLineLegacyRequest>, Vortex.Application.Validators.SavePayrollProvisionReportLineLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollAnnualProvisionReportLegacyRequest>, Vortex.Application.Validators.SavePayrollAnnualProvisionReportLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollOrdinaryStampRecordLegacyRequest>, Vortex.Application.Validators.SavePayrollOrdinaryStampRecordLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollAguinaldoStampRecordLegacyRequest>, Vortex.Application.Validators.SavePayrollAguinaldoStampRecordLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollDepartmentConceptLegacyRequest>, Vortex.Application.Validators.SavePayrollDepartmentConceptLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollWorkerDeptConceptLegacyRequest>, Vortex.Application.Validators.SavePayrollWorkerDeptConceptLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollVariabilityImssLegacyRequest>, Vortex.Application.Validators.SavePayrollVariabilityImssLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ApplyPayrollVariabilityBatchLegacyRequest>, Vortex.Application.Validators.ApplyPayrollVariabilityBatchLegacyRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePendingTaskNotificationLegacyRequest>, Vortex.Application.Validators.SavePendingTaskNotificationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveMyScaniaUnitQueueLegacyRequest>, Vortex.Application.Validators.SaveMyScaniaUnitQueueLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePurchaseOrderStaggeredApprovalLegacyRequest>, Vortex.Application.Validators.SavePurchaseOrderStaggeredApprovalLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePurchaseOrderPartidaMonitorLegacyRequest>, Vortex.Application.Validators.SavePurchaseOrderPartidaMonitorLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveVendorPurchaseOrderBrowseLegacyRequest>, Vortex.Application.Validators.SaveVendorPurchaseOrderBrowseLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveBillableMaintenanceOrderLegacyRequest>, Vortex.Application.Validators.SaveBillableMaintenanceOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateMaintenanceOrderQuotedHoursLegacyRequest>, Vortex.Application.Validators.UpdateMaintenanceOrderQuotedHoursLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveMassPaymentCandidateInvoiceLegacyRequest>, Vortex.Application.Validators.SaveMassPaymentCandidateInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveDirectDepositPendingPolicyLegacyRequest>, Vortex.Application.Validators.SaveDirectDepositPendingPolicyLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveMonitoringPanelIndicatorLegacyRequest>, Vortex.Application.Validators.SaveMonitoringPanelIndicatorLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveMonitoringPanelV3IndicatorLegacyRequest>, Vortex.Application.Validators.SaveMonitoringPanelV3IndicatorLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveAccountingParameterConfigLegacyRequest>, Vortex.Application.Validators.SaveAccountingParameterConfigLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveVolumetricControlHeaderLegacyRequest>, Vortex.Application.Validators.SaveVolumetricControlHeaderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddVolumetricControlSatProductLegacyRequest>, Vortex.Application.Validators.AddVolumetricControlSatProductLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCxpInvoiceInstallmentLegacyRequest>, Vortex.Application.Validators.SaveCxpInvoiceInstallmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePurchaseOrderLineReportLegacyRequest>, Vortex.Application.Validators.SavePurchaseOrderLineReportLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveRequisitionLineReportLegacyRequest>, Vortex.Application.Validators.SaveRequisitionLineReportLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePendingBillingOrderLegacyRequest>, Vortex.Application.Validators.SavePendingBillingOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePendingBillingOrderOtherChargeLegacyRequest>, Vortex.Application.Validators.SavePendingBillingOrderOtherChargeLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePendingDispatchOrderLegacyRequest>, Vortex.Application.Validators.SavePendingDispatchOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveDispatchComplianceOrderLegacyRequest>, Vortex.Application.Validators.SaveDispatchComplianceOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCarrierPermitDispatchLegacyRequest>, Vortex.Application.Validators.SaveCarrierPermitDispatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveConsolidatedOrderInvoiceDraftLegacyRequest>, Vortex.Application.Validators.SaveConsolidatedOrderInvoiceDraftLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddConsolidatedInvoiceConceptLegacyRequest>, Vortex.Application.Validators.AddConsolidatedInvoiceConceptLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddConsolidatedInvoiceLocalTaxLegacyRequest>, Vortex.Application.Validators.AddConsolidatedInvoiceLocalTaxLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePendingBillingB1OrderLegacyRequest>, Vortex.Application.Validators.SavePendingBillingB1OrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateSecurityGroupDirectoryLegacyRequest>, Vortex.Application.Validators.CreateSecurityGroupDirectoryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveDeletedUnitVinLegacyRequest>, Vortex.Application.Validators.SaveDeletedUnitVinLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveLoadPlanCalendarEntryLegacyRequest>, Vortex.Application.Validators.SaveLoadPlanCalendarEntryLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveAvlAssetLastPositionLegacyRequest>, Vortex.Application.Validators.SaveAvlAssetLastPositionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveAvlAssetPositionExtendedLegacyRequest>, Vortex.Application.Validators.SaveAvlAssetPositionExtendedLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveFleetGpsTelemetryPingLegacyRequest>, Vortex.Application.Validators.SaveFleetGpsTelemetryPingLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePricingQuoteRouteAuthorizationLegacyRequest>, Vortex.Application.Validators.SavePricingQuoteRouteAuthorizationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendPricingQuoteRouteEmailLegacyRequest>, Vortex.Application.Validators.SendPricingQuoteRouteEmailLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePricingSystemParameterValueLegacyRequest>, Vortex.Application.Validators.SavePricingSystemParameterValueLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePricingTariffPerKmLegacyRequest>, Vortex.Application.Validators.SavePricingTariffPerKmLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ProcessVendorInvoicesBatchLegacyRequest>, Vortex.Application.Validators.ProcessVendorInvoicesBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ExecutePaymentScheduleBatchLegacyRequest>, Vortex.Application.Validators.ExecutePaymentScheduleBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordPtuStampErrorLegacyRequest>, Vortex.Application.Validators.RecordPtuStampErrorLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchPtuReceiptActionLegacyRequest>, Vortex.Application.Validators.BatchPtuReceiptActionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddInvoiceAssociatedPartLegacyRequest>, Vortex.Application.Validators.AddInvoiceAssociatedPartLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ExecutePolicyRegenerationLegacyRequest>, Vortex.Application.Validators.ExecutePolicyRegenerationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmVinNoDamageLegacyRequest>, Vortex.Application.Validators.ConfirmVinNoDamageLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RelateOrderOwnerLegacyRequest>, Vortex.Application.Validators.RelateOrderOwnerLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchAssignFuelLoadsBitacoraLegacyRequest>, Vortex.Application.Validators.BatchAssignFuelLoadsBitacoraLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchMatchInboundReceiptsLegacyRequest>, Vortex.Application.Validators.BatchMatchInboundReceiptsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchLinkCarrierTripsInvoiceLegacyRequest>, Vortex.Application.Validators.BatchLinkCarrierTripsInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchLinkCustomerOrdersTripLegacyRequest>, Vortex.Application.Validators.BatchLinkCustomerOrdersTripLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchTripIdsLegacyRequest>, Vortex.Application.Validators.BatchTripIdsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveTripLiberationCheckLegacyRequest>, Vortex.Application.Validators.SaveTripLiberationCheckLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchMarkHyundaiEdiReportedLegacyRequest>, Vortex.Application.Validators.BatchMarkHyundaiEdiReportedLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateEconomicSupportDirectDepositsLegacyRequest>, Vortex.Application.Validators.GenerateEconomicSupportDirectDepositsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchAuthorizeVendorAdvancesLegacyRequest>, Vortex.Application.Validators.BatchAuthorizeVendorAdvancesLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordTripLogRealTimestampLegacyRequest>, Vortex.Application.Validators.RecordTripLogRealTimestampLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveOperatorAnnualTaxCalculationsLegacyRequest>, Vortex.Application.Validators.SaveOperatorAnnualTaxCalculationsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelPayableInvoiceLegacyRequest>, Vortex.Application.Validators.CancelPayableInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateCartaPorteForOrderLegacyRequest>, Vortex.Application.Validators.GenerateCartaPorteForOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateCommissionPayableLegacyRequest>, Vortex.Application.Validators.GenerateCommissionPayableLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ChangeDispatchShipmentDateLegacyRequest>, Vortex.Application.Validators.ChangeDispatchShipmentDateLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateUnitDepreciationPolicyLegacyRequest>, Vortex.Application.Validators.GenerateUnitDepreciationPolicyLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateReorderRequisitionLegacyRequest>, Vortex.Application.Validators.GenerateReorderRequisitionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SubmitLoanProductReturnQuantitiesLegacyRequest>, Vortex.Application.Validators.SubmitLoanProductReturnQuantitiesLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BulkReturnAllLoanProductsLegacyRequest>, Vortex.Application.Validators.BulkReturnAllLoanProductsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateContraReceiptFromStatementLegacyRequest>, Vortex.Application.Validators.CreateContraReceiptFromStatementLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RefreshCanceledInvoiceSatStatusLegacyRequest>, Vortex.Application.Validators.RefreshCanceledInvoiceSatStatusLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendInvoiceCancellationLegacyRequest>, Vortex.Application.Validators.SendInvoiceCancellationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateBillingInvoiceControlMetadataLegacyRequest>, Vortex.Application.Validators.UpdateBillingInvoiceControlMetadataLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateBatchContraReceiptFromBillingLegacyRequest>, Vortex.Application.Validators.GenerateBatchContraReceiptFromBillingLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateMasterInvoiceAdditionalDataLegacyRequest>, Vortex.Application.Validators.UpdateMasterInvoiceAdditionalDataLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DecideVendorSubmittedCxpInvoiceLegacyRequest>, Vortex.Application.Validators.DecideVendorSubmittedCxpInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ScheduleCxpPaymentWithAdvanceLegacyRequest>, Vortex.Application.Validators.ScheduleCxpPaymentWithAdvanceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GenerateCxpContraReceiptLegacyRequest>, Vortex.Application.Validators.GenerateCxpContraReceiptLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddCxpInvoiceCommentLegacyRequest>, Vortex.Application.Validators.AddCxpInvoiceCommentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelClientPaymentRepLegacyRequest>, Vortex.Application.Validators.CancelClientPaymentRepLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleVendorInvoiceApplicableLegacyRequest>, Vortex.Application.Validators.ToggleVendorInvoiceApplicableLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.StampOrCancelExtraordinaryReceiptLegacyRequest>, Vortex.Application.Validators.StampOrCancelExtraordinaryReceiptLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchPrintPoliciesLegacyRequest>, Vortex.Application.Validators.BatchPrintPoliciesLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchSettlementOperationLegacyRequest>, Vortex.Application.Validators.BatchSettlementOperationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchStampPositiveNegativeLegacyRequest>, Vortex.Application.Validators.BatchStampPositiveNegativeLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ModifyOrderBillingAmountLegacyRequest>, Vortex.Application.Validators.ModifyOrderBillingAmountLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveOrderDelayObservationLegacyRequest>, Vortex.Application.Validators.SaveOrderDelayObservationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecoverCancelledDebitNotePolicyLegacyRequest>, Vortex.Application.Validators.RecoverCancelledDebitNotePolicyLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchClientPaymentRepActionLegacyRequest>, Vortex.Application.Validators.BatchClientPaymentRepActionLegacyRequestValidator>();

        return services;
    }
}
