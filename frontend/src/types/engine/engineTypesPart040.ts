// Vortex ERP - Modular Engine Types Part 40
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface RecordMillimeterInspectionDto {
  companyId: number;
  tireInventoryId: number;
  unitEconomicNumber: string;
  positionCode: string;
  axleType: string;
  odometerKm: number;
  inspectorTechnicianName: string;
  inspectionYardCode: string;
  outerShoulderDepthMm: number;
  centerTreadDepthMm: number;
  innerShoulderDepthMm: number;
  tpmsMeasuredPressurePsi: number;
  temperatureCelsius: number;
  irregularWearType: string;
  actionTaken?: string;
  notes?: string;
}

export interface RotationMovementDetailDto {
  tireCode: string;
  fromPositionCode: string;
  toPositionCode: string;
  treadDepthBeforeMm: number;
  pressureBeforePsi: number;
}

export interface YardTireRotationResponseDto {
  id: number;
  companyId: number;
  rotationFolio: string;
  unitEconomicNumber: string;
  rotationDateUtc: string;
  odometerKm: number;
  rotationTechnicianName: string;
  yardLocationCode: string;
  rotationPattern: string;
  requiresWheelBalancing: boolean;
  wheelBalancingCompleted: boolean;
  appliedTorqueFootPounds: number;
  torqueWrenchSerial?: string;
  totalTiresRotated: number;
  status: string;
  notes?: string;
}

export interface ExecuteYardTireRotationDto {
  companyId: number;
  unitEconomicNumber: string;
  odometerKm: number;
  rotationTechnicianName: string;
  yardLocationCode: string;
  rotationPattern: string;
  requiresWheelBalancing: boolean;
  wheelBalancingCompleted: boolean;
  appliedTorqueFootPounds: number;
  torqueWrenchSerial?: string;
  movements: RotationMovementDetailDto[];
  notes?: string;
}

export interface YardTireRetreadResponseDto {
  id: number;
  companyId: number;
  orderFolio: string;
  tireInventoryId: number;
  tireCode: string;
  dotSerialNumber: string;
  retreadPlantName: string;
  shipmentDateUtc: string;
  shipmentGuideNumber: string;
  preRetreadCasingInspectionApproved: boolean;
  approvedRetreadTreadPattern: string;
  retreadCycleIndex: string;
  receptionDateUtc?: string;
  receptionQualityInspector?: string;
  postRetreadTreadDepthMm?: number;
  retreadCost: number;
  warrantyPeriodMonths: number;
  status: string;
  rejectionReason?: string;
  notes?: string;
}

export interface CreateRetreadShipmentDto {
  companyId: number;
  tireInventoryId: number;
  retreadPlantName: string;
  shipmentGuideNumber: string;
  preRetreadCasingInspectionApproved: boolean;
  approvedRetreadTreadPattern: string;
  retreadCycleIndex: string;
  notes?: string;
}

export interface ReceiveRetreadOrderDto {
  orderId: number;
  receptionQualityInspector: string;
  postRetreadTreadDepthMm: number;
  retreadCost: number;
  warrantyPeriodMonths: number;
  isApproved: boolean;
  rejectionReason?: string;
  notes?: string;
}

export interface YardTireScrapResponseDto {
  id: number;
  companyId: number;
  scrapFolio: string;
  tireInventoryId: number;
  tireCode: string;
  dotSerialNumber: string;
  disposalDateUtc: string;
  certifiedTechnicianName: string;
  authorizingManagerName: string;
  damageClassification: string;
  finalOdometerKm: number;
  accumulatedTotalKm: number;
  finalTreadDepthMm: number;
  ecologicalDisposalCertificateNumber: string;
  scrapRecyclingFacilityName: string;
  salvageRecoveryAmount: number;
  rootCauseDiagnosis?: string;
  notes?: string;
}

export interface RecordScrapDisposalDto {
  companyId: number;
  tireInventoryId: number;
  certifiedTechnicianName: string;
  authorizingManagerName: string;
  damageClassification: string;
  finalOdometerKm: number;
  accumulatedTotalKm: number;
  finalTreadDepthMm: number;
  ecologicalDisposalCertificateNumber: string;
  scrapRecyclingFacilityName: string;
  salvageRecoveryAmount: number;
  rootCauseDiagnosis?: string;
  notes?: string;
}

export interface YardTireDashboardSummaryDto {
  totalTiresInYard: number;
  totalActiveMountedTires: number;
  tiresPendingDismountWarningCount: number;
  tiresInRetreadProcessCount: number;
  monthlyScrappedCount: number;
  torqueCompliancePercentage: number;
  averageFleetTreadDepthMm: number;
}

export interface PreTripInspectionItemDto {
  systemCategory: string;
  itemCode: string;
  itemDescription: string;
  isApproved: boolean;
  severity: 'NINGUNA' | 'MENOR' | 'MAYOR' | 'CRITICA' | string;
  defectDescription?: string;
  correctiveActionRequired?: string;
  workOrderId?: number;
  orderIndex: number;
}

export interface PreTripVehicleInspectionResponseDto {
  id: number;
  companyId: number;
  inspectionFolio: string;
  unitId: number;
  unitEconomicNumber: string;
  trailer1Id?: number;
  trailer1EconomicNumber?: string;
  dollyId?: number;
  dollyEconomicNumber?: string;
  trailer2Id?: number;
  trailer2EconomicNumber?: string;
  driverId: number;
  driverFullName: string;
  inspectorId: number;
  inspectorFullName: string;
  inspectionYardCode: string;
  inspectionDateUtc: string;
  odometerKm: number;
  overallStatusLamp: 'VERDE_LIBERADO' | 'AMARILLO_OBSERVACIONES' | 'ROJO_DESPACHO_BLOQUEADO' | string;
  dispatchReleaseApproved: boolean;
  dispatchBlockedReason?: string;
  requiresWorkOrder: boolean;
  generatedWorkOrderFolio?: string;
  expirationDateUtc: string;
  inspectorDigitalSignature?: string;
  driverDigitalSignature?: string;
  notes?: string;
  items: PreTripInspectionItemDto[];
  createdAtUtc: string;
}

export interface RegisterPreTripInspectionDto {
  companyId: number;
  unitId: number;
  unitEconomicNumber: string;
  trailer1Id?: number;
  trailer1EconomicNumber?: string;
  dollyId?: number;
  dollyEconomicNumber?: string;
  trailer2Id?: number;
  trailer2EconomicNumber?: string;
  driverId: number;
  driverFullName: string;
  inspectorId: number;
  inspectorFullName: string;
  inspectionYardCode: string;
  odometerKm: number;
  inspectorDigitalSignature?: string;
  driverDigitalSignature?: string;
  items: PreTripInspectionItemDto[];
  notes?: string;
}
