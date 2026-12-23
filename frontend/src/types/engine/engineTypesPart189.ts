// Vortex ERP - Modular Engine Types Part 189
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateSpecialRouteSegmentItem {
  segmentOrder: number;
  originName: string;
  destinationName: string;
  distanceKm: number;
  tollBoothCount: number;
  tollCost: number;
  estimatedHours: number;
}

export interface CreateSpecialRouteFuelBenchmarkItem {
  vehicleFamily: string;
  standardKmPerLiter: number;
  extraDieselApprovedLiters: number;
  notes?: string;
}

export interface MyScaniaTelemetrySnapshotDto {
  id: number;
  unitEconomicNumber: string;
  vin: string;
  odometerKm: number;
  fuelLevelPercentage: number;
  engineHours: number;
  totalFuelConsumedLiters: number;
  activeDtcFaultsCount: number;
  lastKnownCoordinates?: string;
  syncStatus: string;
  lastSignalUtc: string;
  companyId: number;
}

export interface SyncMyScaniaTelemetryRequest {
  unitEconomicNumber: string;
  vin: string;
  odometerKm: number;
  fuelLevelPercentage: number;
  engineHours: number;
  totalFuelConsumedLiters: number;
  activeDtcFaultsCount: number;
  lastKnownCoordinates?: string;
}

export interface UnitBaseReallocationDto {
  id: number;
  unitId: number;
  unitEconomicNumber: string;
  previousBaseId: number;
  previousBaseName: string;
  targetBaseId: number;
  targetBaseName: string;
  reallocationDateUtc: string;
  reason?: string;
  status: string;
  authorizedBy?: string;
  companyId: number;
}

export interface ReallocateUnitBaseRequest {
  unitId: number;
  unitEconomicNumber: string;
  previousBaseId: number;
  previousBaseName: string;
  targetBaseId: number;
  targetBaseName: string;
  reason?: string;
}

export interface UnitClientRetentionHoldDto {
  id: number;
  unitId: number;
  unitEconomicNumber: string;
  customerId: number;
  customerName: string;
  destinationFacility: string;
  arrivalAtFacilityUtc: string;
  hoursOnSite: number;
  maxAllowedFreeHours: number;
  hasDemurrageCharge: boolean;
  demurrageAmountEstimated: number;
  releaseStatus: string;
  supervisorNotified: boolean;
  releasedAtUtc?: string | null;
  releaseNotes?: string;
  companyId: number;
}

export interface RegisterUnitRetentionHoldRequest {
  unitId: number;
  unitEconomicNumber: string;
  customerId: number;
  customerName: string;
  destinationFacility: string;
  arrivalAtFacilityUtc: string;
  hoursOnSite: number;
}

export interface ReleaseUnitHoldRequest {
  releaseNotes?: string;
}

export interface UnitEquipmentRelationDto {
  id: number;
  primaryUnitId: number;
  primaryEconomicNumber: string;
  secondaryUnitId: number;
  secondaryEconomicNumber: string;
  secondaryType: string;
  relationshipType: string;
  isActive: boolean;
  coupledDateUtc: string;
  decoupledDateUtc?: string | null;
  decoupledReason?: string;
  companyId: number;
}

export interface CoupleEquipmentRelationRequest {
  primaryUnitId: number;
  primaryEconomicNumber: string;
  secondaryUnitId: number;
  secondaryEconomicNumber: string;
  secondaryType: string;
  relationshipType: string;
}

export interface DecoupleEquipmentRelationRequest {
  decoupledReason?: string;
}

export interface CarrierInstructionDto {
  id: number;
  carrierId: number;
  carrierName: string;
  contactName: string;
  contactPhone: string;
  operatingZones: string;
  insurancePolicyNumber: string;
  insuranceExpiryDate?: string | null;
  hasGpsTrackingAgreement: boolean;
  specialInstructions: string;
  isActive: boolean;
  companyId: number;
}

export interface UpdateCarrierInstructionRequest {
  carrierId: number;
  carrierName: string;
  contactName: string;
  contactPhone: string;
  operatingZones: string;
  insurancePolicyNumber: string;
  insuranceExpiryDate?: string | null;
  hasGpsTrackingAgreement: boolean;
  specialInstructions: string;
}

export interface TireMasterDto {
  id: number;
  folio: string;
  economicNumber: string;
  serialNumber: string;
  dotCode: string;
  brandId: number;
  brandName: string;
  modelId: number;
  modelName: string;
  sizeId: number;
  sizeName: string;
  tireType: string;
  treadPatternType: string;
  status: string;
  currentUnitId?: number | null;
  currentUnitEconomicNumber: string;
  currentPosition: string;
  currentTreadDepthMm: number;
  originalTreadDepthMm: number;
  currentPressurePsi: number;
  accumulatedKilometers: number;
  totalCost: number;
  costPerKilometer: number;
  retreadCount: number;
  warehouseId: number;
  warehouseName: string;
  companyId: number;
  createdAtUtc: string;
}

export interface CreateTireMasterRequest {
  economicNumber: string;
  serialNumber: string;
  dotCode?: string;
  brandId: number;
  brandName: string;
  modelId: number;
  modelName: string;
  sizeId: number;
  sizeName: string;
  tireType: string;
  treadPatternType: string;
  originalTreadDepthMm: number;
  currentPressurePsi: number;
  warehouseId: number;
  warehouseName: string;
  totalCost: number;
}

export interface UpdateTireMasterRequest {
  id: number;
  brandId: number;
  brandName: string;
  modelId: number;
  modelName: string;
  sizeId: number;
  sizeName: string;
  tireType: string;
  treadPatternType: string;
  warehouseId: number;
  warehouseName: string;
}

export interface TireLifecycleMountRequest {
  tireId: number;
  unitId: number;
  unitEconomicNumber: string;
  positionCode: string;
  axleNumber: number;
  isDualPosition: boolean;
  dualMateTireId?: number | null;
  dualMateEconomicNumber?: string;
  mountOdometerKm: number;
  mountTreadDepthMm: number;
}

export interface UnmountTireRequest {
  mountId: number;
  unmountOdometerKm: number;
  unmountTreadDepthMm: number;
  unmountReason: string;
  targetWarehouseId: number;
  targetWarehouseName: string;
}
