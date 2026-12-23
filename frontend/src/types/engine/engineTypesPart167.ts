// Vortex ERP - Modular Engine Types Part 167
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface PreconfiguredMaintenanceKitDto {
  id: number;
  companyId: number;
  kitCode: string;
  kitName: string;
  maintenanceServiceType: string;
  estimatedLaborHours: number;
  standardKitCost: number;
  includedItemsSummary: string;
  isActive: boolean;
}

export interface CreateMaintenanceKitPayload {
  kitCode: string;
  kitName: string;
  maintenanceServiceType: string;
  estimatedLaborHours: number;
  standardKitCost: number;
  includedItemsSummary: string;
}

export interface WorkshopAndWarehouseKpisDto {
  activeWorkOrdersCount: number;
  totalMaintenanceCostMonth: number;
  lowStockCriticalAlertsCount: number;
  totalMechanicLaborHoursMonth: number;
  availableKitsCount: number;
}

export interface LogisticsLoadPlanDto {
  id: number;
  companyId: number;
  planFolio: string;
  description: string;
  originTerminal: string;
  destinationTerminal: string;
  scheduledDepartureDateUtc: string;
  actualDepartureDateUtc?: string | null;
  assignedTractorNumber: string;
  assignedCarHaulerMadrinaNumber: string;
  assignedOperatorName: string;
  maxVehicleCapacity: number;
  loadedVehicleCount: number;
  totalWeightKg: number;
  status: string;
  supervisorValidationSignature: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateLogisticsLoadPlanRequest {
  companyId: number;
  planFolio: string;
  description: string;
  originTerminal: string;
  destinationTerminal: string;
  scheduledDepartureDateUtc: string;
  assignedTractorNumber: string;
  assignedCarHaulerMadrinaNumber: string;
  assignedOperatorName: string;
  maxVehicleCapacity: number;
  totalWeightKg: number;
}

export interface ValidateAndDispatchLoadPlanRequest {
  loadPlanId: number;
  supervisorName: string;
  dispatchNotes: string;
}

export interface TransportOrderRequestDto {
  id: number;
  companyId: number;
  orderFolio: string;
  clientId: number;
  clientName: string;
  pickupAddress: string;
  deliveryAddress: string;
  requestedDeliveryDateUtc: string;
  requestedVehicleCount: number;
  assignedVehicleCount: number;
  agreedFreightRate: number;
  currencyCode: string;
  associatedLoadPlanId?: number | null;
  status: string;
  specialInstructions: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateTransportOrderRequest {
  companyId: number;
  orderFolio: string;
  clientId: number;
  clientName: string;
  pickupAddress: string;
  deliveryAddress: string;
  requestedDeliveryDateUtc: string;
  requestedVehicleCount: number;
  agreedFreightRate: number;
  currencyCode: string;
  specialInstructions: string;
}

export interface CarHaulerMadrinaYardItemDto {
  id: number;
  companyId: number;
  madrinaNumber: string;
  licensePlate: string;
  serialOrDollyNumber: string;
  vehicleCapacity: number;
  currentOccupiedSlots: number;
  currentYardLocation: string;
  inspectionExpirationDateUtc?: string | null;
  operationalStatus: string;
  hasFrontLicensePlate: boolean;
  physicalConditionNotes: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateCarHaulerMadrinaYardItemRequest {
  companyId: number;
  madrinaNumber: string;
  licensePlate: string;
  serialOrDollyNumber: string;
  vehicleCapacity: number;
  currentYardLocation: string;
  inspectionExpirationDateUtc?: string | null;
  hasFrontLicensePlate: boolean;
  physicalConditionNotes: string;
}

export interface VehicleVinTrackingItemDto {
  id: number;
  companyId: number;
  vinNumber: string;
  brand: string;
  model: string;
  modelYear: number;
  color: string;
  associatedTransportOrderId?: number | null;
  associatedLoadPlanId?: number | null;
  assignedCarHaulerNumber: string;
  positionDeckIndex: number;
  status: string;
  hasTransitDamageReported: boolean;
  damageDescription: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateVehicleVinTrackingItemRequest {
  companyId: number;
  vinNumber: string;
  brand: string;
  model: string;
  modelYear: number;
  color: string;
  associatedTransportOrderId?: number | null;
  associatedLoadPlanId?: number | null;
  assignedCarHaulerNumber: string;
  positionDeckIndex: number;
  status: string;
}

export interface CargoRiggingEquipmentAssignmentDto {
  id: number;
  companyId: number;
  assignmentFolio: string;
  equipmentType: string;
  serialOrCode: string;
  quantity: number;
  assignedTractorOrTrailerNumber: string;
  assignedOperatorName: string;
  assignedDateUtc: string;
  returnDateUtc?: string | null;
  status: string;
  inspectionConditionNotes: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateCargoRiggingEquipmentAssignmentRequest {
  companyId: number;
  assignmentFolio: string;
  equipmentType: string;
  serialOrCode: string;
  quantity: number;
  assignedTractorOrTrailerNumber: string;
  assignedOperatorName: string;
  inspectionConditionNotes: string;
}

export interface CargoTypeClassificationDto {
  id: number;
  companyId: number;
  cargoCode: string;
  name: string;
  category: string;
  maxAllowableWeightKg: number;
  requiresSpecialRiggingPermit: boolean;
  isActive: boolean;
  description: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateCargoTypeClassificationRequest {
  companyId: number;
  cargoCode: string;
  name: string;
  category: string;
  maxAllowableWeightKg: number;
  requiresSpecialRiggingPermit: boolean;
  description: string;
}

export interface LoadPlanningAndLogisticsKpiDto {
  activeLoadPlansCount: number;
  pendingTransportOrdersCount: number;
  availableCarHaulersCount: number;
  trackedVinsInTransitCount: number;
  activeFreightRevenueMxn: number;
}

export interface CostAccountingKpiDto {
  totalActiveCostCenters: number;
  totalAnnualBudgetMxn: number;
  totalExecutedBudgetMxn: number;
  budgetExecutionPercentage: number;
  netCashFlowForecastMxn: number;
  averageLiquidityRatio: number;
  pendingPaymentCommitments: number;
  pendingCollectionCommitments: number;
}
