// Vortex ERP - Modular Engine Types Part 136
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface WarehouseInterTransferItem {
  id: number;
  companyId: number;
  transferFolio: string;
  sourceWarehouseId: number;
  sourceWarehouseName: string;
  destinationWarehouseId: number;
  destinationWarehouseName: string;
  transferStatus: string;
  carrierPersonOrUnit: string;
  departureDateUtc: string;
  receivedDateUtc?: string;
  totalItemsCount: number;
  totalTransferCost: number;
  notes: string;
}

export interface WarehouseConsignmentReconciliationItem {
  id: number;
  companyId: number;
  reconciliationFolio: string;
  warehouseId: number;
  vendorId: number;
  vendorName: string;
  vendorInvoiceId?: number;
  vendorInvoiceFolio?: string;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  totalPartsConsumed: number;
  totalAmountPayable: number;
  reconciliationStatus: string;
  notes: string;
}

export interface WarehousePartsKpiSummary {
  totalInventoryValuation: number;
  activeWarehousesCount: number;
  itemsBelowMinimumCount: number;
  pendingRequisitionsCount: number;
  inTransitTransfersCount: number;
  recoveredPartsCount: number;
}

export interface CreateWarehouseLocationPayload {
  warehouseCode: string;
  warehouseName: string;
  warehouseType: string;
  address: string;
  city: string;
  state: string;
  isWorkshop: boolean;
  isConsignment: boolean;
  isTransitTransfer: boolean;
  isDieselDispenser: boolean;
  isUreaDispenser: boolean;
}

export interface CreatePartItemPayload {
  warehouseId: number;
  warehouseCode: string;
  partNumber: string;
  description: string;
  category: string;
  currentStock: number;
  minimumStock: number;
  maximumStock: number;
  reorderPoint: number;
  averageUnitCost: number;
  lastPurchasePrice: number;
  currency: string;
  binLocation: string;
  unitOfMeasure: string;
  isConsignment: boolean;
  consignmentVendorId?: number;
  consignmentVendorName?: string;
  requiresSerialNumberTracking: boolean;
}

export interface CreateWarehouseRequisitionPayload {
  warehouseId: number;
  workOrderId?: number;
  workOrderFolio?: string;
  unitEconomicNumber?: string;
  requestedBy: string;
  priority: string;
  notes: string;
  items: Array<{
    partItemId: number;
    partNumber: string;
    description: string;
    requestedQuantity: number;
    unitCost: number;
  }>;
}

export interface RegisterStockMovementPayload {
  warehouseId: number;
  movementType: string;
  partItemId: number;
  partNumber: string;
  description: string;
  quantity: number;
  unitCost: number;
  referenceFolio: string;
  serialNumber?: string;
  recipientPerson: string;
  notes: string;
}

export interface RegisterMaterialRecoveryPayload {
  warehouseId: number;
  originalPartNumber: string;
  recoveredDescription: string;
  originWorkOrderId?: number;
  originUnitEconomicNumber?: string;
  recoveryCondition: string;
  assignedValuationAmount: number;
  inspectionTechnician?: string;
  notes: string;
}

export interface CreateInterTransferPayload {
  sourceWarehouseId: number;
  sourceWarehouseName: string;
  destinationWarehouseId: number;
  destinationWarehouseName: string;
  carrierPersonOrUnit: string;
  totalItemsCount: number;
  totalTransferCost: number;
  notes: string;
}

export interface CreateConsignmentReconciliationPayload {
  warehouseId: number;
  vendorId: number;
  vendorName: string;
  vendorInvoiceId?: number;
  vendorInvoiceFolio?: string;
  periodStartDateUtc: string;
  periodEndDateUtc: string;
  totalPartsConsumed: number;
  totalAmountPayable: number;
  notes: string;
}

export interface ProcurementPurchaseOrderItemDto {
  id: number;
  purchaseOrderId: number;
  partItemId?: number;
  partNumber: string;
  description: string;
  warehouseId?: number;
  warehouseName: string;
  quantity: number;
  unitOfMeasure: string;
  unitPrice: number;
  vatRate: number;
  vatAmount: number;
  retentionRate: number;
  retentionAmount: number;
  subtotal: number;
  lineTotal: number;
  deliveredQuantity: number;
  pendingQuantity: number;
  itemStatus: string;
}

export interface ProcurementApprovalStepDto {
  id: number;
  purchaseOrderId: number;
  stepOrder: number;
  approverRole: string;
  approverUserId?: number;
  approverUserName: string;
  decision: string;
  decisionDateUtc?: string;
  comments: string;
  maxAuthorizedAmount: number;
}

export interface ProcurementPurchaseOrderDto {
  id: number;
  companyId: number;
  orderFolio: string;
  requisitionId?: number;
  requisitionFolio?: string;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  destinationType: string;
  destinationId?: number;
  destinationName: string;
  orderDateUtc: string;
  promisedDeliveryDateUtc?: string;
  subtotal: number;
  taxAmount: number;
  retentionAmount: number;
  totalAmount: number;
  currency: string;
  paymentTerms: string;
  approvalStatus: string;
  currentApprovalLevel: number;
  requiredApprovalLevels: number;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  notes: string;
  createdAtUtc: string;
  items: ProcurementPurchaseOrderItemDto[];
  approvalSteps: ProcurementApprovalStepDto[];
}

export interface ProcurementVendorInvoiceDto {
  id: number;
  companyId: number;
  purchaseOrderId?: number;
  purchaseOrderFolio?: string;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  invoiceSeries: string;
  invoiceFolio: string;
  fiscalUuid: string;
  issueDateUtc: string;
  dueDateUtc: string;
  subtotal: number;
  taxAmount: number;
  retentionAmount: number;
  totalAmount: number;
  currency: string;
  status: string;
  pdfUrl?: string;
  xmlUrl?: string;
  notes: string;
  createdAtUtc: string;
}
