// Vortex ERP - Modular Engine Types Part 79
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { VendorBillPurchaseItemDto, VendorCarrierComplementDto, VendorExpenseCategory, VendorInvoiceAddendaDto, VendorInvoiceApprovalStatus, VendorInvoiceSatStatus, VendorPaymentMethod, VendorTaxBlacklistStatus } from './engineTypesPart078';

export interface VendorTaxInvoiceDto {
  id: number;
  companyId: number;
  internalFolio: string;
  series: string;
  invoiceFolio: string;
  fiscalUuid: string;
  issuedAtUtc: string;
  stampedAtUtc?: string;
  vendorId: number;
  vendorRfc: string;
  vendorLegalName: string;
  vendorTaxRegime: string;
  vendorPostalCode: string;
  receiverRfc: string;
  receiverLegalName: string;
  cfdiUse: string;
  subtotalAmount: number;
  discountAmount: number;
  ivaAmount: number;
  ivaWithholdingAmount: number;
  isrWithholdingAmount: number;
  otherTaxesAmount: number;
  totalAmount: number;
  outstandingBalance: number;
  paidAmount: number;
  currencyCode: string;
  exchangeRate: number;
  paymentMethod: VendorPaymentMethod;
  paymentFormCode: string;
  expenseCategory: VendorExpenseCategory;
  satStatus: VendorInvoiceSatStatus;
  satValidationDateUtc?: string;
  satValidationMessage?: string;
  blacklist69BStatus: VendorTaxBlacklistStatus;
  blacklistCheckedAtUtc?: string;
  approvalStatus: VendorInvoiceApprovalStatus;
  approvedByUsername?: string;
  approvedAtUtc?: string;
  approvalNotes?: string;
  digitalSealSha256?: string;
  purchaseOrderId?: number;
  purchaseOrderFolio?: string;
  accountingJournalEntryId?: number;
  accountingJournalEntryFolio?: string;
  xmlStorageUri?: string;
  pdfStorageUri?: string;
  notes?: string;
  createdAtUtc: string;
  items: VendorBillPurchaseItemDto[];
  addendas: VendorInvoiceAddendaDto[];
  carrierComplements: VendorCarrierComplementDto[];
}

export interface VendorInvoiceSummaryKpiDto {
  totalInvoicesCount: number;
  pendingValidationCount: number;
  pendingApprovalCount: number;
  approvedCount: number;
  postedToAccountingCount: number;
  totalAccountsPayableBalance: number;
  totalApprovedToPayAmount: number;
  totalWithheldTaxesAmount: number;
  invoicesWith69BAlertCount: number;
}

export interface RegisterVendorInvoiceRequest {
  companyId: number;
  series: string;
  invoiceFolio: string;
  fiscalUuid: string;
  issuedAtUtc: string;
  stampedAtUtc?: string;
  vendorId: number;
  vendorRfc: string;
  vendorLegalName: string;
  vendorTaxRegime: string;
  vendorPostalCode: string;
  receiverRfc: string;
  receiverLegalName: string;
  cfdiUse: string;
  subtotalAmount: number;
  discountAmount: number;
  ivaAmount: number;
  ivaWithholdingAmount?: number;
  isrWithholdingAmount?: number;
  totalAmount: number;
  currencyCode?: string;
  exchangeRate?: number;
  paymentMethod: VendorPaymentMethod;
  paymentFormCode?: string;
  expenseCategory: VendorExpenseCategory;
  purchaseOrderId?: number;
  purchaseOrderFolio?: string;
  purchaseOrderTotalExpected?: number;
  xmlStorageUri?: string;
  pdfStorageUri?: string;
  notes?: string;
  items?: {
    itemNumber: number;
    productServiceSatCode: string;
    unitOfMeasureSatCode: string;
    internalSku: string;
    description: string;
    quantity: number;
    unitPrice: number;
    subtotal: number;
    discount: number;
    ivaRatePercentage: number;
    ivaAmount: number;
    total: number;
    linkedPurchaseOrderItemId?: number;
    linkedWorkOrderPartId?: number;
    notes?: string;
  }[];
  addendaFields?: Record<string, string>;
}

export interface ValidateVendorInvoiceSatRequest {
  invoiceId: number;
  satStatus: VendorInvoiceSatStatus;
  blacklistStatus: VendorTaxBlacklistStatus;
  validationMessage?: string;
}

export interface AuthorizeVendorInvoiceRequest {
  invoiceId: number;
  authorizerUsername: string;
  notes?: string;
  dualApprovalGranted: boolean;
}

export interface BatchPostVendorInvoicesRequest {
  companyId: number;
  invoiceIds: number[];
  postedByUsername: string;
  accountingPeriodCode: string;
}

export interface BatchPostResultDto {
  totalProcessed: number;
  totalSucceeded: number;
  totalFailed: number;
  successFolios: string[];
  errorMessages: string[];
}

export interface AttachVendorCarrierComplementRequest {
  invoiceId: number;
  carrierPermitNumberSct: string;
  vehicleTractorPlate: string;
  driverLicenseNumber: string;
  driverFullName: string;
  originLocationAddress: string;
  destinationLocationAddress: string;
  totalDistanceKm: number;
  totalWeightTons: number;
  securitySealNumber: string;
  verifiedByUsername: string;
}

export interface RecordVendorInvoiceCancellationRequest {
  invoiceId: number;
  satCancellationReasonCode: string;
  replacementFiscalUuid?: string;
  requestedByUsername: string;
  cancellationReceiptXmlSnippet: string;
  cancellationNotes?: string;
}

export interface BankingTreasuryDashboardSummary {
  totalActiveBankAccounts: number;
  totalBookBalanceMxn: number;
  totalStatementBalanceMxn: number;
  pendingMovementsToReconcileCount: number;
  pendingMovementsAmount: number;
  pendingTransfersCount: number;
  unbalancedConciliationsCount: number;
  activeBeneficiaryAccountsCount: number;
  generatedLayoutsCount: number;
}

export interface CompanyBankAccount {
  id: number;
  companyId: number;
  bankName: string;
  accountNumber: string;
  clabe: string;
  currency: string;
  alias: string;
  accountType: string;
  currentBalance: number;
  accountingAccountCode: string;
  isActive: boolean;
}

export interface BankInternalTransfer {
  id: number;
  companyId: number;
  transferFolio: string;
  sourceBankAccountId: number;
  sourceAccountNumber: string;
  sourceBankName: string;
  sourceCurrency: string;
  sourceDebitReference: string;
  destinationBankAccountId: number;
  destinationAccountNumber: string;
  destinationBankName: string;
  destinationCurrency: string;
  destinationCreditReference: string;
  transferAmount: number;
  exchangeRate: number;
  destinationCreditedAmount: number;
  isCurrencyExchange: boolean;
  transferDateUtc: string;
  speiTrackingKey: string;
  concept: string;
  purposeCategory: string;
  status: 'BORRADOR' | 'PENDIENTE_AUTORIZACION' | 'APLICADO' | 'CANCELADO' | string;
  requiresDualApproval: boolean;
  dualApprovalGranted: boolean;
  authorizedByUsername?: string;
  authorizedAtUtc?: string;
  accountingJournalEntryFolio?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateBankInternalTransferRequest {
  companyId: number;
  sourceBankAccountId: number;
  destinationBankAccountId: number;
  transferAmount: number;
  exchangeRate: number;
  concept: string;
  purposeCategory: string;
  speiTrackingKey?: string;
  dualApprovalGranted: boolean;
  authorizedByUsername?: string;
  notes?: string;
}
