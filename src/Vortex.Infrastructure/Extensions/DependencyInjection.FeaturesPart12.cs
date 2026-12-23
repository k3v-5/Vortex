using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Infrastructure;

public static class DependencyInjectionFeaturesPart12
{
    public static IServiceCollection AddFeatureServicesPart12(this IServiceCollection services)
    {
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkOrderToInvoiceWave02Request>, Vortex.Application.Validators.LinkOrderToInvoiceWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReleaseOrderCartaPorteWave02Request>, Vortex.Application.Validators.ReleaseOrderCartaPorteWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateOrderInvoicedAmountWave02Request>, Vortex.Application.Validators.UpdateOrderInvoicedAmountWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.SubcontractorCarriers.Dtos.RelateOrderCarrierWave02Request>, Vortex.Application.Validators.RelateOrderCarrierWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.GeneralLedger.Dtos.ExportDiotBatchLayoutWave02Request>, Vortex.Application.Validators.ExportDiotBatchLayoutWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.Payroll.Dtos.StampPayrollReceiptsWave02Request>, Vortex.Application.Validators.StampPayrollReceiptsWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.IndustrialMachineryWeighing.Dtos.SaveMachineryDayTaskWave02Request>, Vortex.Application.Validators.SaveMachineryDayTaskWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.IndustrialMachineryWeighing.Dtos.MachineryOperationalCloseWave02Request>, Vortex.Application.Validators.MachineryOperationalCloseWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.IndustrialMachineryWeighing.Dtos.ReopenMachineryOrderWave02Request>, Vortex.Application.Validators.ReopenMachineryOrderWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.AutomatedReportsBi.Dtos.ExecuteGenericReportChartWave02Request>, Vortex.Application.Validators.ExecuteGenericReportChartWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.AutomatedReportsBi.Dtos.ExecuteAiReportQueryWave02Request>, Vortex.Application.Validators.ExecuteAiReportQueryWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.StampCartaPorteOrdersWave02Request>, Vortex.Application.Validators.StampCartaPorteOrdersWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BulkDownloadCartaPorteWave02Request>, Vortex.Application.Validators.BulkDownloadCartaPorteWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateCartaPorteCarrierInfoWave02Request>, Vortex.Application.Validators.UpdateCartaPorteCarrierInfoWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelStampedInvoiceWave02Request>, Vortex.Application.Validators.CancelStampedInvoiceWave02RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ExportStampedDocumentsPackageWave02Request>, Vortex.Application.Validators.ExportStampedDocumentsPackageWave02RequestValidator>();

        // Wave 3 Validators
        services.AddScoped<IValidator<Vortex.Application.Features.Payroll.Dtos.ExportWorkersCoverWave03Request>, Vortex.Application.Validators.ExportWorkersCoverWave03RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.Payroll.Dtos.ReturnSeveranceToolWave03Request>, Vortex.Application.Validators.ReturnSeveranceToolWave03RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.FleetMaster.Dtos.ExportUnitsMasterWave03Request>, Vortex.Application.Validators.ExportUnitsMasterWave03RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.FleetMaster.Dtos.UpdateTripControlDeskStatusWave03Request>, Vortex.Application.Validators.UpdateTripControlDeskStatusWave03RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GeneratePoFromRequisitionsWave03Request>, Vortex.Application.Validators.GeneratePoFromRequisitionsWave03RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DecidePartsRequisitionWave03Request>, Vortex.Application.Validators.DecidePartsRequisitionWave03RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddRequisitionItemsToPoWave03Request>, Vortex.Application.Validators.AddRequisitionItemsToPoWave03RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConvertViaticosToAgreementWave03Request>, Vortex.Application.Validators.ConvertViaticosToAgreementWave03RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateTripTrackingLogisticsWave03Request>, Vortex.Application.Validators.UpdateTripTrackingLogisticsWave03RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateTrackingTrailerWave03Request>, Vortex.Application.Validators.UpdateTrackingTrailerWave03RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TransitionTicketWave03Request>, Vortex.Application.Validators.TransitionTicketWave03RequestValidator>();

        // Wave 4 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.SubmitOrderNewChargeAuthWave04Request>, Vortex.Application.Validators.SubmitOrderNewChargeAuthWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UploadLoadPlanWave04Request>, Vortex.Application.Validators.UploadLoadPlanWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddAssignmentRouteSegmentWave04Request>, Vortex.Application.Validators.AddAssignmentRouteSegmentWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateSavingsLoanRequestWave04Request>, Vortex.Application.Validators.CreateSavingsLoanRequestWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UploadExternalCfdiWave04Request>, Vortex.Application.Validators.UploadExternalCfdiWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.StampClassicCartaPorteWave04Request>, Vortex.Application.Validators.StampClassicCartaPorteWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.FulfillRequisitionWave04Request>, Vortex.Application.Validators.FulfillRequisitionWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.FuelDiesel.Dtos.ConfirmSelfConsumptionTransferWave04Request>, Vortex.Application.Validators.ConfirmSelfConsumptionTransferWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.FleetMaster.Dtos.ToggleVinBitacoraLinkWave04Request>, Vortex.Application.Validators.ToggleVinBitacoraLinkWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.FleetMaster.Dtos.UpdatePreBitacoraVinWave04Request>, Vortex.Application.Validators.UpdatePreBitacoraVinWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DecideQuoteExpirationWave04Request>, Vortex.Application.Validators.DecideQuoteExpirationWave04RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.MergeViaticosRequestsWave04Request>, Vortex.Application.Validators.MergeViaticosRequestsWave04RequestValidator>();

        // Wave 7 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleFinancialAccountMappingWave07Request>, Vortex.Application.Validators.ToggleFinancialAccountMappingWave07RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AttachBankDepositComplementWave07Request>, Vortex.Application.Validators.AttachBankDepositComplementWave07RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ApplyInvoicesToDepositWave07Request>, Vortex.Application.Validators.ApplyInvoicesToDepositWave07RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.FleetMaster.Dtos.AttachOrDeleteUnitDocWave07Request>, Vortex.Application.Validators.AttachOrDeleteUnitDocWave07RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Features.FleetMaster.Dtos.AssignOrDismountTireWave07Request>, Vortex.Application.Validators.AssignOrDismountTireWave07RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ManageOrderAttachmentWave07Request>, Vortex.Application.Validators.ManageOrderAttachmentWave07RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignTrailerToOrderWave07Request>, Vortex.Application.Validators.AssignTrailerToOrderWave07RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertVendorExternalInvoiceWave07Request>, Vortex.Application.Validators.UpsertVendorExternalInvoiceWave07RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.EnrollSavingsWorkerWave07Request>, Vortex.Application.Validators.EnrollSavingsWorkerWave07RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddCourseAttendeeWave07Request>, Vortex.Application.Validators.AddCourseAttendeeWave07RequestValidator>();

        // Wave 8 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.TerminateWorkerWave08Request>, Vortex.Application.Validators.TerminateWorkerWave08RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BulkEnrollSavingsWorkersWave08Request>, Vortex.Application.Validators.BulkEnrollSavingsWorkersWave08RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.QuickCreateBillingBeneficiaryWave08Request>, Vortex.Application.Validators.QuickCreateBillingBeneficiaryWave08RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PettyCashTaxesComputeWave08Request>, Vortex.Application.Validators.PettyCashTaxesComputeWave08RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelCreditNoteWave08Request>, Vortex.Application.Validators.CancelCreditNoteWave08RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelCfdiWave08Request>, Vortex.Application.Validators.CancelCfdiWave08RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CaptureWorkOrderTaskDatesWave08Request>, Vortex.Application.Validators.CaptureWorkOrderTaskDatesWave08RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.FinalizeTripRouteWave08Request>, Vortex.Application.Validators.FinalizeTripRouteWave08RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateVinDirectionWave08Request>, Vortex.Application.Validators.UpdateVinDirectionWave08RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.QuickCreateTrailerUnitWave08Request>, Vortex.Application.Validators.QuickCreateTrailerUnitWave08RequestValidator>();

        // Wave 9 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConvertQuoteToAgreementWave09Request>, Vortex.Application.Validators.ConvertQuoteToAgreementWave09RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ManualBankReconciliationWave09Request>, Vortex.Application.Validators.ManualBankReconciliationWave09RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmPettyCashDeliveryWave09Request>, Vortex.Application.Validators.ConfirmPettyCashDeliveryWave09RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmFuelLitersWave09Request>, Vortex.Application.Validators.ConfirmFuelLitersWave09RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmSparePartQuantityWave09Request>, Vortex.Application.Validators.ConfirmSparePartQuantityWave09RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RemoveWarehouseProductStockWave09Request>, Vortex.Application.Validators.RemoveWarehouseProductStockWave09RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DismountUnitTireWave09Request>, Vortex.Application.Validators.DismountUnitTireWave09RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertPnlGlAccountWave09Request>, Vortex.Application.Validators.UpsertPnlGlAccountWave09RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ClientUncollectibleBalanceWave09Request>, Vortex.Application.Validators.ClientUncollectibleBalanceWave09RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.EditTripAdvanceExpenseWave09Request>, Vortex.Application.Validators.EditTripAdvanceExpenseWave09RequestValidator>();

        // Wave 10 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateOrderRequiredEquipmentWave10Request>, Vortex.Application.Validators.UpdateOrderRequiredEquipmentWave10RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdatePermisionarioUnitEcoWave10Request>, Vortex.Application.Validators.UpdatePermisionarioUnitEcoWave10RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateScheduledDeductionWave10Request>, Vortex.Application.Validators.UpdateScheduledDeductionWave10RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.EditBankMovementWave10Request>, Vortex.Application.Validators.EditBankMovementWave10RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateRelatedWarehouseProductWave10Request>, Vortex.Application.Validators.UpdateRelatedWarehouseProductWave10RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignItAccessoriesWave10Request>, Vortex.Application.Validators.AssignItAccessoriesWave10RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ComputeVendorInvoiceTaxesWave10Request>, Vortex.Application.Validators.ComputeVendorInvoiceTaxesWave10RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddInvoicesToCounterReceiptWave10Request>, Vortex.Application.Validators.AddInvoicesToCounterReceiptWave10RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateCounterReceiptReviewDateWave10Request>, Vortex.Application.Validators.UpdateCounterReceiptReviewDateWave10RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ApplyInvoicesToFactoringWave10Request>, Vortex.Application.Validators.ApplyInvoicesToFactoringWave10RequestValidator>();

        // Wave 11 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssociateVendorInvoiceTripWave11Request>, Vortex.Application.Validators.AssociateVendorInvoiceTripWave11RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchGenerateAddendaWave11Request>, Vortex.Application.Validators.BatchGenerateAddendaWave11RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateCourseScheduledDateWave11Request>, Vortex.Application.Validators.UpdateCourseScheduledDateWave11RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddMedicalPrescriptionWave11Request>, Vortex.Application.Validators.AddMedicalPrescriptionWave11RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ManageOrderChargeWave11Request>, Vortex.Application.Validators.ManageOrderChargeWave11RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SelectUsedTireForRetreadWave11Request>, Vortex.Application.Validators.SelectUsedTireForRetreadWave11RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateUnitModemGpsWave11Request>, Vortex.Application.Validators.UpdateUnitModemGpsWave11RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateWorkerContactWave11Request>, Vortex.Application.Validators.UpdateWorkerContactWave11RequestValidator>();

        // Wave 12 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelTripLiquidationWave12Request>, Vortex.Application.Validators.CancelTripLiquidationWave12RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.VendorInvoiceUnlinkReasonWave12Request>, Vortex.Application.Validators.VendorInvoiceUnlinkReasonWave12RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ManagePayrollMultiIncidentsWave12Request>, Vortex.Application.Validators.ManagePayrollMultiIncidentsWave12RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignOperatorToOrderWave12Request>, Vortex.Application.Validators.AssignOperatorToOrderWave12RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignWorkshopBaseStaffWave12Request>, Vortex.Application.Validators.AssignWorkshopBaseStaffWave12RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterWarehouseProductOrSerialWave12Request>, Vortex.Application.Validators.RegisterWarehouseProductOrSerialWave12RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfigurePartnerAgreementUnitsWave12Request>, Vortex.Application.Validators.ConfigurePartnerAgreementUnitsWave12RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TruncateTripRouteWave12Request>, Vortex.Application.Validators.TruncateTripRouteWave12RequestValidator>();

        // Wave 13 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignTrailerOrTeamWave13Request>, Vortex.Application.Validators.AssignTrailerOrTeamWave13RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TripTrackingBitacoraWave13Request>, Vortex.Application.Validators.TripTrackingBitacoraWave13RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RelocateYardVinWave13Request>, Vortex.Application.Validators.RelocateYardVinWave13RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ManageFreightTariffChargeWave13Request>, Vortex.Application.Validators.ManageFreightTariffChargeWave13RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SuspendOrReactivateAgreementWave13Request>, Vortex.Application.Validators.SuspendOrReactivateAgreementWave13RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ManageAgreementTariffWave13Request>, Vortex.Application.Validators.ManageAgreementTariffWave13RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SerialOutboundTempWave13Request>, Vortex.Application.Validators.SerialOutboundTempWave13RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TicketMonitorOrCloseWave13Request>, Vortex.Application.Validators.TicketMonitorOrCloseWave13RequestValidator>();

        // Wave 14 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.ManagePendingOrderCcpDocWave14Request>, Vortex.Application.Validators.ManagePendingOrderCcpDocWave14RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateUnitAttachmentValidityWave14Request>, Vortex.Application.Validators.UpdateUnitAttachmentValidityWave14RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignWorkshopTaskWorkerWave14Request>, Vortex.Application.Validators.AssignWorkshopTaskWorkerWave14RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CalculateViaticosTaxWave14Request>, Vortex.Application.Validators.CalculateViaticosTaxWave14RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateProductLocationWave14Request>, Vortex.Application.Validators.UpdateProductLocationWave14RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TireInspectionWave14Request>, Vortex.Application.Validators.TireInspectionWave14RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RelateInvoiceCfdiWave14Request>, Vortex.Application.Validators.RelateInvoiceCfdiWave14RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterYardVinDamageWave14Request>, Vortex.Application.Validators.RegisterYardVinDamageWave14RequestValidator>();

        // Wave 15 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelCustomerBalanceWave15Request>, Vortex.Application.Validators.CancelCustomerBalanceWave15RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.FuelStationLayoutOrLoadWave15Request>, Vortex.Application.Validators.FuelStationLayoutOrLoadWave15RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReconcileIaveTollWave15Request>, Vortex.Application.Validators.ReconcileIaveTollWave15RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CartaPorteManageWave15Request>, Vortex.Application.Validators.CartaPorteManageWave15RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ChartAccountManageWave15Request>, Vortex.Application.Validators.ChartAccountManageWave15RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ViaticoVoucherAttachWave15Request>, Vortex.Application.Validators.ViaticoVoucherAttachWave15RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CompanyPortalConfigWave15Request>, Vortex.Application.Validators.CompanyPortalConfigWave15RequestValidator>();

        // Wave 16 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.AdvanceBonusExpenseWave16Request>, Vortex.Application.Validators.AdvanceBonusExpenseWave16RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.WarehouseProductStockDispatchWave16Request>, Vortex.Application.Validators.WarehouseProductStockDispatchWave16RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RouteSegmentsBitacoraWave16Request>, Vortex.Application.Validators.RouteSegmentsBitacoraWave16RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReconcileBankDepositWave16Request>, Vortex.Application.Validators.ReconcileBankDepositWave16RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReconcileDieselVoucherWave16Request>, Vortex.Application.Validators.ReconcileDieselVoucherWave16RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.YardGateEntryWave16Request>, Vortex.Application.Validators.YardGateEntryWave16RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendVendorNotificationMailWave16Request>, Vortex.Application.Validators.SendVendorNotificationMailWave16RequestValidator>();

        // Wave 17 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.JournalVoucherImportWave17Request>, Vortex.Application.Validators.JournalVoucherImportWave17RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PhysicalCyclicAuditWave17Request>, Vortex.Application.Validators.PhysicalCyclicAuditWave17RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TreasuryIncomeExpenseWave17Request>, Vortex.Application.Validators.TreasuryIncomeExpenseWave17RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DriverLiquidationGuardWave17Request>, Vortex.Application.Validators.DriverLiquidationGuardWave17RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PortalLoginKpiAuditWave17Request>, Vortex.Application.Validators.PortalLoginKpiAuditWave17RequestValidator>();

        // Wave 18 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReopenTripOrEditDatesWave18Request>, Vortex.Application.Validators.ReopenTripOrEditDatesWave18RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ImssSuaMovementWave18Request>, Vortex.Application.Validators.ImssSuaMovementWave18RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.WorkshopKioskTaskKitWave18Request>, Vortex.Application.Validators.WorkshopKioskTaskKitWave18RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.WorkshopInvoiceCxpReconcileWave18Request>, Vortex.Application.Validators.WorkshopInvoiceCxpReconcileWave18RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.QuickCreateTicketWave18Request>, Vortex.Application.Validators.QuickCreateTicketWave18RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ManagePricingQuoteOrAgreementWave18Request>, Vortex.Application.Validators.ManagePricingQuoteOrAgreementWave18RequestValidator>();

        // Wave 19 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.PasswordRecoveryOrRegisterWave19Request>, Vortex.Application.Validators.PasswordRecoveryOrRegisterWave19RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DocumentScaleIsoWave19Request>, Vortex.Application.Validators.DocumentScaleIsoWave19RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ClientStampingRequirementWave19Request>, Vortex.Application.Validators.ClientStampingRequirementWave19RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReviewPettyCashOrTravelVouchersWave19Request>, Vortex.Application.Validators.ReviewPettyCashOrTravelVouchersWave19RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.YardExitWave19Request>, Vortex.Application.Validators.YardExitWave19RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BitacoraTrackingStatusWave19Request>, Vortex.Application.Validators.BitacoraTrackingStatusWave19RequestValidator>();

        // Wave 20 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.TrackingLogisticsCutoverTariffWave20Request>, Vortex.Application.Validators.TrackingLogisticsCutoverTariffWave20RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SplitCxpOrReadCfdiXmlWave20Request>, Vortex.Application.Validators.SplitCxpOrReadCfdiXmlWave20RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PettyCashReplenishmentWave20Request>, Vortex.Application.Validators.PettyCashReplenishmentWave20RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.WorkerDeductionSaveWave20Request>, Vortex.Application.Validators.WorkerDeductionSaveWave20RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TransferDriverExpenseDepositWave20Request>, Vortex.Application.Validators.TransferDriverExpenseDepositWave20RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.WorkshopOperatorPartsWave20Request>, Vortex.Application.Validators.WorkshopOperatorPartsWave20RequestValidator>();

        // Wave 21 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.CommercialBillingGroupOrRuleWave21Request>, Vortex.Application.Validators.CommercialBillingGroupOrRuleWave21RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.FleetOdometerUnitStatusTeamWave21Request>, Vortex.Application.Validators.FleetOdometerUnitStatusTeamWave21RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TireAssignmentInspectionWave21Request>, Vortex.Application.Validators.TireAssignmentInspectionWave21RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavingsFundWorkerContributionWave21Request>, Vortex.Application.Validators.SavingsFundWorkerContributionWave21RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TreasuryAdvancesPaymentsBalanceWave21Request>, Vortex.Application.Validators.TreasuryAdvancesPaymentsBalanceWave21RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.InvoiceBeneficiaryStampingWave21Request>, Vortex.Application.Validators.InvoiceBeneficiaryStampingWave21RequestValidator>();

        // Wave 22 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.EmptyTripTollYieldCategoryWave22Request>, Vortex.Application.Validators.EmptyTripTollYieldCategoryWave22RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PettyCashLayoutPrintWave22Request>, Vortex.Application.Validators.PettyCashLayoutPrintWave22RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CourseGradesAndTrainingWave22Request>, Vortex.Application.Validators.CourseGradesAndTrainingWave22RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.FuelSelfConsumptionPreventiveTaskWave22Request>, Vortex.Application.Validators.FuelSelfConsumptionPreventiveTaskWave22RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CgiAndTeamAdvanceCollectionWave22Request>, Vortex.Application.Validators.CgiAndTeamAdvanceCollectionWave22RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CommercialClientRulesWave22Request>, Vortex.Application.Validators.CommercialClientRulesWave22RequestValidator>();

        // Wave 23 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.TreasuryComplementReconcileAccountingWave23Request>, Vortex.Application.Validators.TreasuryComplementReconcileAccountingWave23RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AllyTollAgreementConfigWave23Request>, Vortex.Application.Validators.AllyTollAgreementConfigWave23RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TireEntryConditionDamageWave23Request>, Vortex.Application.Validators.TireEntryConditionDamageWave23RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.YardConfigGateEntryExitWave23Request>, Vortex.Application.Validators.YardConfigGateEntryExitWave23RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.WorkshopEcmDieselWarehouseEntryWave23Request>, Vortex.Application.Validators.WorkshopEcmDieselWarehouseEntryWave23RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PayrollCafeteriaUniformSchoolWave23Request>, Vortex.Application.Validators.PayrollCafeteriaUniformSchoolWave23RequestValidator>();

        // Wave 24 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.InvoiceFactoringNettingCxpCreditNoteWave24Request>, Vortex.Application.Validators.InvoiceFactoringNettingCxpCreditNoteWave24RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PayrollSeveranceTablesTreasuryWave24Request>, Vortex.Application.Validators.PayrollSeveranceTablesTreasuryWave24RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.WorkshopOrderFamilyExternalCxpWave24Request>, Vortex.Application.Validators.WorkshopOrderFamilyExternalCxpWave24RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GovernanceSatBlacklistLabelFormulaWave24Request>, Vortex.Application.Validators.GovernanceSatBlacklistLabelFormulaWave24RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignmentOrderCreateUpdateWave24Request>, Vortex.Application.Validators.AssignmentOrderCreateUpdateWave24RequestValidator>();

        // Wave 25 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.FreightOrderDispatchOrderWave25Request>, Vortex.Application.Validators.FreightOrderDispatchOrderWave25RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.WorkshopAppointmentsExternalOrderWave25Request>, Vortex.Application.Validators.WorkshopAppointmentsExternalOrderWave25RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.YardOriginsDestHistoryWave25Request>, Vortex.Application.Validators.YardOriginsDestHistoryWave25RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TreasuryLayoutsLedgersDepositsWave25Request>, Vortex.Application.Validators.TreasuryLayoutsLedgersDepositsWave25RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PettyCashReplenishmentsExtraordinaryWave25Request>, Vortex.Application.Validators.PettyCashReplenishmentsExtraordinaryWave25RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BillingPendingStampingSettlementsWave25Request>, Vortex.Application.Validators.BillingPendingStampingSettlementsWave25RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignmentAvailabilityDispersionRouteWave25Request>, Vortex.Application.Validators.AssignmentAvailabilityDispersionRouteWave25RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GovernanceCrmAttachmentsKpiWarehouseWave25Request>, Vortex.Application.Validators.GovernanceCrmAttachmentsKpiWarehouseWave25RequestValidator>();

        // Wave 26 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.WorkshopPreTripInspectionPartsWave26Request>, Vortex.Application.Validators.WorkshopPreTripInspectionPartsWave26RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DriverSettlementFuelBonusTripWave26Request>, Vortex.Application.Validators.DriverSettlementFuelBonusTripWave26RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PayrollPtuOvertimeHomeOfficeWave26Request>, Vortex.Application.Validators.PayrollPtuOvertimeHomeOfficeWave26RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.InvoiceCxpMassPostingMatchingWave26Request>, Vortex.Application.Validators.InvoiceCxpMassPostingMatchingWave26RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CommercialPricingQuotesTariffsWave26Request>, Vortex.Application.Validators.CommercialPricingQuotesTariffsWave26RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignmentVinsRoutesFuelDeliveryWave26Request>, Vortex.Application.Validators.AssignmentVinsRoutesFuelDeliveryWave26RequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GovernanceSatMetadataClaimsAuditWave26Request>, Vortex.Application.Validators.GovernanceSatMetadataClaimsAuditWave26RequestValidator>();

        return services;
    }
}
