using Microsoft.EntityFrameworkCore;
using Vortex.Domain.Entities;

namespace Vortex.Infrastructure.Data;

public partial class VortexDbContext
{
    public DbSet<ReeferDieselLogRecord> ReeferDieselLogs => Set<ReeferDieselLogRecord>();
    public DbSet<InternalSalePaymentMethodCatalog> InternalSalePaymentMethods => Set<InternalSalePaymentMethodCatalog>();
    public DbSet<InternalSparePartsSale> InternalSparePartsSales => Set<InternalSparePartsSale>();
    public DbSet<InternalSparePartsSaleDetail> InternalSparePartsSaleDetails => Set<InternalSparePartsSaleDetail>();
    public DbSet<InternalSparePartsSaleDocument> InternalSparePartsSaleDocuments => Set<InternalSparePartsSaleDocument>();

    public DbSet<ValidationRuleMetadataExtension> ValidationRuleMetadataExtensions => Set<ValidationRuleMetadataExtension>();
    public DbSet<CustomScreenValidationSetting> CustomScreenValidationSettings => Set<CustomScreenValidationSetting>();
    public DbSet<CompanyDynamicValidationFlag> CompanyDynamicValidationFlags => Set<CompanyDynamicValidationFlag>();
    public DbSet<UserValidationOverrideSetting> UserValidationOverrideSettings => Set<UserValidationOverrideSetting>();
    public DbSet<CustomerCreditValidationRuleCatalog> CustomerCreditValidationRules => Set<CustomerCreditValidationRuleCatalog>();
    public DbSet<CustomerValidationRuleAssignment> CustomerValidationRuleAssignments => Set<CustomerValidationRuleAssignment>();
    public DbSet<TravelExpenseReasonCatalog> TravelExpenseReasons => Set<TravelExpenseReasonCatalog>();
    public DbSet<TravelExpenseRequestExtension> TravelExpenseRequestExtensions => Set<TravelExpenseRequestExtension>();
    public DbSet<TravelExpenseRequestCompanion> TravelExpenseRequestCompanions => Set<TravelExpenseRequestCompanion>();
    public DbSet<TravelExpenseConceptCatalog> TravelExpenseConceptCatalogs => Set<TravelExpenseConceptCatalog>();
    public DbSet<TelecomMobileLinkedDevice> TelecomMobileLinkedDevices => Set<TelecomMobileLinkedDevice>();
    public DbSet<SystemReleaseNote> SystemReleaseNotes => Set<SystemReleaseNote>();
    public DbSet<UserEmailConfirmationToken> UserEmailConfirmationTokens => Set<UserEmailConfirmationToken>();
    public DbSet<WarehouseCyclicAuditLineCountHistory> WarehouseCyclicAuditLineCountHistories => Set<WarehouseCyclicAuditLineCountHistory>();
    public DbSet<TrafficExpenseAuthorizationRecord> TrafficExpenseAuthorizationRecords => Set<TrafficExpenseAuthorizationRecord>();
    public DbSet<TrafficExpenseUserAuthorizationExtension> TrafficExpenseUserAuthorizationExtensions => Set<TrafficExpenseUserAuthorizationExtension>();
    public DbSet<SettlementModificationAuthorizationRequest> SettlementModificationAuthorizationRequests => Set<SettlementModificationAuthorizationRequest>();
    public DbSet<PartnerSettlementAuthorizationRecord> PartnerSettlementAuthorizationRecords => Set<PartnerSettlementAuthorizationRecord>();
    public DbSet<TripBitacoraPrintableItem> TripBitacoraPrintableItems => Set<TripBitacoraPrintableItem>();
    public DbSet<PricingMailConfigurationRecord> PricingMailConfigurationRecords => Set<PricingMailConfigurationRecord>();
    public DbSet<PricingNoteCatalogRecord> PricingNoteCatalogRecords => Set<PricingNoteCatalogRecord>();
    public DbSet<PricingSystemParameterExtendedRecord> PricingSystemParameterExtendedRecords => Set<PricingSystemParameterExtendedRecord>();
    public DbSet<PricingAuthorizationHierarchyPermissionRecord> PricingAuthorizationHierarchyPermissionRecords => Set<PricingAuthorizationHierarchyPermissionRecord>();
    public DbSet<PricingSeriesCatalogRecord> PricingSeriesCatalogRecords => Set<PricingSeriesCatalogRecord>();
    public DbSet<PricingCatalogTypeRecord> PricingCatalogTypeRecords => Set<PricingCatalogTypeRecord>();
    public DbSet<PricingCatalogTypeAnswerRecord> PricingCatalogTypeAnswerRecords => Set<PricingCatalogTypeAnswerRecord>();
    public DbSet<WorkshopActionPlanKanbanRecord> WorkshopActionPlanKanbanRecords => Set<WorkshopActionPlanKanbanRecord>();
    public DbSet<AccountingFixedAssetTemplateRecord> AccountingFixedAssetTemplateRecords => Set<AccountingFixedAssetTemplateRecord>();
    public DbSet<IdleUnitWithoutActiveTripRecord> IdleUnitWithoutActiveTripRecords => Set<IdleUnitWithoutActiveTripRecord>();
    public DbSet<ExternalImportInvoiceConceptDetailRecord> ExternalImportInvoiceConceptDetailRecords => Set<ExternalImportInvoiceConceptDetailRecord>();
    public DbSet<MassiveWorkerSalaryStagingRecord> MassiveWorkerSalaryStagingRecords => Set<MassiveWorkerSalaryStagingRecord>();
    public DbSet<PayrollAccumulatedReportRecord> PayrollAccumulatedReportRecords => Set<PayrollAccumulatedReportRecord>();

    public DbSet<PayrollCatalogLegacyRecord> PayrollCatalogLegacyRecords => Set<PayrollCatalogLegacyRecord>();
    public DbSet<PayrollPaymentAccountLegacyRecord> PayrollPaymentAccountLegacyRecords => Set<PayrollPaymentAccountLegacyRecord>();
    public DbSet<PayrollListaRayaAccumulatedRecord> PayrollListaRayaAccumulatedRecords => Set<PayrollListaRayaAccumulatedRecord>();
    public DbSet<MassiveAddendaTemplateConfig> MassiveAddendaTemplateConfigs => Set<MassiveAddendaTemplateConfig>();
    public DbSet<MassiveAddendaColumnRule> MassiveAddendaColumnRules => Set<MassiveAddendaColumnRule>();
    public DbSet<MassiveAddendaBatchExecution> MassiveAddendaBatchExecutions => Set<MassiveAddendaBatchExecution>();
    public DbSet<MassiveAddendaBatchLineRecord> MassiveAddendaBatchLineRecords => Set<MassiveAddendaBatchLineRecord>();
    public DbSet<KpiChartCatalogRecord> KpiChartCatalogRecords => Set<KpiChartCatalogRecord>();
    public DbSet<GraphicGroupChartAssignment> GraphicGroupChartAssignments => Set<GraphicGroupChartAssignment>();
    public DbSet<AccountingPeriodModuleStatusRecord> AccountingPeriodModuleStatusRecords => Set<AccountingPeriodModuleStatusRecord>();
    public DbSet<AccountingPeriodModuleAuditRecord> AccountingPeriodModuleAuditRecords => Set<AccountingPeriodModuleAuditRecord>();
    public DbSet<AccountingPeriodRecalculatedBalanceRecord> AccountingPeriodRecalculatedBalanceRecords => Set<AccountingPeriodRecalculatedBalanceRecord>();

