// Vortex ERP - Modular Engine Types Part 29
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { KardexMovementType, PhysicalAuditStatus, PhysicalAuditType, WarehouseDispatchStatus, WarehouseDispatchType, WarehouseInboundItemDto, WarehouseInboundStatus } from './engineTypesPart028';

export interface WarehouseInboundReceiptDto {
  id: number;
  companyId: number;
  warehouseStoreId: number;
  warehouseName: string;
  receiptFolio: string;
  purchaseOrderId?: number;
  purchaseOrderFolio: string;
  supplierId?: number;
  supplierRfc: string;
  supplierName: string;
  supplierInvoiceOrRemision: string;
  receiptDateUtc: string;
  receivedByEmployeeName: string;
  currency: string;
  exchangeRate: number;
  subtotalAmount: number;
  vatAmount: number;
  totalAmount: number;
  status: WarehouseInboundStatus;
  qualityInspectionNotes: string;
  notes: string;
  items: WarehouseInboundItemDto[];
}

export interface AddInboundItemDto {
  productCode: string;
  description: string;
  unitOfMeasure: string;
  quantityReceived: number;
  unitCost: number;
  batchNumber?: string;
  serialNumber?: string;
  targetShelfLocation?: string;
}

export interface CreateWarehouseInboundReceiptDto {
  companyId: number;
  warehouseStoreId: number;
  receiptFolio: string;
  purchaseOrderId?: number;
  purchaseOrderFolio?: string;
  supplierId?: number;
  supplierRfc: string;
  supplierName: string;
  supplierInvoiceOrRemision: string;
  receivedByEmployeeName: string;
  currency: string;
  exchangeRate: number;
  notes?: string;
  items: AddInboundItemDto[];
}

export interface WarehouseOutboundItemDto {
  id: number;
  warehouseOutboundDispatchId: number;
  productCode: string;
  description: string;
  quantityDispatched: number;
  unitCostValuation: number;
  totalCostValuation: number;
  previousStock: number;
  postStock: number;
}

export interface WarehouseOutboundDispatchDto {
  id: number;
  companyId: number;
  warehouseStoreId: number;
  warehouseName: string;
  dispatchFolio: string;
  dispatchType: WarehouseDispatchType;
  workOrderId?: number;
  vehicleEconomicNumber: string;
  destinationWarehouseStoreId?: number;
  destinationWarehouseName: string;
  transferTrackingToken: string;
  requestedByEmployeeName: string;
  dispatchedByEmployeeName: string;
  dispatchDateUtc: string;
  totalCostValue: number;
  status: WarehouseDispatchStatus;
  notes: string;
  items: WarehouseOutboundItemDto[];
}

export interface AddOutboundItemDto {
  productCode: string;
  quantityDispatched: number;
}

export interface CreateWarehouseOutboundDispatchDto {
  companyId: number;
  warehouseStoreId: number;
  dispatchFolio: string;
  dispatchType: WarehouseDispatchType;
  workOrderId?: number;
  vehicleEconomicNumber?: string;
  destinationWarehouseStoreId?: number;
  requestedByEmployeeName: string;
  dispatchedByEmployeeName: string;
  notes?: string;
  items: AddOutboundItemDto[];
}

export interface PhysicalInventoryAuditItemDto {
  id: number;
  physicalInventoryAuditId: number;
  productCode: string;
  description: string;
  theoreticalStock: number;
  countedPhysicalStock: number;
  differenceQuantity: number;
  unitCost: number;
  varianceCostAmount: number;
  adjustmentStatus: string;
}

export interface PhysicalInventoryAuditDto {
  id: number;
  companyId: number;
  warehouseStoreId: number;
  warehouseName: string;
  auditFolio: string;
  auditType: PhysicalAuditType;
  scheduledDateUtc: string;
  executedDateUtc?: string;
  auditorEmployeeName: string;
  status: PhysicalAuditStatus;
  totalItemsAudited: number;
  discrepantItemsCount: number;
  totalNetCostAdjustment: number;
  notes: string;
  items: PhysicalInventoryAuditItemDto[];
}

export interface CreatePhysicalInventoryAuditDto {
  companyId: number;
  warehouseStoreId: number;
  auditFolio: string;
  auditType: PhysicalAuditType;
  scheduledDateUtc: string;
  auditorEmployeeName: string;
  notes?: string;
}

export interface RecordAuditCountItemDto {
  productCode: string;
  countedPhysicalStock: number;
}

export interface ReconcilePhysicalAuditDto {
  physicalInventoryAuditId: number;
  isAuthorizedBySupervisor: boolean;
  authorizedByUser: string;
  countedItems: RecordAuditCountItemDto[];
}

export interface InventoryKardexMovementDto {
  id: number;
  companyId: number;
  warehouseStoreId: number;
  warehouseName: string;
  movementDateUtc: string;
  movementFolio: string;
  movementType: KardexMovementType;
  productCode: string;
  description: string;
  quantityChange: number;
  balanceQuantity: number;
  unitCost: number;
  totalTransactionValue: number;
  balanceTotalValue: number;
  referenceDocument: string;
  createdByUser: string;
}

export interface WarehouseDashboardSummaryDto {
  totalWarehousesCount: number;
  totalSkusTracked: number;
  totalInventoryValuation: number;
  totalReceiptsCurrentMonth: number;
  totalReceiptsAmountCurrentMonth: number;
  totalDispatchesCurrentMonth: number;
  totalDispatchesValuationCurrentMonth: number;
  totalActiveStockAlerts: number;
  totalAuditsConducted: number;
  netAuditsVarianceAmount: number;
}

export type ContraReceiptStatus =
  | 'Draft'
  | 'PendingReview'
  | 'ApprovedForPayment'
  | 'PartiallyPaid'
  | 'PaidInFull'
  | 'Cancelled';

export type VendorTaxStatus =
  | 'SatValidActive'
  | 'SatCancelled'
  | 'Blacklist69BDefinitive'
  | 'Blacklist69BPresumed'
  | 'TaxDiscrepancyHeld';

export type DiotVendorOperationType =
  | 'GeneralServices'
  | 'LeaseRent'
  | 'GoodsAcquisition'
  | 'ForeignImports'
  | 'Others';

export interface VendorContraReceiptInvoiceItemDto {
  id: number;
  vendorContraReceiptId: number;
  purchaseOrderId?: number;
  purchaseOrderFolio?: string;
  invoiceSeries: string;
  invoiceFolio: string;
  satUuid: string;
  invoiceDateUtc: string;
  dueDateUtc: string;
  subtotal: number;
  vatAmount: number;
  vatRetainedAmount: number;
  isrRetainedAmount: number;
  totalAmount: number;
  amountPaid: number;
  pendingBalance: number;
  accountingExpenseAccountCode: string;
  expenseConceptDescription: string;
  isXmlValidatedAgainstSat: boolean;
  taxStatus: VendorTaxStatus;
}
