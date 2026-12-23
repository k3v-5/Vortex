using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.GeneralLedger;
using Vortex.Application.Features.Payroll;
using Vortex.Application.Features.PhysicalInspection;
using Vortex.Application.Features.Procurement;
using Vortex.Application.Features.RoutePlanning;
using Vortex.Application.Features.SubcontractorCarriers;
using Vortex.Application.Features.TollAudit;
using Vortex.Application.Features.Workshop;
using Vortex.Application.Features.YardManagement;
using Vortex.Application.Validators;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Infrastructure;

public static partial class DependencyInjection
{
    internal static IServiceCollection AddFeatureServicesPart04(this IServiceCollection services)
    {
    
            services.AddScoped<IValidator<CreateJournalEntryCommand>, CreateJournalEntryCommandValidator>();
            services.AddScoped<IValidator<ApplyJournalEntryCommand>, ApplyJournalEntryCommandValidator>();
            services.AddScoped<IValidator<CancelJournalEntryCommand>, CancelJournalEntryCommandValidator>();
            services.AddScoped<IValidator<CreateAccountingAccountCommand>, CreateAccountingAccountCommandValidator>();
            services.AddScoped<IValidator<UpdatePeriodStatusAndLocksCommand>, UpdatePeriodStatusAndLocksCommandValidator>();
            services.AddScoped<IValidator<GenerateDiotLayoutCommand>, GenerateDiotLayoutCommandValidator>();
    
            services.AddScoped<IValidator<CreateSubcontractorCarrierRequest>, CreateSubcontractorCarrierRequestValidator>();
            services.AddScoped<IValidator<UpdateSubcontractorCarrierRequest>, UpdateSubcontractorCarrierRequestValidator>();
            services.AddScoped<IValidator<CreateSubcontractorBankAccountRequest>, CreateSubcontractorBankAccountRequestValidator>();
            services.AddScoped<IValidator<AssignSubcontractorVehicleRequest>, AssignSubcontractorVehicleRequestValidator>();
            services.AddScoped<IValidator<CreateSubcontractorTripAgreementRequest>, CreateSubcontractorTripAgreementRequestValidator>();
            services.AddScoped<IValidator<RequestSubcontractorAdvanceRequest>, RequestSubcontractorAdvanceRequestValidator>();
            services.AddScoped<IValidator<ReconcileTripInvoiceRequest>, ReconcileTripInvoiceRequestValidator>();
    
            services.AddScoped<IValidator<CreateTollBoothCommand>, CreateTollBoothCommandValidator>();
            services.AddScoped<IValidator<UpdateTollBoothCommand>, UpdateTollBoothCommandValidator>();
            services.AddScoped<IValidator<RegisterTollTagCommand>, RegisterTollTagCommandValidator>();
            services.AddScoped<IValidator<AssignTagToVehicleCommand>, AssignTagToVehicleCommandValidator>();
            services.AddScoped<IValidator<ImportTollCrossingsCommand>, ImportTollCrossingsCommandValidator>();
            services.AddScoped<IValidator<ReconcileTollCrossingCommand>, ReconcileTollCrossingCommandValidator>();
            services.AddScoped<IValidator<ResolveDiscrepancyCommand>, ResolveDiscrepancyCommandValidator>();
            services.AddScoped<IValidator<CreateConcessionaireStatementCommand>, CreateConcessionaireStatementCommandValidator>();
            services.AddScoped<IValidator<ReconcileStatementWithInvoiceCommand>, ReconcileStatementWithInvoiceCommandValidator>();
    
            services.AddScoped<IValidator<CreateMasterRouteCommand>, CreateMasterRouteValidator>();
            services.AddScoped<IValidator<UpdateMasterRouteCommand>, UpdateMasterRouteValidator>();
            services.AddScoped<IValidator<CreateRouteLegCommand>, CreateRouteLegValidator>();
            services.AddScoped<IValidator<UpdateRouteLegCommand>, UpdateRouteLegValidator>();
            services.AddScoped<IValidator<ConfigureRouteLegsSequenceCommand>, ConfigureRouteLegsSequenceValidator>();
            services.AddScoped<IValidator<CreateClientCommercialRouteCommand>, CreateClientCommercialRouteValidator>();
            services.AddScoped<IValidator<SaveRouteOperationalParametersCommand>, SaveRouteOperationalParametersValidator>();
            services.AddScoped<IValidator<RecordRouteLegExecutionCommand>, RecordRouteLegExecutionValidator>();
    
            services.AddScoped<IValidator<CreateYardFacilityCommand>, CreateYardFacilityValidator>();
            services.AddScoped<IValidator<UpdateYardFacilityCommand>, UpdateYardFacilityValidator>();
            services.AddScoped<IValidator<RegisterGatePassCommand>, RegisterGatePassValidator>();
            services.AddScoped<IValidator<CreateShuntMovementCommand>, CreateShuntMovementValidator>();
            services.AddScoped<IValidator<AssignParkingSlotCommand>, AssignParkingSlotValidator>();
            services.AddScoped<IValidator<SaveYardDemurrageTariffCommand>, SaveYardDemurrageTariffValidator>();
    
            services.AddScoped<IValidator<CreatePhysicalInspectionFormatCommand>, CreatePhysicalInspectionFormatCommandValidator>();
            services.AddScoped<IValidator<CreatePhysicalMechanicalInspectionCommand>, CreatePhysicalMechanicalInspectionCommandValidator>();
            services.AddScoped<IValidator<CreatePhysicalInspectionChecklistItemCommand>, CreatePhysicalInspectionChecklistItemCommandValidator>();
            services.AddScoped<IValidator<CreatePreTripInspectionRecordCommand>, CreatePreTripInspectionRecordCommandValidator>();
            services.AddScoped<IValidator<CreatePreTripInspectionItemCommand>, CreatePreTripInspectionItemCommandValidator>();
            services.AddScoped<IValidator<CreateInspectionDamageEvidenceCommand>, CreateInspectionDamageEvidenceCommandValidator>();
            services.AddScoped<IValidator<VerifyTirePressureCommand>, VerifyTirePressureCommandValidator>();
    
            services.AddScoped<IValidator<CreatePayrollEnginePeriodRequest>, CreatePayrollEnginePeriodRequestValidator>();
            services.AddScoped<IValidator<AuthorizePayrollEnginePeriodRequest>, AuthorizePayrollEnginePeriodRequestValidator>();
            services.AddScoped<IValidator<CalculatePayrollEngineReceiptRequest>, CalculatePayrollEngineReceiptRequestValidator>();
            services.AddScoped<IValidator<CreatePayrollEnginePerceptionRequest>, CreatePayrollEnginePerceptionRequestValidator>();
            services.AddScoped<IValidator<CreatePayrollEngineDeductionRequest>, CreatePayrollEngineDeductionRequestValidator>();
            services.AddScoped<IValidator<PayrollEngineGrossNetSimulationRequest>, PayrollEngineGrossNetSimulationRequestValidator>();
    
            services.AddScoped<IValidator<CreateMaintenanceRoutinePlanRequest>, CreateMaintenanceRoutinePlanRequestValidator>();
            services.AddScoped<IValidator<CreateWorkshopStandardTaskRequest>, CreateWorkshopStandardTaskRequestValidator>();
            services.AddScoped<IValidator<UpdateWorkshopStandardTaskRequest>, UpdateWorkshopStandardTaskRequestValidator>();
            services.AddScoped<IValidator<CreateWorkshopAppointmentRequest>, CreateWorkshopAppointmentRequestValidator>();
            services.AddScoped<IValidator<CreateExternalWorkshopOrderRequest>, CreateExternalWorkshopOrderRequestValidator>();
            services.AddScoped<IValidator<AuthorizeExternalWorkshopOrderRequest>, AuthorizeExternalWorkshopOrderRequestValidator>();
            services.AddScoped<IValidator<StartWorkshopTaskTimeLogRequest>, StartWorkshopTaskTimeLogRequestValidator>();
    
            services.AddScoped<IValidator<CreatePurchaseRequisitionRequest>, CreatePurchaseRequisitionRequestValidator>();
            services.AddScoped<IValidator<CreatePurchaseRequisitionItemRequest>, CreatePurchaseRequisitionItemRequestValidator>();
            services.AddScoped<IValidator<CreateVendorQuotationRequest>, CreateVendorQuotationRequestValidator>();
            services.AddScoped<IValidator<CreateVendorQuotationItemRequest>, CreateVendorQuotationItemRequestValidator>();
            services.AddScoped<IValidator<CreateProcurementOrderRequest>, CreateProcurementOrderRequestValidator>();
            services.AddScoped<IValidator<CreateProcurementOrderItemRequest>, CreateProcurementOrderItemRequestValidator>();
            services.AddScoped<IValidator<ApproveProcurementOrderRequest>, ApproveProcurementOrderRequestValidator>();
    
            services.AddScoped<IValidator<CreateTravelExpenseAdvanceRequest>, CreateTravelExpenseAdvanceRequestValidator>();
            services.AddScoped<IValidator<AuthorizeTravelExpenseAdvanceRequest>, AuthorizeTravelExpenseAdvanceRequestValidator>();
            services.AddScoped<IValidator<CreateTravelExpenseDisbursementRequest>, CreateTravelExpenseDisbursementRequestValidator>();
            services.AddScoped<IValidator<RegisterTravelExpenseVoucherRequest>, RegisterTravelExpenseVoucherRequestValidator>();
            services.AddScoped<IValidator<VerifyVoucherOperationalRequest>, VerifyVoucherOperationalRequestValidator>();
            services.AddScoped<IValidator<VerifyVoucherAccountingRequest>, VerifyVoucherAccountingRequestValidator>();
    
            services.AddScoped<IValidator<CreateTripSettlementMasterRequest>, CreateTripSettlementMasterRequestValidator>();
            services.AddScoped<IValidator<CreatePartnerSettlementRequest>, CreatePartnerSettlementRequestValidator>();
            services.AddScoped<IValidator<AuthorizeTripSettlementRequest>, AuthorizeTripSettlementRequestValidator>();
            services.AddScoped<IValidator<RequestSettlementReopeningRequest>, RequestSettlementReopeningRequestValidator>();
    
            services.AddScoped<IValidator<CreateTripTrackingMasterRequest>, CreateTripTrackingMasterRequestValidator>();
            services.AddScoped<IValidator<RecordCheckpointArrivalRequest>, RecordCheckpointArrivalRequestValidator>();
            services.AddScoped<IValidator<ReportTrackingIncidentRequest>, ReportTrackingIncidentRequestValidator>();
            services.AddScoped<IValidator<ResolveTrackingIncidentRequest>, ResolveTrackingIncidentRequestValidator>();
            services.AddScoped<IValidator<IngestGpsPingRequest>, IngestGpsPingRequestValidator>();
            services.AddScoped<IValidator<CloseTripTrackingRequest>, CloseTripTrackingRequestValidator>();
    
            services.AddScoped<IValidator<CreatePodTripMasterRequest>, CreatePodTripMasterRequestValidator>();
            services.AddScoped<IValidator<UploadPodDocumentFileRequest>, UploadPodDocumentFileRequestValidator>();
            services.AddScoped<IValidator<AuditPodDocumentFileRequest>, AuditPodDocumentFileRequestValidator>();
            services.AddScoped<IValidator<RegisterPodDiscrepancyRequest>, RegisterPodDiscrepancyRequestValidator>();
            services.AddScoped<IValidator<ResolvePodDiscrepancyRequest>, ResolvePodDiscrepancyRequestValidator>();
            services.AddScoped<IValidator<LiberatePodForBillingRequest>, LiberatePodForBillingRequestValidator>();
    
            services.AddScoped<IValidator<CreateAccountsReceivableInvoiceRequest>, CreateAccountsReceivableInvoiceRequestValidator>();
            services.AddScoped<IValidator<CreateCollectionForecastRequest>, CreateCollectionForecastRequestValidator>();
            services.AddScoped<IValidator<ReconcileForecastCollectionRequest>, ReconcileForecastCollectionRequestValidator>();
            services.AddScoped<IValidator<CloseCollectionForecastRequest>, CloseCollectionForecastRequestValidator>();
            services.AddScoped<IValidator<AttachRetailAddendaRequest>, AttachRetailAddendaRequestValidator>();
            services.AddScoped<IValidator<SaveBillingFrequencyRuleRequest>, SaveBillingFrequencyRuleRequestValidator>();
    
            services.AddScoped<IValidator<RegisterVendorInvoiceRequest>, RegisterVendorInvoiceValidator>();
            services.AddScoped<IValidator<ValidateVendorInvoiceSatRequest>, ValidateVendorInvoiceSatValidator>();
            services.AddScoped<IValidator<AuthorizeVendorInvoiceRequest>, AuthorizeVendorInvoiceValidator>();
            services.AddScoped<IValidator<BatchPostVendorInvoicesRequest>, BatchPostVendorInvoicesValidator>();
            services.AddScoped<IValidator<AttachVendorCarrierComplementRequest>, AttachVendorCarrierComplementValidator>();
    
            services.AddScoped<IValidator<CreateBankInternalTransferRequest>, CreateBankInternalTransferRequestValidator>();
            services.AddScoped<IValidator<ImportBankStatementRequest>, ImportBankStatementRequestValidator>();
            services.AddScoped<IValidator<RegisterBankBeneficiaryAccountRequest>, RegisterBankBeneficiaryAccountRequestValidator>();
            services.AddScoped<IValidator<GenerateDisbursementLayoutRequest>, GenerateDisbursementLayoutRequestValidator>();
            services.AddScoped<IValidator<CloseBankConciliationRequest>, CloseBankConciliationRequestValidator>();
    
            services.AddScoped<IValidator<CreateFuelVoucherRequest>, CreateFuelVoucherRequestValidator>();
            services.AddScoped<IValidator<RegisterFuelDispensationRequest>, RegisterFuelDispensationRequestValidator>();
            services.AddScoped<IValidator<AuditEcmPerformanceRequest>, AuditEcmPerformanceRequestValidator>();
            services.AddScoped<IValidator<InvestigateFuelAnomalyRequest>, InvestigateFuelAnomalyRequestValidator>();
            services.AddScoped<IValidator<ReconcileFuelWithVendorInvoiceRequest>, ReconcileFuelWithVendorInvoiceRequestValidator>();
            services.AddScoped<IValidator<ImportExternalCardBatchRequest>, ImportExternalCardBatchRequestValidator>();
            services.AddScoped<IValidator<UpsertFuelPricingRequest>, UpsertFuelPricingRequestValidator>();
    
            services.AddScoped<IValidator<CreateTireAxleSchemePositionDto>, CreateTireAxleSchemePositionValidator>();
            services.AddScoped<IValidator<CreateTireModelDesignDto>, CreateTireModelDesignValidator>();
            services.AddScoped<IValidator<CreateTireSpecificationDto>, CreateTireSpecificationValidator>();
            services.AddScoped<IValidator<MountTireRequestDto>, TireMountRequestValidator>();
            services.AddScoped<IValidator<DismountTireRequestDto>, TireDismountRequestValidator>();
            services.AddScoped<IValidator<CreateTireDamageDiagnosisDto>, CreateTireDamageDiagnosisValidator>();
            services.AddScoped<IValidator<CreateRoadsideEmergencyServiceDto>, CreateRoadsideEmergencyServiceValidator>();
            services.AddScoped<IValidator<CreateRetreadBatchItemDto>, CreateRetreadBatchItemValidator>();
    
            services.AddScoped<IValidator<CreateExternalRepairWorkOrderDto>, CreateExternalRepairWorkOrderValidator>();
            services.AddScoped<IValidator<AuthorizeExternalWorkOrderDto>, AuthorizeExternalWorkOrderValidator>();
            services.AddScoped<IValidator<CompleteExternalWorkOrderDto>, CompleteExternalWorkOrderValidator>();
            services.AddScoped<IValidator<CreateShopBayAppointmentDto>, CreateShopBayAppointmentValidator>();
            services.AddScoped<IValidator<ConfirmShopBayAppointmentDto>, ConfirmShopBayAppointmentValidator>();
            services.AddScoped<IValidator<ReceiveUnitAtShopBayDto>, ReceiveUnitAtShopBayValidator>();
            services.AddScoped<IValidator<CreatePreventativeScheduleDto>, CreatePreventativeScheduleValidator>();
            services.AddScoped<IValidator<CreateMaintenanceTaskStandardDto>, CreateMaintenanceTaskStandardValidator>();
            services.AddScoped<IValidator<CreateTaskRequiredSupplyDto>, CreateTaskRequiredSupplyValidator>();
    
            services.AddScoped<IValidator<CreateCustomerCommercialAgreementDto>, CreateCustomerCommercialAgreementDtoValidator>();
            services.AddScoped<IValidator<AuthorizeCustomerCommercialAgreementDto>, AuthorizeCustomerCommercialAgreementDtoValidator>();
            services.AddScoped<IValidator<CreateAgreementRouteTariffDto>, CreateAgreementRouteTariffDtoValidator>();
            services.AddScoped<IValidator<CreatePartnerCarrierAgreementDto>, CreatePartnerCarrierAgreementDtoValidator>();
            services.AddScoped<IValidator<CreateDifferentialRateTariffDto>, CreateDifferentialRateTariffDtoValidator>();
            services.AddScoped<IValidator<CreateB1FreightSettlementDto>, CreateB1FreightSettlementDtoValidator>();
            services.AddScoped<IValidator<AuthorizeB1SettlementDto>, AuthorizeB1SettlementDtoValidator>();
    
            services.AddScoped<IValidator<CreateShippingOrderRequest>, CreateShippingOrderRequestValidator>();
            services.AddScoped<IValidator<UpdateShippingOrderRequest>, UpdateShippingOrderRequestValidator>();
            services.AddScoped<IValidator<CreateCargoItemRequest>, CreateCargoItemRequestValidator>();
            services.AddScoped<IValidator<AssignVehicleRequest>, AssignVehicleRequestValidator>();
            services.AddScoped<IValidator<IngestEdi204Request>, IngestEdi204RequestValidator>();
            services.AddScoped<IValidator<UploadDocumentAttachmentRequest>, UploadDocumentAttachmentRequestValidator>();
            services.AddScoped<IValidator<UpsertMachinerySpecRequest>, UpsertMachinerySpecRequestValidator>();
    
            services.AddScoped<IValidator<CreateOperationalRouteRequest>, CreateOperationalRouteValidator>();
            services.AddScoped<IValidator<CreateRouteSubSegmentRequest>, CreateRouteSubSegmentValidator>();
            services.AddScoped<IValidator<CreateRouteCheckpointRequest>, CreateRouteCheckpointValidator>();
            services.AddScoped<IValidator<CreateRouteGeofenceRequest>, CreateRouteGeofenceValidator>();
            services.AddScoped<IValidator<CreateRouteTransitTimeMatrixRequest>, CreateRouteTransitTimeMatrixValidator>();
            services.AddScoped<IValidator<CreateRouteSafetyRestrictionRequest>, CreateRouteSafetyRestrictionValidator>();
            services.AddScoped<IValidator<VerifyRouteComplianceRequest>, VerifyRouteComplianceValidator>();
    
            services.AddScoped<IValidator<CreateTowingEquipmentRequest>, CreateTowingEquipmentValidator>();
            services.AddScoped<IValidator<UpdateTowingEquipmentRequest>, UpdateTowingEquipmentValidator>();
            services.AddScoped<IValidator<CreateDollyCouplingRequest>, CreateDollyCouplingValidator>();
            services.AddScoped<IValidator<CreateEquipmentMaintenanceOrderRequest>, CreateEquipmentMaintenanceOrderValidator>();
            services.AddScoped<IValidator<UpdateEquipmentMaintenanceOrderStatusRequest>, UpdateEquipmentMaintenanceOrderStatusValidator>();
            services.AddScoped<IValidator<CreateMaintenanceTaskItemRequest>, CreateMaintenanceTaskItemValidator>();
            services.AddScoped<IValidator<RecordReeferTelemetryRequest>, RecordReeferTelemetryValidator>();
            services.AddScoped<IValidator<CreateEquipmentInspectionRequest>, CreateEquipmentInspectionValidator>();
    
            services.AddScoped<IValidator<CreateBulkFuelStorageTankRequest>, CreateBulkFuelStorageTankValidator>();
            services.AddScoped<IValidator<CreateBulkFuelReceptionRequest>, CreateBulkFuelReceptionValidator>();
            services.AddScoped<IValidator<CreateFuelDispensaryPumpRequest>, CreateFuelDispensaryPumpValidator>();
            services.AddScoped<IValidator<CalibrateDispensaryPumpRequest>, CalibrateDispensaryPumpValidator>();
            services.AddScoped<IValidator<CreateYardFuelDispensationRequest>, CreateYardFuelDispensationValidator>();
            services.AddScoped<IValidator<CreateBulkFuelTransferRequest>, CreateBulkFuelTransferValidator>();
            services.AddScoped<IValidator<ExecuteAnnex30ReconciliationRequest>, ExecuteAnnex30ReconciliationValidator>();
    
            services.AddScoped<IValidator<CreateCarHaulerCarrierRequest>, CreateCarHaulerCarrierValidator>();
            services.AddScoped<IValidator<CreateVehicleVinMasterRequest>, CreateVehicleVinMasterValidator>();
            services.AddScoped<IValidator<UpdateVinDealershipDestinationRequest>, UpdateVinDealershipDestinationValidator>();
            services.AddScoped<IValidator<BatchUpdateVinDealershipRequest>, BatchUpdateVinDealershipValidator>();
            services.AddScoped<IValidator<CreateCarHaulerLoadingAssignmentRequest>, CreateCarHaulerLoadingAssignmentValidator>();
            services.AddScoped<IValidator<StowVinInCarrierRequest>, StowVinInCarrierValidator>();
            services.AddScoped<IValidator<UnstowVinFromCarrierRequest>, UnstowVinFromCarrierValidator>();
            services.AddScoped<IValidator<CreateAiagDamageClaimRequest>, CreateAiagDamageClaimValidator>();
            services.AddScoped<IValidator<ApproveDamageClaimQualityRequest>, ApproveDamageClaimQualityValidator>();
            services.AddScoped<IValidator<AssessDriverDamageLiabilityRequest>, AssessDriverDamageLiabilityValidator>();
            services.AddScoped<IValidator<CreateVinDeliveryPreManifestRequest>, CreateVinDeliveryPreManifestValidator>();
            services.AddScoped<IValidator<CompleteVinDeliveryRequest>, CompleteVinDeliveryValidator>();
    
            services.AddScoped<IValidator<CreateLitigationCaseRequest>, CreateLitigationCaseValidator>();
            services.AddScoped<IValidator<UpdateLitigationStageRequest>, UpdateLitigationStageValidator>();
            services.AddScoped<IValidator<RegisterPrecautionaryEmbargoRequest>, RegisterPrecautionaryEmbargoValidator>();
            services.AddScoped<IValidator<ReleasePrecautionaryEmbargoRequest>, ReleasePrecautionaryEmbargoValidator>();
            services.AddScoped<IValidator<CreateRestructuredDebtAgreementRequest>, CreateRestructuredDebtAgreementValidator>();
            services.AddScoped<IValidator<RecordPromissoryNotePaymentRequest>, RecordPromissoryNotePaymentValidator>();
            services.AddScoped<IValidator<SuspendAgreementRequest>, SuspendAgreementValidator>();
            services.AddScoped<IValidator<AuthorizeDebtWriteOffRequest>, AuthorizeDebtWriteOffValidator>();
        return services;
    }
}