    public DbSet<AiAgentChatSessionRecord> AiAgentChatSessionRecords => Set<AiAgentChatSessionRecord>();
    public DbSet<AiAgentChatMessageRecord> AiAgentChatMessageRecords => Set<AiAgentChatMessageRecord>();
    public DbSet<SettledConceptSupportRecord> SettledConceptSupportRecords => Set<SettledConceptSupportRecord>();
    public DbSet<AnnualAdjustmentNoCalcCauseCatalog> AnnualAdjustmentNoCalcCauseCatalogs => Set<AnnualAdjustmentNoCalcCauseCatalog>();
    public DbSet<AnnualPayrollAdjustmentRecord> AnnualPayrollAdjustmentRecords => Set<AnnualPayrollAdjustmentRecord>();
    public DbSet<AnnualPayrollAdjustmentTaxRecord> AnnualPayrollAdjustmentTaxRecords => Set<AnnualPayrollAdjustmentTaxRecord>();

    public DbSet<DollyMaintenanceAlertRecord> DollyMaintenanceAlertRecords => Set<DollyMaintenanceAlertRecord>();
    public DbSet<TireWarehouseStockLegacyRecord> TireWarehouseStockLegacyRecords => Set<TireWarehouseStockLegacyRecord>();
    public DbSet<WorkerCardAssignmentLegacyRecord> WorkerCardAssignmentLegacyRecords => Set<WorkerCardAssignmentLegacyRecord>();
    public DbSet<InvoiceFreightOrderLinkRecord> InvoiceFreightOrderLinkRecords => Set<InvoiceFreightOrderLinkRecord>();
    public DbSet<ReceivableAgingBucketRecord> ReceivableAgingBucketRecords => Set<ReceivableAgingBucketRecord>();
    public DbSet<AccountingCxpApplicationRecord> AccountingCxpApplicationRecords => Set<AccountingCxpApplicationRecord>();
    public DbSet<CxpOrderApplicationRecord> CxpOrderApplicationRecords => Set<CxpOrderApplicationRecord>();
    public DbSet<ToolAccessoryTypeCatalog> ToolAccessoryTypeCatalogs => Set<ToolAccessoryTypeCatalog>();
    public DbSet<ToolAccessorySubTypeCatalog> ToolAccessorySubTypeCatalogs => Set<ToolAccessorySubTypeCatalog>();
    public DbSet<ToolAccessoryAssignmentHeader> ToolAccessoryAssignmentHeaders => Set<ToolAccessoryAssignmentHeader>();
    public DbSet<ToolAccessoryAssignmentDetail> ToolAccessoryAssignmentDetails => Set<ToolAccessoryAssignmentDetail>();
    public DbSet<ToolAccessoryAssignmentProductItem> ToolAccessoryAssignmentProductItems => Set<ToolAccessoryAssignmentProductItem>();
    public DbSet<ToolAccessoryResponsibleHistory> ToolAccessoryResponsibleHistories => Set<ToolAccessoryResponsibleHistory>();

    public DbSet<CargoLashingAssignmentRecord> CargoLashingAssignmentRecords => Set<CargoLashingAssignmentRecord>();
    public DbSet<TripTollBoothAssignmentRecord> TripTollBoothAssignmentRecords => Set<TripTollBoothAssignmentRecord>();
    public DbSet<FleetUnitGroupLinkRecord> FleetUnitGroupLinkRecords => Set<FleetUnitGroupLinkRecord>();
    public DbSet<FuelTripAuditRecord> FuelTripAuditRecords => Set<FuelTripAuditRecord>();

    public DbSet<Nom012WeightsAndDimensionsAuditRecord> Nom012WeightsAndDimensionsAuditRecords => Set<Nom012WeightsAndDimensionsAuditRecord>();
    public DbSet<SupplierFiscalRiskAuditRecord> SupplierFiscalRiskAuditRecords => Set<SupplierFiscalRiskAuditRecord>();
    public DbSet<PneumaticSystemAuditRecord> PneumaticSystemAuditRecords => Set<PneumaticSystemAuditRecord>();
    public DbSet<YardFuelSelfConsumptionRecord> YardFuelSelfConsumptionRecords => Set<YardFuelSelfConsumptionRecord>();
    public DbSet<VendorCashAdvanceAuthorizationRecord> VendorCashAdvanceAuthorizationRecords => Set<VendorCashAdvanceAuthorizationRecord>();
    public DbSet<PettyCashExpenseAuthorizationRecord> PettyCashExpenseAuthorizationRecords => Set<PettyCashExpenseAuthorizationRecord>();

    public DbSet<TollBoothReplenishmentAuthorizationRecord> TollBoothReplenishmentAuthorizationRecords => Set<TollBoothReplenishmentAuthorizationRecord>();
    public DbSet<VendorAccountsPayableAuthorizationRecord> VendorAccountsPayableAuthorizationRecords => Set<VendorAccountsPayableAuthorizationRecord>();
    public DbSet<VendorTaxInvoiceApprovalRecord> VendorTaxInvoiceApprovalRecords => Set<VendorTaxInvoiceApprovalRecord>();
    public DbSet<GenericTokenAuthorizationRecord> GenericTokenAuthorizationRecords => Set<GenericTokenAuthorizationRecord>();
    public DbSet<DispatchOrderAuthorizationRecord> DispatchOrderAuthorizationRecords => Set<DispatchOrderAuthorizationRecord>();
    public DbSet<PersonnelRequisitionAuthorizationRecord> PersonnelRequisitionAuthorizationRecords => Set<PersonnelRequisitionAuthorizationRecord>();

