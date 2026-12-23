// Vortex ERP - Modular Engine Types Part 16
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface FiscalRiskAssessmentDto {
  rfc: string;
  businessName: string;
  riskLevel: string;
  isBlocked: boolean;
  blockingReason: string;
  activeSatCancelledInvoices: number;
  fiscalExposureAmount: number;
  blacklistStatus: string;
  policyApplied: string;
  evaluationDateUtc: string;
}

export interface AuditVendorPayload {
  companyId: number;
  rfc: string;
  businessName: string;
  auditorUser: string;
}

export interface ExecutiveKpiTargetDto {
  id: number;
  companyId: number;
  kpiCode: string;
  kpiName: string;
  category: string;
  fiscalYear: number;
  fiscalMonth: number;
  targetValue: number;
  warningThreshold: number;
  criticalThreshold: number;
  unitOfMeasure: string;
  naturalDays: number;
  businessDays: number;
  baseLocationId?: number;
  status: string;
  notes: string;
}

export interface CreateKpiTargetPayload {
  kpiCode: string;
  kpiName: string;
  category: string;
  fiscalYear: number;
  fiscalMonth: number;
  targetValue: number;
  warningThreshold: number;
  criticalThreshold: number;
  unitOfMeasure: string;
  naturalDays: number;
  businessDays: number;
  baseLocationId?: number;
  notes?: string;
}

export interface ExecutiveKpiSnapshotDto {
  id: number;
  companyId: number;
  kpiCode: string;
  kpiName: string;
  category: string;
  snapshotDateUtc: string;
  fiscalYear: number;
  fiscalMonth: number;
  targetValue: number;
  actualValue: number;
  varianceValue: number;
  achievementPercentage: number;
  healthStatus: string; 
  unitOfMeasure: string;
  totalEvaluatedItems: number;
}

export interface ControlTowerAlertDto {
  id: number;
  companyId: number;
  alertCode: string;
  title: string;
  description: string;
  category: string;
  severity: string; 
  relatedEntity: string;
  relatedEntityId: string;
  triggeredAtUtc: string;
  isResolved: boolean;
  resolvedAtUtc?: string;
  resolvedBy?: string;
  resolutionNotes: string;
  actionTaken: string;
}

export interface ResolveControlTowerAlertPayload {
  alertId: number;
  actionTaken: string;
  resolutionNotes: string;
}

export interface ExecutiveFinancialHealthDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  currentAssets: number;
  currentLiabilities: number;
  inventoryAmount: number;
  totalAssets: number;
  totalLiabilities: number;
  netIncome: number;
  totalRevenue: number;
  currentRatio: number;
  quickRatio: number;
  solvencyRatio: number;
  netProfitMarginPercentage: number;
  workingCapital: number;
  healthStatus: string;
}

export interface FleetUtilizationSummaryDto {
  totalUnits: number;
  inTrip: number;
  inYard: number;
  inMaintenance: number;
  available: number;
  utilizationPercentage: number;
}

export interface ExecutiveBiSummaryDto {
  companyId: number;
  companyName: string;
  policyName: string;
  targetOtd: number;
  actualOtd: number;
  targetDieselKmPerLiter: number;
  actualDieselKmPerLiter: number;
  maxEmptyKmPercentage: number;
  actualEmptyKmPercentage: number;
  targetGrossMarginPercentage: number;
  actualGrossMarginPercentage: number;
  fleetUtilization: FleetUtilizationSummaryDto;
  financialHealth: ExecutiveFinancialHealthDto;
  kpiSnapshots: ExecutiveKpiSnapshotDto[];
  activeAlerts: ControlTowerAlertDto[];
}

export interface VehicleWeightAndDimensionAuditDto {
  id: number;
  auditFolio: string;
  unitId: number;
  economicNumber: string;
  trailer1Id?: number;
  trailer1EconomicNumber?: string;
  trailer2Id?: number;
  trailer2EconomicNumber?: string;
  dollyId?: number;
  dollyEconomicNumber?: string;
  configurationCode: string;
  roadClassification: string;
  maximumAuthorizedWeightKg: number;
  actualGrossWeightKg: number;
  tareWeightKg: number;
  payloadWeightKg: number;
  overweightKg: number;
  overweightPercentage: number;
  totalLengthMeters: number;
  maxAuthorizedLengthMeters: number;
  totalWidthMeters: number;
  totalHeightMeters: number;
  hasConnectivityAuthorization: boolean;
  connectivityAuthorizationFolio?: string;
  connectivityAuthorizationExpiryDateUtc?: string;
  scaleTicketFolio?: string;
  originLocation?: string;
  destinationLocation?: string;
  complianceStatus: string; 
  inspectorNotes?: string;
  createdAtUtc: string;
}

export interface CreateWeightDimensionAuditRequest {
  unitId: number;
  economicNumber: string;
  trailer1Id?: number;
  trailer1EconomicNumber?: string;
  trailer2Id?: number;
  trailer2EconomicNumber?: string;
  dollyId?: number;
  dollyEconomicNumber?: string;
  configurationCode: string;
  roadClassification: string;
  maximumAuthorizedWeightKg: number;
  actualGrossWeightKg: number;
  tareWeightKg: number;
  payloadWeightKg: number;
  totalLengthMeters: number;
  maxAuthorizedLengthMeters: number;
  totalWidthMeters: number;
  totalHeightMeters: number;
  hasConnectivityAuthorization: boolean;
  connectivityAuthorizationFolio?: string;
  connectivityAuthorizationExpiryDateUtc?: string;
  scaleTicketFolio?: string;
  originLocation?: string;
  destinationLocation?: string;
  inspectorNotes?: string;
}

export interface PhysicalMechanicalInspectionItemDto {
  id: number;
  inspectionId: number;
  systemCategory: string; 
  itemConcept: string;
  conditionStatus: string; 
  defectDescription?: string;
  correctiveAction?: string;
}

export interface PhysicalMechanicalInspectionDto {
  id: number;
  inspectionFolio: string;
  unitId: number;
  economicNumber: string;
  operatorId?: number;
  operatorName?: string;
  inspectorName: string;
  inspectionDateUtc: string;
  odometerKm: number;
  inspectionType: string; 
  overallResult: string; 
  isOutOfService: boolean;
  outOfServiceReason?: string;
  maintenanceOrderId?: number;
  uvaDictamenFolio?: string;
  uvaVerificationCenter?: string;
  uvaHologramNumber?: string;
  uvaValidityExpirationDateUtc?: string;
  comments?: string;
  createdAtUtc: string;
  items: PhysicalMechanicalInspectionItemDto[];
}
