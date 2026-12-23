using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Features.CreditNotesAndRep.Dtos;
using Vortex.Application.Features.CreditNotesAndRep.Validators;
using Vortex.Application.Features.FreightBilling.Dtos;
using Vortex.Application.Features.FreightBilling.Validators;
using Vortex.Application.Features.VendorAccountsPayable.Dtos;
using Vortex.Application.Features.VendorAccountsPayable.Validators;
using Vortex.Application.Validators;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Infrastructure;

public static partial class DependencyInjection
{
    internal static IServiceCollection AddFeatureServicesPart03(this IServiceCollection services)
    {
    
            services.AddScoped<IValidator<CreateSavingsFundCycleDto>, CreateSavingsFundCycleValidator>();
            services.AddScoped<IValidator<UpdateSavingsFundCycleDto>, UpdateSavingsFundCycleValidator>();
            services.AddScoped<IValidator<EnrollEmployeeSavingsAccountDto>, EnrollEmployeeSavingsAccountValidator>();
            services.AddScoped<IValidator<UpdateEmployeeSavingsAccountDto>, UpdateEmployeeSavingsAccountValidator>();
            services.AddScoped<IValidator<CreateSavingsBeneficiaryDto>, CreateSavingsBeneficiaryValidator>();
            services.AddScoped<IValidator<CreateSavingsContributionDto>, CreateSavingsContributionValidator>();
            services.AddScoped<IValidator<RequestSavingsLoanDto>, RequestSavingsLoanValidator>();
            services.AddScoped<IValidator<AuthorizeSavingsLoanDto>, AuthorizeSavingsLoanValidator>();
            services.AddScoped<IValidator<DisburseSavingsLoanDto>, DisburseSavingsLoanValidator>();
            services.AddScoped<IValidator<RecordSavingsLoanPaymentDto>, RecordSavingsLoanPaymentValidator>();
    
            services.AddScoped<IValidator<CreateYardTireDto>, CreateYardTireValidator>();
            services.AddScoped<IValidator<UpdateYardTireDto>, UpdateYardTireValidator>();
            services.AddScoped<IValidator<MountYardTireDto>, MountYardTireValidator>();
            services.AddScoped<IValidator<DismountYardTireDto>, DismountYardTireValidator>();
            services.AddScoped<IValidator<RecordMillimeterInspectionDto>, RecordMillimeterInspectionValidator>();
            services.AddScoped<IValidator<ExecuteYardTireRotationDto>, ExecuteYardTireRotationValidator>();
            services.AddScoped<IValidator<CreateRetreadShipmentDto>, CreateRetreadShipmentValidator>();
            services.AddScoped<IValidator<ReceiveRetreadOrderDto>, ReceiveRetreadOrderValidator>();
            services.AddScoped<IValidator<RecordScrapDisposalDto>, RecordScrapDisposalValidator>();
    
            services.AddScoped<IValidator<PreTripInspectionItemDto>, PreTripInspectionItemValidator>();
            services.AddScoped<IValidator<RegisterPreTripInspectionDto>, RegisterPreTripInspectionValidator>();
            services.AddScoped<IValidator<RegisterSecurity17PointInspectionDto>, RegisterSecurity17PointInspectionValidator>();
            services.AddScoped<IValidator<CreateSafetyChecklistTemplateDto>, CreateSafetyChecklistTemplateValidator>();
            services.AddScoped<IValidator<ExecuteOperationalSafetyChecklistDto>, ExecuteOperationalSafetyChecklistValidator>();
            services.AddScoped<IValidator<CreateVehicleSafetyEquipmentDto>, CreateVehicleSafetyEquipmentValidator>();
    
            services.AddScoped<IValidator<CreatePettyCashFundDto>, CreatePettyCashFundValidator>();
            services.AddScoped<IValidator<UpdatePettyCashFundDto>, UpdatePettyCashFundValidator>();
            services.AddScoped<IValidator<RegisterPettyCashTransactionDto>, RegisterPettyCashTransactionValidator>();
            services.AddScoped<IValidator<AuthorizePettyCashTransactionDto>, AuthorizePettyCashTransactionValidator>();
            services.AddScoped<IValidator<RequestPettyCashReplenishmentDto>, RequestPettyCashReplenishmentValidator>();
            services.AddScoped<IValidator<DisbursePettyCashReplenishmentDto>, DisbursePettyCashReplenishmentValidator>();
            services.AddScoped<IValidator<CreatePettyCashExpenseCategoryDto>, CreatePettyCashExpenseCategoryValidator>();
            services.AddScoped<IValidator<ExecutePettyCashAuditCountDto>, ExecutePettyCashAuditCountValidator>();
            services.AddScoped<IValidator<VerifyExpenseProofDto>, VerifyExpenseProofValidator>();
            services.AddScoped<IValidator<ReviewComprobacionDto>, ReviewComprobacionValidator>();
            services.AddScoped<IValidator<GeneratePettyCashBankLayoutDto>, GeneratePettyCashBankLayoutValidator>();
            services.AddScoped<IValidator<UploadPettyCashEvidenceDto>, UploadPettyCashEvidenceValidator>();
            services.AddScoped<IValidator<SavePettyCashFundLegacyRequest>, SavePettyCashFundLegacyRequestValidator>();
            services.AddScoped<IValidator<IncreasePettyCashFundAmountRequest>, IncreasePettyCashFundAmountRequestValidator>();
    
            services.AddScoped<IValidator<CreateEmployeeVacationBalanceDto>, CreateEmployeeVacationBalanceDtoValidator>();
            services.AddScoped<IValidator<SubmitVacationRequestDto>, SubmitVacationRequestDtoValidator>();
            services.AddScoped<IValidator<ApproveVacationRequestDto>, ApproveVacationRequestDtoValidator>();
            services.AddScoped<IValidator<RegisterLaborIncidentDto>, RegisterLaborIncidentDtoValidator>();
            services.AddScoped<IValidator<RegisterMedicalDisabilityDto>, RegisterMedicalDisabilityDtoValidator>();
            services.AddScoped<IValidator<CalculateAnnualBonusDto>, CalculateAnnualBonusDtoValidator>();
            services.AddScoped<IValidator<CalculateProfitSharingDto>, CalculateProfitSharingDtoValidator>();
    
            services.AddScoped<IValidator<CalculateSeveranceSettlementDto>, CalculateSeveranceSettlementDtoValidator>();
            services.AddScoped<IValidator<ApproveSeveranceSettlementDto>, ApproveSeveranceSettlementDtoValidator>();
            services.AddScoped<IValidator<DisburseSeveranceSettlementDto>, DisburseSeveranceSettlementDtoValidator>();
            services.AddScoped<IValidator<AddSeveranceDeductionDto>, AddSeveranceDeductionDtoValidator>();
            services.AddScoped<IValidator<ScheduleCfcrlAgreementDto>, ScheduleCfcrlAgreementDtoValidator>();
            services.AddScoped<IValidator<UpdateCfcrlAgreementStatusDto>, UpdateCfcrlAgreementStatusDtoValidator>();
    
            services.AddScoped<IValidator<CreateIndustrialDiningFacilityDto>, CreateIndustrialDiningFacilityDtoValidator>();
            services.AddScoped<IValidator<CreateMealServiceShiftDto>, CreateMealServiceShiftDtoValidator>();
            services.AddScoped<IValidator<IssueMealVoucherDto>, IssueMealVoucherDtoValidator>();
            services.AddScoped<IValidator<RedeemMealVoucherDto>, RedeemMealVoucherDtoValidator>();
            services.AddScoped<IValidator<RegisterMealConsumptionDto>, RegisterMealConsumptionDtoValidator>();
            services.AddScoped<IValidator<GenerateCateringSettlementDto>, GenerateCateringSettlementDtoValidator>();
            services.AddScoped<IValidator<ApproveCateringSettlementDto>, ApproveCateringSettlementDtoValidator>();
    
            services.AddScoped<IValidator<CreateUniformPpeItemRequest>, CreateUniformPpeItemValidator>();
            services.AddScoped<IValidator<UpdateUniformPpeItemRequest>, UpdateUniformPpeItemValidator>();
            services.AddScoped<IValidator<SaveEmployeeUniformProfileRequest>, SaveEmployeeUniformProfileValidator>();
            services.AddScoped<IValidator<CreateUniformIssuanceOrderRequest>, CreateUniformIssuanceOrderValidator>();
            services.AddScoped<IValidator<CreateUniformReturnRecordRequest>, CreateUniformReturnRecordValidator>();
    
            services.AddScoped<IValidator<CreateTrainingCourseRequest>, CreateTrainingCourseRequestValidator>();
            services.AddScoped<IValidator<CreateTrainingModuleSessionRequest>, CreateTrainingModuleSessionRequestValidator>();
            services.AddScoped<IValidator<CreateCourseEnrollmentRequest>, CreateCourseEnrollmentRequestValidator>();
            services.AddScoped<IValidator<RecordCourseAttendanceAndScoreRequest>, RecordCourseAttendanceAndScoreRequestValidator>();
            services.AddScoped<IValidator<IssueDc3CertificateRequest>, IssueDc3CertificateRequestValidator>();
            services.AddScoped<IValidator<SaveEmployeeTrainingProfileRequest>, SaveEmployeeTrainingProfileRequestValidator>();
            services.AddScoped<IValidator<RegisterOperatorTrainingRequest>, RegisterOperatorTrainingRequestValidator>();
    
            services.AddScoped<IValidator<CreateEmployeeSocialSecurityProfileRequest>, CreateEmployeeSocialSecurityProfileRequestValidator>();
            services.AddScoped<IValidator<CreateSocialSecurityMovementRequest>, CreateSocialSecurityMovementRequestValidator>();
            services.AddScoped<IValidator<CreateImssMedicalDisabilityRequest>, CreateImssMedicalDisabilityRequestValidator>();
            services.AddScoped<IValidator<CreateInfonavitLoanRetentionRequest>, CreateInfonavitLoanRetentionRequestValidator>();
            services.AddScoped<IValidator<CreateFonacotRetentionCreditRequest>, CreateFonacotRetentionCreditRequestValidator>();
            services.AddScoped<IValidator<GenerateSocialSecurityTaxReportRequest>, GenerateSocialSecurityTaxReportRequestValidator>();
    
            services.AddScoped<IValidator<CreateToolEquipmentCategoryRequest>, CreateToolEquipmentCategoryRequestValidator>();
            services.AddScoped<IValidator<UpdateToolEquipmentCategoryRequest>, UpdateToolEquipmentCategoryRequestValidator>();
            services.AddScoped<IValidator<CreateToolEquipmentItemRequest>, CreateToolEquipmentItemRequestValidator>();
            services.AddScoped<IValidator<UpdateToolEquipmentItemRequest>, UpdateToolEquipmentItemRequestValidator>();
            services.AddScoped<IValidator<CreateToolEquipmentAssignmentRequest>, CreateToolEquipmentAssignmentRequestValidator>();
            services.AddScoped<IValidator<ReturnToolEquipmentAssignmentRequest>, ReturnToolEquipmentAssignmentRequestValidator>();
            services.AddScoped<IValidator<TransferCustodyRequest>, TransferCustodyRequestValidator>();
            services.AddScoped<IValidator<CreateVehicleAccessoryAuditRequest>, CreateVehicleAccessoryAuditRequestValidator>();
    
            services.AddScoped<IValidator<CreateOrUpdateVacationLeaveBalanceRequest>, CreateOrUpdateVacationLeaveBalanceRequestValidator>();
            services.AddScoped<IValidator<CreateVacationLeaveRequestDto>, CreateVacationLeaveRequestDtoValidator>();
            services.AddScoped<IValidator<ApproveVacationLeaveRequestDto>, ApproveVacationLeaveRequestDtoValidator>();
            services.AddScoped<IValidator<RejectVacationLeaveRequestDto>, RejectVacationLeaveRequestDtoValidator>();
            services.AddScoped<IValidator<CreateVacationNonTakenSettlementRequest>, CreateVacationNonTakenSettlementRequestValidator>();
            services.AddScoped<IValidator<CreateWorkIncidentTypeRequest>, CreateWorkIncidentTypeRequestValidator>();
            services.AddScoped<IValidator<CreateEmployeeWorkIncidentRequest>, CreateEmployeeWorkIncidentRequestValidator>();
            services.AddScoped<IValidator<CreateOfficialHolidayRequest>, CreateOfficialHolidayRequestValidator>();
    
            services.AddScoped<IValidator<CreateLoanAgreementTypeDto>, CreateLoanAgreementTypeValidator>();
            services.AddScoped<IValidator<CreatePersonalLoanRequestDto>, CreatePersonalLoanRequestValidator>();
            services.AddScoped<IValidator<SimulateLoanScheduleDto>, SimulateLoanScheduleValidator>();
            services.AddScoped<IValidator<ApprovePersonalLoanDto>, ApprovePersonalLoanValidator>();
            services.AddScoped<IValidator<RejectPersonalLoanDto>, RejectPersonalLoanValidator>();
            services.AddScoped<IValidator<RecordInstallmentPaymentDto>, RecordInstallmentPaymentValidator>();
            services.AddScoped<IValidator<CreateSalaryAdvanceDto>, CreateSalaryAdvanceValidator>();
            services.AddScoped<IValidator<ExecuteLoanSettlementDto>, ExecuteLoanSettlementValidator>();
    
            services.AddScoped<IValidator<CreateTransferCrossingDto>, CreateTransferCrossingValidator>();
            services.AddScoped<IValidator<UpdateTransferCrossingStatusDto>, UpdateTransferCrossingStatusValidator>();
            services.AddScoped<IValidator<AddTransferCheckpointDto>, AddTransferCheckpointValidator>();
            services.AddScoped<IValidator<CreateBridgeCrossingTariffDto>, CreateBridgeCrossingTariffValidator>();
            services.AddScoped<IValidator<CreateCustomsManeuverVoucherDto>, CreateCustomsManeuverVoucherValidator>();
            services.AddScoped<IValidator<AuthorizeManeuverVoucherDto>, AuthorizeManeuverVoucherValidator>();
            services.AddScoped<IValidator<CancelManeuverVoucherDto>, CancelManeuverVoucherValidator>();
            services.AddScoped<IValidator<CreateManeuverVoucherReconciliationDto>, CreateManeuverVoucherReconciliationValidator>();
    
            services.AddScoped<IValidator<CreateFreightOrderDto>, CreateFreightOrderValidator>();
            services.AddScoped<IValidator<UpdateFreightOrderStatusDto>, UpdateFreightOrderStatusValidator>();
            services.AddScoped<IValidator<AssignFreightOrderToDispatchDto>, AssignFreightOrderToDispatchValidator>();
            services.AddScoped<IValidator<MarkFreightOrderDeliveredDto>, MarkFreightOrderDeliveredValidator>();
            services.AddScoped<IValidator<InvoiceFreightOrderDto>, InvoiceFreightOrderValidator>();
            services.AddScoped<IValidator<AddFreightOrderProductDto>, AddFreightOrderProductValidator>();
            services.AddScoped<IValidator<AddFreightOrderChargeDto>, AddFreightOrderChargeValidator>();
            services.AddScoped<IValidator<CloneFreightOrderDto>, CloneFreightOrderValidator>();
    
            services.AddScoped<IValidator<CreateCartaPorteComprobanteDto>, CreateCartaPorteComprobanteDtoValidator>();
            services.AddScoped<IValidator<UpdateCartaPorteStatusDto>, UpdateCartaPorteStatusDtoValidator>();
            services.AddScoped<IValidator<AddCartaPorteLocationDto>, AddCartaPorteLocationDtoValidator>();
            services.AddScoped<IValidator<AddCartaPorteStretchDto>, AddCartaPorteStretchDtoValidator>();
            services.AddScoped<IValidator<AddCartaPorteGoodItemDto>, AddCartaPorteGoodItemDtoValidator>();
            services.AddScoped<IValidator<StampCartaPorte31Dto>, StampCartaPorteDtoValidator>();
            services.AddScoped<IValidator<CancelCartaPorte31Dto>, CancelCartaPorteDtoValidator>();
            services.AddScoped<IValidator<ReorderCartaPorteStretchesDto>, ReorderCartaPorteStretchesDtoValidator>();
    
            services.AddScoped<IValidator<CreateExtraordinaryExpenseDto>, CreateExtraordinaryExpenseValidator>();
            services.AddScoped<IValidator<AuthorizeExtraordinaryExpenseDto>, AuthorizeExtraordinaryExpenseValidator>();
            services.AddScoped<IValidator<BatchAuthorizeExpensesDto>, BatchAuthorizeExpensesValidator>();
            services.AddScoped<IValidator<CreateManeuverVoucherDto>, CreateExtraordinaryManeuverVoucherValidator>();
            services.AddScoped<IValidator<AuthorizeExtraordinaryManeuverVoucherDto>, AuthorizeExtraordinaryManeuverVoucherValidator>();
            services.AddScoped<IValidator<GenerateExpenseReceiptDto>, GenerateExpenseReceiptValidator>();
            services.AddScoped<IValidator<CreateManeuverReconciliationDto>, CreateManeuverReconciliationValidator>();
            services.AddScoped<IValidator<SaveExpenseConceptCatalogDto>, SaveExpenseConceptCatalogValidator>();
    
            services.AddScoped<IValidator<CreateTripDispatchAuthorizationDto>, CreateTripDispatchAuthorizationValidator>();
            services.AddScoped<IValidator<AuthorizeTripDispatchDto>, AuthorizeTripDispatchValidator>();
            services.AddScoped<IValidator<ReleaseTripDispatchDto>, ReleaseTripDispatchValidator>();
            services.AddScoped<IValidator<SaveDispatchDocumentRequirementDto>, SaveDispatchDocumentRequirementValidator>();
            services.AddScoped<IValidator<AddTripRouteStretchDto>, AddTripRouteStretchValidator>();
            services.AddScoped<IValidator<ReportDispatchExceptionDto>, ReportDispatchExceptionValidator>();
            services.AddScoped<IValidator<RegisterYardExpressDepartureDto>, RegisterYardExpressDepartureValidator>();
    
            services.AddScoped<IValidator<CreateFuelVoucherDto>, CreateFuelVoucherValidator>();
            services.AddScoped<IValidator<AuthorizeFuelVoucherDto>, AuthorizeFuelVoucherValidator>();
            services.AddScoped<IValidator<CancelFuelVoucherDto>, CancelFuelVoucherValidator>();
            services.AddScoped<IValidator<RegisterFuelChargeDto>, RegisterFuelChargeValidator>();
            services.AddScoped<IValidator<ImportFuelLayoutBatchDto>, ImportFuelLayoutBatchValidator>();
            services.AddScoped<IValidator<ReconcileFuelChargeDto>, ReconcileFuelChargeValidator>();
            services.AddScoped<IValidator<DisperseFuelToSettlementDto>, DisperseFuelToSettlementValidator>();
            services.AddScoped<IValidator<CreateFuelStationDto>, CreateFuelStationValidator>();
            services.AddScoped<IValidator<SaveLegacyDieselChargeRequest>, SaveLegacyDieselChargeRequestValidator>();
    
            services.AddScoped<IValidator<CreateDriverPayrollSettlementDto>, CreateDriverPayrollSettlementDtoValidator>();
            services.AddScoped<IValidator<AuthorizeDriverPayrollSettlementDto>, AuthorizeDriverPayrollSettlementDtoValidator>();
            services.AddScoped<IValidator<RevokeDriverPayrollSettlementDto>, RevokeDriverPayrollSettlementDtoValidator>();
            services.AddScoped<IValidator<CancelDriverPayrollSettlementDto>, CancelDriverPayrollSettlementDtoValidator>();
            services.AddScoped<IValidator<AddSettlementBonusDto>, AddSettlementBonusDtoValidator>();
            services.AddScoped<IValidator<AddSettlementExpenseDto>, AddSettlementExpenseDtoValidator>();
            services.AddScoped<IValidator<AuditSettlementDocumentDto>, AuditSettlementDocumentDtoValidator>();
            services.AddScoped<IValidator<GenerateBankBatchDto>, GenerateBankBatchDtoValidator>();
    
            services.AddScoped<IValidator<CreateCommercialPricingQuotationDto>, CreateCommercialPricingQuotationValidator>();
            services.AddScoped<IValidator<CalculateRoutePricingQuoteDto>, CalculateRoutePricingQuoteValidator>();
            services.AddScoped<IValidator<AuthorizeCommercialQuotationDto>, AuthorizeCommercialQuotationValidator>();
            services.AddScoped<IValidator<ConvertToCommercialAgreementDto>, ConvertToCommercialAgreementValidator>();
            services.AddScoped<IValidator<RejectCommercialQuotationDto>, RejectCommercialQuotationValidator>();
            services.AddScoped<IValidator<CreatePricingRateConfigDto>, CreatePricingRateConfigValidator>();
            services.AddScoped<IValidator<CreateCommercialManeuverRateDto>, CreateCommercialManeuverRateValidator>();
            services.AddScoped<IValidator<CreateQuotationClauseDto>, CreateQuotationClauseValidator>();
    
            services.AddScoped<IValidator<CreateFreightInvoiceCommand>, CreateFreightInvoiceCommandValidator>();
            services.AddScoped<IValidator<StampFreightInvoiceCommand>, StampFreightInvoiceCommandValidator>();
            services.AddScoped<IValidator<CancelFreightInvoiceCommand>, CancelFreightInvoiceCommandValidator>();
            services.AddScoped<IValidator<InjectAddendaCommand>, InjectAddendaCommandValidator>();
            services.AddScoped<IValidator<UpdateFreightBillingConfigCommand>, UpdateFreightBillingConfigCommandValidator>();
    
            services.AddScoped<IValidator<CreateCreditNoteCommand>, CreateCreditNoteCommandValidator>();
            services.AddScoped<IValidator<ApplyCreditNoteToInvoiceCommand>, ApplyCreditNoteToInvoiceCommandValidator>();
            services.AddScoped<IValidator<AuthorizeCreditNoteCommand>, AuthorizeCreditNoteCommandValidator>();
            services.AddScoped<IValidator<CreatePaymentReceiptCommand>, CreatePaymentReceiptCommandValidator>();
            services.AddScoped<IValidator<StampCreditNoteCommand>, StampCreditNoteCommandValidator>();
            services.AddScoped<IValidator<StampPaymentReceiptCommand>, StampPaymentReceiptCommandValidator>();
    
            services.AddScoped<IValidator<CreateVendorInvoiceCommand>, CreateVendorInvoiceValidator>();
            services.AddScoped<IValidator<AuthorizeVendorPaymentCommand>, AuthorizeVendorPaymentValidator>();
            services.AddScoped<IValidator<ApplyNeteoCommand>, ApplyNeteoValidator>();
            services.AddScoped<IValidator<CreateVendorAdvanceCommand>, CreateVendorAdvanceValidator>();
        return services;
    }
}
