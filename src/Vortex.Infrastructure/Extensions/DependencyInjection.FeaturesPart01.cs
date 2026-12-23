using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Vortex.Application.Dtos;
using Vortex.Application.Interfaces;
using Vortex.Application.Services;
using Vortex.Application.Validators;
using Vortex.Domain.Policies;
using Vortex.Infrastructure.Policies;
using Vortex.Infrastructure.Services;

namespace Vortex.Infrastructure;

public static partial class DependencyInjection
{
    internal static IServiceCollection AddFeatureServicesPart01(this IServiceCollection services)
    {
            services.AddTransient<DefaultTrailerAirBrakeAndSuspensionPolicy>();
            services.AddTransient<StrictProfileTrailerAirBrakeAndSuspensionPolicy>();
            services.AddScoped<ITrailerAirBrakeAndSuspensionPolicy, DefaultTrailerAirBrakeAndSuspensionPolicy>();
            services.AddScoped<ITrailerAirBrakeAndSuspensionPolicy, StrictProfileTrailerAirBrakeAndSuspensionPolicy>();
            services.AddScoped<ITrailerAirBrakeAndSuspensionService, TrailerAirBrakeAndSuspensionService>();
    
            services.AddScoped<IValidator<CreateTrailerBrakeOrderRequest>, CreateTrailerBrakeOrderRequestValidator>();
            services.AddScoped<IValidator<CreateAirBrakeInspectionRequest>, CreateAirBrakeInspectionRequestValidator>();
            services.AddScoped<IValidator<CreateSuspensionCalibrationRequest>, CreateSuspensionCalibrationRequestValidator>();
            services.AddScoped<IValidator<CreatePneumaticValveConfigRequest>, CreatePneumaticValveConfigRequestValidator>();
            services.AddScoped<IValidator<CreateNom068CertificationRequest>, CreateNom068CertificationRequestValidator>();
    
            services.AddTransient<DefaultIsoDocumentPolicy>();
            services.AddTransient<StrictProfileIsoDocumentPolicy>();
            services.AddScoped<IIsoDocumentManagementPolicy, DefaultIsoDocumentPolicy>();
            services.AddScoped<IIsoDocumentManagementPolicy, StrictProfileIsoDocumentPolicy>();
            services.AddScoped<IIsoQualityDocumentService, IsoQualityDocumentService>();
    
            services.AddTransient<DefaultCustomerPaymentApplicationPolicy>();
            services.AddTransient<StrictProfileCustomerPaymentApplicationPolicy>();
            services.AddScoped<ICustomerPaymentApplicationPolicy, DefaultCustomerPaymentApplicationPolicy>();
            services.AddScoped<ICustomerPaymentApplicationPolicy, StrictProfileCustomerPaymentApplicationPolicy>();
            services.AddScoped<ICustomerPaymentApplicationService, CustomerPaymentApplicationService>();
    
            services.AddTransient<DefaultTrailerInterchangePolicy>();
            services.AddTransient<StrictProfileTrailerInterchangePolicy>();
            services.AddScoped<ITrailerInterchangePolicy, DefaultTrailerInterchangePolicy>();
            services.AddScoped<ITrailerInterchangePolicy, StrictProfileTrailerInterchangePolicy>();
            services.AddScoped<ITrailerInterchangeService, TrailerInterchangeService>();
    
            services.AddScoped<IValidator<CreateTrailerLineOwnerDto>, CreateTrailerLineOwnerValidator>();
            services.AddScoped<IValidator<CreateTrailerInterchangeDto>, CreateTrailerInterchangeValidator>();
            services.AddScoped<IValidator<AddTrailerDamageDto>, AddTrailerDamageValidator>();
            services.AddScoped<IValidator<RegisterYardMovementDto>, RegisterYardMovementValidator>();
            services.AddScoped<IValidator<RegisterAuthorizedTractorDto>, RegisterAuthorizedTractorValidator>();
    
            services.AddTransient<DefaultAccountingBudgetAndXmlLedgerPolicy>();
            services.AddTransient<StrictProfileAccountingBudgetAndXmlLedgerPolicy>();
            services.AddScoped<IAccountingBudgetAndXmlLedgerPolicy, DefaultAccountingBudgetAndXmlLedgerPolicy>();
            services.AddScoped<IAccountingBudgetAndXmlLedgerPolicy, StrictProfileAccountingBudgetAndXmlLedgerPolicy>();
            services.AddScoped<IAccountingBudgetAndXmlLedgerService, AccountingBudgetAndXmlLedgerService>();
    
            services.AddScoped<IValidator<CreateAccountingAnnualBudgetDto>, CreateAccountingAnnualBudgetValidator>();
            services.AddScoped<IValidator<CreateOrUpdatePeriodBalanceDto>, CreateOrUpdatePeriodBalanceValidator>();
            services.AddScoped<IValidator<GenerateSatElectronicXmlDto>, GenerateSatElectronicXmlValidator>();
            services.AddScoped<IValidator<ExecutePolicyRegenerationBatchDto>, ExecutePolicyRegenerationBatchValidator>();
    
            services.AddTransient<DefaultBankingPolicy>();
            services.AddTransient<StrictProfileBankingPolicy>();
            services.AddScoped<IBankingAndReconciliationPolicy, DefaultBankingPolicy>();
            services.AddScoped<IBankingAndReconciliationPolicy, StrictProfileBankingPolicy>();
            services.AddScoped<IBankingAndReconciliationService, BankingAndReconciliationService>();
    
            services.AddScoped<IValidator<UpsertBankingInstitutionDto>, UpsertBankingInstitutionValidator>();
            services.AddScoped<IValidator<UpsertCorporateBankAccountDto>, UpsertCorporateBankAccountValidator>();
            services.AddScoped<IValidator<ExecuteInterbankTransferDto>, ExecuteInterbankTransferValidator>();
            services.AddScoped<IValidator<RegisterTreasuryMovementDto>, RegisterTreasuryMovementValidator>();
            services.AddScoped<IValidator<OpenBankReconciliationPeriodDto>, OpenBankReconciliationPeriodValidator>();
    
            services.AddTransient<DefaultFixedAssetPolicy>();
            services.AddTransient<StrictProfileFixedAssetPolicy>();
            services.AddScoped<IFixedAssetManagementPolicy, DefaultFixedAssetPolicy>();
            services.AddScoped<IFixedAssetManagementPolicy, StrictProfileFixedAssetPolicy>();
            services.AddScoped<IFixedAssetManagementService, FixedAssetManagementService>();
    
            services.AddScoped<IValidator<CreateFixedAssetTypeRequest>, CreateFixedAssetTypeValidator>();
            services.AddScoped<IValidator<CreateFixedAssetInvoiceConceptRequest>, CreateFixedAssetInvoiceConceptValidator>();
            services.AddScoped<IValidator<CreateFixedAssetDisposalInvoiceRequest>, CreateFixedAssetDisposalInvoiceValidator>();
            services.AddScoped<IValidator<RegisterFixedAssetAcquisitionInvoiceRequest>, RegisterFixedAssetAcquisitionInvoiceValidator>();
            services.AddScoped<IValidator<GenerateMonthlyDepreciationRequest>, GenerateMonthlyDepreciationValidator>();
    
            services.AddTransient<SpecializedPayrollDefaultPolicy>();
            services.AddTransient<SpecializedPayrollSpecializedPolicy>();
            services.AddScoped<ISpecializedPayrollPolicy, SpecializedPayrollDefaultPolicy>();
            services.AddScoped<ISpecializedPayrollPolicy, SpecializedPayrollSpecializedPolicy>();
            services.AddScoped<ISpecializedPayrollService, SpecializedPayrollService>();
    
            services.AddScoped<IValidator<CalculateYearEndBonusRequest>, CalculateYearEndBonusRequestValidator>();
            services.AddScoped<IValidator<CalculatePtuBatchRequest>, CalculatePtuBatchRequestValidator>();
            services.AddScoped<IValidator<RegisterCourtOrderedAlimonyRequest>, RegisterCourtOrderedAlimonyRequestValidator>();
            services.AddScoped<IValidator<RegisterFonacotCreditRequest>, RegisterFonacotCreditRequestValidator>();
            services.AddScoped<IValidator<CreatePayrollProvisionRuleRequest>, CreatePayrollProvisionRuleRequestValidator>();
            services.AddScoped<IValidator<UpsertStatePayrollTaxRateRequest>, UpsertStatePayrollTaxRateRequestValidator>();
    
            services.AddTransient<PayrollFiscalDefaultPolicy>();
            services.AddTransient<PayrollFiscalSpecializedPolicy>();
            services.AddScoped<IPayrollFiscalPolicy, PayrollFiscalDefaultPolicy>();
            services.AddScoped<IPayrollFiscalPolicy, PayrollFiscalSpecializedPolicy>();
            services.AddScoped<IPayrollFiscalService, PayrollFiscalService>();
    
            services.AddScoped<IValidator<UpsertTaxBracketRequest>, UpsertTaxBracketRequestValidator>();
            services.AddScoped<IValidator<UpdateSocialSecurityRateRequest>, UpdateSocialSecurityRateRequestValidator>();
            services.AddScoped<IValidator<UpsertStatutoryReferenceRequest>, UpsertStatutoryReferenceRequestValidator>();
            services.AddScoped<IValidator<CalculateBimonthlyVariabilityRequest>, CalculateBimonthlyVariabilityRequestValidator>();
            services.AddScoped<IValidator<GenerateSuaMovementBatchRequest>, GenerateSuaMovementBatchRequestValidator>();
            services.AddScoped<IValidator<SalaryCalculatorRequest>, SalaryCalculatorRequestValidator>();
    
            services.AddTransient<SpecializedOperationsPayrollStandardPolicy>();
            services.AddTransient<SpecializedOperationsPayrollSpecializedPolicy>();
            services.AddScoped<ISpecializedOperationsPayrollPolicy, SpecializedOperationsPayrollStandardPolicy>();
            services.AddScoped<ISpecializedOperationsPayrollPolicy, SpecializedOperationsPayrollSpecializedPolicy>();
            services.AddScoped<ISpecializedOperationsPayrollService, SpecializedOperationsPayrollService>();
    
            services.AddScoped<IValidator<CreateOperatorSchoolPeriodRequest>, CreateOperatorSchoolPeriodValidator>();
            services.AddScoped<IValidator<UpsertOperatorSchoolTariffRequest>, UpsertOperatorSchoolTariffValidator>();
            services.AddScoped<IValidator<CalculateCadetPayrollRequest>, CalculateCadetPayrollValidator>();
            services.AddScoped<IValidator<CreateCargoLashingPeriodRequest>, CreateCargoLashingPeriodValidator>();
            services.AddScoped<IValidator<UpsertCargoLashingTariffRequest>, UpsertCargoLashingTariffValidator>();
            services.AddScoped<IValidator<CalculateCargoLashingPayrollRequest>, CalculateCargoLashingPayrollValidator>();
            services.AddScoped<IValidator<UpsertProductivityBonusRequest>, UpsertProductivityBonusValidator>();
            services.AddScoped<IValidator<UpsertBenefitPackageRequest>, UpsertBenefitPackageValidator>();
            services.AddScoped<IValidator<UpsertFleetGroupDeductionRequest>, UpsertFleetGroupDeductionValidator>();
            services.AddScoped<IValidator<CreateExtraordinaryReceiptRequest>, CreateExtraordinaryReceiptValidator>();
    
            services.AddTransient<PayrollIncidentsDefaultPolicy>();
            services.AddTransient<PayrollIncidentsSpecializedPolicy>();
            services.AddScoped<IPayrollIncidentsPolicy, PayrollIncidentsDefaultPolicy>();
            services.AddScoped<IPayrollIncidentsPolicy, PayrollIncidentsSpecializedPolicy>();
            services.AddScoped<IPayrollIncidentsService, PayrollIncidentsService>();
    
            services.AddScoped<IValidator<CreatePayrollIncidentTypeRequest>, CreatePayrollIncidentTypeRequestValidator>();
            services.AddScoped<IValidator<UpdatePayrollIncidentTypeRequest>, UpdatePayrollIncidentTypeRequestValidator>();
            services.AddScoped<IValidator<CreateClientOperationalIncidentTypeRequest>, CreateClientOperationalIncidentTypeRequestValidator>();
            services.AddScoped<IValidator<UpsertIncidentAuthorizationEmailRuleRequest>, UpsertIncidentAuthorizationEmailRuleRequestValidator>();
            services.AddScoped<IValidator<UpsertAguinaldoIncidentImpactConfigRequest>, UpsertAguinaldoIncidentImpactConfigRequestValidator>();
            services.AddScoped<IValidator<CreateIndividualScheduledBonusDeductionRequest>, CreateIndividualScheduledBonusDeductionRequestValidator>();
            services.AddScoped<IValidator<ApplyIndividualAdjustmentRequest>, ApplyIndividualAdjustmentRequestValidator>();
            services.AddScoped<IValidator<ProcessPayrollLayoutRequest>, ProcessPayrollLayoutRequestValidator>();
            services.AddScoped<IValidator<CreateNonFiscalTreasuryDisbursementRequest>, CreateNonFiscalTreasuryDisbursementRequestValidator>();
    
            services.AddTransient<SeveranceSettlementDefaultPolicy>();
            services.AddTransient<SeveranceSettlementSpecializedPolicy>();
            services.AddScoped<ISeveranceSettlementPolicy, SeveranceSettlementDefaultPolicy>();
            services.AddScoped<ISeveranceSettlementPolicy, SeveranceSettlementSpecializedPolicy>();
            services.AddScoped<ISeveranceSettlementService, SeveranceSettlementService>();
    
            services.AddScoped<IValidator<CreateEmployeeTerminationCauseRequest>, CreateEmployeeTerminationCauseRequestValidator>();
            services.AddScoped<IValidator<CreateEmployeeTerminationRequest>, CreateEmployeeTerminationRequestValidator>();
            services.AddScoped<IValidator<AuthorizeEmployeeTerminationRequest>, AuthorizeEmployeeTerminationRequestValidator>();
            services.AddScoped<IValidator<CalculateEmployeeSeveranceRequest>, CalculateEmployeeSeveranceRequestValidator>();
            services.AddScoped<IValidator<AuthorizeEmployeeSeveranceRequest>, AuthorizeEmployeeSeveranceRequestValidator>();
            services.AddScoped<IValidator<CreateSeveranceDisbursementRequest>, CreateSeveranceDisbursementRequestValidator>();
    
            services.AddTransient<SavingsAndCafeteriaStandardPolicy>();
            services.AddTransient<SavingsAndCafeteriaSpecializedPolicy>();
            services.AddScoped<ISavingsAndCafeteriaPolicy, SavingsAndCafeteriaStandardPolicy>();
            services.AddScoped<ISavingsAndCafeteriaPolicy, SavingsAndCafeteriaSpecializedPolicy>();
            services.AddScoped<IEmployeeSavingsAndCafeteriaService, EmployeeSavingsAndCafeteriaService>();
    
            services.AddScoped<IValidator<CreateSavingsContributionRequest>, CreateSavingsContributionRequestValidator>();
            services.AddScoped<IValidator<CreateSavingsPeriodCycleRequest>, CreateSavingsPeriodCycleValidator>();
            services.AddScoped<IValidator<RequestSavingsLoanApplication>, RequestSavingsLoanApplicationValidator>();
            services.AddScoped<IValidator<TripartiteApproveLoanRequest>, TripartiteApproveLoanValidator>();
            services.AddScoped<IValidator<CreateCafeteriaMenuItemRequest>, CreateCafeteriaMenuItemValidator>();
            services.AddScoped<IValidator<IssueMealTicketRequest>, IssueMealTicketValidator>();
            services.AddScoped<IValidator<CalculateOperatorAnnualDeductionRequest>, CalculateOperatorAnnualDeductionValidator>();
    
            services.AddTransient<EcmTelematicsAndGpsDefaultPolicy>();
            services.AddTransient<EcmTelematicsAndGpsSpecializedPolicy>();
            services.AddScoped<IEcmTelematicsAndGpsPolicy, EcmTelematicsAndGpsDefaultPolicy>();
            services.AddScoped<IEcmTelematicsAndGpsPolicy, EcmTelematicsAndGpsSpecializedPolicy>();
            services.AddScoped<IEcmTelematicsAndGpsService, EcmTelematicsAndGpsService>();
    
            services.AddScoped<IValidator<RegisterEcmDownloadRequest>, RegisterEcmDownloadRequestValidator>();
            services.AddScoped<IValidator<ReviewEcmAuditRequest>, ReviewEcmAuditRequestValidator>();
            services.AddScoped<IValidator<AuthorizeExtractionCostRequest>, AuthorizeExtractionCostRequestValidator>();
            services.AddScoped<IValidator<LogCriticalEngineEventRequest>, LogCriticalEngineEventRequestValidator>();
            services.AddScoped<IValidator<RegisterExternalGpsHardwareRequest>, RegisterExternalGpsHardwareRequestValidator>();
            services.AddScoped<IValidator<RequestHardwareReplacementRequest>, RequestHardwareReplacementRequestValidator>();
            services.AddScoped<IValidator<ConfirmHardwareInstallationRequest>, ConfirmHardwareInstallationRequestValidator>();
            services.AddScoped<IValidator<UploadEcmAttachmentRequest>, UploadEcmAttachmentRequestValidator>();
    
            services.AddScoped<IValidator<RegisterCustomerBankDepositRequest>, RegisterCustomerBankDepositValidator>();
            services.AddScoped<IValidator<ReconcileDepositSpeiRequest>, ReconcileDepositSpeiValidator>();
            services.AddScoped<IValidator<CreateCustomerPaymentApplicationRequest>, CreateCustomerPaymentApplicationValidator>();
            services.AddScoped<IValidator<GeneratePaymentComplementRepRequest>, GeneratePaymentComplementRepValidator>();
    
            services.AddScoped<IValidator<CreateIsoQualityDocumentRequest>, CreateIsoQualityDocumentValidator>();
            services.AddScoped<IValidator<CreateRetentionPolicyRequest>, CreateRetentionPolicyValidator>();
            services.AddScoped<IValidator<IssueUncontrolledCopyRequest>, IssueUncontrolledCopyValidator>();
            services.AddScoped<IValidator<CreateDigitalAttachmentRequest>, CreateDigitalAttachmentValidator>();
    
            services.AddScoped<IValidator<CreateCfdiDocumentRequest>, CreateCfdiDocumentRequestValidator>();
            services.AddScoped<IValidator<CreateCartaPorteRequest>, CreateCartaPorteRequestValidator>();
            services.AddScoped<IValidator<CreateRetentionPaymentRequest>, CreateRetentionPaymentRequestValidator>();
            services.AddScoped<IValidator<CreateCancellationRequest>, CreateCancellationRequestValidator>();
    
            services.AddScoped<IValidator<CreateDirectDepositRequestDto>, CreateDirectDepositRequestDtoValidator>();
            services.AddScoped<IValidator<CreateRouteExpenseReimbursementDto>, CreateRouteExpenseReimbursementDtoValidator>();
            services.AddScoped<IValidator<CreateDepositReturnRecordDto>, CreateDepositReturnRecordDtoValidator>();
            services.AddScoped<IValidator<CreateAdditionalViaticoDepositDto>, CreateAdditionalViaticoDepositDtoValidator>();
            services.AddScoped<IValidator<CreatePettyCashTreasuryDisbursementDto>, CreatePettyCashTreasuryDisbursementDtoValidator>();
            services.AddScoped<IValidator<CreateBankDepositAgreementDto>, CreateBankDepositAgreementDtoValidator>();
    
            services.AddScoped<IValidator<CreateElectronicFuelCardRequest>, CreateElectronicFuelCardValidator>();
            services.AddScoped<IValidator<AssignFuelCardRequest>, AssignFuelCardValidator>();
            services.AddScoped<IValidator<CreateDieselFuelVoucherRequest>, CreateDieselFuelVoucherValidator>();
            services.AddScoped<IValidator<CreateFuelDispensationReconciliationRequest>, CreateFuelDispensationReconciliationValidator>();
            services.AddScoped<IValidator<CreateManeuverYardVoucherRequest>, CreateManeuverYardVoucherValidator>();
    
            services.AddScoped<IValidator<CreateTollBoothMasterDto>, CreateTollBoothMasterValidator>();
            services.AddScoped<IValidator<ImportIaveTagTransactionDto>, ImportIaveTagTransactionValidator>();
            services.AddScoped<IValidator<AuthorizeTollTransactionDto>, AuthorizeTollTransactionValidator>();
            services.AddScoped<IValidator<ReconcileTollWithCfdiDto>, ReconcileTollWithCfdiValidator>();
            services.AddScoped<IValidator<RegisterTollDisputeDto>, RegisterTollDisputeValidator>();
            services.AddScoped<IValidator<AssignTollToTripLiquidationDto>, AssignTollToTripLiquidationValidator>();
        return services;
    }
}
