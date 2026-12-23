// Vortex ERP - Modular Engine Types Part 140
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateAllowanceRatePayload {
  companyId?: number;
  rateType: string;
  unitType: string;
  routeId?: number;
  routeName?: string;
  dailyFoodAllowance: number;
  dailyLodgingAllowance: number;
  dailyManeuverAllowance: number;
  requiresStrictProof: boolean;
}

export interface CreatePartnerDeductionPayload {
  partnerOwnerId: number;
  partnerName: string;
  travelExpenseProofId?: number;
  deductionAmount: number;
  deductionReason: string;
  user: string;
}

export interface DriverTravelExpenseLookupItemDto {
  id: number;
  companyId: number;
  catalogType: string;
  code: string;
  description: string;
  isActive: boolean;
}

export interface YardDockFacilityDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  city: string;
  state: string;
  latitude: number;
  longitude: number;
  totalCapacity: number;
  occupiedSlots: number;
  availableSlots: number;
  activeDocksCount: number;
  contactName: string;
  phone: string;
  isActive: boolean;
}

export interface CreateYardDockFacilityPayload {
  code: string;
  name: string;
  address: string;
  city: string;
  state: string;
  postalCode: string;
  latitude: number;
  longitude: number;
  totalCapacity: number;
  contactName: string;
  phone: string;
}

export interface DockBayDto {
  id: number;
  companyId: number;
  yardLocationId: number;
  yardName: string;
  bayNumber: string;
  section: string;
  dockType: string;
  status: string;
  currentUnitNumber?: string;
  currentTrailerNumber?: string;
  currentAssignmentOrderId?: number;
  occupiedSinceUtc?: string;
  notes?: string;
}

export interface ConfigureDockBayPayload {
  yardLocationId: number;
  bayNumber: string;
  section: string;
  dockType: number; 
  notes?: string;
}

export interface GateAccessLogDto {
  id: number;
  companyId: number;
  folio: string;
  yardLocationId: number;
  yardName: string;
  movementType: 'ENTRADA' | 'SALIDA';
  accessTimestampUtc: string;
  unitEconomicNumber: string;
  unitPlate: string;
  trailer1Number?: string;
  trailer2Number?: string;
  dollyNumber?: string;
  operatorName: string;
  guardName: string;
  odometerKm: number;
  fuelLevelPercentage: number;
  tripFolio?: string;
  hasDiscrepancies: boolean;
  discrepancyDetails?: string;
  sealInspectionsCount: number;
}

export interface RegisterGateAccessPayload {
  yardLocationId: number;
  movementType: number; 
  unitEconomicNumber: string;
  unitPlate?: string;
  trailer1Number?: string;
  trailer1Plate?: string;
  trailer2Number?: string;
  trailer2Plate?: string;
  dollyNumber?: string;
  operatorEmployeeId: number;
  operatorName: string;
  guardEmployeeId: number;
  guardName: string;
  odometerKm: number;
  fuelLevelPercentage: number;
  tripFolio?: string;
  assignmentOrderId?: number;
  physicalConditionNotes?: string;
  hasDiscrepancies: boolean;
  discrepancyDetails?: string;
}

export interface SecuritySealInspectionDto {
  id: number;
  companyId: number;
  gateAccessLogId: number;
  gateAccessFolio: string;
  trailerNumber: string;
  sealNumber1: string;
  sealNumber2?: string;
  sealNumber3?: string;
  sealStatus: string;
  fiscalAuthorityOrigin: string;
  inspectorName: string;
  photoEvidenceUrl?: string;
  isAuditedByMesaControl: boolean;
  auditedBy?: string;
  auditedAtUtc?: string;
  discrepancyNotes?: string;
  createdAtUtc: string;
}

export interface RegisterSecuritySealInspectionPayload {
  gateAccessLogId: number;
  assignmentOrderId?: number;
  trailerNumber: string;
  sealNumber1: string;
  sealNumber2?: string;
  sealNumber3?: string;
  sealStatus: number; 
  fiscalAuthorityOrigin: string;
  inspectorName: string;
  photoEvidenceUrl?: string;
  discrepancyNotes?: string;
}

export interface AuditSealRequest {
  auditorName: string;
  notes?: string;
}

export interface YardManeuverDto {
  id: number;
  companyId: number;
  folio: string;
  yardLocationId: number;
  yardName: string;
  yardDockBayId?: number;
  bayNumber?: string;
  unitEconomicNumber: string;
  trailerNumber?: string;
  maneuverType: string;
  assignedCrewTeamName: string;
  maneuverOperatorName: string;
  scheduledStartUtc: string;
  actualStartUtc?: string;
  actualEndUtc?: string;
  durationMinutes: number;
  status: string;
  demurrageMinutes: number;
  isDemurrageImputableToClient: boolean;
  costAmount: number;
  notes?: string;
}

export interface CreateYardManeuverPayload {
  yardLocationId: number;
  yardDockBayId?: number;
  unitEconomicNumber: string;
  trailerNumber?: string;
  maneuverType: string;
  assignedCrewTeamName?: string;
  maneuverOperatorName?: string;
  scheduledStartUtc: string;
  costAmount: number;
  notes?: string;
}

export interface UpdateManeuverStatusPayload {
  maneuverId: number;
  newStatus: number; 
  timestampUtc?: string;
  demurrageMinutes: number;
  isDemurrageImputableToClient: boolean;
  notes?: string;
}

export interface DockDemurrageDto {
  id: number;
  companyId: number;
  yardDockBayId: number;
  bayNumber: string;
  assignmentOrderId?: number;
  unitEconomicNumber: string;
  trailerNumber: string;
  arrivalAtDockUtc: string;
  operationsStartUtc?: string;
  operationsEndUtc?: string;
  departureFromDockUtc?: string;
  allowedFreeMinutes: number;
  totalMinutesAtDock: number;
  excessDemurrageMinutes: number;
  colorSemaphore: 'VERDE' | 'AMARILLO' | 'ROJO';
  demurrageStatus: string;
  customerChargeAmount: number;
  justification?: string;
}
