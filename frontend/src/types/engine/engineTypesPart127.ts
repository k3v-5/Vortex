// Vortex ERP - Modular Engine Types Part 127
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface WarehouseStockTransferDto {
  id: number;
  companyId: number;
  transferFolio: string;
  originWarehouseId: number;
  originWarehouseName: string;
  destinationWarehouseId: number;
  destinationWarehouseName: string;
  shippingTrackingNumber: string;
  carrierName: string;
  securitySealNumber: string;
  transferStatus: string;
  shippedAtUtc?: string | null;
  receivedAtUtc?: string | null;
  sentByUserName: string;
  receivedByUserName?: string | null;
  totalItemsCount: number;
  totalEstimatedCost: number;
  transferReasonNotes: string;
  createdAtUtc: string;
  items: WarehouseStockTransferItemDto[];
}

export interface WarehouseStockTransferItemDto {
  id: number;
  productId: number;
  productCode: string;
  productName: string;
  quantityShipped: number;
  quantityReceived: number;
  varianceShrinkage: number;
  unitOfMeasure: string;
  unitCost: number;
  itemStatus: string;
}

export interface CreateStockTransferItemRequest {
  productId: number;
  productCode: string;
  productName: string;
  quantityShipped: number;
  unitOfMeasure: string;
  unitCost: number;
}

export interface CreateStockTransferRequest {
  originWarehouseId: number;
  originWarehouseName: string;
  destinationWarehouseId: number;
  destinationWarehouseName: string;
  carrierName: string;
  shippingTrackingNumber?: string;
  securitySealNumber?: string;
  sentByUserName: string;
  transferReasonNotes?: string;
  items: CreateStockTransferItemRequest[];
}

export interface ReceiveStockTransferItemRequest {
  productId: number;
  quantityReceived: number;
  itemNotes?: string;
}

export interface ReceiveStockTransferRequest {
  transferId: number;
  receivedByUserName: string;
  securitySealVerificationStatus?: string;
  receivedItems: ReceiveStockTransferItemRequest[];
}

export interface UreaTransferDispersionDto {
  id: number;
  companyId: number;
  dispersionFolio: string;
  originWarehouseId: number;
  originWarehouseName: string;
  destinationWarehouseId: number;
  destinationWarehouseName: string;
  litersDispatched: number;
  liquidDensityGramsCm3: number;
  manufacturerBatchNumber: string;
  tankIdentifier: string;
  targetVehicleEconomicNumber: string;
  vehicleOdometerReading?: number | null;
  unitPricePerLiter: number;
  totalCostAmount: number;
  status: string;
  operatorOrReceiverName: string;
  dispenserPumpReading: string;
  createdAtUtc: string;
}

export interface DispatchUreaRequest {
  originWarehouseId: number;
  originWarehouseName: string;
  destinationWarehouseId: number;
  destinationWarehouseName: string;
  litersDispatched: number;
  liquidDensityGramsCm3: number;
  manufacturerBatchNumber: string;
  tankIdentifier: string;
  targetVehicleEconomicNumber: string;
  vehicleOdometerReading?: number;
  unitPricePerLiter: number;
  operatorOrReceiverName: string;
  dispenserPumpReading: string;
}

export interface InventoryValuationBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  warehouseId: number;
  warehouseName: string;
  valuationMethod: string;
  totalProductsValuated: number;
  totalInventoryCostValue: number;
  criticalItemsBelowMinimum: number;
  overstockedItemsAboveMaximum: number;
  valuationDateUtc: string;
  valuationStatus: string;
  performedByUserName: string;
  auditorNotes: string;
  valuationItems: InventoryValuationItemDto[];
}

export interface InventoryValuationItemDto {
  productId: number;
  productCode: string;
  productName: string;
  category: string;
  currentStockQuantity: number;
  unitAverageCost: number;
  totalValuationAmount: number;
  minimumStockAlert: number;
  maximumStockLimit: number;
  isBelowMinimum: boolean;
  isOverMaximum: boolean;
}

export interface RunInventoryValuationRequest {
  warehouseId: number;
  warehouseName: string;
  valuationMethod?: string;
  performedByUserName: string;
  auditorNotes?: string;
}

export interface WarehouseProductKitDto {
  id: number;
  companyId: number;
  kitCode: string;
  kitName: string;
  maintenanceCategory: string;
  description: string;
  estimatedTotalCost: number;
  isActive: boolean;
  compatibleVehicleModels: string;
  createdAtUtc: string;
  components: WarehouseKitComponentDto[];
}

export interface WarehouseKitComponentDto {
  id: number;
  productId: number;
  productCode: string;
  productName: string;
  requiredQuantity: number;
  unitOfMeasure: string;
  unitCost: number;
  isMandatory: boolean;
}

export interface CreateKitComponentRequest {
  productId: number;
  productCode: string;
  productName: string;
  requiredQuantity: number;
  unitOfMeasure: string;
  unitCost: number;
  isMandatory: boolean;
}

export interface CreateProductKitRequest {
  kitCode: string;
  kitName: string;
  maintenanceCategory: string;
  description: string;
  compatibleVehicleModels?: string;
  components: CreateKitComponentRequest[];
}

export interface WarehouseAdjustmentReceiptDto {
  id: number;
  companyId: number;
  adjustmentFolio: string;
  warehouseId: number;
  warehouseName: string;
  adjustmentType: string;
  reason: string;
  vendorId?: number | null;
  vendorName?: string | null;
  invoiceReferenceUuid?: string | null;
  totalAmount: number;
  accountingVoucherNumber: string;
  status: string;
  authorizedBy?: string | null;
  authorizedAtUtc?: string | null;
  createdAtUtc: string;
}

export interface CreateAdjustmentReceiptRequest {
  warehouseId: number;
  warehouseName: string;
  adjustmentType: string;
  reason: string;
  vendorId?: number;
  vendorName?: string;
  invoiceReferenceUuid?: string;
  totalAmount: number;
  accountingVoucherNumber?: string;
}

export interface WarehouseEvidenceDocumentDto {
  id: number;
  companyId: number;
  entityType: string;
  entityId: number;
  fileName: string;
  mimeType: string;
  fileSizeBytes: number;
  documentHashSha256: string;
  storageRelativePath: string;
  description: string;
  uploadedByUserName: string;
  createdAtUtc: string;
}