    public DbSet<OrderAdditionalChargeAuthorizationRecord> OrderAdditionalChargeAuthorizationRecords => Set<OrderAdditionalChargeAuthorizationRecord>();
    public DbSet<CommercialQuoteAuthorizationRecord> CommercialQuoteAuthorizationRecords => Set<CommercialQuoteAuthorizationRecord>();
    public DbSet<TripComplementaryExpenseAuthorizationRecord> TripComplementaryExpenseAuthorizationRecords => Set<TripComplementaryExpenseAuthorizationRecord>();
    public DbSet<EcmDownloadExpenseAuthorizationRecord> EcmDownloadExpenseAuthorizationRecords => Set<EcmDownloadExpenseAuthorizationRecord>();
    public DbSet<PerDiemViaticosAuthorizationRecord> PerDiemViaticosAuthorizationRecords => Set<PerDiemViaticosAuthorizationRecord>();
    public DbSet<ProcurementPurchaseOrderAuthorizationRecord> ProcurementPurchaseOrderAuthorizationRecords => Set<ProcurementPurchaseOrderAuthorizationRecord>();

    public DbSet<PensionAlimonyAuthorizationRecord> PensionAlimonyAuthorizationRecords => Set<PensionAlimonyAuthorizationRecord>();
    public DbSet<ChristmasBonusAuthorizationRecord> ChristmasBonusAuthorizationRecords => Set<ChristmasBonusAuthorizationRecord>();
    public DbSet<SavingsBankContributionAuthorizationRecord> SavingsBankContributionAuthorizationRecords => Set<SavingsBankContributionAuthorizationRecord>();
    public DbSet<YardFuelSelfConsumptionAuthorizationRecord> YardFuelSelfConsumptionAuthorizationRecords => Set<YardFuelSelfConsumptionAuthorizationRecord>();
    public DbSet<CommercialFreightAgreementAuthorizationRecord> CommercialFreightAgreementAuthorizationRecords => Set<CommercialFreightAgreementAuthorizationRecord>();
    public DbSet<CommercialSalesAgreementRateChangeAuthorizationRecord> CommercialSalesAgreementRateChangeAuthorizationRecords => Set<CommercialSalesAgreementRateChangeAuthorizationRecord>();

    public DbSet<SupplierQuotePurchaseOrderAuthorizationRecord> SupplierQuotePurchaseOrderAuthorizationRecords => Set<SupplierQuotePurchaseOrderAuthorizationRecord>();
    public DbSet<PettyCashReplenishmentAuthorizationRecord> PettyCashReplenishmentAuthorizationRecords => Set<PettyCashReplenishmentAuthorizationRecord>();
    public DbSet<VendorInvoiceBatchApprovalRecord> VendorInvoiceBatchApprovalRecords => Set<VendorInvoiceBatchApprovalRecord>();
    public DbSet<ExtraordinaryExpenseApprovalRecord> ExtraordinaryExpenseApprovalRecords => Set<ExtraordinaryExpenseApprovalRecord>();
    public DbSet<DriverSettlementAuthorizationRecord> DriverSettlementAuthorizationRecords => Set<DriverSettlementAuthorizationRecord>();
    public DbSet<PrePayrollAuthorizationRecord> PrePayrollAuthorizationRecords => Set<PrePayrollAuthorizationRecord>();

    public DbSet<ProfitSharingAuthorizationRecord> ProfitSharingAuthorizationRecords => Set<ProfitSharingAuthorizationRecord>();
    public DbSet<OperatorPerDiemTravelExpenseAuthorizationRecord> OperatorPerDiemTravelExpenseAuthorizationRecords => Set<OperatorPerDiemTravelExpenseAuthorizationRecord>();
    public DbSet<DieselFuelVoucherAuthorizationRecord> DieselFuelVoucherAuthorizationRecords => Set<DieselFuelVoucherAuthorizationRecord>();
    public DbSet<GeneralLedgerAuxiliaryInquiryRecord> GeneralLedgerAuxiliaryInquiryRecords => Set<GeneralLedgerAuxiliaryInquiryRecord>();
    public DbSet<SystemModuleHelpDocumentationRecord> SystemModuleHelpDocumentationRecords => Set<SystemModuleHelpDocumentationRecord>();
    public DbSet<FreightOrderInvoiceAttachmentRecord> FreightOrderInvoiceAttachmentRecords => Set<FreightOrderInvoiceAttachmentRecord>();

    public DbSet<GeneralBalanceSheetAccountRecord> GeneralBalanceSheetAccountRecords => Set<GeneralBalanceSheetAccountRecord>();
    public DbSet<GeneralBalanceSheetPeriodRecord> GeneralBalanceSheetPeriodRecords => Set<GeneralBalanceSheetPeriodRecord>();
    public DbSet<SatTrialBalanceAccountRecord> SatTrialBalanceAccountRecords => Set<SatTrialBalanceAccountRecord>();
    public DbSet<TreasuryBankAccountCatalogRecord> TreasuryBankAccountCatalogRecords => Set<TreasuryBankAccountCatalogRecord>();
    public DbSet<TreasuryBankStatementItemRecord> TreasuryBankStatementItemRecords => Set<TreasuryBankStatementItemRecord>();
    public DbSet<TreasuryBankTransactionRecord> TreasuryBankTransactionRecords => Set<TreasuryBankTransactionRecord>();

    public DbSet<EmailOutboxDetailAttachmentRecord> EmailOutboxDetailAttachmentRecords => Set<EmailOutboxDetailAttachmentRecord>();
    public DbSet<BeneficiaryCustomerPortfolioRecord> BeneficiaryCustomerPortfolioRecords => Set<BeneficiaryCustomerPortfolioRecord>();
    public DbSet<BeneficiaryAttachmentRecord> BeneficiaryAttachmentRecords => Set<BeneficiaryAttachmentRecord>();
    public DbSet<TripCancellationAuditLogRecord> TripCancellationAuditLogRecords => Set<TripCancellationAuditLogRecord>();
    public DbSet<EngineControlModuleDownloadLogRecord> EngineControlModuleDownloadLogRecords => Set<EngineControlModuleDownloadLogRecord>();
    public DbSet<ElectronicLoggingDeviceHoursOfServiceLogRecord> ElectronicLoggingDeviceHoursOfServiceLogRecords => Set<ElectronicLoggingDeviceHoursOfServiceLogRecord>();

    public DbSet<TripMasterLogOperationalSummaryRecord> TripMasterLogOperationalSummaryRecords => Set<TripMasterLogOperationalSummaryRecord>();
    public DbSet<TripMasterPreLogConversionRecord> TripMasterPreLogConversionRecords => Set<TripMasterPreLogConversionRecord>();
    public DbSet<TripDispatchEquipmentAssignmentRecord> TripDispatchEquipmentAssignmentRecords => Set<TripDispatchEquipmentAssignmentRecord>();
    public DbSet<TripDispatchStampingNotificationRecord> TripDispatchStampingNotificationRecords => Set<TripDispatchStampingNotificationRecord>();
    public DbSet<TripDistanceOdometerAuditRecord> TripDistanceOdometerAuditRecords => Set<TripDistanceOdometerAuditRecord>();
    public DbSet<OperatorAnnualImssDeductionRecord> OperatorAnnualImssDeductionRecords => Set<OperatorAnnualImssDeductionRecord>();

