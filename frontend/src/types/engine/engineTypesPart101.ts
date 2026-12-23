// Vortex ERP - Modular Engine Types Part 101
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TransferAccessoryRequest {
  assignmentId: number;
  newTargetType: number;
  newVehicleUnitId?: number;
  newVehicleEcoNumber?: string;
  newCustodianEmployeeId?: number;
  newCustodianEmployeeName?: string;
  reason: string;
  authorizedBy: string;
}

export interface ReturnAccessoryRequest {
  assignmentId: number;
  reason: string;
  receivedByWarehouseEmployee: string;
}

export interface AccessoryInspectionComplianceDto {
  id: number;
  companyId: number;
  inspectionFolio: string;
  vehicleUnitId: number;
  vehicleEcoNumber: string;
  inspectionType: string;
  accessoryId: number;
  accessoryName: string;
  isMandatory: boolean;
  isPresent: boolean;
  isCalibratedOrCompliant: boolean;
  hasDocumentationInCab: boolean;
  discrepancyReason: string;
  inspectorId: number;
  inspectorName: string;
  inspectionDateUtc: string;
  status: string; 
}

export interface RecordInspectionComplianceRequest {
  inspectionFolio: string;
  vehicleUnitId: number;
  vehicleEcoNumber?: string;
  inspectionType?: string;
  accessoryId: number;
  isMandatory: boolean;
  isPresent: boolean;
  isCalibratedOrCompliant: boolean;
  hasDocumentationInCab: boolean;
  discrepancyReason?: string;
  inspectorId: number;
  inspectorName?: string;
}

export interface AccessoryTransferLogDto {
  id: number;
  companyId: number;
  folio: string;
  assignmentId: number;
  accessoryId: number;
  accessoryCode: string;
  transferType: number;
  originTargetType: number;
  originIdentifier: string;
  destinationTargetType: number;
  destinationIdentifier: string;
  previousCustodianName: string;
  newCustodianName: string;
  reason: string;
  authorizedBy: string;
  transferDateUtc: string;
  status: string;
}

export interface AccessoryDashboardKpiDto {
  totalAccessoriesInCatalog: number;
  activeAssignmentsCount: number;
  inWarehouseAvailableCount: number;
  damagedOrPendingCalibrationCount: number;
  nom068NonCompliantUnitsCount: number;
  totalPatrimonialValueMxn: number;
}

export interface VehicleDispatchCheckResultDto {
  isAllowed: boolean;
  reason: string;
  vehicleEcoNumber: string;
  missingMandatoryAccessories: string[];
}

export interface WarehouseSummaryDto {
  id: number;
  companyId: number;
  warehouseCode: string;
  name: string;
  warehouseType: number;
  physicalAddress: string;
  isActive: boolean;
  allowsNegativeStock: boolean;
  requiresDualSignOffForTransfers: boolean;
  managerEmployeeName: string;
}

export interface WarehouseMovementItemDto {
  id: number;
  movementDocumentId: number;
  movementFolio: string;
  productId: number;
  productCode: string;
  productName: string;
  quantity: number;
  unitPriceMxn: number;
  lineTotalMxn: number;
  serialNumber: string;
  batchNumber: string;
  storageBin: string;
  observations: string;
}

export interface WarehouseMovementSummaryDto {
  id: number;
  companyId: number;
  folio: string;
  documentType: number;
  sourceWarehouseId: number;
  sourceWarehouseCode: string;
  targetWarehouseId?: number | null;
  targetWarehouseCode: string;
  workOrderId?: number | null;
  vehicleEcoNumber: string;
  supplierInvoiceNumber: string;
  requesterEmployeeName: string;
  dispatcherEmployeeName: string;
  receiverEmployeeName: string;
  documentDateUtc: string;
  totalCostMxn: number;
  status: number;
  integrityHash: string;
}

export interface WarehouseMovementDetailDto extends WarehouseMovementSummaryDto {
  vehicleUnitId?: number | null;
  supplierId?: number | null;
  supplierInvoiceUuid: string;
  requesterEmployeeId?: number | null;
  dispatcherEmployeeId?: number | null;
  receiverEmployeeId?: number | null;
  notes: string;
  items: WarehouseMovementItemDto[];
}

export interface WarehouseCyclicAuditLineDto {
  id: number;
  cyclicAuditId: number;
  auditFolio: string;
  productId: number;
  productCode: string;
  productName: string;
  theoreticalStock: number;
  countedPhysicalStock: number;
  discrepancyQuantity: number;
  unitCostMxn: number;
  discrepancyAmountMxn: number;
  discrepancyReason: string;
  storageBinLocation: string;
  isResolved: boolean;
}

export interface WarehouseCyclicAuditSummaryDto {
  id: number;
  companyId: number;
  auditFolio: string;
  warehouseId: number;
  warehouseCode: string;
  abcClassificationFilter: number;
  scheduledDateUtc: string;
  executionDateUtc?: string | null;
  auditorEmployeeName: string;
  supervisorEmployeeName: string;
  totalItemsAudited: number;
  itemsWithDiscrepancyCount: number;
  netDiscrepancyAmountMxn: number;
  status: number;
}

export interface WarehouseCyclicAuditDetailDto extends WarehouseCyclicAuditSummaryDto {
  auditorEmployeeId: number;
  supervisorEmployeeId?: number | null;
  supervisorNotes: string;
  lines: WarehouseCyclicAuditLineDto[];
}

export interface WarehouseKpiSummaryDto {
  totalWarehouses: number;
  totalCatalogedProducts: number;
  totalInventoryValuationMxn: number;
  expressIssuesCurrentMonth: number;
  inTransitTransfers: number;
  pendingAuditsCount: number;
  totalStockVarianceCurrentMonthMxn: number;
}

export interface MovementItemInputDto {
  productId: number;
  productCode: string;
  productName: string;
  quantity: number;
  unitPriceMxn: number;
  serialNumber?: string;
  batchNumber?: string;
  storageBin?: string;
  observations?: string;
}

export interface CreateWarehouseRequest {
  companyId: number;
  warehouseCode: string;
  name: string;
  warehouseType: number;
  physicalAddress: string;
  allowsNegativeStock: boolean;
  requiresDualSignOffForTransfers: boolean;
  managerEmployeeId?: number | null;
  managerEmployeeName?: string;
}

export interface RegisterExpressIssueRequest {
  companyId: number;
  sourceWarehouseId: number;
  sourceWarehouseCode: string;
  workOrderId?: number | null;
  vehicleUnitId?: number | null;
  vehicleEcoNumber?: string;
  requesterEmployeeId: number;
  requesterEmployeeName: string;
  dispatcherEmployeeId: number;
  dispatcherEmployeeName: string;
  notes?: string;
  items: MovementItemInputDto[];
}
