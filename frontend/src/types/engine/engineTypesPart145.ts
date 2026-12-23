// Vortex ERP - Modular Engine Types Part 145
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface RegisterTrajectoryGeometryPayload {
  segmentId: number;
  trajectoryName: string;
  routeType: string;
  originLat: number;
  originLon: number;
  originName: string;
  destLat: number;
  destLon: number;
  destName: string;
  distanceKm: number;
  durationFormatted?: string | null;
  encodedWaypointsJson?: string | null;
}

export interface CreateRouteCheckpointPayload {
  segmentId: number;
  checkpointName: string;
  latitude: number;
  longitude: number;
  radiusMeters: number;
  geofenceCategory: string;
  isMandatoryReport: boolean;
  maxDwellTimeMinutes: number;
}

export interface IntermodalContainerDto {
  id: number;
  companyId: number;
  containerNumber: string;
  sizeType: string;
  shippingLine: string;
  ownerOrLessor: string;
  tareWeightKg: number;
  maxPayloadKg: number;
  sealNumber?: string | null;
  customsDeclarationNumber?: string | null;
  currentLocationOrHub: string;
  status: string;
  isDamaged: boolean;
  damageNotes?: string | null;
  createdAtUtc: string;
}

export interface ForeignUnitInterchangeDto {
  id: number;
  companyId: number;
  unitEconomicNumber: string;
  foreignCarrierLine: string;
  foreignPlateNumber: string;
  plateState: string;
  unitType: string;
  vinNumber: string;
  interchangeStatus: string;
  dotInspectionDateUtc?: string | null;
  sctAuthorizationDateUtc?: string | null;
  hasGpsTracking: boolean;
  notes?: string | null;
  createdAtUtc: string;
}

export interface ForeignBoxMovementDto {
  id: number;
  companyId: number;
  movementFolio: string;
  foreignUnitId: number;
  boxEconomicNumber: string;
  foreignCarrierLine: string;
  movementType: string;
  movementDateUtc: string;
  tripAssignmentId?: number | null;
  tripFolio?: string | null;
  customerId?: number | null;
  customerName: string;
  subCustomer: string;
  destinationWarehouse: string;
  transferCarrierName?: string | null;
  borderCrossingDateUtc?: string | null;
  pendingCustomsClearance: boolean;
  pendingDataSubmission: boolean;
  movementCostMxn: number;
  movementCostUsd: number;
  status: string;
  comments?: string | null;
  createdAtUtc: string;
}

export interface TeamDriverCrewDto {
  id: number;
  companyId: number;
  teamCode: string;
  teamName: string;
  primaryDriverEmployeeId: number;
  primaryDriverName: string;
  secondaryDriverEmployeeId: number;
  secondaryDriverName: string;
  assignedTractorEconomicNumber: string;
  splitType: string;
  primaryDriverSplitPercentage: number;
  secondaryDriverSplitPercentage: number;
  bonusPerMileRate: number;
  isCertifiedHazmat: boolean;
  isCertifiedFastC_TPAT: boolean;
  isActive: boolean;
  effectiveStartDateUtc?: string | null;
  effectiveEndDateUtc?: string | null;
  remarks?: string | null;
  createdAtUtc: string;
}

export interface DollyTrailerLinkDto {
  id: number;
  companyId: number;
  configurationCode: string;
  dollyEconomicNumber: string;
  leadTrailerEconomicNumber: string;
  rearTrailerEconomicNumber: string;
  sctFullPermitFolio: string;
  sctPermitValidityDateUtc: string;
  totalCombinationWeightTons: number;
  totalCombinationLengthMeters: number;
  hasAutomaticBrakingAbs: boolean;
  hasElectronicStabilityControl: boolean;
  isActive: boolean;
  notes?: string | null;
  createdAtUtc: string;
}

export interface IntermodalDashboardSummaryDto {
  totalContainersInYard: number;
  totalForeignUnitsAuthorized: number;
  activeForeignBoxMovements: number;
  activeTeamDriverCrews: number;
  activeFullDollyCombinations: number;
  pendingCustomsCrossingsCount: number;
  totalMovementCostMxn: number;
  totalMovementCostUsd: number;
}

export interface CreateOrUpdateContainerPayload {
  containerNumber: string;
  sizeType: string;
  shippingLine: string;
  ownerOrLessor: string;
  tareWeightKg: number;
  maxPayloadKg: number;
  sealNumber?: string | null;
  customsDeclarationNumber?: string | null;
  currentLocationOrHub: string;
  status: string;
  isDamaged: boolean;
  damageNotes?: string | null;
}

export interface CreateOrUpdateForeignUnitPayload {
  unitEconomicNumber: string;
  foreignCarrierLine: string;
  foreignPlateNumber: string;
  plateState: string;
  unitType: string;
  vinNumber: string;
  interchangeStatus: string;
  dotInspectionDateUtc?: string | null;
  sctAuthorizationDateUtc?: string | null;
  hasGpsTracking: boolean;
  notes?: string | null;
}

export interface RegisterForeignBoxMovementPayload {
  foreignUnitId: number;
  boxEconomicNumber: string;
  foreignCarrierLine: string;
  movementType: string;
  movementDateUtc: string;
  tripAssignmentId?: number | null;
  tripFolio?: string | null;
  customerId?: number | null;
  customerName: string;
  subCustomer: string;
  destinationWarehouse: string;
  transferCarrierName?: string | null;
  borderCrossingDateUtc?: string | null;
  pendingCustomsClearance: boolean;
  pendingDataSubmission: boolean;
  movementCostMxn: number;
  movementCostUsd: number;
  comments?: string | null;
}

export interface CreateOrUpdateTeamCrewPayload {
  teamCode: string;
  teamName: string;
  primaryDriverEmployeeId: number;
  primaryDriverName: string;
  secondaryDriverEmployeeId: number;
  secondaryDriverName: string;
  assignedTractorEconomicNumber: string;
  splitType: string;
  primaryDriverSplitPercentage: number;
  secondaryDriverSplitPercentage: number;
  bonusPerMileRate: number;
  isCertifiedHazmat: boolean;
  isCertifiedFastC_TPAT: boolean;
  remarks?: string | null;
}

export interface CreateOrUpdateDollyLinkPayload {
  configurationCode: string;
  dollyEconomicNumber: string;
  leadTrailerEconomicNumber: string;
  rearTrailerEconomicNumber: string;
  sctFullPermitFolio: string;
  sctPermitValidityDateUtc: string;
  totalCombinationWeightTons: number;
  totalCombinationLengthMeters: number;
  hasAutomaticBrakingAbs: boolean;
  hasElectronicStabilityControl: boolean;
  notes?: string | null;
}