    public DbSet<StatutoryHolidayCalendarRecord> StatutoryHolidayCalendarRecords => Set<StatutoryHolidayCalendarRecord>();
    public DbSet<OperatorTaxRateAdjustmentAuthorizationRecord> OperatorTaxRateAdjustmentAuthorizationRecords => Set<OperatorTaxRateAdjustmentAuthorizationRecord>();
    public DbSet<SatCfdiCancellationSyncRecord> SatCfdiCancellationSyncRecords => Set<SatCfdiCancellationSyncRecord>();
    public DbSet<VendorAdvanceCancellationRecord> VendorAdvanceCancellationRecords => Set<VendorAdvanceCancellationRecord>();
    public DbSet<VendorAdvanceBalanceAdjustmentRecord> VendorAdvanceBalanceAdjustmentRecords => Set<VendorAdvanceBalanceAdjustmentRecord>();
    public DbSet<InvoiceCancellationWorkflowRecord> InvoiceCancellationWorkflowRecords => Set<InvoiceCancellationWorkflowRecord>();

    public DbSet<InvoiceCancellationWorkflowV2Record> InvoiceCancellationWorkflowV2Records => Set<InvoiceCancellationWorkflowV2Record>();
    public DbSet<FileMetadataVaultUploadRecord> FileMetadataVaultUploadRecords => Set<FileMetadataVaultUploadRecord>();
    public DbSet<FuelDieselDispatchTrackingRecord> FuelDieselDispatchTrackingRecords => Set<FuelDieselDispatchTrackingRecord>();
    public DbSet<FuelDieselSettlementPendingRecord> FuelDieselSettlementPendingRecords => Set<FuelDieselSettlementPendingRecord>();
    public DbSet<FuelDieselMasterControlRecord> FuelDieselMasterControlRecords => Set<FuelDieselMasterControlRecord>();
    public DbSet<CartaPorteCancellationAuditRecord> CartaPorteCancellationAuditRecords => Set<CartaPorteCancellationAuditRecord>();

    public DbSet<HighwayTollBoothCatalogRecord> HighwayTollBoothCatalogRecords => Set<HighwayTollBoothCatalogRecord>();
    public DbSet<TollBoothExpenseAuthorizationRecord> TollBoothExpenseAuthorizationRecords => Set<TollBoothExpenseAuthorizationRecord>();
    public DbSet<TollConcessionCfdiReconciliationRecord> TollConcessionCfdiReconciliationRecords => Set<TollConcessionCfdiReconciliationRecord>();
    public DbSet<TollCfdiAuthorizationRecord> TollCfdiAuthorizationRecords => Set<TollCfdiAuthorizationRecord>();
    public DbSet<TollConcessionCfdiComplementRecord> TollConcessionCfdiComplementRecords => Set<TollConcessionCfdiComplementRecord>();
    public DbSet<TollElectronicTagCrossingRecord> TollElectronicTagCrossingRecords => Set<TollElectronicTagCrossingRecord>();

    public DbSet<SatAccountCatalogRecord> SatAccountCatalogRecords => Set<SatAccountCatalogRecord>();
    public DbSet<ExistingJournalVoucherCatalogRecord> ExistingJournalVoucherCatalogRecords => Set<ExistingJournalVoucherCatalogRecord>();
    public DbSet<ExistingJournalVoucherDetailCfdiRecord> ExistingJournalVoucherDetailCfdiRecords => Set<ExistingJournalVoucherDetailCfdiRecord>();
    public DbSet<PayrollCostCenterDeductionAccountRecord> PayrollCostCenterDeductionAccountRecords => Set<PayrollCostCenterDeductionAccountRecord>();
    public DbSet<PayrollCostCenterEmployerObligationAccountRecord> PayrollCostCenterEmployerObligationAccountRecords => Set<PayrollCostCenterEmployerObligationAccountRecord>();
    public DbSet<PayrollCostCenterPerceptionAccountRecord> PayrollCostCenterPerceptionAccountRecords => Set<PayrollCostCenterPerceptionAccountRecord>();
    public DbSet<PayrollCostCenterProvisionAccountRecord> PayrollCostCenterProvisionAccountRecords => Set<PayrollCostCenterProvisionAccountRecord>();

    public DbSet<TrailerNom068InspectionCertificateRecord> TrailerNom068InspectionCertificateRecords => Set<TrailerNom068InspectionCertificateRecord>();
    public DbSet<YardPreCoolingCertificateRecord> YardPreCoolingCertificateRecords => Set<YardPreCoolingCertificateRecord>();
    public DbSet<IssuedCfdiCounterReportRecord> IssuedCfdiCounterReportRecords => Set<IssuedCfdiCounterReportRecord>();
    public DbSet<DynamicChecklistTemplateRecord> DynamicChecklistTemplateRecords => Set<DynamicChecklistTemplateRecord>();
    public DbSet<DynamicChecklistCompletionRecord> DynamicChecklistCompletionRecords => Set<DynamicChecklistCompletionRecord>();
    public DbSet<YardDockAppointmentRecord> YardDockAppointmentRecords => Set<YardDockAppointmentRecord>();

    public DbSet<WorkshopCalendarAppointmentRecord> WorkshopCalendarAppointmentRecords => Set<WorkshopCalendarAppointmentRecord>();
    public DbSet<PaymentComplementSatCheckLogRecord> PaymentComplementSatCheckLogRecords => Set<PaymentComplementSatCheckLogRecord>();
    public DbSet<DynamicChecklistProgressRecord> DynamicChecklistProgressRecords => Set<DynamicChecklistProgressRecord>();

    public DbSet<BankReconciliationDossierDocumentRecord> BankReconciliationDossierDocumentRecords => Set<BankReconciliationDossierDocumentRecord>();
    public DbSet<MonthlyTollPayableReconciliationRecord> MonthlyTollPayableReconciliationRecords => Set<MonthlyTollPayableReconciliationRecord>();

    public DbSet<CfdiExpenseReconciliationLinkRecord> CfdiExpenseReconciliationLinkRecords => Set<CfdiExpenseReconciliationLinkRecord>();
    public DbSet<IaveTollReconciliationMatchRecord> IaveTollReconciliationMatchRecords => Set<IaveTollReconciliationMatchRecord>();
    public DbSet<CreditNotePayableApplicationRecord> CreditNotePayableApplicationRecords => Set<CreditNotePayableApplicationRecord>();
    public DbSet<SupervisorUnitCellAssignmentRecord> SupervisorUnitCellAssignmentRecords => Set<SupervisorUnitCellAssignmentRecord>();
    public DbSet<CorporateCreditCardStatementLineRecord> CorporateCreditCardStatementLineRecords => Set<CorporateCreditCardStatementLineRecord>();

