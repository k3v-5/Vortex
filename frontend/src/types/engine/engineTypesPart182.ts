// Vortex ERP - Modular Engine Types Part 182
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface WarehousePurchaseRequisitionDto {
  id: number;
  companyId: number;
  requisitionFolio: string;
  departmentCode: string;
  requestedBy: string;
  requiredDateUtc: string;
  estimatedCostMxn: number;
  status: string;
  convertedToPurchaseOrderId?: number | null;
  justification: string;
  createdAtUtc: string;
}

export interface GoodsReceiptConfirmationDto {
  id: number;
  companyId: number;
  receiptFolio: string;
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  warehouseId: number;
  warehouseName: string;
  receiverName: string;
  receiptDateUtc: string;
  hasDiscrepancy: boolean;
  discrepancyNotes: string;
  isLiberated: boolean;
  liberationDateUtc?: string | null;
}

export interface CreatePurchaseOrderAuthorizationRequest {
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  supplierId: number;
  supplierName: string;
  totalAmountMxn: number;
  operationalBaseCode: string;
}

export interface DecidePurchaseOrderAuthorizationRequest {
  authorizationId: number;
  isApproved: boolean;
  authorizedBy: string;
  rejectionReason: string;
}

export interface CreatePurchaseOrderLineItemRequest {
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  lineItemNumber: number;
  productCode: string;
  description: string;
  quantity: number;
  unitPriceMxn: number;
  vatRatePercentage: number;
  unitOfMeasure: string;
  partCategory: string;
}

export interface LinkInvoicePurchaseOrderRequest {
  supplierInvoiceId: number;
  supplierInvoiceFolio: string;
  fiscalUuid: string;
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  linkedAmountMxn: number;
  invoiceTotalMxn: number;
  notes: string;
}

export interface CreateInvoicePartRelationshipRequest {
  supplierInvoiceId: number;
  supplierInvoiceFolio: string;
  partCode: string;
  partName: string;
  workOrderId?: number | null;
  quantity: number;
  unitCostMxn: number;
  isInventoryItem: boolean;
  warehouseCode: string;
}

export interface CreatePaymentSchedulingBatchRequest {
  batchFolio: string;
  scheduledPaymentDateUtc: string;
  bankAccountId: number;
  bankAccountNumber: string;
  currencyCode: string;
  approvedBy: string;
  remarks: string;
}

export interface AddPaymentSchedulingItemRequest {
  batchId: number;
  supplierInvoiceId: number;
  supplierInvoiceFolio: string;
  supplierId: number;
  supplierName: string;
  scheduledAmountMxn: number;
  remainingBalanceMxn: number;
  commissionPercentage: number;
  paymentMethodCode: string;
}

export interface ExecuteMassivePaymentDisbursementRequest {
  batchId: number;
  disbursementFolio: string;
  accountingVoucherId?: number | null;
  bankingReference: string;
  totalDisbursedMxn: number;
  executedBy: string;
  bankConfirmationSlip: string;
  executionNotes: string;
}

export interface CreateWarehousePurchaseRequisitionRequest {
  requisitionFolio: string;
  departmentCode: string;
  requestedBy: string;
  requiredDateUtc: string;
  estimatedCostMxn: number;
  justification: string;
}

export interface CreateGoodsReceiptConfirmationRequest {
  receiptFolio: string;
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  warehouseId: number;
  warehouseName: string;
  receiverName: string;
  hasDiscrepancy: boolean;
  discrepancyNotes: string;
}

export interface ErpAccountingKpisDto {
  totalSapConceptsCount: number;
  openPeriodsCount: number;
  inProcessVouchersCount: number;
  totalVoucherDebitMxn: number;
  totalVoucherCreditMxn: number;
  totalBudgetAllocatedMxn: number;
  totalBudgetExecutedMxn: number;
  pendingTransfersCount: number;
  totalTransferredAmountMxn: number;
  closedCutoffsCount: number;
  totalOverdueBalanceMxn: number;
  activeExpenseCardsCount: number;
}

export interface SapAccountConceptDto {
  id: number;
  companyId: number;
  conceptCode: string;
  conceptName: string;
  sapAccountCode: string;
  accountType: string;
  costCenterSapCode: string;
  taxIndicatorSap: string;
  isActive: boolean;
  description: string;
  createdAtUtc: string;
}

export interface CreateSapAccountConceptRequest {
  conceptCode: string;
  conceptName: string;
  sapAccountCode: string;
  accountType: string;
  costCenterSapCode: string;
  taxIndicatorSap: string;
  description: string;
}

export interface CreateAccountingPeriodRequest {
  fiscalYear: number;
  periodMonth: number;
  periodName: string;
  startDateUtc: string;
  endDateUtc: string;
  allowAdjustmentEntries: boolean;
}

export interface CloseAccountingPeriodRequest {
  periodId: number;
  closedBy: string;
}

export interface InProcessAccountingVoucherDto {
  id: number;
  companyId: number;
  voucherFolio: string;
  voucherType: string;
  periodId: number;
  voucherDateUtc: string;
  conceptDescription: string;
  totalDebitMxn: number;
  totalCreditMxn: number;
  isBalanced: boolean;
  status: string;
  createdBy?: string | null;
  createdAtUtc: string;
}

export interface CreateInProcessVoucherRequest {
  voucherFolio: string;
  voucherType: string;
  periodId: number;
  voucherDateUtc: string;
  conceptDescription: string;
  totalDebitMxn: number;
  totalCreditMxn: number;
  createdBy: string;
}

export interface PostAccountingVoucherRequest {
  voucherId: number;
  approvedBy: string;
}

export interface CorporateBudgetPlanningDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  accountId: number;
  accountCode: string;
  costCenterCode: string;
  allocatedBudgetMxn: number;
  executedBudgetMxn: number;
  remainingBudgetMxn: number;
  variancePercentage: number;
  notes: string;
  createdAtUtc: string;
}

export interface CreateCorporateBudgetRequest {
  fiscalYear: number;
  accountId: number;
  accountCode: string;
  costCenterCode: string;
  allocatedBudgetMxn: number;
  notes: string;
}
