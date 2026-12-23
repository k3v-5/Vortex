// Vortex ERP - Modular Engine Types Part 181
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface FreightOrderPricingHistoryDto {
  id: number;
  companyId: number;
  freightOrderPricingId: number;
  orderId: number;
  modificationVersion: number;
  oldSubtotalMxn: number;
  newSubtotalMxn: number;
  oldTotalAmountMxn: number;
  newTotalAmountMxn: number;
  changedBy: string;
  changeDateUtc: string;
  reasonForChange: string;
}

export interface CommercialAgreementPricingDto {
  id: number;
  companyId: number;
  agreementFolio: string;
  clientBeneficiaryId: number;
  clientName: string;
  routeDescription: string;
  pricingScheme: string;
  agreedBaseRateMxn: number;
  hasB1Bonus: boolean;
  b1BonusPercentage: number;
  authorizedOverheadExpensesMxn: number;
  validFromUtc: string;
  validUntilUtc?: string | null;
  isActive: boolean;
  termsSummary: string;
}

export interface CreateCommercialAgreementPricingRequest {
  agreementFolio: string;
  clientBeneficiaryId: number;
  clientName: string;
  routeDescription: string;
  pricingScheme: string;
  agreedBaseRateMxn: number;
  hasB1Bonus: boolean;
  b1BonusPercentage: number;
  authorizedOverheadExpensesMxn: number;
  termsSummary: string;
}

export interface DirectPaymentAgreementDto {
  id: number;
  companyId: number;
  agreementFolio: string;
  clientBeneficiaryId: number;
  clientName: string;
  payorEntityName: string;
  payorRfc: string;
  paymentTermsDays: number;
  authorizedCreditLimitMxn: number;
  isDirectSettlementEnabled: boolean;
  isActive: boolean;
  notes: string;
}

export interface CreateDirectPaymentAgreementRequest {
  agreementFolio: string;
  clientBeneficiaryId: number;
  clientName: string;
  payorEntityName: string;
  payorRfc: string;
  paymentTermsDays: number;
  authorizedCreditLimitMxn: number;
  notes: string;
}

export interface LogisticsProjectDto {
  id: number;
  companyId: number;
  projectCode: string;
  name: string;
  clientBeneficiaryId: number;
  clientName: string;
  startDateUtc: string;
  targetCompletionDateUtc?: string | null;
  allocatedBudgetMxn: number;
  projectStatus: string;
  projectManagerName: string;
  description: string;
}

export interface CreateLogisticsProjectRequest {
  projectCode: string;
  name: string;
  clientBeneficiaryId: number;
  clientName: string;
  startDateUtc: string;
  targetCompletionDateUtc?: string | null;
  allocatedBudgetMxn: number;
  projectManagerName: string;
  description: string;
}

export interface DistributionPlacementOrderDto {
  id: number;
  companyId: number;
  placementFolio: string;
  dealerId: number;
  orderId: number;
  orderFolio: string;
  vehicleId: number;
  vehiclePlate: string;
  placedDateUtc: string;
  placementStatus: string;
  assignedDispatcher: string;
  notes: string;
}

export interface CreateDistributionPlacementOrderRequest {
  dealerId: number;
  orderId: number;
  orderFolio: string;
  vehicleId: number;
  vehiclePlate: string;
  assignedDispatcher: string;
  notes: string;
}

export interface ProcurementPaymentKpisDto {
  pendingAuthorizationsCount: number;
  approvedAuthorizationsCount: number;
  linkedInvoicesCount: number;
  scheduledBatchesCount: number;
  totalScheduledAmountMxn: number;
  totalDisbursedAmountMxn: number;
  pendingRequisitionsCount: number;
  completedGoodsReceiptsCount: number;
}

export interface PurchaseOrderAuthorizationDto {
  id: number;
  companyId: number;
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  supplierId: number;
  supplierName: string;
  totalAmountMxn: number;
  authorizationStatus: string;
  requiresTieredAuthorization: boolean;
  authorizedBy: string;
  authorizationDateUtc?: string | null;
  rejectionReason: string;
  operationalBaseCode: string;
  createdAtUtc: string;
}

export interface PurchaseOrderLineItemDto {
  id: number;
  companyId: number;
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  lineItemNumber: number;
  productCode: string;
  description: string;
  quantity: number;
  unitPriceMxn: number;
  subtotalMxn: number;
  vatRatePercentage: number;
  vatAmountMxn: number;
  totalMxn: number;
  unitOfMeasure: string;
  partCategory: string;
}

export interface InvoicePurchaseOrderLinkDto {
  id: number;
  companyId: number;
  supplierInvoiceId: number;
  supplierInvoiceFolio: string;
  fiscalUuid: string;
  purchaseOrderId: number;
  purchaseOrderFolio: string;
  linkedAmountMxn: number;
  invoiceTotalMxn: number;
  pendingBalanceMxn: number;
  linkStatus: string;
  notes: string;
  createdAtUtc: string;
}

export interface InvoicePartRelationshipDto {
  id: number;
  companyId: number;
  supplierInvoiceId: number;
  supplierInvoiceFolio: string;
  partCode: string;
  partName: string;
  workOrderId?: number | null;
  quantity: number;
  unitCostMxn: number;
  totalCostMxn: number;
  isInventoryItem: boolean;
  warehouseCode: string;
}

export interface PaymentSchedulingBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  scheduledPaymentDateUtc: string;
  bankAccountId: number;
  bankAccountNumber: string;
  currencyCode: string;
  totalBatchAmountMxn: number;
  totalItemsCount: number;
  batchStatus: string;
  approvedBy: string;
  remarks: string;
  createdAtUtc: string;
}

export interface PaymentSchedulingItemDto {
  id: number;
  companyId: number;
  batchId: number;
  supplierInvoiceId: number;
  supplierInvoiceFolio: string;
  supplierId: number;
  supplierName: string;
  scheduledAmountMxn: number;
  remainingBalanceMxn: number;
  commissionPercentage: number;
  commissionAmountMxn: number;
  paymentMethodCode: string;
  paymentStatus: string;
}

export interface MassivePaymentDisbursementDto {
  id: number;
  companyId: number;
  disbursementFolio: string;
  batchId: number;
  accountingVoucherId?: number | null;
  bankingReference: string;
  totalDisbursedMxn: number;
  disbursementDateUtc: string;
  executedBy: string;
  bankConfirmationSlip: string;
  executionNotes: string;
}
