// Vortex ERP - Modular Engine Types Part 195
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AdvancedBillingInvoiceLineItemDto {
  id: number;
  masterInvoiceId: number;
  satProductServiceCode: string;
  satUnitCode: string;
  itemDescription: string;
  quantity: number;
  unitPrice: number;
  discountAmount: number;
  subtotalAmount: number;
  transferredIvaRate: number;
  transferredIvaAmount: number;
  retainedIvaRate: number;
  retainedIvaAmount: number;
  totalAmount: number;
  taxObjectCode: string;
}

export interface AdvancedBillingMasterInvoiceDto {
  id: number;
  companyId: number;
  folio: string;
  series: string;
  satUuid: string;
  issuerRfc: string;
  receiverRfc: string;
  receiverBusinessName: string;
  invoiceDateUtc: string;
  stampedAtUtc?: string;
  cfdiType: string;
  paymentMethod: string;
  paymentForm: string;
  currency: string;
  exchangeRate: number;
  subtotalAmount: number;
  transferredIvaAmount: number;
  retainedIvaAmount: number;
  retainedIsrAmount: number;
  totalAmount: number;
  outstandingBalanceAmount: number;
  invoiceStatus: string;
  cancellationReason?: string;
  relatedUuid?: string;
  relationType?: string;
  billingFrequency?: string;
  internalNotes?: string;
  lineItems?: AdvancedBillingInvoiceLineItemDto[];
}

export interface CreateMasterInvoiceCommand {
  companyId: number;
  folio: string;
  series: string;
  satUuid?: string;
  issuerRfc: string;
  receiverRfc: string;
  receiverBusinessName: string;
  invoiceDateUtc: string;
  cfdiType: string;
  paymentMethod: string;
  paymentForm: string;
  currency: string;
  exchangeRate: number;
  subtotalAmount: number;
  transferredIvaAmount: number;
  retainedIvaAmount: number;
  retainedIsrAmount: number;
  totalAmount: number;
  relatedUuid?: string;
  relationType?: string;
  billingFrequency?: string;
  internalNotes?: string;
}

export interface StampMasterInvoiceCommand {
  id: number;
  satUuid: string;
}

export interface CancelMasterInvoiceCommand {
  id: number;
  cancellationReason: string;
}

export interface CreateMasterInvoiceLineItemCommand {
  companyId: number;
  masterInvoiceId: number;
  satProductServiceCode: string;
  satUnitCode: string;
  itemDescription: string;
  quantity: number;
  unitPrice: number;
  discountAmount: number;
  transferredIvaRate: number;
  retainedIvaRate: number;
  taxObjectCode: string;
}

export interface XmlIngestionBatchPackageDto {
  id: number;
  companyId: number;
  batchFolio: string;
  batchType: string;
  packageFileName: string;
  totalFilesCount: number;
  validFilesCount: number;
  rejectedFilesCount: number;
  totalBatchAmount: number;
  processingStatus: string;
  processingNotes?: string;
  createdAtUtc: string;
}

export interface CreateXmlIngestionBatchCommand {
  companyId: number;
  batchFolio: string;
  batchType: string;
  packageFileName: string;
  totalFilesCount: number;
  totalBatchAmount: number;
  processingNotes?: string;
}

export interface XmlIngestionParsedRecordDto {
  id: number;
  batchPackageId: number;
  satUuid: string;
  series: string;
  folio: string;
  issuerRfc: string;
  issuerName: string;
  receiverRfc: string;
  receiverName: string;
  invoiceDateUtc: string;
  cfdiType: string;
  cfdiVersion: string;
  subtotalAmount: number;
  taxAmount: number;
  totalAmount: number;
  satValidationStatus: string;
  validationErrorMessage?: string;
  isReconciled: boolean;
}

export interface CreateXmlParsedRecordCommand {
  companyId: number;
  batchPackageId: number;
  satUuid: string;
  series: string;
  folio: string;
  issuerRfc: string;
  issuerName: string;
  receiverRfc: string;
  receiverName: string;
  invoiceDateUtc: string;
  cfdiType: string;
  cfdiVersion: string;
  subtotalAmount: number;
  taxAmount: number;
  totalAmount: number;
  satValidationStatus: string;
  validationErrorMessage?: string;
}

export interface PendingDocumentAuditAlertDto {
  id: number;
  companyId: number;
  documentType: string;
  sourceFolio: string;
  customerId: number;
  customerName: string;
  documentDateUtc: string;
  elapsedDays: number;
  pendingAmount: number;
  alertSeverity: string;
  isResolved: boolean;
  resolutionActionNotes?: string;
}

export interface CreatePendingDocumentAlertCommand {
  companyId: number;
  documentType: string;
  sourceFolio: string;
  customerId: number;
  customerName: string;
  documentDateUtc: string;
  pendingAmount: number;
  alertSeverity: string;
}

export interface ResolvePendingDocumentAlertCommand {
  id: number;
  resolutionActionNotes: string;
}

export interface PaymentReconciliationApplicationDto {
  id: number;
  companyId: number;
  masterInvoiceId: number;
  paymentComplementFolio: string;
  paymentUuid: string;
  installmentNumber: number;
  previousBalanceAmount: number;
  paidAmount: number;
  remainingBalanceAmount: number;
  paymentDateUtc: string;
  paymentForm: string;
  reconciliationStatus: string;
}

export interface CreatePaymentReconciliationCommand {
  companyId: number;
  masterInvoiceId: number;
  paymentComplementFolio: string;
  paymentUuid: string;
  installmentNumber: number;
  previousBalanceAmount: number;
  paidAmount: number;
  paymentDateUtc: string;
  paymentForm: string;
}

export interface CustomerDebitNoteItemDto {
  id: number;
  companyId: number;
  debitNoteFolio: string;
  customerId: number;
  customerName: string;
  relatedInvoiceId?: number;
  relatedInvoiceFolio: string;
  deReasonCategory?: string;
  debitReasonCategory: string;
  debitAmount: number;
  taxAmount: number;
  totalAmount: number;
  status: string;
  justificationText?: string;
  requiresManagerApproval: boolean;
  isApproved: boolean;
  approvedBy?: string;
}
