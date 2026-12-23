// Vortex ERP - Modular Engine Types Part 169
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateTaxFuelIepsCostParameterRequest {
  companyId: number;
  fuelTypeId: number;
  fuelTypeDescription: string;
  decreeDateUtc: string;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  incentiveAmountPerLiter: number;
  quotaAmountPerLiter: number;
  legalDecreeReference: string;
  observations: string;
}

export interface TrafficControlKpiDto {
  activeTripsInTransit: number;
  delayedTripsCount: number;
  activeCriticalAlerts: number;
  scheduledReShipments: number;
  pendingPodAudits: number;
  onTimeArrivalRatePercent: number;
  fleetEquipmentPlacementsActive: number;
  totalMonitoredUnits: number;
}

export interface TripTrackingLogEntryDto {
  id: number;
  companyId: number;
  tripFolio: string;
  assignmentOrderId: number;
  unitCode: string;
  operatorName: string;
  checkpointName: string;
  eventType: string;
  eventTimestampUtc: string;
  latitude?: number;
  longitude?: number;
  odometerKm: number;
  speedKmh: number;
  fuelLevelPercent: number;
  comments: string;
  severityLevel: string;
  reportedBySource: string;
  createdAtUtc: string;
}

export interface RecordTripTrackingLogRequest {
  companyId: number;
  tripFolio: string;
  assignmentOrderId: number;
  unitCode: string;
  operatorName: string;
  checkpointName: string;
  eventType: string;
  latitude?: number;
  longitude?: number;
  odometerKm: number;
  speedKmh: number;
  fuelLevelPercent: number;
  comments: string;
  severityLevel: string;
  reportedBySource: string;
}

export interface MasterTrafficMonitoringItemDto {
  id: number;
  companyId: number;
  tripFolio: string;
  assignmentOrderId: number;
  customerName: string;
  originCity: string;
  destinationCity: string;
  unitCode: string;
  trailerCode: string;
  operatorName: string;
  operatorPhone: string;
  currentStatus: string;
  departureTimeUtc: string;
  etaUtc: string;
  actualArrivalTimeUtc?: string;
  delayMinutes: number;
  lastReportUtc: string;
  lastReportLocation: string;
  progressPercent: number;
  isLoaded: boolean;
  isLate: boolean;
  isPanicTriggered: boolean;
}

export interface UpdateTrafficMonitoringStatusRequest {
  id: number;
  companyId: number;
  currentStatus: string;
  delayMinutes: number;
  lastReportLocation: string;
  progressPercent: number;
  isPanicTriggered: boolean;
}

export interface TripReShipmentConfigurationDto {
  id: number;
  companyId: number;
  folio: string;
  originalAssignmentOrderId: number;
  originalTripFolio: string;
  newAssignmentOrderId?: number;
  newTripFolio?: string;
  originUnitCode: string;
  targetUnitCode: string;
  transferTerminal: string;
  transferReason: string;
  authorizedBy: string;
  scheduledTransferUtc: string;
  completedTransferUtc?: string;
  transferredPalletsCount: number;
  transferredWeightTons: number;
  status: string;
  isActive: boolean;
}

export interface CreateTripReShipmentRequest {
  companyId: number;
  folio: string;
  originalAssignmentOrderId: number;
  originalTripFolio: string;
  newAssignmentOrderId?: number;
  newTripFolio?: string;
  originUnitCode: string;
  targetUnitCode: string;
  transferTerminal: string;
  transferReason: string;
  authorizedBy: string;
  scheduledTransferUtc: string;
  transferredPalletsCount: number;
  transferredWeightTons: number;
}

export interface CompleteTripReShipmentRequest {
  id: number;
  companyId: number;
  newAssignmentOrderId?: number;
  newTripFolio?: string;
  completedByNotes: string;
}

export interface TripOperationalAlertDto {
  id: number;
  companyId: number;
  alertCode: string;
  tripFolio: string;
  unitCode: string;
  alertCategory: string;
  alertSeverity: string;
  description: string;
  location: string;
  triggeredAtUtc: string;
  acknowledgedAtUtc?: string;
  acknowledgedBy?: string;
  resolvedAtUtc?: string;
  resolvedBy?: string;
  resolutionNotes?: string;
  isResolved: boolean;
}

export interface TriggerTripAlertRequest {
  companyId: number;
  alertCode: string;
  tripFolio: string;
  unitCode: string;
  alertCategory: string;
  alertSeverity: string;
  description: string;
  location: string;
}

export interface AcknowledgeTrafficAlertRequest {
  id: number;
  companyId: number;
  acknowledgedBy: string;
}

export interface ResolveTrafficAlertRequest {
  id: number;
  companyId: number;
  resolvedBy: string;
  resolutionNotes: string;
}

export interface FleetEquipmentPlacementDto {
  id: number;
  companyId: number;
  placementFolio: string;
  customerId: number;
  customerName: string;
  originLocationId?: number;
  originLocationName: string;
  destinationLocationName: string;
  unitCode: string;
  trailerCode: string;
  placementDateUtc: string;
  targetLoadingDateUtc: string;
  status: string;
  tariffAmount: number;
  currency: string;
  observations: string;
}

export interface CreateFleetEquipmentPlacementRequest {
  companyId: number;
  placementFolio: string;
  customerId: number;
  customerName: string;
  originLocationId?: number;
  originLocationName: string;
  destinationLocationName: string;
  unitCode: string;
  trailerCode: string;
  placementDateUtc: string;
  targetLoadingDateUtc: string;
  tariffAmount: number;
  currency: string;
  observations: string;
}

export interface UpdateEquipmentPlacementStatusRequest {
  id: number;
  companyId: number;
  status: string;
  unitCode?: string;
  trailerCode?: string;
  observations: string;
}
