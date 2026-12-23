// Vortex ERP - Modular Engine Types Part 151
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ProcurementPriceListItemDto {
  id: number;
  companyId: number;
  priceListId: number;
  supplyItemId: number;
  supplyItemCode: string;
  supplyItemName: string;
  manufacturerPartNumber?: string | null;
  baseListPrice: number;
  discountPercent: number;
  agreedNetPrice: number;
  status: string;
}

export interface CreateOrUpdatePriceListItemRequest {
  id?: number | null;
  priceListId: number;
  supplyItemId: number;
  supplyItemCode: string;
  supplyItemName: string;
  manufacturerPartNumber?: string | null;
  baseListPrice: number;
  discountPercent: number;
  status: string;
}

export interface OperationalSupplyItemDto {
  id: number;
  companyId: number;
  itemCode: string;
  name: string;
  category: string;
  unitOfMeasure: string;
  averageCost: number;
  lastPurchasePrice: number;
  minStock: number;
  maxStock: number;
  currentStock: number;
  hasWarrantyCoverage: boolean;
  warrantyDays: number;
  status: string;
}

export interface CreateOrUpdateSupplyItemRequest {
  id?: number | null;
  itemCode: string;
  name: string;
  category: string;
  unitOfMeasure: string;
  averageCost: number;
  lastPurchasePrice: number;
  minStock: number;
  maxStock: number;
  currentStock: number;
  hasWarrantyCoverage: boolean;
  warrantyDays: number;
  status: string;
}

export interface SupplyRequisitionDto {
  id: number;
  companyId: number;
  requisitionFolio: string;
  requestedByWorkerId: number;
  requestedByWorkerName: string;
  department: string;
  priority: string;
  targetUnitId?: number | null;
  targetUnitEconomicNumber?: string | null;
  requestDate: string;
  requiredDate: string;
  estimatedTotalCost: number;
  status: string;
  authorizedBy?: string | null;
  authorizedDate?: string | null;
  justification?: string | null;
  itemsCount: number;
}

export interface CreateSupplyRequisitionRequest {
  requisitionFolio: string;
  requestedByWorkerId: number;
  requestedByWorkerName: string;
  department: string;
  priority: string;
  targetUnitId?: number | null;
  targetUnitEconomicNumber?: string | null;
  requiredDate: string;
  justification?: string | null;
  items?: CreateRequisitionItemDto[];
}

export interface CreateRequisitionItemDto {
  supplyItemId: number;
  supplyItemCode: string;
  supplyItemName: string;
  quantityRequested: number;
  estimatedUnitPrice: number;
  notes?: string | null;
}

export interface AuthorizeRequisitionRequest {
  requisitionId: number;
  approve: boolean;
  authorizedBy: string;
  justification?: string | null;
}

export interface SupplyRequisitionItemDto {
  id: number;
  companyId: number;
  requisitionId: number;
  supplyItemId: number;
  supplyItemCode: string;
  supplyItemName: string;
  quantityRequested: number;
  quantityDispensed: number;
  estimatedUnitPrice: number;
  status: string;
  notes?: string | null;
}

export interface DispenseRequisitionItemRequest {
  itemId: number;
  quantityToDispense: number;
  notes?: string | null;
}

export interface DirectWarehouseReceiptDto {
  id: number;
  companyId: number;
  receiptFolio: string;
  supplierId: number;
  supplierName: string;
  warehouseId: number;
  warehouseName: string;
  receiptDate: string;
  referenceDocumentNumber: string;
  totalAmount: number;
  reasonForDirectEntry: string;
  vehicleUnitId?: number | null;
  vehicleEconomicNumber?: string | null;
  receivedByWorkerName: string;
  status: string;
  notes?: string | null;
}

export interface CreateDirectWarehouseReceiptRequest {
  receiptFolio: string;
  supplierId: number;
  supplierName: string;
  warehouseId: number;
  warehouseName: string;
  referenceDocumentNumber: string;
  totalAmount: number;
  reasonForDirectEntry: string;
  vehicleUnitId?: number | null;
  vehicleEconomicNumber?: string | null;
  receivedByWorkerName: string;
  notes?: string | null;
}

export interface SupplierInvoiceMatchRecordDto {
  id: number;
  companyId: number;
  fiscalUuid: string;
  invoiceSeriesFolio: string;
  supplierId: number;
  supplierRfc: string;
  supplierName: string;
  purchaseOrderId?: number | null;
  purchaseOrderFolio?: string | null;
  emissionDate: string;
  subtotal: number;
  taxAmount: number;
  total: number;
  currency: string;
  treasuryPaymentStatus: string;
  scheduledPaymentDate?: string | null;
  proofAttachmentFileName?: string | null;
  status: string;
}

export interface MatchSupplierInvoiceRequest {
  fiscalUuid: string;
  invoiceSeriesFolio: string;
  supplierId: number;
  supplierRfc: string;
  supplierName: string;
  purchaseOrderId?: number | null;
  purchaseOrderFolio?: string | null;
  emissionDate: string;
  subtotal: number;
  taxAmount: number;
  total: number;
  currency: string;
  proofAttachmentFileName?: string | null;
}

export interface UpdateInvoicePaymentStatusRequest {
  invoiceMatchId: number;
  treasuryPaymentStatus: string;
  scheduledPaymentDate?: string | null;
}

export interface ProcurementSummaryDto {
  activePriceListsCount: number;
  totalSupplyItemsCount: number;
  pendingRequisitionsCount: number;
  urgentRequisitionsCount: number;
  totalDirectReceiptsMonth: number;
  directReceiptsCountMonth: number;
  pendingInvoicesToPayCount: number;
  totalInvoicesPendingPayment: number;
}
