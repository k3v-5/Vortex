// Vortex ERP - Modular Engine Types Part 76
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { PodAuditStatus } from './engineCoreTypes';
import type { CheckpointStatus, TrackingIncidentSeverity, TrackingIncidentType, TripTrackingStatus } from './engineTypesPart075';
import type { PodDeliveryDiscrepancyDto, PodDocumentFileDto } from './engineTypesPart077';

export interface TripTrackingRouteCheckpointDto {
  id: number;
  companyId: number;
  tripTrackingControlMasterId: number;
  sequenceOrder: number;
  name: string;
  city: string;
  state: string;
  distanceKmFromOrigin: number;
  latitude: number;
  longitude: number;
  plannedArrivalUtc: string;
  actualArrivalUtc?: string;
  plannedDepartureUtc: string;
  actualDepartureUtc?: string;
  dwellTimeMinutes: number;
  status: CheckpointStatus;
  notes: string;
}

export interface TripTrackingIncidentLogDto {
  id: number;
  companyId: number;
  tripTrackingControlMasterId: number;
  incidentType: TrackingIncidentType;
  severity: TrackingIncidentSeverity;
  description: string;
  reportedByUsername: string;
  reportedAtUtc: string;
  latitude: number;
  longitude: number;
  locationName: string;
  isResolved: boolean;
  resolutionNotes: string;
  resolvedAtUtc?: string;
  resolvedByUsername: string;
}

export interface TripTrackingGpsPositionDto {
  id: number;
  companyId: number;
  tripTrackingControlMasterId: number;
  latitude: number;
  longitude: number;
  speedKph: number;
  headingDegrees: number;
  odometerKm: number;
  fuelLevelPercentage: number;
  batteryVoltage: number;
  inGeofence: boolean;
  geofenceName: string;
  panicButtonPressed: boolean;
  doorSensorOpen: boolean;
  jammerSignalDetected: boolean;
  addressReverseGeocoded: string;
  recordedAtUtc: string;
}

export interface TripTrackingControlMasterDto {
  id: number;
  companyId: number;
  folio: string;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  vehiclePlate: string;
  vehicleEconomicNumber: string;
  trailerPlate: string;
  trailerEconomicNumber: string;
  originCity: string;
  destinationCity: string;
  totalDistanceKm: number;
  coveredDistanceKm: number;
  remainingDistanceKm: number;
  plannedDepartureUtc: string;
  actualDepartureUtc?: string;
  plannedEtaUtc: string;
  actualArrivalUtc?: string;
  delayMinutes: number;
  status: TripTrackingStatus;
  lastLatitude: number;
  lastLongitude: number;
  lastSpeedKph: number;
  lastFuelLevelPercentage: number;
  lastLocationDescription: string;
  lastPingUtc?: string;
  currentCheckpointName: string;
  securityRiskLevel: number;
  panicAlertActive: boolean;
  routeDeviationDetected: boolean;
  firstControllerName: string;
  secondSupervisorName: string;
  digitalSealSha256: string;
  observations: string;
  createdAtUtc: string;
  checkpoints: TripTrackingRouteCheckpointDto[];
  incidents: TripTrackingIncidentLogDto[];
  recentPings: TripTrackingGpsPositionDto[];
}

export interface CreateTripTrackingCheckpointItem {
  sequenceOrder: number;
  name: string;
  city: string;
  state: string;
  distanceKmFromOrigin: number;
  latitude: number;
  longitude: number;
  plannedArrivalUtc: string;
  plannedDepartureUtc: string;
}

export interface CreateTripTrackingMasterRequest {
  companyId: number;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  vehiclePlate: string;
  vehicleEconomicNumber: string;
  trailerPlate: string;
  trailerEconomicNumber: string;
  originCity: string;
  destinationCity: string;
  totalDistanceKm: number;
  plannedDepartureUtc: string;
  plannedEtaUtc: string;
  firstControllerName: string;
  observations: string;
  checkpoints?: CreateTripTrackingCheckpointItem[];
}

export interface RecordCheckpointArrivalRequest {
  checkpointId: number;
  actualArrivalUtc: string;
  actualDepartureUtc?: string;
  notes: string;
}

export interface ReportTrackingIncidentRequest {
  masterTrackingId: number;
  incidentType: TrackingIncidentType;
  severity: TrackingIncidentSeverity;
  description: string;
  reportedByUsername: string;
  latitude: number;
  longitude: number;
  locationName: string;
}

export interface ResolveTrackingIncidentRequest {
  incidentId: number;
  resolutionNotes: string;
  resolvedByUsername: string;
}

export interface IngestGpsPingRequest {
  masterTrackingId: number;
  latitude: number;
  longitude: number;
  speedKph: number;
  headingDegrees: number;
  odometerKm: number;
  fuelLevelPercentage: number;
  batteryVoltage: number;
  inGeofence: boolean;
  geofenceName: string;
  panicButtonPressed: boolean;
  doorSensorOpen: boolean;
  jammerSignalDetected: boolean;
  addressReverseGeocoded: string;
  recordedAtUtc?: string;
}

export interface CloseTripTrackingRequest {
  masterTrackingId: number;
  actualArrivalUtc: string;
  firstControllerSignature: string;
  secondSupervisorSignature?: string;
  closureNotes: string;
}

export interface TripTrackingDashboardSummaryDto {
  totalActiveTrips: number;
  inTransitTrips: number;
  delayedTrips: number;
  highRiskOrPanicTrips: number;
  routeDeviationTrips: number;
  completedTodayTrips: number;
  averageFleetSpeedKph: number;
  onTimeDeliveryPercentage: number;
}

export interface PodTripMasterDto {
  id: number;
  companyId: number;
  folio: string;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  tripTrackingFolio: string;
  customerId: number;
  customerCode: string;
  customerName: string;
  deliveryDestinationCity: string;
  deliveryAddress: string;
  plannedDeliveryUtc: string;
  actualDeliveryUtc?: string;
  status: PodAuditStatus;
  hasDiscrepancy: boolean;
  isLiberatedForBilling: boolean;
  liberatedForBillingAtUtc?: string;
  liberatedByUsername?: string;
  dualSupervisorApprover?: string;
  dualApprovedAtUtc?: string;
  rejectionReason?: string;
  digitalSealSha256?: string;
  notes?: string;
  createdAtUtc: string;
  files: PodDocumentFileDto[];
  discrepancies: PodDeliveryDiscrepancyDto[];
}
