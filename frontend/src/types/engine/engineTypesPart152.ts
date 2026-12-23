// Vortex ERP - Modular Engine Types Part 152
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TripMasterLogDto {
  id: number;
  companyId: number;
  folio: string;
  series: string;
  assignmentOrderId: number;
  unitId: number;
  unitEconomicNumber: string;
  trailer1Id?: number | null;
  trailer1Number?: string | null;
  dollyId?: number | null;
  trailer2Id?: number | null;
  trailer2Number?: string | null;
  primaryOperatorId: number;
  primaryOperatorName: string;
  teamOperatorId?: number | null;
  teamOperatorName?: string | null;
  isTeamCrew: boolean;
  tripType: string;
  movementType: string;
  corridor: string;
  originTerminal: string;
  destinationTerminal: string;
  scheduledDepartureUtc: string;
  scheduledArrivalUtc: string;
  estimatedTotalKm: number;
  estimatedFuelLiters: number;
  operatorAdvanceAmount: number;
  status: string;
  notes: string;
  createdAtUtc: string;
}

export interface CreateTripMasterLogRequest {
  folio: string;
  series: string;
  assignmentOrderId: number;
  unitId: number;
  unitEconomicNumber: string;
  trailer1Id?: number | null;
  trailer1Number?: string | null;
  dollyId?: number | null;
  trailer2Id?: number | null;
  trailer2Number?: string | null;
  primaryOperatorId: number;
  primaryOperatorName: string;
  teamOperatorId?: number | null;
  teamOperatorName?: string | null;
  isTeamCrew: boolean;
  tripType: string;
  movementType: string;
  corridor: string;
  originTerminal: string;
  destinationTerminal: string;
  scheduledDepartureUtc: string;
  scheduledArrivalUtc: string;
  estimatedTotalKm: number;
  estimatedFuelLiters: number;
  operatorAdvanceAmount: number;
  notes: string;
}

export interface UpdateTripMasterLogStatusRequest {
  status: string;
  notes: string;
}

export interface TripLogisticsTrackingRecordDto {
  id: number;
  companyId: number;
  tripMasterLogId: number;
  assignmentOrderId: number;
  folioBitacora: string;
  unitId: number;
  currentLocation: string;
  odometerKm: number;
  status: string;
  subStatus: string;
  eventTimestampUtc: string;
  delayMinutes: number;
  delayCauseId?: number | null;
  delayCauseDescription: string;
  isCriticalTracking: boolean;
  nextReviewUtc?: string | null;
  hasRestPeriod: boolean;
  restStartUtc?: string | null;
  restEndUtc?: string | null;
  observations: string;
}

export interface CreateTripTrackingRecordRequest {
  tripMasterLogId: number;
  assignmentOrderId: number;
  folioBitacora: string;
  unitId: number;
  currentLocation: string;
  odometerKm: number;
  status: string;
  subStatus: string;
  eventTimestampUtc: string;
  delayMinutes: number;
  delayCauseId?: number | null;
  delayCauseDescription: string;
  isCriticalTracking: boolean;
  nextReviewUtc?: string | null;
  hasRestPeriod: boolean;
  restStartUtc?: string | null;
  restEndUtc?: string | null;
  observations: string;
}

export interface CargoLashingAssignmentDto {
  id: number;
  companyId: number;
  tripMasterLogId: number;
  assignmentOrderId: number;
  workerId: number;
  workerName: string;
  lashingDateUtc: string;
  shiftType: string;
  daytimeHours: number;
  nighttimeHours: number;
  mealAllowanceIncluded: boolean;
  isForeignLashing: boolean;
  isHoliday: boolean;
  laborCost: number;
  status: string;
  notes: string;
}

export interface CreateCargoLashingAssignmentRequest {
  tripMasterLogId: number;
  assignmentOrderId: number;
  workerId: number;
  workerName: string;
  lashingDateUtc: string;
  shiftType: string;
  daytimeHours: number;
  nighttimeHours: number;
  mealAllowanceIncluded: boolean;
  isForeignLashing: boolean;
  isHoliday: boolean;
  laborCost: number;
  notes: string;
}

export interface TripEmptyLegRecordDto {
  id: number;
  companyId: number;
  tripMasterLogId: number;
  assignmentOrderId: number;
  reasonConcept: string;
  originCity: string;
  destinationCity: string;
  authorizedKm: number;
  actualKm: number;
  authorizedFuelLiters: number;
  authorizerUser: string;
  isAuthorized: boolean;
  authorizedAtUtc?: string | null;
  justificationNotes: string;
  status: string;
}

export interface CreateTripEmptyLegRequest {
  tripMasterLogId: number;
  assignmentOrderId: number;
  reasonConcept: string;
  originCity: string;
  destinationCity: string;
  authorizedKm: number;
  actualKm: number;
  authorizedFuelLiters: number;
  justificationNotes: string;
}

export interface AuthorizeTripEmptyLegRequest {
  authorizerUser: string;
  isAuthorized: boolean;
  justificationNotes: string;
}

export interface TripLogCancellationRecordDto {
  id: number;
  companyId: number;
  tripMasterLogId: number;
  assignmentOrderId: number;
  cancellationReason: string;
  detailedComments: string;
  cancellationDateUtc: string;
  penaltyAmount: number;
  isCustomerPenalized: boolean;
  status: string;
  dictamenNotes: string;
  dictaminedByUser: string;
}

export interface CreateTripCancellationRequest {
  tripMasterLogId: number;
  assignmentOrderId: number;
  cancellationReason: string;
  detailedComments: string;
  cancellationDateUtc: string;
  penaltyAmount: number;
  isCustomerPenalized: boolean;
}

export interface DictamineTripCancellationRequest {
  status: string;
  dictamenNotes: string;
  dictaminedByUser: string;
}

export interface TripFuelConciliationRecordDto {
  id: number;
  companyId: number;
  tripMasterLogId: number;
  assignmentOrderId: number;
  fuelVoucherFolio: string;
  gasStationName: string;
  fuelDateUtc: string;
  liters: number;
  pricePerLiter: number;
  totalAmount: number;
  odometerAtRefuel: number;
  isConciliated: boolean;
  conciliatedAtUtc?: string | null;
  conciliatedBy: string;
  status: string;
  notes: string;
}

export interface CreateTripFuelConciliationRequest {
  tripMasterLogId: number;
  assignmentOrderId: number;
  fuelVoucherFolio: string;
  gasStationName: string;
  fuelDateUtc: string;
  liters: number;
  pricePerLiter: number;
  totalAmount: number;
  odometerAtRefuel: number;
  notes: string;
}
