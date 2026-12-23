using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Vortex.Infrastructure;

public static class DependencyInjectionFeaturesPart10
{
    public static IServiceCollection AddFeatureServicesPart10(this IServiceCollection services)
    {
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateActionPlanKanbanCardRequest>, Vortex.Application.Validators.CreateActionPlanKanbanCardRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TransitionActionPlanKanbanCardRequest>, Vortex.Application.Validators.TransitionActionPlanKanbanCardRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveFixedAssetTemplateRequest>, Vortex.Application.Validators.SaveFixedAssetTemplateRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveIdleUnitWithoutTripStatusRequest>, Vortex.Application.Validators.SaveIdleUnitWithoutTripStatusRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleHideOperatorIdleUnitRequest>, Vortex.Application.Validators.ToggleHideOperatorIdleUnitRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BulkUpdateExternalImportConceptRequest>, Vortex.Application.Validators.BulkUpdateExternalImportConceptRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.StageMassiveWorkerSalariesRequest>, Vortex.Application.Validators.StageMassiveWorkerSalariesRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ApplyMassiveWorkerSalariesRequest>, Vortex.Application.Validators.ApplyMassiveWorkerSalariesRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.ProcessMassiveAddendaUploadRequest>, Vortex.Application.Validators.ProcessMassiveAddendaUploadRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveGraphicGroupAdminRequest>, Vortex.Application.Validators.SaveGraphicGroupAdminRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchGraphicGroupAssignmentRequest>, Vortex.Application.Validators.BatchGraphicGroupAssignmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AccountingPeriodStatusActionRequest>, Vortex.Application.Validators.AccountingPeriodStatusActionRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleAccountingPeriodModuleStatusRequest>, Vortex.Application.Validators.ToggleAccountingPeriodModuleStatusRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateOrResumeAiAgentSessionRequest>, Vortex.Application.Validators.CreateOrResumeAiAgentSessionRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendAiAgentMessageRequest>, Vortex.Application.Validators.SendAiAgentMessageRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ClearAiAgentChatRequest>, Vortex.Application.Validators.ClearAiAgentChatRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AnnualAdjustmentRecalcRequest>, Vortex.Application.Validators.AnnualAdjustmentRecalcRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateAnnualAdjustmentAppliesRequest>, Vortex.Application.Validators.UpdateAnnualAdjustmentAppliesRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateAnnualAdjustmentCauseRequest>, Vortex.Application.Validators.UpdateAnnualAdjustmentCauseRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateAnnualAdjustmentTaxableBaseRequest>, Vortex.Application.Validators.UpdateAnnualAdjustmentTaxableBaseRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.WarehouseProductAuthorizationRequest>, Vortex.Application.Validators.WarehouseProductAuthorizationRequestValidator>();

        services.AddScoped<IValidator<Vortex.Application.Dtos.AcknowledgeGeofenceAlertRequest>, Vortex.Application.Validators.AcknowledgeGeofenceAlertRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ResolveDollyMaintenanceAlertRequest>, Vortex.Application.Validators.ResolveDollyMaintenanceAlertRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignWorkerCardRequest>, Vortex.Application.Validators.AssignWorkerCardRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RemoveWorkerCardRequest>, Vortex.Application.Validators.RemoveWorkerCardRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AttachOrderToInvoiceRequest>, Vortex.Application.Validators.AttachOrderToInvoiceRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DetachOrderFromInvoiceRequest>, Vortex.Application.Validators.DetachOrderFromInvoiceRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveAccountingCxpApplicationRequest>, Vortex.Application.Validators.SaveAccountingCxpApplicationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchApplyCxpAccountingRequest>, Vortex.Application.Validators.BatchApplyCxpAccountingRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ApplyCxpToOrderRequest>, Vortex.Application.Validators.ApplyCxpToOrderRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RemoveCxpOrderApplicationRequest>, Vortex.Application.Validators.RemoveCxpOrderApplicationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveToolAccessoryTypeRequest>, Vortex.Application.Validators.SaveToolAccessoryTypeRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveToolAccessoryHeaderRequest>, Vortex.Application.Validators.SaveToolAccessoryHeaderRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddToolAccessoryDetailRequest>, Vortex.Application.Validators.AddToolAccessoryDetailRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SetToolAccessoryProductQuantityRequest>, Vortex.Application.Validators.SetToolAccessoryProductQuantityRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ApplyToolAccessoryDetailRequest>, Vortex.Application.Validators.ApplyToolAccessoryDetailRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReturnToolAccessoryProductRequest>, Vortex.Application.Validators.ReturnToolAccessoryProductRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GroupToolAccessoriesRequest>, Vortex.Application.Validators.GroupToolAccessoriesRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ChangeToolAccessoryResponsibleRequest>, Vortex.Application.Validators.ChangeToolAccessoryResponsibleRequestValidator>();

        // Sub-lote D-01.125 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveCargoLashingAssignmentRequest>, Vortex.Application.Validators.SaveCargoLashingAssignmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveTripTollBoothRequest>, Vortex.Application.Validators.SaveTripTollBoothRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateReeferThermoHoursRequest>, Vortex.Application.Validators.UpdateReeferThermoHoursRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveFreightOrderExternalDataRequest>, Vortex.Application.Validators.SaveFreightOrderExternalDataRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateTripRouteTollsRequest>, Vortex.Application.Validators.UpdateTripRouteTollsRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveLowesCardAssignmentRequest>, Vortex.Application.Validators.SaveLowesCardAssignmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LowesCardBajaRequest>, Vortex.Application.Validators.LowesCardBajaRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateLowesCardAssignmentEndDateRequest>, Vortex.Application.Validators.UpdateLowesCardAssignmentEndDateRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchSaveLowesCardAssignmentRequest>, Vortex.Application.Validators.BatchSaveLowesCardAssignmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignUnitToGroupRequest>, Vortex.Application.Validators.AssignUnitToGroupRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchAssignUnitsToGroupRequest>, Vortex.Application.Validators.BatchAssignUnitsToGroupRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterFuelTripAuditRequest>, Vortex.Application.Validators.RegisterFuelTripAuditRequestValidator>();

        // Sub-lote D-01.126 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateWeightsDimensionsAuditRequest>, Vortex.Application.Validators.CreateWeightsDimensionsAuditRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateSupplierRiskStatusRequest>, Vortex.Application.Validators.UpdateSupplierRiskStatusRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchSupplierRiskScanRequest>, Vortex.Application.Validators.BatchSupplierRiskScanRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreatePneumaticSystemAuditRequest>, Vortex.Application.Validators.CreatePneumaticSystemAuditRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateYardFuelAdjustmentRequest>, Vortex.Application.Validators.CreateYardFuelAdjustmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeVendorAdvanceLegacyRequest>, Vortex.Application.Validators.AuthorizeVendorAdvanceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RejectVendorAdvanceLegacyRequest>, Vortex.Application.Validators.RejectVendorAdvanceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizePettyCashExpenseRequest>, Vortex.Application.Validators.AuthorizePettyCashExpenseRequestValidator>();

        // Sub-lot D-01.127 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateTollBoothReplenishmentRequest>, Vortex.Application.Validators.CreateTollBoothReplenishmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ProcessTollBoothAuthorizationRequest>, Vortex.Application.Validators.ProcessTollBoothAuthorizationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateVendorAccountsPayableAuthRequest>, Vortex.Application.Validators.CreateVendorAccountsPayableAuthRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateVendorTaxInvoiceApprovalRequest>, Vortex.Application.Validators.CreateVendorTaxInvoiceApprovalRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ProcessVendorTaxInvoiceApprovalRequest>, Vortex.Application.Validators.ProcessVendorTaxInvoiceApprovalRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateGenericTokenAuthorizationRequest>, Vortex.Application.Validators.CreateGenericTokenAuthorizationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RedeemGenericTokenAuthorizationRequest>, Vortex.Application.Validators.RedeemGenericTokenAuthorizationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateDispatchOrderAuthorizationRequest>, Vortex.Application.Validators.CreateDispatchOrderAuthorizationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ValidateDispatchOrderRequest>, Vortex.Application.Validators.ValidateDispatchOrderRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreatePersonnelRequisitionAuthorizationRequest>, Vortex.Application.Validators.CreatePersonnelRequisitionAuthorizationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizePersonnelRequisitionsBatchRequest>, Vortex.Application.Validators.AuthorizePersonnelRequisitionsBatchRequestValidator>();

        // Sub-lot D-01.128 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeOrderAdditionalChargeRequest>, Vortex.Application.Validators.AuthorizeOrderAdditionalChargeRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeCommercialQuoteRequest>, Vortex.Application.Validators.AuthorizeCommercialQuoteRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchAuthorizeCommercialQuotesRequest>, Vortex.Application.Validators.BatchAuthorizeCommercialQuotesRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeTripComplementaryExpenseRequest>, Vortex.Application.Validators.AuthorizeTripComplementaryExpenseRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeEcmDownloadExpenseRequest>, Vortex.Application.Validators.AuthorizeEcmDownloadExpenseRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizePerDiemViaticosRequest>, Vortex.Application.Validators.AuthorizePerDiemViaticosRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeProcurementPurchaseOrderRequest>, Vortex.Application.Validators.AuthorizeProcurementPurchaseOrderRequestValidator>();

        // Sub-lot D-01.129 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizePensionAlimonyRequest>, Vortex.Application.Validators.AuthorizePensionAlimonyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelPensionAlimonyRequest>, Vortex.Application.Validators.CancelPensionAlimonyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeChristmasBonusRequest>, Vortex.Application.Validators.AuthorizeChristmasBonusRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelChristmasBonusRequest>, Vortex.Application.Validators.CancelChristmasBonusRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeSavingsBankContributionRequest>, Vortex.Application.Validators.AuthorizeSavingsBankContributionRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RejectSavingsBankContributionRequest>, Vortex.Application.Validators.RejectSavingsBankContributionRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeYardFuelSelfConsumptionRequest>, Vortex.Application.Validators.AuthorizeYardFuelSelfConsumptionRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchAuthorizeYardFuelSelfConsumptionRequest>, Vortex.Application.Validators.BatchAuthorizeYardFuelSelfConsumptionRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeauthorizeYardFuelSelfConsumptionRequest>, Vortex.Application.Validators.DeauthorizeYardFuelSelfConsumptionRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteYardFuelSelfConsumptionRequest>, Vortex.Application.Validators.DeleteYardFuelSelfConsumptionRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeCommercialFreightAgreementRequest>, Vortex.Application.Validators.AuthorizeCommercialFreightAgreementRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchAuthorizeCommercialFreightAgreementRequest>, Vortex.Application.Validators.BatchAuthorizeCommercialFreightAgreementRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeSalesAgreementRateChangeRequest>, Vortex.Application.Validators.AuthorizeSalesAgreementRateChangeRequestValidator>();

        // Sub-lot D-01.130 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeSupplierQuoteRequest>, Vortex.Application.Validators.AuthorizeSupplierQuoteRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeauthorizeSupplierQuoteRequest>, Vortex.Application.Validators.DeauthorizeSupplierQuoteRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizePettyCashReplenishmentRequest>, Vortex.Application.Validators.AuthorizePettyCashReplenishmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeVendorInvoiceBatchRequest>, Vortex.Application.Validators.AuthorizeVendorInvoiceBatchRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeExtraordinaryExpenseBatchRequest>, Vortex.Application.Validators.AuthorizeExtraordinaryExpenseBatchRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RevertExtraordinaryExpenseRequest>, Vortex.Application.Validators.RevertExtraordinaryExpenseRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeDriverSettlementBatchRequest>, Vortex.Application.Validators.AuthorizeDriverSettlementBatchRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizePrePayrollBatchRequest>, Vortex.Application.Validators.AuthorizePrePayrollBatchRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelPrePayrollBatchRequest>, Vortex.Application.Validators.CancelPrePayrollBatchRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecalculatePrePayrollAmountsRequest>, Vortex.Application.Validators.RecalculatePrePayrollAmountsRequestValidator>();

        // Sub-lot D-01.131 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeProfitSharingRequestDto>, Vortex.Application.Validators.AuthorizeProfitSharingRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelProfitSharingAuthorizationRequestDto>, Vortex.Application.Validators.CancelProfitSharingAuthorizationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeOperatorPerDiemBatchRequestDto>, Vortex.Application.Validators.AuthorizeOperatorPerDiemBatchRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelOperatorPerDiemBatchRequestDto>, Vortex.Application.Validators.CancelOperatorPerDiemBatchRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RevertOperatorPerDiemToRegisteredRequestDto>, Vortex.Application.Validators.RevertOperatorPerDiemToRegisteredRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeDieselFuelVoucherRequestDto>, Vortex.Application.Validators.AuthorizeDieselFuelVoucherRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RejectDieselFuelVoucherRequestDto>, Vortex.Application.Validators.RejectDieselFuelVoucherRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AttachOrderToInvoiceRequestDto>, Vortex.Application.Validators.AttachOrderToInvoiceRequestDtoValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DetachOrderFromInvoiceRequestDto>, Vortex.Application.Validators.DetachOrderFromInvoiceRequestDtoValidator>();

        // Sub-lot D-01.132 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.GeneralBalanceSheetFilterRequest>, Vortex.Application.Validators.GeneralBalanceSheetFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.GeneralBalanceSheetPeriodFilterRequest>, Vortex.Application.Validators.GeneralBalanceSheetPeriodFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CloseBalanceSheetPeriodRequest>, Vortex.Application.Validators.CloseBalanceSheetPeriodRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SatTrialBalanceFilterRequest>, Vortex.Application.Validators.SatTrialBalanceFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TreasuryBankAccountFilterRequest>, Vortex.Application.Validators.TreasuryBankAccountFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateTreasuryBankAccountRequest>, Vortex.Application.Validators.CreateTreasuryBankAccountRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateTreasuryBankAccountRequest>, Vortex.Application.Validators.UpdateTreasuryBankAccountRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TreasuryBankStatementFilterRequest>, Vortex.Application.Validators.TreasuryBankStatementFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TreasuryImportBankStatementBatchRequest>, Vortex.Application.Validators.TreasuryImportBankStatementBatchRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TreasuryBankTransactionFilterRequest>, Vortex.Application.Validators.TreasuryBankTransactionFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateTreasuryBankTransactionRequest>, Vortex.Application.Validators.CreateTreasuryBankTransactionRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConciliateBankTransactionRequest>, Vortex.Application.Validators.ConciliateBankTransactionRequestValidator>();

        // Sub-lot D-01.133 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.EmailOutboxFilterRequest>, Vortex.Application.Validators.EmailOutboxFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AttachFileToEmailRequest>, Vortex.Application.Validators.AttachFileToEmailRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.MarkEmailAsReadRequest>, Vortex.Application.Validators.MarkEmailAsReadRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BeneficiaryPortfolioFilterRequest>, Vortex.Application.Validators.BeneficiaryPortfolioFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateBeneficiaryCreditTermsRequest>, Vortex.Application.Validators.UpdateBeneficiaryCreditTermsRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BeneficiaryAttachmentFilterRequest>, Vortex.Application.Validators.BeneficiaryAttachmentFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UploadBeneficiaryAttachmentRequest>, Vortex.Application.Validators.UploadBeneficiaryAttachmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.VerifyBeneficiaryAttachmentRequest>, Vortex.Application.Validators.VerifyBeneficiaryAttachmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TripCancellationAuditFilterRequest>, Vortex.Application.Validators.TripCancellationAuditFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelTripWithAuditRequest>, Vortex.Application.Validators.CancelTripWithAuditRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.EcmDownloadLogFilterRequest>, Vortex.Application.Validators.EcmDownloadLogFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterEcmEngineDownloadRecordRequest>, Vortex.Application.Validators.RegisterEcmEngineDownloadRecordRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.EldHoursOfServiceFilterRequest>, Vortex.Application.Validators.EldHoursOfServiceFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterEldDutyEventRequest>, Vortex.Application.Validators.RegisterEldDutyEventRequestValidator>();

        // Sub-lot D-01.134 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.TripMasterLogFilterRequest>, Vortex.Application.Validators.TripMasterLogFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveTripMasterLogOperationalSummaryRequest>, Vortex.Application.Validators.SaveTripMasterLogOperationalSummaryRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TripMasterPreLogFilterRequest>, Vortex.Application.Validators.TripMasterPreLogFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConvertPreLogToBitacoraRequest>, Vortex.Application.Validators.ConvertPreLogToBitacoraRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelPreLogRequest>, Vortex.Application.Validators.CancelPreLogRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TripDispatchEquipmentFilterRequest>, Vortex.Application.Validators.TripDispatchEquipmentFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignDispatchEquipmentRequest>, Vortex.Application.Validators.AssignDispatchEquipmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConfirmDispatchDepartureRequest>, Vortex.Application.Validators.ConfirmDispatchDepartureRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelDispatchDepartureRequest>, Vortex.Application.Validators.CancelDispatchDepartureRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TripDispatchStampingFilterRequest>, Vortex.Application.Validators.TripDispatchStampingFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateStampingNotificationStatusRequest>, Vortex.Application.Validators.UpdateStampingNotificationStatusRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendDistributionEmailNotificationRequest>, Vortex.Application.Validators.SendDistributionEmailNotificationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.TripDistanceOdometerFilterRequest>, Vortex.Application.Validators.TripDistanceOdometerFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecordTripOdometerAuditRequest>, Vortex.Application.Validators.RecordTripOdometerAuditRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReconcileTripOdometerAuditRequest>, Vortex.Application.Validators.ReconcileTripOdometerAuditRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.OperatorAnnualImssFilterRequest>, Vortex.Application.Validators.OperatorAnnualImssFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CalculateOperatorAnnualImssDeductionRequest>, Vortex.Application.Validators.CalculateOperatorAnnualImssDeductionRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ApplyOperatorAnnualImssSettlementRequest>, Vortex.Application.Validators.ApplyOperatorAnnualImssSettlementRequestValidator>();

        // D-01.135 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.HolidayCalendarFilterRequest>, Vortex.Application.Validators.HolidayCalendarFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveHolidayCalendarDayRequest>, Vortex.Application.Validators.SaveHolidayCalendarDayRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.OperatorTaxAdjustmentFilterRequest>, Vortex.Application.Validators.OperatorTaxAdjustmentFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeOperatorTaxAdjustmentRequest>, Vortex.Application.Validators.AuthorizeOperatorTaxAdjustmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RemoveOperatorTaxAdjustmentRequest>, Vortex.Application.Validators.RemoveOperatorTaxAdjustmentRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SatCfdiCancellationFilterRequest>, Vortex.Application.Validators.SatCfdiCancellationFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SyncSatCfdiStatusRequest>, Vortex.Application.Validators.SyncSatCfdiStatusRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReactivateSatCfdiInvoiceRequest>, Vortex.Application.Validators.ReactivateSatCfdiInvoiceRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.VendorAdvanceCancellationFilterRequest>, Vortex.Application.Validators.VendorAdvanceCancellationFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelVendorAdvanceRequest>, Vortex.Application.Validators.CancelVendorAdvanceRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UncancelVendorAdvanceRequest>, Vortex.Application.Validators.UncancelVendorAdvanceRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.VendorAdvanceBalanceAdjustmentFilterRequest>, Vortex.Application.Validators.VendorAdvanceBalanceAdjustmentFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AdjustVendorAdvanceBalanceRequest>, Vortex.Application.Validators.AdjustVendorAdvanceBalanceRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.InvoiceCancellationWorkflowFilterRequest>, Vortex.Application.Validators.InvoiceCancellationWorkflowFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ProcessInvoiceCancellationWorkflowRequest>, Vortex.Application.Validators.ProcessInvoiceCancellationWorkflowRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RelinkOrderToReplacementInvoiceRequest>, Vortex.Application.Validators.RelinkOrderToReplacementInvoiceRequestValidator>();

        // D-01.136 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.RequestInvoiceCancellationV2LegacyRequest>, Vortex.Application.Validators.RequestInvoiceCancellationV2LegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkOrdersToSubstituteInvoiceLegacyRequest>, Vortex.Application.Validators.LinkOrdersToSubstituteInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RecalculateCancellationTripAmountsRequest>, Vortex.Application.Validators.RecalculateCancellationTripAmountsRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UploadFileMetadataVaultLegacyRequest>, Vortex.Application.Validators.UploadFileMetadataVaultLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteFileMetadataVaultLegacyRequest>, Vortex.Application.Validators.DeleteFileMetadataVaultLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveFuelDieselDispatchLegacyRequest>, Vortex.Application.Validators.SaveFuelDieselDispatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelFuelDieselDispatchLegacyRequest>, Vortex.Application.Validators.CancelFuelDieselDispatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ExecuteFuelDieselSettlementBatchLegacyRequest>, Vortex.Application.Validators.ExecuteFuelDieselSettlementBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveFuelDieselMasterLegacyRequest>, Vortex.Application.Validators.SaveFuelDieselMasterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteFuelDieselMasterLegacyRequest>, Vortex.Application.Validators.DeleteFuelDieselMasterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RequestCartaPorteCancellationLegacyRequest>, Vortex.Application.Validators.RequestCartaPorteCancellationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegenerateCartaPorteBatchLegacyRequest>, Vortex.Application.Validators.RegenerateCartaPorteBatchLegacyRequestValidator>();

        // D-01.137 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveHighwayTollBoothLegacyRequest>, Vortex.Application.Validators.SaveHighwayTollBoothLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveTollBoothTicketFolioLegacyRequest>, Vortex.Application.Validators.SaveTollBoothTicketFolioLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RequestTollBoothAuthorizationLegacyRequest>, Vortex.Application.Validators.RequestTollBoothAuthorizationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkTollCfdiExpenseLegacyRequest>, Vortex.Application.Validators.LinkTollCfdiExpenseLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteTollCfdiRelationLegacyRequest>, Vortex.Application.Validators.DeleteTollCfdiRelationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeTollCfdiReconciliationBatchLegacyRequest>, Vortex.Application.Validators.AuthorizeTollCfdiReconciliationBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UploadTollCfdiEvidenceLegacyRequest>, Vortex.Application.Validators.UploadTollCfdiEvidenceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterTollElectronicTagCrossingLegacyRequest>, Vortex.Application.Validators.RegisterTollElectronicTagCrossingLegacyRequestValidator>();

        // D-01.138 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveSatAccountCatalogLegacyRequest>, Vortex.Application.Validators.SaveSatAccountCatalogLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConciliateExistingJournalVoucherLegacyRequest>, Vortex.Application.Validators.ConciliateExistingJournalVoucherLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ConciliateExistingVoucherDetailLegacyRequest>, Vortex.Application.Validators.ConciliateExistingVoucherDetailLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AttachCfdiToExistingVoucherDetailLegacyRequest>, Vortex.Application.Validators.AttachCfdiToExistingVoucherDetailLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RemoveCfdiFromExistingVoucherDetailLegacyRequest>, Vortex.Application.Validators.RemoveCfdiFromExistingVoucherDetailLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollCostCenterDeductionAccountLegacyRequest>, Vortex.Application.Validators.SavePayrollCostCenterDeductionAccountLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollCostCenterEmployerObligationAccountLegacyRequest>, Vortex.Application.Validators.SavePayrollCostCenterEmployerObligationAccountLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollCostCenterPerceptionAccountLegacyRequest>, Vortex.Application.Validators.SavePayrollCostCenterPerceptionAccountLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SavePayrollCostCenterProvisionAccountLegacyRequest>, Vortex.Application.Validators.SavePayrollCostCenterProvisionAccountLegacyRequestValidator>();

        // D-01.139 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveTrailerNom068InspectionCertificateLegacyRequest>, Vortex.Application.Validators.SaveTrailerNom068InspectionCertificateLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveYardPreCoolingCertificateLegacyRequest>, Vortex.Application.Validators.SaveYardPreCoolingCertificateLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveDynamicChecklistTemplateLegacyRequest>, Vortex.Application.Validators.SaveDynamicChecklistTemplateLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteDynamicChecklistTemplateLegacyRequest>, Vortex.Application.Validators.DeleteDynamicChecklistTemplateLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveDynamicChecklistCompletionLegacyRequest>, Vortex.Application.Validators.SaveDynamicChecklistCompletionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteDynamicChecklistCompletionLegacyRequest>, Vortex.Application.Validators.DeleteDynamicChecklistCompletionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveYardDockAppointmentLegacyRequest>, Vortex.Application.Validators.SaveYardDockAppointmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateYardDockAppointmentStatusLegacyRequest>, Vortex.Application.Validators.UpdateYardDockAppointmentStatusLegacyRequestValidator>();

        // D-01.140 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.WorkshopCalendarFilterLegacyRequest>, Vortex.Application.Validators.WorkshopCalendarFilterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveWorkshopCalendarAppointmentLegacyRequest>, Vortex.Application.Validators.SaveWorkshopCalendarAppointmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteWorkshopCalendarAppointmentLegacyRequest>, Vortex.Application.Validators.DeleteWorkshopCalendarAppointmentLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BatchCloneFreightOrderLegacyRequest>, Vortex.Application.Validators.BatchCloneFreightOrderLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ClonedOrderSearchFilterLegacyRequest>, Vortex.Application.Validators.ClonedOrderSearchFilterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateClonedOrderBookingContainerLegacyRequest>, Vortex.Application.Validators.UpdateClonedOrderBookingContainerLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CollectionVsPayableComparisonFilterLegacyRequest>, Vortex.Application.Validators.CollectionVsPayableComparisonFilterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ValidatePayablePaymentSelectionLegacyRequest>, Vortex.Application.Validators.ValidatePayablePaymentSelectionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PaymentComplementBrowserFilterLegacyRequest>, Vortex.Application.Validators.PaymentComplementBrowserFilterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdatePaymentComplementSatCheckStatusLegacyRequest>, Vortex.Application.Validators.UpdatePaymentComplementSatCheckStatusLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdatePaymentComplementRelDocSatFieldsLegacyRequest>, Vortex.Application.Validators.UpdatePaymentComplementRelDocSatFieldsLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.PaymentComplementMonitorFilterLegacyRequest>, Vortex.Application.Validators.PaymentComplementMonitorFilterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveChecklistDraftProgressLegacyRequest>, Vortex.Application.Validators.SaveChecklistDraftProgressLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CompleteChecklistInteractiveLegacyRequest>, Vortex.Application.Validators.CompleteChecklistInteractiveLegacyRequestValidator>();

        // D-01.141 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.CompletePositionalChecklistLegacyRequest>, Vortex.Application.Validators.CompletePositionalChecklistLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.VendorInvoiceBrowserFilterLegacyRequest>, Vortex.Application.Validators.VendorInvoiceBrowserFilterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DepositCollectionApplicationFilterLegacyRequest>, Vortex.Application.Validators.DepositCollectionApplicationFilterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertLegacyBankReconciliationHeaderRequest>, Vortex.Application.Validators.UpsertLegacyBankReconciliationHeaderRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LegacyBankReconciliationFilterRequest>, Vortex.Application.Validators.LegacyBankReconciliationFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AttachBankReconciliationDossierDocRequest>, Vortex.Application.Validators.AttachBankReconciliationDossierDocRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.BankReconciliationActionByIdRequest>, Vortex.Application.Validators.BankReconciliationActionByIdRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnreconcileBankMatchLegacyRequest>, Vortex.Application.Validators.UnreconcileBankMatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteBankReconciliationStatementDayRequest>, Vortex.Application.Validators.DeleteBankReconciliationStatementDayRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.MonthlyTollPayableReconciliationFilterLegacyRequest>, Vortex.Application.Validators.MonthlyTollPayableReconciliationFilterLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreateOrRecalculateMonthlyTollPayableReconciliationRequest>, Vortex.Application.Validators.CreateOrRecalculateMonthlyTollPayableReconciliationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AuthorizeMonthlyTollPayableDiscrepancyRequest>, Vortex.Application.Validators.AuthorizeMonthlyTollPayableDiscrepancyRequestValidator>();

        // D-01.142 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.CfdiExpenseInvoiceSearchLegacyRequest>, Vortex.Application.Validators.CfdiExpenseInvoiceSearchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReconcileCfdiWithExpensesLegacyRequest>, Vortex.Application.Validators.ReconcileCfdiWithExpensesLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteCfdiExpenseReconciliationLegacyRequest>, Vortex.Application.Validators.DeleteCfdiExpenseReconciliationLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.FuelPeriodCxPReconciliationFilterRequest>, Vortex.Application.Validators.FuelPeriodCxPReconciliationFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ExecuteFuelPeriodCxPReconciliationRequest>, Vortex.Application.Validators.ExecuteFuelPeriodCxPReconciliationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ApproveFuelPeriodCxPReconciliationRequest>, Vortex.Application.Validators.ApproveFuelPeriodCxPReconciliationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.IaveTollReconciliationFilterRequest>, Vortex.Application.Validators.IaveTollReconciliationFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReconcileIaveCrossingMatchRequest>, Vortex.Application.Validators.ReconcileIaveCrossingMatchRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ChargeIaveCrossingToOperatorRequest>, Vortex.Application.Validators.ChargeIaveCrossingToOperatorRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateIaveCrossingBoothOrAmountRequest>, Vortex.Application.Validators.UpdateIaveCrossingBoothOrAmountRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CancelIaveCrossingReconciliationRequest>, Vortex.Application.Validators.CancelIaveCrossingReconciliationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AutoReconcileIaveCrossingsRequest>, Vortex.Application.Validators.AutoReconcileIaveCrossingsRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CreditNotePayableFilterRequest>, Vortex.Application.Validators.CreditNotePayableFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ApplyCreditNoteToPayableInvoiceRequest>, Vortex.Application.Validators.ApplyCreditNoteToPayableInvoiceRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.DeleteCreditNotePayableApplicationRequest>, Vortex.Application.Validators.DeleteCreditNotePayableApplicationRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SupervisorUnitsUniverseFilterRequest>, Vortex.Application.Validators.SupervisorUnitsUniverseFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignSupervisorTractorCellRequest>, Vortex.Application.Validators.AssignSupervisorTractorCellRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RemoveSupervisorTractorCellRequest>, Vortex.Application.Validators.RemoveSupervisorTractorCellRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.CorporateCardStatementFilterRequest>, Vortex.Application.Validators.CorporateCardStatementFilterRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.RegisterCorporateCardStatementLineRequest>, Vortex.Application.Validators.RegisterCorporateCardStatementLineRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReconcileCorporateCardStatementLineRequest>, Vortex.Application.Validators.ReconcileCorporateCardStatementLineRequestValidator>();

        // D-01.143 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkLeaseUnitToInvoiceLegacyRequest>, Vortex.Application.Validators.LinkLeaseUnitToInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnlinkLeaseUnitsFromInvoiceLegacyRequest>, Vortex.Application.Validators.UnlinkLeaseUnitsFromInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendLeaseInvoiceToCxPLegacyRequest>, Vortex.Application.Validators.SendLeaseInvoiceToCxPLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkFuelLoadToTripBitacorasLegacyRequest>, Vortex.Application.Validators.LinkFuelLoadToTripBitacorasLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnlinkFuelLoadTripBitacorasLegacyRequest>, Vortex.Application.Validators.UnlinkFuelLoadTripBitacorasLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateFuelLoadLitersOrPriceLegacyRequest>, Vortex.Application.Validators.UpdateFuelLoadLitersOrPriceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkFuelLoadsToCxPLegacyRequest>, Vortex.Application.Validators.LinkFuelLoadsToCxPLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnlinkFuelLoadsFromCxPLegacyRequest>, Vortex.Application.Validators.UnlinkFuelLoadsFromCxPLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateFuelInvoiceCommissionLegacyRequest>, Vortex.Application.Validators.UpdateFuelInvoiceCommissionLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkFuelLoadsToVendorInvoiceLegacyRequest>, Vortex.Application.Validators.LinkFuelLoadsToVendorInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnlinkFuelLoadsFromVendorInvoiceLegacyRequest>, Vortex.Application.Validators.UnlinkFuelLoadsFromVendorInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendFuelInvoiceReconciliationToCxPLegacyRequest>, Vortex.Application.Validators.SendFuelInvoiceReconciliationToCxPLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkOrUnlinkTollTicketsInvoiceLegacyRequest>, Vortex.Application.Validators.LinkOrUnlinkTollTicketsInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendTollInvoiceToCxPLegacyRequest>, Vortex.Application.Validators.SendTollInvoiceToCxPLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ReconcileIaveWithInvoiceBatchLegacyRequest>, Vortex.Application.Validators.ReconcileIaveWithInvoiceBatchLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnlinkIaveFromInvoiceLegacyRequest>, Vortex.Application.Validators.UnlinkIaveFromInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ImportIaveExcelToInvoiceLegacyRequest>, Vortex.Application.Validators.ImportIaveExcelToInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendIaveInvoiceToCxPLegacyRequest>, Vortex.Application.Validators.SendIaveInvoiceToCxPLegacyRequestValidator>();

        // D-01.144 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkManeuverVouchersToInvoiceLegacyRequest>, Vortex.Application.Validators.LinkManeuverVouchersToInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnlinkManeuverVouchersFromInvoiceLegacyRequest>, Vortex.Application.Validators.UnlinkManeuverVouchersFromInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendManeuverInvoiceToCxPLegacyRequest>, Vortex.Application.Validators.SendManeuverInvoiceToCxPLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkConsignmentExitsToInvoiceLegacyRequest>, Vortex.Application.Validators.LinkConsignmentExitsToInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnlinkConsignmentExitsFromInvoiceLegacyRequest>, Vortex.Application.Validators.UnlinkConsignmentExitsFromInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendConsignmentExitInvoiceToCxPLegacyRequest>, Vortex.Application.Validators.SendConsignmentExitInvoiceToCxPLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkYardManeuverVouchersToInvoiceLegacyRequest>, Vortex.Application.Validators.LinkYardManeuverVouchersToInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnlinkYardManeuverVouchersFromInvoiceLegacyRequest>, Vortex.Application.Validators.UnlinkYardManeuverVouchersFromInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SendYardManeuverVoucherInvoiceToCxPLegacyRequest>, Vortex.Application.Validators.SendYardManeuverVoucherInvoiceToCxPLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.LinkPermitCarrierTripsToInvoiceLegacyRequest>, Vortex.Application.Validators.LinkPermitCarrierTripsToInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UnlinkPermitCarrierTripsFromInvoiceLegacyRequest>, Vortex.Application.Validators.UnlinkPermitCarrierTripsFromInvoiceLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.SaveUserWhatsAppRuleGroupLegacyRequest>, Vortex.Application.Validators.SaveUserWhatsAppRuleGroupLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertBeneficiaryCfdiXmlConfigLegacyRequest>, Vortex.Application.Validators.UpsertBeneficiaryCfdiXmlConfigLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleBeneficiaryCfdiXmlNodeParamLegacyRequest>, Vortex.Application.Validators.ToggleBeneficiaryCfdiXmlNodeParamLegacyRequestValidator>();

        // D-01.145 Validators
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertModuleDynamicGridColumnLegacyRequest>, Vortex.Application.Validators.UpsertModuleDynamicGridColumnLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleModuleDynamicGridColumnVisibilityLegacyRequest>, Vortex.Application.Validators.ToggleModuleDynamicGridColumnVisibilityLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateModuleDynamicGridColumnLabelLegacyRequest>, Vortex.Application.Validators.UpdateModuleDynamicGridColumnLabelLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertDispatchDocumentConfigLegacyRequest>, Vortex.Application.Validators.UpsertDispatchDocumentConfigLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleDispatchDocumentVisibilityLegacyRequest>, Vortex.Application.Validators.ToggleDispatchDocumentVisibilityLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateCompanyCoreIdentityLegacyRequest>, Vortex.Application.Validators.UpdateCompanyCoreIdentityLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddCompanyPaymentCutoffDayLegacyRequest>, Vortex.Application.Validators.AddCompanyPaymentCutoffDayLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AddCompanyUnitMileageTypeLegacyRequest>, Vortex.Application.Validators.AddCompanyUnitMileageTypeLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateCompanyFrontendColorLegacyRequest>, Vortex.Application.Validators.UpdateCompanyFrontendColorLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpdateCompanyStampingAndCcpLegacyRequest>, Vortex.Application.Validators.UpdateCompanyStampingAndCcpLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertCompanySettlementRuleLegacyRequest>, Vortex.Application.Validators.UpsertCompanySettlementRuleLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleCompanySettlementRuleStatusLegacyRequest>, Vortex.Application.Validators.ToggleCompanySettlementRuleStatusLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.UpsertCompanyPayrollConfigSettingLegacyRequest>, Vortex.Application.Validators.UpsertCompanyPayrollConfigSettingLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.ToggleCompanyPayrollConfigSettingLegacyRequest>, Vortex.Application.Validators.ToggleCompanyPayrollConfigSettingLegacyRequestValidator>();
        services.AddScoped<IValidator<Vortex.Application.Dtos.AssignMaintenanceOrderPdfTemplateLegacyRequest>, Vortex.Application.Validators.AssignMaintenanceOrderPdfTemplateLegacyRequestValidator>();

        return services;
    }
}
