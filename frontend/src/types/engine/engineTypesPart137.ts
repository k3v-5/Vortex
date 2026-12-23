// Vortex ERP - Modular Engine Types Part 137
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ProcurementPurchasePaymentDto {
  id: number;
  companyId: number;
  invoiceId: number;
  invoiceFolio: string;
  purchaseOrderId?: number;
  paymentAmount: number;
  paymentDateUtc: string;
  paymentMethod: string;
  bankAccountId?: number;
  bankAccountName: string;
  bankReference: string;
  status: string;
  confirmedBy?: string;
  confirmedAtUtc?: string;
  notes: string;
  createdAtUtc: string;
}

export interface ProcurementVendorPriceListItemDto {
  id: number;
  priceListId: number;
  partNumber: string;
  description: string;
  unitPrice: number;
  currency: string;
  minimumOrderQuantity: number;
  leadTimeDays: number;
}

export interface ProcurementVendorPriceListDto {
  id: number;
  companyId: number;
  vendorId: number;
  vendorName: string;
  listCode: string;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  status: string;
  notes: string;
  items: ProcurementVendorPriceListItemDto[];
}

export interface ProcurementWarrantyProviderDto {
  id: number;
  companyId: number;
  vendorId: number;
  vendorName: string;
  warrantyPolicyFolio: string;
  coverageType: string;
  effectiveUntilUtc: string;
  maxCoverageAmount: number;
  contactPhone: string;
  contactEmail: string;
  status: string;
}

export interface ProcurementKpiSummaryDto {
  totalPurchaseOrdersAmount: number;
  pendingApprovalOrdersCount: number;
  registeredInvoicesCount: number;
  scheduledPaymentsTotalAmount: number;
  activeWarrantyProvidersCount: number;
  activePriceListsCount: number;
}

export interface CreateProcurementWorkflowOrderItemPayload {
  partItemId?: number;
  partNumber: string;
  description: string;
  warehouseId?: number;
  warehouseName?: string;
  quantity: number;
  unitOfMeasure: string;
  unitPrice: number;
  vatRate: number;
  retentionRate: number;
}

export interface CreateProcurementWorkflowOrderPayload {
  requisitionId?: number;
  requisitionFolio?: string;
  vendorId: number;
  vendorName: string;
  vendorRfc?: string;
  destinationType: string;
  destinationId?: number;
  destinationName?: string;
  promisedDeliveryDateUtc?: string;
  currency: string;
  paymentTerms: string;
  notes?: string;
  items: CreateProcurementWorkflowOrderItemPayload[];
}

export interface AuthorizePurchaseOrderPayload {
  approverUserId: number;
  approverUserName: string;
  approverRole: string;
  decision: string;
  comments: string;
}

export interface RegisterProcurementInvoicePayload {
  purchaseOrderId?: number;
  purchaseOrderFolio?: string;
  vendorId: number;
  vendorName: string;
  vendorRfc?: string;
  invoiceSeries?: string;
  invoiceFolio: string;
  fiscalUuid?: string;
  issueDateUtc: string;
  dueDateUtc: string;
  subtotal: number;
  taxAmount: number;
  retentionAmount: number;
  totalAmount: number;
  currency: string;
  pdfUrl?: string;
  xmlUrl?: string;
  notes?: string;
}

export interface RegisterPurchasePaymentPayload {
  invoiceId: number;
  invoiceFolio: string;
  purchaseOrderId?: number;
  paymentAmount: number;
  paymentDateUtc: string;
  paymentMethod: string;
  bankAccountId?: number;
  bankAccountName?: string;
  bankReference?: string;
  notes?: string;
}

export interface CreateVendorPriceListPayload {
  vendorId: number;
  vendorName: string;
  listCode: string;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  notes?: string;
  items: {
    partNumber: string;
    description: string;
    unitPrice: number;
    currency: string;
    minimumOrderQuantity: number;
    leadTimeDays: number;
  }[];
}

export interface RegisterWarrantyProviderPayload {
  vendorId: number;
  vendorName: string;
  warrantyPolicyFolio: string;
  coverageType: string;
  effectiveUntilUtc: string;
  maxCoverageAmount: number;
  contactPhone?: string;
  contactEmail?: string;
}

export interface ElectronicAccountDto {
  id: number;
  companyId: number;
  parentAccountId?: number;
  accountNumber: string;
  accountName: string;
  accountType: string;
  accountSubtype: string;
  level: number;
  nature: string;
  isAffectable: boolean;
  status: string;
  satGroupingCodeId?: number;
  satGroupingCode: string;
  currency: string;
  currentBalance: number;
}

export interface ElectronicJournalVoucherItemDto {
  id: number;
  journalVoucherId: number;
  lineNumber: number;
  accountId: number;
  accountNumber: string;
  accountName: string;
  movementType: string;
  debitAmount: number;
  creditAmount: number;
  concept: string;
  reference?: string;
  fiscalUuid?: string;
  costCenter?: string;
}

export interface ElectronicJournalVoucherDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  periodNumber: number;
  voucherType: string;
  series: string;
  folio: number;
  concept: string;
  voucherDateUtc: string;
  totalDebits: number;
  totalCredits: number;
  isBalanced: boolean;
  status: string;
  beneficiary?: string;
  beneficiaryType?: string;
  voucherGuid: string;
  sourceModule: string;
  items: ElectronicJournalVoucherItemDto[];
}

export interface ElectronicAccountingPeriodDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  periodNumber: number;
  startDateUtc: string;
  endDateUtc: string;
  status: string;
  journalVoucherCount: number;
  incomeVoucherCount: number;
  expenseVoucherCount: number;
  closingVoucherCount: number;
  closedAtUtc?: string;
  closedBy?: string;
}
