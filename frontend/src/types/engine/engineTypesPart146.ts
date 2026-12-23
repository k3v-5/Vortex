// Vortex ERP - Modular Engine Types Part 146
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface FleetTireMasterDto {
  id: number;
  companyId: number;
  tireCode: string;
  serialNumber: string;
  dotCode: string;
  brand: string;
  model: string;
  size: string;
  tireType: string;
  recommendedAxleType: string;
  initialTreadDepthMm: number;
  currentTreadDepthMm: number;
  targetPressurePsi: number;
  currentPressurePsi: number;
  purchaseCost: number;
  accumulatedKm: number;
  retreadLifeCount: number;
  status: string;
  currentUnitId?: number | null;
  currentUnitEconomicNumber: string;
  currentWheelPosition: string;
  warehouseLocation: string;
  notes?: string | null;
  createdAtUtc: string;
}

export interface FleetTireAssignmentDto {
  id: number;
  companyId: number;
  tireId: number;
  tireCode: string;
  unitId: number;
  unitEconomicNumber: string;
  unitType: string;
  wheelPosition: string;
  mountDateUtc: string;
  mountOdometerKm: number;
  mountTreadDepthMm: number;
  dismountDateUtc?: string | null;
  dismountOdometerKm?: number | null;
  dismountTreadDepthMm?: number | null;
  dismountReason?: string | null;
  isActive: boolean;
  mountedByWorkerName: string;
  createdAtUtc: string;
}

export interface FleetTireInspectionLogDto {
  id: number;
  companyId: number;
  inspectionFolio: string;
  inspectionDateUtc: string;
  tireId: number;
  tireCode: string;
  unitId?: number | null;
  unitEconomicNumber: string;
  wheelPosition: string;
  unitOdometerKm: number;
  outerTreadDepthMm: number;
  centerTreadDepthMm: number;
  innerTreadDepthMm: number;
  averageTreadDepthMm: number;
  semaphoreStatus: string;
  measuredPressurePsi: number;
  hasIrregularWear: boolean;
  hasSidewallCutOrBulge: boolean;
  damageDescription?: string | null;
  inspectorWorkerName: string;
  actionTaken: string;
  createdAtUtc: string;
}

export interface FleetTireRetreadOrderDto {
  id: number;
  companyId: number;
  retreadFolio: string;
  tireId: number;
  tireCode: string;
  serialNumber: string;
  dotCode: string;
  vendorProviderId: number;
  vendorProviderName: string;
  casingTrackingToken: string;
  repairType: string;
  treadPatternModel: string;
  newTreadDepthMm: number;
  sentDateUtc: string;
  receivedDateUtc?: string | null;
  retreadCostMxn: number;
  warrantyMonths: number;
  passedCasingInspection: boolean;
  status: string;
  remarks?: string | null;
  createdAtUtc: string;
}

export interface FleetTireScrapRecordDto {
  id: number;
  companyId: number;
  scrapFolio: string;
  tireId: number;
  tireCode: string;
  serialNumber: string;
  scrapDateUtc: string;
  technicalScrapReason: string;
  finalTreadDepthMm: number;
  lifetimeAccumulatedKm: number;
  totalLifecyclesCompleted: number;
  certifiedInspectorName: string;
  disposalMethod: string;
  scrapSalvageValueMxn: number;
  notes?: string | null;
  createdAtUtc: string;
}

export interface FleetTireSummaryDto {
  totalTiresInInventory: number;
  totalMountedOnUnits: number;
  totalInRetreadProcess: number;
  totalScrappedLifetime: number;
  tiresInGreenOptimal: number;
  tiresInYellowWarning: number;
  tiresInRedCritical: number;
  averageFleetTreadDepthMm: number;
}

export interface CreateOrUpdateTirePayload {
  tireCode: string;
  serialNumber: string;
  dotCode: string;
  brand: string;
  model: string;
  size: string;
  tireType: string;
  recommendedAxleType: string;
  initialTreadDepthMm: number;
  targetPressurePsi: number;
  purchaseCost: number;
  warehouseLocation: string;
  notes?: string | null;
}

export interface AssignTirePayload {
  tireId: number;
  unitId: number;
  unitEconomicNumber: string;
  unitType: string;
  wheelPosition: string;
  mountOdometerKm: number;
  mountedByWorkerName: string;
}

export interface DismountTirePayload {
  assignmentId: number;
  dismountOdometerKm: number;
  dismountTreadDepthMm: number;
  dismountReason: string;
  newWarehouseLocation: string;
}

export interface RegisterInspectionPayload {
  tireId: number;
  unitId?: number | null;
  unitEconomicNumber?: string | null;
  wheelPosition?: string | null;
  unitOdometerKm: number;
  outerTreadDepthMm: number;
  centerTreadDepthMm: number;
  innerTreadDepthMm: number;
  measuredPressurePsi: number;
  hasIrregularWear: boolean;
  hasSidewallCutOrBulge: boolean;
  damageDescription?: string | null;
  inspectorWorkerName: string;
}

export interface CreateRetreadOrderPayload {
  tireId: number;
  vendorProviderId: number;
  vendorProviderName: string;
  casingTrackingToken: string;
  repairType: string;
  treadPatternModel: string;
  retreadCostMxn: number;
  warrantyMonths: number;
  remarks?: string | null;
}

export interface ReceiveRetreadRequest {
  newTreadDepthMm: number;
  passedInspection: boolean;
  remarks?: string | null;
}

export interface RegisterScrapPayload {
  tireId: number;
  technicalScrapReason: string;
  finalTreadDepthMm: number;
  certifiedInspectorName: string;
  disposalMethod: string;
  notes?: string | null;
}

export interface CommercialPricingParameterDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  description: string;
  unitOfMeasure: string;
  isMandatory: boolean;
  addLoadingCost: number;
  addUnloadingCost: number;
  divideRouteKm: number;
  divideRouteHours: number;
  isDefaultConfiguration: boolean;
  calculationRule: string;
  currentValue: number;
  effectiveStartDate?: string | null;
  isActive: boolean;
}

export interface CreateOrUpdateCommercialPricingParameterPayload {
  id?: number | null;
  code: string;
  name: string;
  description: string;
  unitOfMeasure: string;
  isMandatory: boolean;
  addLoadingCost: number;
  addUnloadingCost: number;
  divideRouteKm: number;
  divideRouteHours: number;
  isDefaultConfiguration: boolean;
  calculationRule: string;
  currentValue: number;
  effectiveStartDate?: string | null;
}