    public DbSet<LeaseInvoiceUnitReconciliationRecord> LeaseInvoiceUnitReconciliationRecords => Set<LeaseInvoiceUnitReconciliationRecord>();
    public DbSet<FuelLoadTripBitacoraLinkRecord> FuelLoadTripBitacoraLinkRecords => Set<FuelLoadTripBitacoraLinkRecord>();
    public DbSet<FuelLoadCxPLinkLegacyRecord> FuelLoadCxPLinkLegacyRecords => Set<FuelLoadCxPLinkLegacyRecord>();
    public DbSet<FuelInvoiceChargeReconciliationRecord> FuelInvoiceChargeReconciliationRecords => Set<FuelInvoiceChargeReconciliationRecord>();
    public DbSet<TollTicketInvoiceReconciliationRecord> TollTicketInvoiceReconciliationRecords => Set<TollTicketInvoiceReconciliationRecord>();
    public DbSet<IaveInvoiceExcelReconciliationRecord> IaveInvoiceExcelReconciliationRecords => Set<IaveInvoiceExcelReconciliationRecord>();

    public DbSet<ManeuverInvoiceReconciliationRecord> ManeuverInvoiceReconciliationRecords => Set<ManeuverInvoiceReconciliationRecord>();
    public DbSet<ConsignmentWarehouseExitInvoiceLinkRecord> ConsignmentWarehouseExitInvoiceLinkRecords => Set<ConsignmentWarehouseExitInvoiceLinkRecord>();
    public DbSet<YardManeuverVoucherInvoiceLinkRecord> YardManeuverVoucherInvoiceLinkRecords => Set<YardManeuverVoucherInvoiceLinkRecord>();
    public DbSet<PermitCarrierTripInvoiceLinkRecord> PermitCarrierTripInvoiceLinkRecords => Set<PermitCarrierTripInvoiceLinkRecord>();
    public DbSet<UserValidationRuleWhatsAppGroupRecord> UserValidationRuleWhatsAppGroupRecords => Set<UserValidationRuleWhatsAppGroupRecord>();
    public DbSet<BeneficiaryCfdiXmlNodeConfigRecord> BeneficiaryCfdiXmlNodeConfigRecords => Set<BeneficiaryCfdiXmlNodeConfigRecord>();

    public DbSet<ModuleDynamicGridColumnConfigRecord> ModuleDynamicGridColumnConfigRecords => Set<ModuleDynamicGridColumnConfigRecord>();
    public DbSet<DispatchDocumentVisibilityConfigRecord> DispatchDocumentVisibilityConfigRecords => Set<DispatchDocumentVisibilityConfigRecord>();
    public DbSet<CompanyPaymentCutoffDayRecord> CompanyPaymentCutoffDayRecords => Set<CompanyPaymentCutoffDayRecord>();
    public DbSet<CompanyUnitMileageTypeConfigRecord> CompanyUnitMileageTypeConfigRecords => Set<CompanyUnitMileageTypeConfigRecord>();
    public DbSet<CompanySettlementRuleActivationRecord> CompanySettlementRuleActivationRecords => Set<CompanySettlementRuleActivationRecord>();
    public DbSet<CompanyPayrollConfigSettingRecord> CompanyPayrollConfigSettingRecords => Set<CompanyPayrollConfigSettingRecord>();
    public DbSet<MaintenanceOrderPdfTemplateLinkRecord> MaintenanceOrderPdfTemplateLinkRecords => Set<MaintenanceOrderPdfTemplateLinkRecord>();

    public DbSet<CompanyEmailTemplateConfigRecord> CompanyEmailTemplateConfigRecords => Set<CompanyEmailTemplateConfigRecord>();
    public DbSet<ManualBeneficiaryEmailTemplateRecord> ManualBeneficiaryEmailTemplateRecords => Set<ManualBeneficiaryEmailTemplateRecord>();
    public DbSet<CompanyPdfTemplateSelectionRecord> CompanyPdfTemplateSelectionRecords => Set<CompanyPdfTemplateSelectionRecord>();
    public DbSet<CompanyReshipmentRuleConfigRecord> CompanyReshipmentRuleConfigRecords => Set<CompanyReshipmentRuleConfigRecord>();
    public DbSet<CompanyBusinessRuleConfigRecord> CompanyBusinessRuleConfigRecords => Set<CompanyBusinessRuleConfigRecord>();
    public DbSet<DynamicWebControlRuleConfigRecord> DynamicWebControlRuleConfigRecords => Set<DynamicWebControlRuleConfigRecord>();

    public DbSet<UserDynamicWebControlRuleConfigRecord> UserDynamicWebControlRuleConfigRecords => Set<UserDynamicWebControlRuleConfigRecord>();
    public DbSet<CompanyDownloadFileNamePolicyRecord> CompanyDownloadFileNamePolicyRecords => Set<CompanyDownloadFileNamePolicyRecord>();
    public DbSet<CompanyDynamicDocumentFileNameRecord> CompanyDynamicDocumentFileNameRecords => Set<CompanyDynamicDocumentFileNameRecord>();
    public DbSet<FuelChargeConfirmationRecord> FuelChargeConfirmationRecords => Set<FuelChargeConfirmationRecord>();
    public DbSet<WorkshopAppointmentConfirmationRecord> WorkshopAppointmentConfirmationRecords => Set<WorkshopAppointmentConfirmationRecord>();
    public DbSet<MixturePreparationConfirmationRecord> MixturePreparationConfirmationRecords => Set<MixturePreparationConfirmationRecord>();
    public DbSet<SupplierPaymentConfirmationRecord> SupplierPaymentConfirmationRecords => Set<SupplierPaymentConfirmationRecord>();

    public DbSet<WarehouseItemReceiptConfirmationRecord> WarehouseItemReceiptConfirmationRecords => Set<WarehouseItemReceiptConfirmationRecord>();
    public DbSet<WorkshopPartReceiptConfirmationRecord> WorkshopPartReceiptConfirmationRecords => Set<WorkshopPartReceiptConfirmationRecord>();
    public DbSet<CafeteriaTicketConfirmationRecord> CafeteriaTicketConfirmationRecords => Set<CafeteriaTicketConfirmationRecord>();
    public DbSet<InterWarehouseTransferConfirmationRecord> InterWarehouseTransferConfirmationRecords => Set<InterWarehouseTransferConfirmationRecord>();
    public DbSet<SelfConsumptionFuelTransferRequestRecord> SelfConsumptionFuelTransferRequestRecords => Set<SelfConsumptionFuelTransferRequestRecord>();
    public DbSet<ElectronicAccountingTrialBalanceLineRecord> ElectronicAccountingTrialBalanceLineRecords => Set<ElectronicAccountingTrialBalanceLineRecord>();

