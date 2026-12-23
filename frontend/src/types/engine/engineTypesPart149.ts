// Vortex ERP - Modular Engine Types Part 149
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateOrUpdateFleetTeamCrewRequest {
  id?: number | null;
  teamCode: string;
  name: string;
  tractorUnitId: number;
  tractorUnitEconomicNumber: string;
  primaryOperatorId: number;
  primaryOperatorName: string;
  secondaryOperatorId?: number | null;
  secondaryOperatorName?: string | null;
  trailer1Id?: number | null;
  trailer1EconomicNumber?: string | null;
  trailer2Id?: number | null;
  trailer2EconomicNumber?: string | null;
  dollyId?: number | null;
  dollyEconomicNumber?: string | null;
  operatingBaseId?: number | null;
  operatingBaseName?: string | null;
  projectId?: number | null;
  projectName?: string | null;
  isMultipleTripsAllowed: boolean;
  isSpecializedHazmat: boolean;
  isRefrigeratedCertified: boolean;
  status: string;
  comments?: string | null;
}

export interface FleetUnitOperationalStatusDto {
  id: number;
  companyId: number;
  statusCode: string;
  name: string;
  description: string;
  colorHex: string;
  requiresReason: boolean;
  allowsDispatch: boolean;
  isActive: boolean;
}

export interface CreateOrUpdateUnitStatusRequest {
  id?: number | null;
  statusCode: string;
  name: string;
  description: string;
  colorHex: string;
  requiresReason: boolean;
  allowsDispatch: boolean;
  isActive: boolean;
}

export interface FleetUnitStatusTransitionDto {
  id: number;
  companyId: number;
  unitId: number;
  unitEconomicNumber: string;
  previousStatus: string;
  newStatus: string;
  reason: string;
  location: string;
  notes: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface RecordUnitStatusTransitionRequest {
  unitId: number;
  unitEconomicNumber: string;
  newStatus: string;
  reason: string;
  location?: string | null;
  notes?: string | null;
}

export interface FleetUnitGroupDto {
  id: number;
  companyId: number;
  groupCode: string;
  name: string;
  description: string;
  operatingBase: string;
  dedicatedClient: string;
  totalUnits: number;
  isActive: boolean;
}

export interface CreateOrUpdateUnitGroupRequest {
  id?: number | null;
  groupCode: string;
  name: string;
  description: string;
  operatingBase: string;
  dedicatedClient: string;
  totalUnits: number;
  isActive: boolean;
}

export interface FleetUnitCategoryDto {
  id: number;
  companyId: number;
  categoryCode: string;
  name: string;
  description: string;
  axleConfiguration: string;
  maxGrossWeightTon: number;
  appliesToFleet: boolean;
  isActive: boolean;
}

export interface CreateOrUpdateUnitCategoryRequest {
  id?: number | null;
  categoryCode: string;
  name: string;
  description: string;
  axleConfiguration: string;
  maxGrossWeightTon: number;
  appliesToFleet: boolean;
  isActive: boolean;
}

export interface FleetForeignUnitTransferDto {
  id: number;
  companyId: number;
  unitEconomicNumber: string;
  vin: string;
  usDotNumber: string;
  mcNumber: string;
  foreignPlateState: string;
  foreignPlateNumber: string;
  sctCrossBorderPermit: string;
  carrierOwner: string;
  crossBorderStatus: string;
  permitExpirationDateUtc?: string | null;
  notes: string;
}

export interface CreateOrUpdateForeignUnitRequest {
  id?: number | null;
  unitEconomicNumber: string;
  vin: string;
  usDotNumber: string;
  mcNumber: string;
  foreignPlateState: string;
  foreignPlateNumber: string;
  sctCrossBorderPermit: string;
  carrierOwner: string;
  crossBorderStatus: string;
  permitExpirationDateUtc?: string | null;
  notes?: string | null;
}

export interface FleetTeamShiftLogDto {
  id: number;
  companyId: number;
  teamId: number;
  tripId?: number | null;
  activeOperatorId: number;
  activeOperatorName: string;
  shiftStartUtc: string;
  shiftEndUtc?: string | null;
  drivingHours: number;
  odometerStart: number;
  odometerEnd: number;
  startLocation: string;
  endLocation: string;
  notes: string;
}

export interface RegisterShiftLogRequest {
  teamId: number;
  tripId?: number | null;
  activeOperatorId: number;
  activeOperatorName: string;
  shiftStartUtc: string;
  shiftEndUtc?: string | null;
  drivingHours: number;
  odometerStart: number;
  odometerEnd: number;
  startLocation?: string | null;
  endLocation?: string | null;
  notes?: string | null;
}

export interface ModifyAssignedUnitOrOperatorRequest {
  tripId?: number | null;
  orderId?: number | null;
  teamId?: number | null;
  newUnitId?: number | null;
  newUnitEconomicNumber?: string | null;
  newPrimaryOperatorId?: number | null;
  newPrimaryOperatorName?: string | null;
  newSecondaryOperatorId?: number | null;
  newSecondaryOperatorName?: string | null;
  newTrailer1Id?: number | null;
  newTrailer1EconomicNumber?: string | null;
  newTrailer2Id?: number | null;
  newTrailer2EconomicNumber?: string | null;
  reason: string;
  notes?: string | null;
}

export interface FleetTeamSummaryDto {
  totalTeams: number;
  activeTeams: number;
  inRouteTeams: number;
  totalForeignUnits: number;
  activeOperationalStatuses: number;
  registeredUnitGroups: number;
  registeredCategories: number;
}

export interface SavingsPeriodDto {
  id: number;
  companyId: number;
  periodCode: string;
  description: string;
  startDate: string;
  endDate: string;
  settlementDate: string;
  maxMonthlySavingsAmount: number;
  annualInterestRate: number;
  status: string;
}

export interface CreateOrUpdateSavingsPeriodRequest {
  id?: number | null;
  periodCode: string;
  description: string;
  startDate: string;
  endDate: string;
  settlementDate: string;
  maxMonthlySavingsAmount: number;
  annualInterestRate: number;
  status: string;
}
