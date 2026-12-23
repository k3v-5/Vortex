// Vortex ERP - Modular Engine Types Part 9
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { VendorContraReciboItemDto, VendorInvoiceItem } from './engineTypesPart008';

export interface VendorContraReciboDto {
  id: number;
  companyId: number;
  folio: string;
  vendorId: number;
  vendorLegalName: string;
  vendorRfc: string;
  receptionDateUtc: string;
  scheduledPaymentDateUtc: string;
  totalInvoicesCount: number;
  totalAmount: number;
  outstandingAmount: number;
  status: string;
  receivedBy: string;
  authorizedBy: string;
  paymentReference: string;
  notes: string;
  items: VendorContraReciboItemDto[];
  createdAtUtc: string;
}

export interface VendorPaymentScheduleItem {
  id: number;
  companyId: number;
  batchFolio: string;
  scheduledDateUtc: string;
  executedDateUtc?: string | null;
  bankAccountId: number;
  bankAccountAlias: string;
  totalInvoicesCount: number;
  totalVendorsCount: number;
  totalDisbursementAmountMxn: number;
  status: string;
  authorizedBy: string;
  bankSpeiBatchReference: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateVendorInvoicePayload {
  vendorId: number;
  vendorRfc: string;
  vendorLegalName: string;
  vendorTradeName?: string;
  series?: string;
  folio: string;
  uuid?: string;
  issueDateUtc: string;
  currency?: string;
  exchangeRate?: number;
  subtotal: number;
  discountAmount?: number;
  isFreightService: boolean;
  isResicoVendor: boolean;
  paymentMethod?: string;
  paymentForm?: string;
  cfdiUsage?: string;
  expenseCategory: string;
  creditDays: number;
  purchaseOrderId?: number | null;
  purchaseOrderFolio?: string;
  workOrderId?: number | null;
  workOrderFolio?: string;
  orderedQuantity?: number;
  receivedQuantity?: number;
  purchaseOrderTotal?: number;
  hasPositiveSatOpinion32D?: boolean;
  notes?: string;
}

export interface UpdateVendorInvoiceStatusPayload {
  status: string;
  notes?: string;
}

export interface CreateVendorContraReciboPayload {
  vendorId: number;
  vendorLegalName: string;
  vendorRfc: string;
  receptionDateUtc: string;
  receivedBy: string;
  invoiceIds: number[];
  notes?: string;
}

export interface AuthorizeContraReciboPayload {
  authorizedBy: string;
  paymentReference: string;
  notes?: string;
}

export interface CreateVendorPaymentSchedulePayload {
  scheduledDateUtc: string;
  bankAccountId: number;
  bankAccountAlias: string;
  contraReciboIds: number[];
  authorizedBy: string;
  notes?: string;
}

export interface AccountsPayableDashboardSummary {
  totalPendingInvoicesCount: number;
  totalAccountsPayableBalanceMxn: number;
  activeContraRecibosCount: number;
  totalScheduledPaymentsMxn: number;
  totalOverdueInvoicesCount: number;
  totalOverdueBalanceMxn: number;
  recentInvoices: VendorInvoiceItem[];
  activeContraRecibos: VendorContraReciboDto[];
  recentPaymentBatches: VendorPaymentScheduleItem[];
}

export interface BankStatementItem {
  id: number;
  companyId: number;
  bankAccountId: number;
  bankAccountAlias: string;
  operationDateUtc: string;
  valueDateUtc: string;
  bankReference: string;
  speiTrackingKey: string;
  checkNumber: string;
  transactionCode: string;
  movementType: 'ABONO' | 'CARGO' | string;
  concept: string;
  detailedDescription: string;
  counterpartyName: string;
  counterpartyRfc: string;
  amount: number;
  runningBalance: number;
  currency: string;
  status: 'PENDIENTE' | 'CONCILIADO_AUTOMATICO' | 'CONCILIADO_MANUAL' | 'EN_ACLARACION' | string;
  bankReconciliationRecordId?: number | null;
  matchedBankMovementId?: number | null;
  matchedAtUtc?: string | null;
  matchedBy?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateBankStatementItemPayload {
  bankAccountId: number;
  bankAccountAlias: string;
  operationDateUtc: string;
  valueDateUtc: string;
  bankReference: string;
  speiTrackingKey: string;
  checkNumber?: string;
  transactionCode?: string;
  movementType: 'ABONO' | 'CARGO' | string;
  concept: string;
  detailedDescription?: string;
  counterpartyName?: string;
  counterpartyRfc?: string;
  amount: number;
  runningBalance?: number;
  currency?: string;
  notes?: string;
}

export interface BankReconciliationMatchItem {
  id: number;
  bankReconciliationRecordId: number;
  bankStatementItemId: number;
  bankMovementId: number;
  statementAmount: number;
  bookAmount: number;
  varianceAmount: number;
  matchType: string;
  status: string;
  matchReason: string;
  authorizedBy: string;
  createdAtUtc: string;
}

export interface BankReconciliationRecordItem {
  id: number;
  companyId: number;
  folio: string;
  bankAccountId: number;
  bankAccountAlias: string;
  periodYear: number;
  periodMonth: number;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  initialBookBalance: number;
  finalBookBalance: number;
  initialStatementBalance: number;
  finalStatementBalance: number;
  totalStatementItemsCount: number;
  reconciledItemsCount: number;
  pendingItemsCount: number;
  reconciledDebitsAmount: number;
  reconciledCreditsAmount: number;
  outstandingDepositsInTransit: number;
  outstandingChecksInTransit: number;
  unreconciledBankCharges: number;
  differenceAmount: number;
  status: 'BORRADOR' | 'CONCILIANDO' | 'CONCILIADO_PARCIAL' | 'CONCILIADO_TOTAL' | 'CERRADO_AUDITADO' | string;
  closedAtUtc?: string | null;
  closedBy?: string;
  auditNotes?: string;
  matches: BankReconciliationMatchItem[];
  createdAtUtc: string;
}

export interface CreateBankReconciliationRecordPayload {
  bankAccountId: number;
  bankAccountAlias: string;
  periodYear: number;
  periodMonth: number;
  initialBookBalance: number;
  finalBookBalance: number;
  initialStatementBalance: number;
  finalStatementBalance: number;
  auditNotes?: string;
}

export interface AutoMatchResult {
  totalProcessedCount: number;
  matchedCount: number;
  unmatchedCount: number;
  totalMatchedAmountMxn: number;
  matches: BankReconciliationMatchItem[];
  policyApplied: string;
}

export interface ManualMatchPayload {
  bankStatementItemId: number;
  bankMovementId: number;
  matchReason?: string;
  authorizedBy: string;
}

export interface CloseReconciliationPayload {
  closedBy: string;
  auditNotes: string;
}