    public DbSet<ElectronicAccountingFiscalPeriodRecord> ElectronicAccountingFiscalPeriodRecords => Set<ElectronicAccountingFiscalPeriodRecord>();
    public DbSet<ElectronicAccountingChartAccountRecord> ElectronicAccountingChartAccountRecords => Set<ElectronicAccountingChartAccountRecord>();
    public DbSet<ElectronicAccountingChartXmlRecord> ElectronicAccountingChartXmlRecords => Set<ElectronicAccountingChartXmlRecord>();
    public DbSet<ElectronicAccountingTrialBalanceXmlRecord> ElectronicAccountingTrialBalanceXmlRecords => Set<ElectronicAccountingTrialBalanceXmlRecord>();
    public DbSet<ElectronicAccountingPolicyHeaderRecord> ElectronicAccountingPolicyHeaderRecords => Set<ElectronicAccountingPolicyHeaderRecord>();
    public DbSet<ElectronicAccountingPolicyEntryRecord> ElectronicAccountingPolicyEntryRecords => Set<ElectronicAccountingPolicyEntryRecord>();

    public DbSet<BatchCxpAccountingQueueRecord> BatchCxpAccountingQueueRecords => Set<BatchCxpAccountingQueueRecord>();
    public DbSet<CrmContactDirectoryRecord> CrmContactDirectoryRecords => Set<CrmContactDirectoryRecord>();
    public DbSet<CrmContactTaskFollowUpRecord> CrmContactTaskFollowUpRecords => Set<CrmContactTaskFollowUpRecord>();
    public DbSet<VendorInvoiceReceiptVoucherRecord> VendorInvoiceReceiptVoucherRecords => Set<VendorInvoiceReceiptVoucherRecord>();
    public DbSet<YardGateUnitMovementRecord> YardGateUnitMovementRecords => Set<YardGateUnitMovementRecord>();
    public DbSet<AgreementRouteSegmentTollRecord> AgreementRouteSegmentTollRecords => Set<AgreementRouteSegmentTollRecord>();
    public DbSet<AllyCarrierCommercialAgreementRecord> AllyCarrierCommercialAgreementRecords => Set<AllyCarrierCommercialAgreementRecord>();

    public DbSet<CommercialSalesAgreementBrowseRecord> CommercialSalesAgreementBrowseRecords => Set<CommercialSalesAgreementBrowseRecord>();
    public DbSet<VehicleRouteTariffConfigRecord> VehicleRouteTariffConfigRecords => Set<VehicleRouteTariffConfigRecord>();
    public DbSet<FreightCostQuotationRecord> FreightCostQuotationRecords => Set<FreightCostQuotationRecord>();
    public DbSet<FreightCostQuotationSegmentRecord> FreightCostQuotationSegmentRecords => Set<FreightCostQuotationSegmentRecord>();
    public DbSet<CrmSalesQuotationRecord> CrmSalesQuotationRecords => Set<CrmSalesQuotationRecord>();
    public DbSet<CrmSalesQuotationLineRecord> CrmSalesQuotationLineRecords => Set<CrmSalesQuotationLineRecord>();
    public DbSet<WarehouseCriticalStockItemRecord> WarehouseCriticalStockItemRecords => Set<WarehouseCriticalStockItemRecord>();
    public DbSet<VendorPortalAccountRecord> VendorPortalAccountRecords => Set<VendorPortalAccountRecord>();

    public DbSet<SatellitePatrimonialCustodyRecord> SatellitePatrimonialCustodyRecords => Set<SatellitePatrimonialCustodyRecord>();
    public DbSet<VehicleTransitDamageRecord> VehicleTransitDamageRecords => Set<VehicleTransitDamageRecord>();
    public DbSet<CrmExecutiveDashboardGoalRecord> CrmExecutiveDashboardGoalRecords => Set<CrmExecutiveDashboardGoalRecord>();
    public DbSet<TreasuryDirectDepositRequestRecord> TreasuryDirectDepositRequestRecords => Set<TreasuryDirectDepositRequestRecord>();
    public DbSet<ApiFileDownloadQueueRecord> ApiFileDownloadQueueRecords => Set<ApiFileDownloadQueueRecord>();
    public DbSet<SatBulkDownloadRequestRecord> SatBulkDownloadRequestRecords => Set<SatBulkDownloadRequestRecord>();

    public DbSet<TripAssignmentDetailHeaderRecord> TripAssignmentDetailHeaderRecords => Set<TripAssignmentDetailHeaderRecord>();
    public DbSet<TripAssignmentDetailSegmentRecord> TripAssignmentDetailSegmentRecords => Set<TripAssignmentDetailSegmentRecord>();
    public DbSet<TripAssignmentDetailTollBoothRecord> TripAssignmentDetailTollBoothRecords => Set<TripAssignmentDetailTollBoothRecord>();
    public DbSet<ContainerSizeCatalogRecord> ContainerSizeCatalogRecords => Set<ContainerSizeCatalogRecord>();
    public DbSet<AuxiliaryAccountingLedgerEntryRecord> AuxiliaryAccountingLedgerEntryRecords => Set<AuxiliaryAccountingLedgerEntryRecord>();
    public DbSet<SavingsFundAmortizationHeaderRecord> SavingsFundAmortizationHeaderRecords => Set<SavingsFundAmortizationHeaderRecord>();
    public DbSet<SavingsFundAmortizationInstallmentRecord> SavingsFundAmortizationInstallmentRecords => Set<SavingsFundAmortizationInstallmentRecord>();
    public DbSet<VoucherOriginDrilldownRecord> VoucherOriginDrilldownRecords => Set<VoucherOriginDrilldownRecord>();
    public DbSet<PettyCashReplenishmentMovementRecord> PettyCashReplenishmentMovementRecords => Set<PettyCashReplenishmentMovementRecord>();

