// Vortex ERP - Modular Engine Types Part 82
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TireTechnicalSpecificationDto {
  id: number;
  tireCode: string;
  serialNumber: string;
  dotCode: string;
  modelDesignId: number;
  brand: string;
  model: string;
  size: string;
  rimType: string;
  purchaseCost: number;
  acquisitionDateUtc: string;
  conditionStatus: string;
  initialTreadDepthMm: number;
  currentTreadDepthMm: number;
  totalAccumulatedKm: number;
  costPerKm: number;
  isCurrentlyMounted: boolean;
  currentUnitPlate?: string;
  currentPositionCode?: string;
  currentMountingOdometer?: number;
  isCtpatInspected: boolean;
  lastCtpatInspectionDateUtc?: string;
  selloDigitalSha256?: string;
}

export interface CreateTireSpecificationDto {
  tireCode: string;
  serialNumber: string;
  dotCode: string;
  modelDesignId: number;
  brand: string;
  model: string;
  size: string;
  rimType: string;
  purchaseCost: number;
  conditionStatus: string;
  initialTreadDepthMm: number;
}

export interface MountTireRequestDto {
  tireCode: string;
  unitPlate: string;
  positionCode: string;
  mountingOdometer: number;
  mountingTreadDepthMm: number;
  currentPressurePsi: number;
  technicianUsername: string;
  isCtpatCleared: boolean;
}

export interface DismountTireRequestDto {
  tireCode: string;
  dismountOdometer: number;
  currentTreadDepthMm: number;
  reason: string;
  destinationStatus: string;
  technicianUsername: string;
}

export interface TireDamageDiagnosisDto {
  id: number;
  diagnosisFolio: string;
  tireCode: string;
  unitPlate: string;
  positionCode: string;
  affectedZone: string;
  damageType: string;
  rootCause: string;
  treadDepthAtDiagnosisMm: number;
  odometerAtDiagnosis: number;
  technicalVerdict: string;
  residualCasqueValue: number;
  technicianUsername: string;
  destructionCertificateFolio?: string;
  selloDigitalSha256?: string;
  createdAtUtc: string;
}

export interface CreateTireDamageDiagnosisDto {
  tireCode: string;
  unitPlate: string;
  positionCode: string;
  affectedZone: string;
  damageType: string;
  rootCause: string;
  treadDepthAtDiagnosisMm: number;
  odometerAtDiagnosis: number;
  technicalVerdict: string;
  residualCasqueValue: number;
  technicianUsername: string;
  destructionCertificateFolio?: string;
}

export interface TireRoadsideEmergencyServiceDto {
  id: number;
  serviceFolio: string;
  tireCode: string;
  unitPlate: string;
  positionCode: string;
  routeLocation: string;
  repairType: string;
  serviceProviderName: string;
  providerInvoiceOrTicket?: string;
  serviceCost: number;
  odometerAtService: number;
  pressureBeforePsi: number;
  pressureAfterPsi: number;
  serviceDateUtc: string;
  driverLicenseNumber: string;
  authorizedByUsername: string;
  selloDigitalSha256?: string;
}

export interface CreateRoadsideEmergencyServiceDto {
  tireCode: string;
  unitPlate: string;
  positionCode: string;
  routeLocation: string;
  repairType: string;
  serviceProviderName: string;
  providerInvoiceOrTicket?: string;
  serviceCost: number;
  odometerAtService: number;
  pressureBeforePsi: number;
  pressureAfterPsi: number;
  driverLicenseNumber: string;
  authorizedByUsername: string;
}

export interface TireRetreadBatchItemDto {
  id: number;
  batchFolio: string;
  tireCode: string;
  dotCode: string;
  originalBrand: string;
  sizeSpecification: string;
  retreadCycleNumber: number;
  retreadPlantName: string;
  appliedTreadPattern: string;
  appliedTreadDepthMm: number;
  retreadUnitCost: number;
  casingAcceptanceVerdict: string;
  rejectionReason?: string;
  status: string;
  sentDateUtc: string;
  receivedDateUtc?: string;
  plantWarrantyCertificate?: string;
  selloDigitalSha256?: string;
}

export interface CreateRetreadBatchItemDto {
  batchFolio: string;
  tireCode: string;
  dotCode: string;
  originalBrand: string;
  sizeSpecification: string;
  retreadCycleNumber: number;
  retreadPlantName: string;
  appliedTreadPattern: string;
  appliedTreadDepthMm: number;
  retreadUnitCost: number;
  casingAcceptanceVerdict: string;
  rejectionReason?: string;
}

export interface TireLifecycleDashboardSummaryDto {
  totalTiresTracked: number;
  totalMounted: number;
  totalInInventory: number;
  totalInRetread: number;
  averageTreadDepthMm: number;
  criticalWearCount: number;
  lowPressureCount: number;
  monthlyTalachasCost: number;
}

export interface ExternalRepairWorkOrderDto {
  id: number;
  workOrderFolio: string;
  unitTractorId: number;
  tractorEconomicNumber: string;
  tractorPlate: string;
  currentOdometerKm: number;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  vendorContactPhone: string;
  driverEmployeeId: number;
  driverFullName: string;
  serviceCategory: string;
  failureDescription: string;
  failureLocationHighway: string;
  authorizedBudgetMxn: number;
  actualCostMxn: number;
  invoiceUuid?: string;
  status: string;
  authorizedByUsername: string;
  authorizedAtUtc?: string;
  receivedAtUtc?: string;
  completedAtUtc?: string;
  selloDigitalSha256?: string;
}

export interface CreateExternalRepairWorkOrderDto {
  unitTractorId: number;
  tractorEconomicNumber: string;
  tractorPlate: string;
  currentOdometerKm: number;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  vendorContactPhone: string;
  driverEmployeeId: number;
  driverFullName: string;
  serviceCategory: string;
  failureDescription: string;
  failureLocationHighway: string;
  authorizedBudgetMxn: number;
  authorizedByUsername: string;
}

export interface AuthorizeExternalWorkOrderDto {
  workOrderId: number;
  approvedBudgetMxn: number;
  authorizedByUsername: string;
  comments: string;
}

export interface CompleteExternalWorkOrderDto {
  workOrderId: number;
  actualCostMxn: number;
  invoiceUuid?: string;
  receivedByUsername: string;
  completionSummary: string;
}
