// Vortex ERP - Modular Engine Types Part 34
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TireAxleWearAnalysisDto {
  id: number;
  companyId: number;
  analysisFolio: string;
  unitId: number;
  unitEconomicNumber: string;
  axleNumber: number;
  axleType: string;
  unitOdometerKm: number;
  analysisDateUtc: string;
  evaluatedBySpecialist: string;
  leftTireCode: string;
  leftOuterMm: number;
  leftCenterMm: number;
  leftInnerMm: number;
  rightTireCode: string;
  rightOuterMm: number;
  rightCenterMm: number;
  rightInnerMm: number;
  leftWearDeltaMm: number;
  rightWearDeltaMm: number;
  crossAxleDeltaMm: number;
  mechanicalDiagnostic: string;
  recommendedAction: string;
  correctiveWorkOrderId?: number;
}

export interface CreateTireAxleWearAnalysisDto {
  unitId: number;
  unitEconomicNumber: string;
  axleNumber: number;
  axleType: string;
  unitOdometerKm: number;
  evaluatedBySpecialist: string;
  leftTireCode: string;
  leftOuterMm: number;
  leftCenterMm: number;
  leftInnerMm: number;
  rightTireCode: string;
  rightOuterMm: number;
  rightCenterMm: number;
  rightInnerMm: number;
}

export interface TireCasingRetreadEvaluationDto {
  id: number;
  companyId: number;
  evaluationFolio: string;
  tireAssetId: number;
  tireCode: string;
  dotSerialNumber: string;
  accumulatedRetreadCycles: number;
  inspectionDateUtc: string;
  plantInspectorName: string;
  retreadPlantName: string;
  isCrownAreaIntact: boolean;
  isSidewallCleanNoCuts: boolean;
  isBeadAreaFreeOfDamage: boolean;
  isInnerLinerHermetic: boolean;
  shearographySteelCordApproved: boolean;
  evaluationVerdict: string;
  appliedTreadModelTarget?: string;
  estimatedCasingSalvageValue: number;
  technicalComments?: string;
}

export interface CreateTireCasingRetreadEvaluationDto {
  tireAssetId: number;
  tireCode: string;
  dotSerialNumber: string;
  accumulatedRetreadCycles: number;
  plantInspectorName: string;
  retreadPlantName: string;
  isCrownAreaIntact: boolean;
  isSidewallCleanNoCuts: boolean;
  isBeadAreaFreeOfDamage: boolean;
  isInnerLinerHermetic: boolean;
  shearographySteelCordApproved: boolean;
  appliedTreadModelTarget?: string;
  estimatedCasingSalvageValue: number;
  technicalComments?: string;
}

export interface TireConditionCatalogDto {
  id: number;
  companyId: number;
  conditionCode: string;
  conditionName: string;
  isUsableInOperation: boolean;
  requiresRetreadProcessing: boolean;
  isScrapFinalState: boolean;
  description: string;
}

export interface CreateTireConditionCatalogDto {
  conditionCode: string;
  conditionName: string;
  isUsableInOperation: boolean;
  requiresRetreadProcessing: boolean;
  isScrapFinalState: boolean;
  description: string;
}

export interface TireSizeSpecificationCatalogDto {
  id: number;
  companyId: number;
  sizeCode: string;
  nominalWidthMm: number;
  aspectRatioPercentage: number;
  rimDiameterInches: number;
  constructionType: string;
  loadIndexSingleKg: number;
  loadIndexDualKg: number;
  speedRating: string;
  recommendedRimType: string;
  isSmartWayStandardSize: boolean;
}

export interface CreateTireSizeSpecificationCatalogDto {
  sizeCode: string;
  nominalWidthMm: number;
  aspectRatioPercentage: number;
  rimDiameterInches: number;
  constructionType: string;
  loadIndexSingleKg: number;
  loadIndexDualKg: number;
  speedRating: string;
  recommendedRimType: string;
  isSmartWayStandardSize: boolean;
}

export interface TireDamageTypeCatalogDto {
  id: number;
  companyId: number;
  damageCode: string;
  damageName: string;
  tireZoneAffected: string;
  severityGrade: string;
  requiresImmediateDismount: boolean;
  invalidatesCasingForRetread: boolean;
  standardReferenceTmc: string;
}

export interface CreateTireDamageTypeCatalogDto {
  damageCode: string;
  damageName: string;
  tireZoneAffected: string;
  severityGrade: string;
  requiresImmediateDismount: boolean;
  invalidatesCasingForRetread: boolean;
  standardReferenceTmc: string;
}

export interface TireBrandModelCatalogDto {
  id: number;
  companyId: number;
  brandName: string;
  modelName: string;
  targetAxleApplication: string;
  originalTreadDepthMm: number;
  estimatedLifespanOriginalKm: number;
  isEpaSmartWayVerified: boolean;
  countryOfOrigin: string;
}

export interface CreateTireBrandModelCatalogDto {
  brandName: string;
  modelName: string;
  targetAxleApplication: string;
  originalTreadDepthMm: number;
  estimatedLifespanOriginalKm: number;
  isEpaSmartWayVerified: boolean;
  countryOfOrigin: string;
}

export interface AdvancedTireDashboardSummaryDto {
  totalActiveTires: number;
  rfidEquippedCount: number;
  rfidAdoptionPercentage: number;
  casingsInEvaluationCount: number;
  dismountsThisMonthCount: number;
  axleAlignmentAlertsCount: number;
  casingsAwaitingRetreadPlantCount: number;
  scrapDecommissionedCount: number;
}

export interface TripOperationalIncidentDto {
  id: number;
  companyId: number;
  incidentFolio: string;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  unitId: number;
  unitEconomicNumber: string;
  trailerId?: number | null;
  trailerEconomicNumber?: string | null;
  operatorId: number;
  operatorFullName: string;
  customerId: number;
  customerName: string;
  incidentDateUtc: string;
  reportedDateUtc: string;
  incidentLocation: string;
  latitude?: number | null;
  longitude?: number | null;
  incidentTypeId: number;
  incidentTypeCode: string;
  severityLevel: string;
  estimatedDelayMinutes: number;
  estimatedEconomicCost: number;
  description: string;
  immediateActionTaken: string;
  status: string;
  isResolved: boolean;
  resolvedDateUtc?: string | null;
  resolutionSummary?: string | null;
  rootCauseCategory?: string | null;
  createdAtUtc: string;
}

export interface CreateTripOperationalIncidentDto {
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  unitId: number;
  unitEconomicNumber: string;
  trailerId?: number | null;
  trailerEconomicNumber?: string | null;
  operatorId: number;
  operatorFullName: string;
  customerId: number;
  customerName: string;
  incidentDateUtc: string;
  incidentLocation: string;
  latitude?: number | null;
  longitude?: number | null;
  incidentTypeId: number;
  incidentTypeCode: string;
  estimatedDelayMinutes: number;
  estimatedEconomicCost: number;
  description: string;
  immediateActionTaken: string;
}