    public DbSet<TripRouteDetailSegmentRecord> TripRouteDetailSegmentRecords => Set<TripRouteDetailSegmentRecord>();
    public DbSet<TripRouteDetailTollRecord> TripRouteDetailTollRecords => Set<TripRouteDetailTollRecord>();
    public DbSet<ClientDepositReturnRecord> ClientDepositReturnRecords => Set<ClientDepositReturnRecord>();
    public DbSet<WarehouseEntryPendingReturnRecord> WarehouseEntryPendingReturnRecords => Set<WarehouseEntryPendingReturnRecord>();
    public DbSet<WarehouseSupplierReturnRecord> WarehouseSupplierReturnRecords => Set<WarehouseSupplierReturnRecord>();
    public DbSet<EmployeeUniformTerminationReturnRecord> EmployeeUniformTerminationReturnRecords => Set<EmployeeUniformTerminationReturnRecord>();
    public DbSet<PneumaticAirLeakDiagnosticRecord> PneumaticAirLeakDiagnosticRecords => Set<PneumaticAirLeakDiagnosticRecord>();
    public DbSet<InsuranceAdjusterDictamenRecord> InsuranceAdjusterDictamenRecords => Set<InsuranceAdjusterDictamenRecord>();
    public DbSet<UvaVerificationDictamenRecord> UvaVerificationDictamenRecords => Set<UvaVerificationDictamenRecord>();
    public DbSet<YardFuelDispenserAuditRecord> YardFuelDispenserAuditRecords => Set<YardFuelDispenserAuditRecord>();
    public DbSet<TripDispersionOrderRecord> TripDispersionOrderRecords => Set<TripDispersionOrderRecord>();
    public DbSet<FleetUnitGroupMonitoringRecord> FleetUnitGroupMonitoringRecords => Set<FleetUnitGroupMonitoringRecord>();
    public DbSet<UnitAvailabilityYardRecord> UnitAvailabilityYardRecords => Set<UnitAvailabilityYardRecord>();
    public DbSet<UnitAvailabilityFollowUpWindowConfig> UnitAvailabilityFollowUpWindowConfigs => Set<UnitAvailabilityFollowUpWindowConfig>();
    public DbSet<OwnerPayTripDispatchOrderRecord> OwnerPayTripDispatchOrderRecords => Set<OwnerPayTripDispatchOrderRecord>();
    public DbSet<TripAttachmentDossierLegacyRecord> TripAttachmentDossierLegacyRecords => Set<TripAttachmentDossierLegacyRecord>();
    public DbSet<TripDispatchDocumentPacketRecord> TripDispatchDocumentPacketRecords => Set<TripDispatchDocumentPacketRecord>();
    public DbSet<OperatorUniformEndowmentRecord> OperatorUniformEndowmentRecords => Set<OperatorUniformEndowmentRecord>();
    public DbSet<EcmPositionHistoryLegacyRecord> EcmPositionHistoryLegacyRecords => Set<EcmPositionHistoryLegacyRecord>();
    public DbSet<ExternalEdiOrderLegacyRecord> ExternalEdiOrderLegacyRecords => Set<ExternalEdiOrderLegacyRecord>();
    public DbSet<PettyCashStatementMovementRecord> PettyCashStatementMovementRecords => Set<PettyCashStatementMovementRecord>();
    public DbSet<CrmExecutiveDirectoryRecord> CrmExecutiveDirectoryRecords => Set<CrmExecutiveDirectoryRecord>();
    public DbSet<CrmExecutiveCompanyLinkRecord> CrmExecutiveCompanyLinkRecords => Set<CrmExecutiveCompanyLinkRecord>();
    public DbSet<UnlinkedAuditedTravelExpenseRecord> UnlinkedAuditedTravelExpenseRecords => Set<UnlinkedAuditedTravelExpenseRecord>();
    public DbSet<PendingFreightOrderMassDeleteRecord> PendingFreightOrderMassDeleteRecords => Set<PendingFreightOrderMassDeleteRecord>();
    public DbSet<CompanyFiscalProfileLegacyRecord> CompanyFiscalProfileLegacyRecords => Set<CompanyFiscalProfileLegacyRecord>();
    public DbSet<CrmCompanyDirectoryRecord> CrmCompanyDirectoryRecords => Set<CrmCompanyDirectoryRecord>();
    public DbSet<WarehousePurchaseEntryMonitorRecord> WarehousePurchaseEntryMonitorRecords => Set<WarehousePurchaseEntryMonitorRecord>();
    public DbSet<SettlementReceiptEmailDispatchRecord> SettlementReceiptEmailDispatchRecords => Set<SettlementReceiptEmailDispatchRecord>();
    public DbSet<PermitCarrierEquipmentRosterRecord> PermitCarrierEquipmentRosterRecords => Set<PermitCarrierEquipmentRosterRecord>();
    public DbSet<CostCenterSpecificationDetailRecord> CostCenterSpecificationDetailRecords => Set<CostCenterSpecificationDetailRecord>();
    public DbSet<IncomeStatementReportLineRecord> IncomeStatementReportLineRecords => Set<IncomeStatementReportLineRecord>();
    public DbSet<VendorComplianceDocumentRecord> VendorComplianceDocumentRecords => Set<VendorComplianceDocumentRecord>();
    public DbSet<PendingVinBillingQueueRecord> PendingVinBillingQueueRecords => Set<PendingVinBillingQueueRecord>();
    public DbSet<PendingStampPreInvoiceRecord> PendingStampPreInvoiceRecords => Set<PendingStampPreInvoiceRecord>();
    public DbSet<SettlementCfdiStampReportRecord> SettlementCfdiStampReportRecords => Set<SettlementCfdiStampReportRecord>();
    public DbSet<WeeklyCashFlowForecastRecord> WeeklyCashFlowForecastRecords => Set<WeeklyCashFlowForecastRecord>();
    public DbSet<GcExtraordinaryExpenseApprovalRecord> GcExtraordinaryExpenseApprovalRecords => Set<GcExtraordinaryExpenseApprovalRecord>();
    public DbSet<WarehouseRecoveryEntryHistoryRecord> WarehouseRecoveryEntryHistoryRecords => Set<WarehouseRecoveryEntryHistoryRecord>();
    public DbSet<ExtraordinaryExpenseReceiptMasterRecord> ExtraordinaryExpenseReceiptMasterRecords => Set<ExtraordinaryExpenseReceiptMasterRecord>();
    public DbSet<DynamicReportChartConfigRecord> DynamicReportChartConfigRecords => Set<DynamicReportChartConfigRecord>();
    public DbSet<ExecutiveKpiChartSeriesRecord> ExecutiveKpiChartSeriesRecords => Set<ExecutiveKpiChartSeriesRecord>();
    public DbSet<UserKpiChartAssignmentRecord> UserKpiChartAssignmentRecords => Set<UserKpiChartAssignmentRecord>();
    public DbSet<KpiChartGroupPermissionRecord> KpiChartGroupPermissionRecords => Set<KpiChartGroupPermissionRecord>();
    public DbSet<AssignedToolLoanRecord> AssignedToolLoanRecords => Set<AssignedToolLoanRecord>();
    public DbSet<TripLogTrackingHistoryRecord> TripLogTrackingHistoryRecords => Set<TripLogTrackingHistoryRecord>();
    public DbSet<YardMovementHistoryRecord> YardMovementHistoryRecords => Set<YardMovementHistoryRecord>();
    public DbSet<GpsUnitPositionHistoryRecord> GpsUnitPositionHistoryRecords => Set<GpsUnitPositionHistoryRecord>();
    public DbSet<UnitTraceabilityMovementRecord> UnitTraceabilityMovementRecords => Set<UnitTraceabilityMovementRecord>();
    public DbSet<UnitAccessoryHistoryRecord> UnitAccessoryHistoryRecords => Set<UnitAccessoryHistoryRecord>();
    public DbSet<TravelExpenseReceiptHistoryRecord> TravelExpenseReceiptHistoryRecords => Set<TravelExpenseReceiptHistoryRecord>();
    public DbSet<WarehouseStockEntryHistoryRecord> WarehouseStockEntryHistoryRecords => Set<WarehouseStockEntryHistoryRecord>();
    public DbSet<TrailerSuspensionHistoryRecord> TrailerSuspensionHistoryRecords => Set<TrailerSuspensionHistoryRecord>();
    public DbSet<HomeOfficeAuthorizationRecord> HomeOfficeAuthorizationRecords => Set<HomeOfficeAuthorizationRecord>();
    public DbSet<OvertimeAuthorizationLegacyRecord> OvertimeAuthorizationLegacyRecords => Set<OvertimeAuthorizationLegacyRecord>();
    public DbSet<InsuranceIndemnityRecoveryRecord> InsuranceIndemnityRecoveryRecords => Set<InsuranceIndemnityRecoveryRecord>();
    public DbSet<TravelExpenseInformativeHeaderRecord> TravelExpenseInformativeHeaderRecords => Set<TravelExpenseInformativeHeaderRecord>();
    public DbSet<TravelExpenseInformativeLineRecord> TravelExpenseInformativeLineRecords => Set<TravelExpenseInformativeLineRecord>();
    public DbSet<CtpatSecurityInspectionRecord> CtpatSecurityInspectionRecords => Set<CtpatSecurityInspectionRecord>();
    public DbSet<Nom068PhysicalMechanicalInspectionRecord> Nom068PhysicalMechanicalInspectionRecords => Set<Nom068PhysicalMechanicalInspectionRecord>();
    public DbSet<TrailerAirBrakeInspectionLegacyRecord> TrailerAirBrakeInspectionLegacyRecords => Set<TrailerAirBrakeInspectionLegacyRecord>();
    public DbSet<ChecklistInspectionSummaryRecord> ChecklistInspectionSummaryRecords => Set<ChecklistInspectionSummaryRecord>();
    public DbSet<PreTripInspectionFollowUpOrderRecord> PreTripInspectionFollowUpOrderRecords => Set<PreTripInspectionFollowUpOrderRecord>();
    public DbSet<ReeferThermographInventoryRecord> ReeferThermographInventoryRecords => Set<ReeferThermographInventoryRecord>();
    public DbSet<YardUniformInventoryRecord> YardUniformInventoryRecords => Set<YardUniformInventoryRecord>();
    public DbSet<WarehouseProductKardexRecord> WarehouseProductKardexRecords => Set<WarehouseProductKardexRecord>();
    public DbSet<InvoiceStartDateReleaseRecord> InvoiceStartDateReleaseRecords => Set<InvoiceStartDateReleaseRecord>();
    public DbSet<GeneralLedgerMayorEntryRecord> GeneralLedgerMayorEntryRecords => Set<GeneralLedgerMayorEntryRecord>();
    public DbSet<CarrierRigVinBitacoraLinkRecord> CarrierRigVinBitacoraLinkRecords => Set<CarrierRigVinBitacoraLinkRecord>();
    public DbSet<DriverTripSettlementControlRecord> DriverTripSettlementControlRecords => Set<DriverTripSettlementControlRecord>();
    public DbSet<PriorSettlementAgreementBalanceRecord> PriorSettlementAgreementBalanceRecords => Set<PriorSettlementAgreementBalanceRecord>();
    public DbSet<SettlementFuelBonusAuditRecord> SettlementFuelBonusAuditRecords => Set<SettlementFuelBonusAuditRecord>();
    public DbSet<TeamDriverSettlementReadOnlyRecord> TeamDriverSettlementReadOnlyRecords => Set<TeamDriverSettlementReadOnlyRecord>();
    public DbSet<SettlementDeductionDetailLegacyRecord> SettlementDeductionDetailLegacyRecords => Set<SettlementDeductionDetailLegacyRecord>();
    public DbSet<TripSettlementMarginBiRecord> TripSettlementMarginBiRecords => Set<TripSettlementMarginBiRecord>();
    public DbSet<OperatorSettlementSummaryLegacyRecord> OperatorSettlementSummaryLegacyRecords => Set<OperatorSettlementSummaryLegacyRecord>();
    public DbSet<SettlementPayrollSatReceiptRecord> SettlementPayrollSatReceiptRecords => Set<SettlementPayrollSatReceiptRecord>();
    public DbSet<OperatorSettlementRouteLegPaymentRecord> OperatorSettlementRouteLegPaymentRecords => Set<OperatorSettlementRouteLegPaymentRecord>();
    public DbSet<SystemModuleCatalogLegacyRecord> SystemModuleCatalogLegacyRecords => Set<SystemModuleCatalogLegacyRecord>();
    public DbSet<SatArt69BBlacklistEntryRecord> SatArt69BBlacklistEntryRecords => Set<SatArt69BBlacklistEntryRecord>();
    public DbSet<TireTreadInventoryLegacyRecord> TireTreadInventoryLegacyRecords => Set<TireTreadInventoryLegacyRecord>();
    public DbSet<BiometricAttendancePunchLegacyRecord> BiometricAttendancePunchLegacyRecords => Set<BiometricAttendancePunchLegacyRecord>();
    public DbSet<SystemPageAccessAuditLegacyRecord> SystemPageAccessAuditLegacyRecords => Set<SystemPageAccessAuditLegacyRecord>();
    public DbSet<TrailerMaintenanceOrderBrowserRecord> TrailerMaintenanceOrderBrowserRecords => Set<TrailerMaintenanceOrderBrowserRecord>();
    public DbSet<DealerNetworkGeoMapRecord> DealerNetworkGeoMapRecords => Set<DealerNetworkGeoMapRecord>();
    public DbSet<LocalityGeoMapLegacyRecord> LocalityGeoMapLegacyRecords => Set<LocalityGeoMapLegacyRecord>();
    public DbSet<PreBitacoraRouteSegmentLegacyRecord> PreBitacoraRouteSegmentLegacyRecords => Set<PreBitacoraRouteSegmentLegacyRecord>();
    public DbSet<PreBitacoraFerryTicketLegacyRecord> PreBitacoraFerryTicketLegacyRecords => Set<PreBitacoraFerryTicketLegacyRecord>();
    public DbSet<SatDownloadedVoucherMetadataRecord> SatDownloadedVoucherMetadataRecords => Set<SatDownloadedVoucherMetadataRecord>();
    public DbSet<ExecutiveKpiMetricTargetRecord> ExecutiveKpiMetricTargetRecords => Set<ExecutiveKpiMetricTargetRecord>();
}
