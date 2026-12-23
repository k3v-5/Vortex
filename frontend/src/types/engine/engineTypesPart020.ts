// Vortex ERP - Modular Engine Types Part 20
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ResolveWorkshopIncidentRequest {
  assignedWorkOrderFolio: string;
  resolutionNotes: string;
  actualLaborCost: number;
  actualPartsCost: number;
}

export interface PredictiveMaintenancePlanDto {
  id: number;
  companyId: number;
  planCode: string;
  planName: string;
  vehicleModelFamily: string;
  serviceType: string;
  intervalKm: number;
  intervalHours: number;
  advanceWarningKm: number;
  advanceWarningHours: number;
  graceExcessKmAllowed: number;
  estimatedDurationHours: number;
  checklistSummary?: string;
  status: string;
}

export interface CreatePredictiveMaintenancePlanRequest {
  planCode: string;
  planName: string;
  vehicleModelFamily: string;
  serviceType: string;
  intervalKm: number;
  intervalHours: number;
  advanceWarningKm: number;
  advanceWarningHours: number;
  graceExcessKmAllowed: number;
  estimatedDurationHours: number;
  checklistSummary?: string;
}

export interface PredictiveUnitServiceProjectionDto {
  unitId: number;
  unitEconomicNumber: string;
  currentOdometerKm: number;
  lastServiceOdometerKm: number;
  nextServiceKm: number;
  kmRemaining: number;
  status: string;
  requiresAppointment: boolean;
  isOverdue: boolean;
  planCode: string;
  serviceType: string;
}

export interface PredictiveMaintenanceSummaryDto {
  totalWorkshops: number;
  activeIncidentsCount: number;
  blockedUnitsCount: number;
  criticalDtcAlertsCount: number;
  unitsOverdueServiceCount: number;
  unitsUpcomingServiceCount: number;
  averageFleetOdometerKm: number;
  fleetLowDefUnitsCount: number;
}

export interface VehicleTireAssetDto {
  id: number;
  companyId: number;
  tireCode: string;
  dotSerialNumber: string;
  brand: string;
  model: string;
  sizeSpecification: string;
  recommendedAxleType: string;
  purchaseCost: number;
  purchaseDateUtc: string;
  purchaseInvoiceFolio?: string;
  supplierName?: string;
  originalTreadDepthMm: number;
  currentTreadDepthMm: number;
  retreadCycleCount: number;
  accumulatedKm: number;
  costPerKm: number;
  status: 'STOCK_ALMACEN' | 'MONTADA_UNIDAD' | 'EN_RENOVADO' | 'DESECHO_RECHAZADO' | 'RETIRO_PENDIENTE' | string;
  currentUnitId?: number;
  currentUnitEconomicNumber?: string;
  currentPositionCode?: string;
  currentAxleNumber?: number;
  mountDateUtc?: string;
  mountOdometerKm?: number;
  attachedTpmsSensorMac?: string;
  lastKnownPressurePsi?: number;
  lastKnownTemperatureCelsius?: number;
  lastTelemetryTimestampUtc?: string;
}

export interface CreateVehicleTireAssetRequest {
  tireCode: string;
  dotSerialNumber: string;
  brand: string;
  model: string;
  sizeSpecification: string;
  recommendedAxleType: string;
  purchaseCost: number;
  purchaseDateUtc?: string;
  purchaseInvoiceFolio?: string;
  supplierName?: string;
  originalTreadDepthMm: number;
}

export interface VehicleTirePositionAssignmentDto {
  id: number;
  companyId: number;
  tireAssetId: number;
  tireCode: string;
  unitId: number;
  unitEconomicNumber: string;
  axleNumber: number;
  positionCode: string;
  axleType: string;
  mountDateUtc: string;
  mountOdometerKm: number;
  mountTreadDepthMm: number;
  mountedByTechnician: string;
  dismountDateUtc?: string;
  dismountOdometerKm?: number;
  dismountTreadDepthMm?: number;
  dismountReason?: string;
  dismountedByTechnician?: string;
  isActive: boolean;
}

export interface MountVehicleTireRequest {
  tireAssetId: number;
  unitId: number;
  unitEconomicNumber: string;
  axleNumber: number;
  positionCode: string;
  axleType: string;
  mountOdometerKm: number;
  mountedByTechnician: string;
}

export interface DismountVehicleTireRequest {
  dismountOdometerKm: number;
  dismountTreadDepthMm: number;
  dismountReason: string;
  dismountedByTechnician: string;
}

export interface VehicleTireInspectionLogDto {
  id: number;
  companyId: number;
  tireAssetId: number;
  tireCode: string;
  unitId?: number;
  unitEconomicNumber?: string;
  positionCode?: string;
  inspectionDateUtc: string;
  odometerAtInspectionKm: number;
  inspectorName: string;
  inspectionYardLocation: string;
  outerTreadDepthMm: number;
  centerTreadDepthMm: number;
  innerTreadDepthMm: number;
  averageTreadDepthMm: number;
  measuredPressurePsi: number;
  recommendedPressurePsi: number;
  wearPattern: string;
  detectedDamageType?: string;
  actionRecommended: string;
  wearSeverityLamp: 'VERDE' | 'AMARILLO' | 'ROJO' | string;
  notes?: string;
}

export interface RecordVehicleTireInspectionRequest {
  tireAssetId: number;
  unitId?: number;
  unitEconomicNumber?: string;
  positionCode?: string;
  odometerAtInspectionKm: number;
  inspectorName: string;
  inspectionYardLocation: string;
  outerTreadDepthMm: number;
  centerTreadDepthMm: number;
  innerTreadDepthMm: number;
  measuredPressurePsi: number;
  wearPattern: string;
  detectedDamageType?: string;
  notes?: string;
}

export interface VehicleTireRetreadOrderDto {
  id: number;
  companyId: number;
  retreadFolio: string;
  tireAssetId: number;
  tireCode: string;
  dotSerialNumber: string;
  preRetreadCycleCount: number;
  retreadSupplierId: number;
  retreadSupplierName: string;
  treadPatternName: string;
  targetTreadDepthMm: number;
  shippedDateUtc: string;
  receivedDateUtc?: string;
  retreadCost: number;
  supplierCertificateFolio?: string;
  warrantyNotes?: string;
  status: 'EN_PROCESO_PLANTA' | 'RECIBIDO_APROBADO' | 'CASCO_RECHAZADO_ESTRUCTURAL' | 'CANCELADA' | string;
  rejectionReason?: string;
  scrappedCasqueCreditAmount?: number;
}

export interface CreateVehicleTireRetreadOrderRequest {
  tireAssetId: number;
  retreadSupplierId: number;
  retreadSupplierName: string;
  treadPatternName: string;
  targetTreadDepthMm: number;
  retreadCost: number;
  warrantyNotes?: string;
}

export interface ReceiveVehicleTireRetreadOrderRequest {
  supplierCertificateFolio: string;
  actualTreadDepthMm: number;
  isCasqueApproved: boolean;
  rejectionReason?: string;
  scrappedCasqueCreditAmount?: number;
}
