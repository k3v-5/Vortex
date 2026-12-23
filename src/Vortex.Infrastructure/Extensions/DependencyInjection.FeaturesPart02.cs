using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.PayrollExecution.DTOs;
using Vortex.Application.Features.PayrollExecution.Validators;
using Vortex.Application.Validators;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Infrastructure;

public static partial class DependencyInjection
{
    internal static IServiceCollection AddFeatureServicesPart02(this IServiceCollection services)
    {
    
            services.AddScoped<IValidator<CreateFleetAccessoryRequest>, CreateFleetAccessoryValidator>();
            services.AddScoped<IValidator<UpdateFleetAccessoryRequest>, UpdateFleetAccessoryValidator>();
            services.AddScoped<IValidator<AssignAccessoryRequest>, AssignAccessoryValidator>();
            services.AddScoped<IValidator<TransferAccessoryRequest>, TransferAccessoryValidator>();
            services.AddScoped<IValidator<ReturnAccessoryRequest>, ReturnAccessoryValidator>();
            services.AddScoped<IValidator<RecordInspectionComplianceRequest>, RecordInspectionComplianceValidator>();
            services.AddScoped<IValidator<SaveFleetAccessoryClassificationRequest>, SaveFleetAccessoryClassificationRequestValidator>();
    
            services.AddScoped<IValidator<CreateWarehouseRequest>, CreateWarehouseRequestValidator>();
            services.AddScoped<IValidator<CreateOrUpdateStockItemRequest>, CreateOrUpdateStockItemRequestValidator>();
            services.AddScoped<IValidator<RegisterExpressIssueRequest>, RegisterExpressIssueRequestValidator>();
            services.AddScoped<IValidator<CreateInterWarehouseTransferRequest>, CreateInterWarehouseTransferRequestValidator>();
            services.AddScoped<IValidator<ScheduleCyclicAuditRequest>, ScheduleCyclicAuditRequestValidator>();
            services.AddScoped<IValidator<RecordCyclicAuditCountsRequest>, RecordCyclicAuditCountsRequestValidator>();
    
            services.AddScoped<IValidator<CreatePayrollPeriodRequest>, CreatePayrollPeriodValidator>();
            services.AddScoped<IValidator<CalculatePayrollReceiptRequest>, CalculatePayrollReceiptValidator>();
            services.AddScoped<IValidator<CreateEmployeeLoanRequest>, CreateEmployeeLoanValidator>();
    
            services.AddScoped<IValidator<CreateYardLocationRequest>, CreateYardLocationValidator>();
            services.AddScoped<IValidator<RegisterGateEventRequest>, RegisterGateEventValidator>();
            services.AddScoped<IValidator<CreatePhysicalInspectionRequest>, CreatePhysicalInspectionValidator>();
            services.AddScoped<IValidator<CreateCtpatInspectionRequest>, CreateCtpatInspectionValidator>();
            services.AddScoped<IValidator<CreateYardMovementRequest>, CreateYardMovementValidator>();
    
            services.AddScoped<IValidator<CreateVendorPortalAccountRequest>, CreateVendorPortalAccountValidator>();
            services.AddScoped<IValidator<UploadComplianceDocumentRequest>, UploadComplianceDocumentValidator>();
            services.AddScoped<IValidator<ScheduleDockAppointmentRequest>, ScheduleDockAppointmentValidator>();
            services.AddScoped<IValidator<SubmitPreInvoiceRequest>, SubmitPreInvoiceValidator>();
            services.AddScoped<IValidator<AddSubmissionObservationRequest>, AddSubmissionObservationValidator>();
    
            services.AddScoped<IValidator<CreateChartOfAccountRequest>, CreateChartOfAccountValidator>();
            services.AddScoped<IValidator<GenerateTrialBalanceRequest>, GenerateTrialBalanceValidator>();
            services.AddScoped<IValidator<CreateAccountingVoucherRequest>, CreateAccountingVoucherValidator>();
            services.AddScoped<IValidator<ClosePeriodRequest>, ClosePeriodValidator>();
            services.AddScoped<IValidator<ReopenPeriodRequest>, ReopenPeriodValidator>();
    
            services.AddScoped<IValidator<CreateSatDownloadRequestCommand>, CreateSatDownloadRequestValidator>();
            services.AddScoped<IValidator<ImportMetadataPackageCommand>, ImportMetadataPackageValidator>();
            services.AddScoped<IValidator<RunFiscalReconciliationCommand>, RunFiscalReconciliationValidator>();
            services.AddScoped<IValidator<RegisterBlacklistRecordCommand>, RegisterBlacklistRecordValidator>();
            services.AddScoped<IValidator<AuditVendorRequestDto>, AuditVendorRequestValidator>();
    
            services.AddScoped<IValidator<CreateKpiTargetRequest>, CreateKpiTargetValidator>();
            services.AddScoped<IValidator<ResolveControlTowerAlertRequest>, ResolveControlTowerAlertValidator>();
    
            services.AddScoped<IValidator<CreateWeightDimensionAuditRequest>, CreateWeightDimensionAuditValidator>();
            services.AddScoped<IValidator<CreateInspectionRequest>, CreateInspectionValidator>();
            services.AddScoped<IValidator<RegisterDriverDutyStatusRequest>, RegisterDriverDutyStatusValidator>();
            services.AddScoped<IValidator<RegisterSctPermitRequest>, RegisterSctPermitValidator>();
    
            services.AddScoped<IValidator<CreateFuelStorageTankRequest>, CreateFuelStorageTankValidator>();
            services.AddScoped<IValidator<UpdateTankTelemetryRequest>, UpdateTankTelemetryValidator>();
            services.AddScoped<IValidator<CreateYardTankRefillRequest>, CreateYardTankRefillValidator>();
            services.AddScoped<IValidator<DispenseFuelTransactionRequest>, DispenseFuelTransactionValidator>();
            services.AddScoped<IValidator<CreateRouteFuelVoucherRequest>, CreateRouteFuelVoucherValidator>();
            services.AddScoped<IValidator<ConfirmRouteFuelVoucherRequest>, ConfirmRouteFuelVoucherValidator>();
            services.AddScoped<IValidator<RunFuelReconciliationRequest>, RunFuelReconciliationValidator>();
            services.AddScoped<IValidator<SaveAutoconsumoLoadRequest>, SaveAutoconsumoLoadRequestValidator>();
    
            services.AddScoped<IValidator<CreateTollBoothRequest>, CreateTollBoothValidator>();
            services.AddScoped<IValidator<RegisterVehicleTollTagRequest>, RegisterVehicleTollTagValidator>();
            services.AddScoped<IValidator<RecordTollCrossingRequest>, RecordTollCrossingValidator>();
            services.AddScoped<IValidator<CreateManeuverVoucherRequest>, CreateManeuverVoucherValidator>();
            services.AddScoped<IValidator<RunTollInvoiceReconciliationRequest>, RunTollInvoiceReconciliationValidator>();
    
            services.AddScoped<IValidator<CreateMaintenanceWorkshopRequest>, CreateMaintenanceWorkshopValidator>();
            services.AddScoped<IValidator<CreateDiagnosticTroubleCodeRequest>, CreateDiagnosticTroubleCodeValidator>();
            services.AddScoped<IValidator<RecordEcmTelematicsRequest>, RecordEcmTelematicsValidator>();
            services.AddScoped<IValidator<ReportWorkshopIncidentRequest>, ReportWorkshopIncidentValidator>();
            services.AddScoped<IValidator<CreatePredictiveMaintenancePlanRequest>, CreatePredictiveMaintenancePlanValidator>();
    
            services.AddScoped<IValidator<CreateTireAssetRequest>, CreateTireAssetRequestValidator>();
            services.AddScoped<IValidator<MountTireRequest>, MountTireRequestValidator>();
            services.AddScoped<IValidator<DismountTireRequest>, DismountTireRequestValidator>();
            services.AddScoped<IValidator<RecordTireInspectionRequest>, RecordTireInspectionRequestValidator>();
            services.AddScoped<IValidator<CreateTireRetreadOrderRequest>, CreateTireRetreadOrderRequestValidator>();
            services.AddScoped<IValidator<IngestTpmsTelemetryRequest>, IngestTpmsTelemetryRequestValidator>();
    
            services.AddScoped<IValidator<CreateTripAdvanceRequestDto>, CreateTripAdvanceRequestValidator>();
            services.AddScoped<IValidator<AuthorizeTripAdvanceRequestDto>, AuthorizeTripAdvanceRequestValidator>();
            services.AddScoped<IValidator<CreateTripAdvancePresetRateDto>, CreateTripAdvancePresetRateValidator>();
            services.AddScoped<IValidator<RegisterElectronicDisbursementDto>, RegisterElectronicDisbursementValidator>();
            services.AddScoped<IValidator<RegisterExpenseVoucherDto>, RegisterExpenseVoucherValidator>();
            services.AddScoped<IValidator<ReviewExpenseVoucherDto>, ReviewExpenseVoucherValidator>();
    
            services.AddScoped<IValidator<CreateReeferUnitAssetDto>, CreateReeferUnitAssetValidator>();
            services.AddScoped<IValidator<CreateColdChainTripOrderDto>, CreateColdChainTripOrderValidator>();
            services.AddScoped<IValidator<IngestReeferTelemetryDto>, IngestReeferTelemetryValidator>();
            services.AddScoped<IValidator<RegisterReeferFuelVoucherDto>, RegisterReeferFuelVoucherValidator>();
            services.AddScoped<IValidator<CreatePreCoolingInspectionCertificateDto>, CreatePreCoolingInspectionCertificateValidator>();
    
            services.AddScoped<IValidator<CreateDriverTripSettlementDto>, CreateDriverTripSettlementValidator>();
            services.AddScoped<IValidator<AddPerceptionDto>, AddPerceptionValidator>();
            services.AddScoped<IValidator<AddDeductionDto>, AddDeductionValidator>();
            services.AddScoped<IValidator<AddRouteLegPaymentDto>, AddRouteLegPaymentValidator>();
            services.AddScoped<IValidator<AuthorizeSettlementDto>, AuthorizeSettlementValidator>();
    
            services.AddScoped<IValidator<CreateVehicleCargoInsurancePolicyDto>, CreateVehicleCargoInsurancePolicyValidator>();
            services.AddScoped<IValidator<CreateAccidentSiniestroRecordDto>, CreateAccidentSiniestroRecordValidator>();
            services.AddScoped<IValidator<CreateCargoDamageClaimRecordDto>, CreateCargoDamageClaimRecordValidator>();
            services.AddScoped<IValidator<RegisterAdjusterAssessmentDto>, RegisterAdjusterAssessmentValidator>();
            services.AddScoped<IValidator<RegisterIndemnificationRecoveryDto>, RegisterIndemnificationRecoveryValidator>();
    
            services.AddScoped<IValidator<CreateDrayageTransferTripDto>, CreateDrayageTransferTripDtoValidator>();
            services.AddScoped<IValidator<UpdateDrayageTransferTripStatusDto>, UpdateDrayageTransferTripStatusDtoValidator>();
            services.AddScoped<IValidator<CreateInterchangeContractTirDto>, CreateInterchangeContractTirDtoValidator>();
            services.AddScoped<IValidator<CreateCustomsPedimentoRegistrationDto>, CreateCustomsPedimentoRegistrationDtoValidator>();
            services.AddScoped<IValidator<CreateCrossBorderBridgeTollRecordDto>, CreateCrossBorderBridgeTollRecordDtoValidator>();
            services.AddScoped<IValidator<GenerateInternationalInvoiceDto>, GenerateInternationalInvoiceDtoValidator>();
    
            services.AddScoped<IValidator<CreateThirdPartyCarrierDto>, CreateThirdPartyCarrierValidator>();
            services.AddScoped<IValidator<CreateCarrierBankAccountDto>, CreateCarrierBankAccountValidator>();
            services.AddScoped<IValidator<CreateCarrierAssignedEquipmentDto>, CreateCarrierAssignedEquipmentValidator>();
            services.AddScoped<IValidator<CreateSubcontractedTripAssignmentDto>, CreateSubcontractedTripAssignmentValidator>();
            services.AddScoped<IValidator<CreateCarrierFreightSettlementDto>, CreateCarrierFreightSettlementValidator>();
            services.AddScoped<IValidator<CreateInvoiceReconciliationDto>, CreateInvoiceReconciliationValidator>();
    
            services.AddScoped<IValidator<CreateCartaPorteDocumentDto>, CreateCartaPorteDocumentValidator>();
            services.AddScoped<IValidator<AddCargoItemDto>, AddCargoItemValidator>();
            services.AddScoped<IValidator<AddLocationStopDto>, AddLocationStopValidator>();
            services.AddScoped<IValidator<AttachCorporateAddendaDto>, AttachCorporateAddendaValidator>();
            services.AddScoped<IValidator<CancelCartaPorteDto>, CancelCartaPorteValidator>();
            services.AddScoped<IValidator<ValidateThirdPartyCartaPorteDto>, ValidateThirdPartyCartaPorteValidator>();
    
            services.AddScoped<IValidator<CreateWarehouseStoreDto>, CreateWarehouseStoreValidator>();
            services.AddScoped<IValidator<CreateWarehouseStockItemDto>, CreateWarehouseStockItemValidator>();
            services.AddScoped<IValidator<CreateWarehouseInboundReceiptDto>, CreateWarehouseInboundReceiptValidator>();
            services.AddScoped<IValidator<CreateWarehouseOutboundDispatchDto>, CreateWarehouseOutboundDispatchValidator>();
            services.AddScoped<IValidator<CreatePhysicalInventoryAuditDto>, CreatePhysicalInventoryAuditValidator>();
            services.AddScoped<IValidator<ReconcilePhysicalAuditDto>, ReconcilePhysicalAuditValidator>();
    
            services.AddScoped<IValidator<CreateVendorContraReceiptDto>, CreateVendorContraReceiptDtoValidator>();
            services.AddScoped<IValidator<AddInvoiceItemToContraReceiptDto>, AddInvoiceItemToContraReceiptDtoValidator>();
            services.AddScoped<IValidator<RegisterVendorTaxInvoiceDto>, RegisterVendorTaxInvoiceDtoValidator>();
            services.AddScoped<IValidator<CreateDisbursementPaymentBeneficiaryDto>, CreateDisbursementPaymentBeneficiaryDtoValidator>();
            services.AddScoped<IValidator<GenerateDiotBatchFileDto>, GenerateDiotBatchFileDtoValidator>();
    
            services.AddScoped<IValidator<CreateFirstMilePickupOrderDto>, CreateFirstMilePickupOrderDtoValidator>();
            services.AddScoped<IValidator<AddPackageToPickupDto>, AddPackageToPickupDtoValidator>();
            services.AddScoped<IValidator<CompletePickupOrderDto>, CompletePickupOrderDtoValidator>();
            services.AddScoped<IValidator<CreateCrossDockHubConsolidationDto>, CreateCrossDockHubConsolidationDtoValidator>();
            services.AddScoped<IValidator<ReportPickupIncidentDto>, ReportPickupIncidentDtoValidator>();
            services.AddScoped<IValidator<CreatePickupZoneTariffAgreementDto>, CreatePickupZoneTariffAgreementDtoValidator>();
    
            services.AddScoped<IValidator<CreateDriverMedicalExamDto>, CreateDriverMedicalExamDtoValidator>();
            services.AddScoped<IValidator<AddMedicalExamCriterionDto>, AddMedicalExamCriterionDtoValidator>();
            services.AddScoped<IValidator<CreateDrugAlcoholTestDto>, CreateDrugAlcoholTestDtoValidator>();
            services.AddScoped<IValidator<CreateOccupationalDisabilityDto>, CreateOccupationalDisabilityDtoValidator>();
            services.AddScoped<IValidator<AuthorizeDisabilityDto>, AuthorizeDisabilityDtoValidator>();
            services.AddScoped<IValidator<CreateFatigueAssessmentDto>, CreateFatigueAssessmentDtoValidator>();
            services.AddScoped<IValidator<CreateConsultationPrescriptionDto>, CreateConsultationPrescriptionDtoValidator>();
    
            services.AddScoped<IValidator<CreateEnvironmentalVerificationDto>, CreateEnvironmentalVerificationValidator>();
            services.AddScoped<IValidator<CreateSmartWayAssessmentDto>, CreateSmartWayAssessmentValidator>();
            services.AddScoped<IValidator<CalculateTripCarbonFootprintDto>, CalculateTripCarbonFootprintValidator>();
            services.AddScoped<IValidator<CreateEnvironmentalInsuranceOffsetDto>, CreateEnvironmentalInsuranceOffsetValidator>();
    
            services.AddScoped<IValidator<CreateTireRfidPairingDto>, CreateTireRfidPairingValidator>();
            services.AddScoped<IValidator<CreateTireDismountRecordDto>, CreateTireDismountRecordValidator>();
            services.AddScoped<IValidator<CreateTireAxleWearAnalysisDto>, CreateTireAxleWearAnalysisValidator>();
            services.AddScoped<IValidator<CreateTireCasingRetreadEvaluationDto>, CreateTireCasingRetreadEvaluationValidator>();
            services.AddScoped<IValidator<CreateTireConditionCatalogDto>, CreateTireConditionCatalogValidator>();
            services.AddScoped<IValidator<CreateTireSizeSpecificationCatalogDto>, CreateTireSizeSpecificationCatalogValidator>();
            services.AddScoped<IValidator<CreateTireDamageTypeCatalogDto>, CreateTireDamageTypeCatalogValidator>();
            services.AddScoped<IValidator<CreateTireBrandModelCatalogDto>, CreateTireBrandModelCatalogValidator>();
    
            services.AddScoped<IValidator<CreateTripOperationalIncidentDto>, CreateTripOperationalIncidentValidator>();
            services.AddScoped<IValidator<UpdateTripOperationalIncidentStatusDto>, UpdateTripOperationalIncidentStatusValidator>();
            services.AddScoped<IValidator<ResolveTripOperationalIncidentDto>, ResolveTripOperationalIncidentValidator>();
            services.AddScoped<IValidator<CreateCustomerIncidentNotificationDto>, CreateCustomerIncidentNotificationValidator>();
            services.AddScoped<IValidator<AcknowledgeCustomerNotificationDto>, AcknowledgeCustomerNotificationValidator>();
            services.AddScoped<IValidator<CreateCustomerSlaIncidentDto>, CreateCustomerSlaIncidentValidator>();
            services.AddScoped<IValidator<CreateTripIncidentTypeCatalogDto>, CreateTripIncidentTypeCatalogValidator>();
    
            services.AddScoped<IValidator<CreateMobileTelephonyDeviceDto>, CreateMobileTelephonyDeviceDtoValidator>();
            services.AddScoped<IValidator<UpdateMobileTelephonyDeviceDto>, UpdateMobileTelephonyDeviceDtoValidator>();
            services.AddScoped<IValidator<CreateMobileTelephonySimChipDto>, CreateMobileTelephonySimChipDtoValidator>();
            services.AddScoped<IValidator<UpdateMobileTelephonySimChipDto>, UpdateMobileTelephonySimChipDtoValidator>();
            services.AddScoped<IValidator<CreateMobileTelephonyDataPlanDto>, CreateMobileTelephonyDataPlanDtoValidator>();
            services.AddScoped<IValidator<UpdateMobileTelephonyDataPlanDto>, UpdateMobileTelephonyDataPlanDtoValidator>();
            services.AddScoped<IValidator<CreateMobileTelephonyAssignmentDto>, CreateMobileTelephonyAssignmentDtoValidator>();
            services.AddScoped<IValidator<ReportLossOrDamageDto>, ReportLossOrDamageDtoValidator>();
            services.AddScoped<IValidator<CreateMobileTelephonyCorporateAccountDto>, CreateMobileTelephonyCorporateAccountDtoValidator>();
            services.AddScoped<IValidator<CreateMobileTelephonyAccessoryDto>, CreateMobileTelephonyAccessoryDtoValidator>();
    
            services.AddScoped<IValidator<CreateYardBayTerminalDto>, CreateYardBayTerminalValidator>();
            services.AddScoped<IValidator<UpdateYardBayTerminalDto>, UpdateYardBayTerminalValidator>();
            services.AddScoped<IValidator<CreateYardBaySlotDto>, CreateYardBaySlotValidator>();
            services.AddScoped<IValidator<UpdateYardBaySlotDto>, UpdateYardBaySlotValidator>();
            services.AddScoped<IValidator<AssignSlotOccupantDto>, AssignSlotOccupantValidator>();
            services.AddScoped<IValidator<CreateYardGateAccessDto>, CreateYardGateAccessValidator>();
            services.AddScoped<IValidator<CreateYardMovementOrderDto>, CreateYardMovementOrderValidator>();
            services.AddScoped<IValidator<StartMovementOrderDto>, StartMovementOrderValidator>();
            services.AddScoped<IValidator<CompleteMovementOrderDto>, CompleteMovementOrderValidator>();
            services.AddScoped<IValidator<CreateYardManeuverRateDto>, CreateYardManeuverRateValidator>();
    
            services.AddScoped<IValidator<CreateHighwayTollBoothDto>, CreateHighwayTollBoothValidator>();
            services.AddScoped<IValidator<UpdateHighwayTollBoothDto>, UpdateHighwayTollBoothValidator>();
            services.AddScoped<IValidator<CreateElectronicTollTagDto>, CreateElectronicTollTagValidator>();
            services.AddScoped<IValidator<UpdateElectronicTollTagDto>, UpdateElectronicTollTagValidator>();
            services.AddScoped<IValidator<CreateTollRouteConfigDto>, CreateTollRouteConfigValidator>();
            services.AddScoped<IValidator<UpdateTollRouteConfigDto>, UpdateTollRouteConfigValidator>();
            services.AddScoped<IValidator<CreateTollCrossRecordDto>, CreateTollCrossRecordValidator>();
            services.AddScoped<IValidator<ReconcileTollCrossDto>, ReconcileTollCrossValidator>();
            services.AddScoped<IValidator<AssociateSatInvoiceUuidDto>, AssociateSatInvoiceUuidValidator>();
            services.AddScoped<IValidator<CreateTollDisputeClaimDto>, CreateTollDisputeClaimValidator>();
            services.AddScoped<IValidator<ResolveTollDisputeClaimDto>, ResolveTollDisputeClaimValidator>();
            services.AddScoped<IValidator<SaveLegacyTollBoothRequest>, SaveLegacyTollBoothRequestValidator>();
            services.AddScoped<IValidator<SaveUnreconciledTollCrossRequest>, SaveUnreconciledTollCrossRequestValidator>();
        return services;
    }
}
