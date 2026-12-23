// Vortex ERP - Modular Engine Types Part 185
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateCommercialAgreementAddendumFolioRequest {
  commercialAgreementId: number;
  folioNumber: string;
  addendumDescription: string;
  addendumVersion: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  adjustedFuelBasePriceMxn: number;
  generalRateAdjustmentPercentage: number;
  status: string;
}

export interface CommercialAgreementApprovalLogDto {
  id: number;
  companyId: number;
  commercialAgreementId: number;
  agreementFolio: string;
  customerName: string;
  agreedFreightRateMxn: number;
  targetProfitMarginPercentage: number;
  approvalLevelRequired: string;
  decision: string;
  reviewerComments: string;
  reviewerUserName: string;
  decidedAtUtc?: string | null;
  createdAtUtc: string;
}

export interface EvaluateAgreementApprovalRequest {
  commercialAgreementId: number;
  agreementFolio: string;
  customerName: string;
  agreedFreightRateMxn: number;
  targetProfitMarginPercentage: number;
  decision: string;
  reviewerComments?: string;
}

export interface CustomerFreightDepositDto {
  id: number;
  companyId: number;
  depositFolio: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  depositType: string;
  bankAccountName: string;
  bankReferenceTrackingCode: string;
  paymentMethod: string;
  currency: string;
  totalDepositAmountMxn: number;
  appliedAmountMxn: number;
  refundedAmountMxn: number;
  availableBalanceMxn: number;
  depositDateUtc: string;
  status: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateCustomerFreightDepositRequest {
  depositFolio: string;
  customerId: number;
  customerName: string;
  customerRfc?: string;
  depositType: string;
  bankAccountName: string;
  bankReferenceTrackingCode?: string;
  paymentMethod: string;
  currency: string;
  totalDepositAmountMxn: number;
  depositDateUtc: string;
  notes?: string;
}

export interface CustomerFreightDepositRefundDto {
  id: number;
  companyId: number;
  customerFreightDepositId: number;
  refundFolio: string;
  customerId: number;
  customerName: string;
  refundAmountMxn: number;
  sourceBankAccountName: string;
  customerDestinationAccountClabe: string;
  speiTrackingKey: string;
  refundReason: string;
  status: string;
  authorizedBy: string;
  authorizedAtUtc?: string | null;
  createdAtUtc: string;
}

export interface CreateCustomerFreightDepositRefundRequest {
  customerFreightDepositId: number;
  refundFolio: string;
  customerId: number;
  customerName: string;
  refundAmountMxn: number;
  sourceBankAccountName: string;
  customerDestinationAccountClabe: string;
  speiTrackingKey?: string;
  refundReason: string;
}

export interface CommercialCreditNoteReasonDto {
  id: number;
  companyId: number;
  reasonCode: string;
  reasonDescription: string;
  satConceptCode: string;
  category: string;
  requiresOperationalClaimReport: boolean;
  maxAllowedPercentageWithoutDualApproval: number;
  status: string;
  createdAtUtc: string;
}

export interface CreateCommercialCreditNoteReasonRequest {
  reasonCode: string;
  reasonDescription: string;
  satConceptCode: string;
  category: string;
  requiresOperationalClaimReport: boolean;
  maxAllowedPercentageWithoutDualApproval: number;
}

export interface CommercialFreightCreditNoteDto {
  id: number;
  companyId: number;
  creditNoteFolio: string;
  serie: string;
  customerId: number;
  customerName: string;
  customerRfc: string;
  reasonId: number;
  reasonCode: string;
  reasonDescription: string;
  relatedInvoiceId?: number | null;
  relatedInvoiceFolio?: string | null;
  fiscalUuid: string;
  subtotalMxn: number;
  vatAmountMxn: number;
  retentionVatAmountMxn: number;
  totalAmountMxn: number;
  appliedAmountMxn: number;
  availableBalanceMxn: number;
  status: string;
  requiresDualApproval: boolean;
  approvedBy: string;
  approvedAtUtc?: string | null;
  createdAtUtc: string;
}

export interface CreateCommercialFreightCreditNoteRequest {
  creditNoteFolio: string;
  serie: string;
  customerId: number;
  customerName: string;
  customerRfc?: string;
  reasonId: number;
  reasonCode: string;
  reasonDescription: string;
  relatedInvoiceId?: number | null;
  relatedInvoiceFolio?: string | null;
  subtotalMxn: number;
  vatAmountMxn: number;
  retentionVatAmountMxn: number;
  totalAmountMxn: number;
}

export interface FreightInvoicePaymentApplicationDto {
  id: number;
  companyId: number;
  applicationFolio: string;
  customerId: number;
  customerName: string;
  sourceType: string;
  sourceDepositId?: number | null;
  sourceCreditNoteId?: number | null;
  sourceFolio: string;
  totalAppliedAmountMxn: number;
  applicationDateUtc: string;
  bankReferenceTrackingCode: string;
  status: string;
  notes: string;
  details: FreightInvoicePaymentApplicationDetailDto[];
  createdAtUtc: string;
}

export interface FreightInvoicePaymentApplicationDetailDto {
  id: number;
  companyId: number;
  freightInvoicePaymentApplicationId: number;
  freightInvoiceId: number;
  invoiceFolio: string;
  invoiceFiscalUuid: string;
  previousInvoiceBalanceMxn: number;
  appliedAmountMxn: number;
  remainingInvoiceBalanceMxn: number;
  installmentNumber: number;
  applicationDateUtc: string;
}

export interface CreateFreightInvoicePaymentApplicationDetailRequest {
  freightInvoiceId: number;
  invoiceFolio: string;
  invoiceFiscalUuid?: string;
  previousInvoiceBalanceMxn: number;
  appliedAmountMxn: number;
  installmentNumber: number;
}

export interface CreateFreightInvoicePaymentApplicationRequest {
  applicationFolio: string;
  customerId: number;
  customerName: string;
  sourceType: string;
  sourceDepositId?: number | null;
  sourceCreditNoteId?: number | null;
  sourceFolio?: string;
  totalAppliedAmountMxn: number;
  applicationDateUtc: string;
  bankReferenceTrackingCode?: string;
  notes?: string;
  details: CreateFreightInvoicePaymentApplicationDetailRequest[];
}

export interface ExtraordinaryExpenseAuditKpis {
  activeReceiptsCount: number;
  pendingApprovalCount: number;
  totalExpensesReceiptMonthMxn: number;
  cancellationsMonthCount: number;
  activeReplenishmentsCount: number;
}
