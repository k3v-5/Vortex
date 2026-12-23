import {
  CreateTripTrackingMasterRequest,
  ReportTrackingIncidentRequest,
  ResolveTrackingIncidentRequest,
  IngestGpsPingRequest,
  CloseTripTrackingRequest,
} from '../../types/modular-engine';

export const createInitialTrackingForm = (companyId: number): CreateTripTrackingMasterRequest => ({
  companyId,
  assignmentOrderId: 0,
  assignmentOrderFolio: '',
  employeeId: 0,
  employeeNumber: '',
  employeeFullName: '',
  vehiclePlate: '',
  vehicleEconomicNumber: '',
  trailerPlate: '',
  trailerEconomicNumber: '',
  originCity: '',
  destinationCity: '',
  totalDistanceKm: 0,
  plannedDepartureUtc: new Date().toISOString(),
  plannedEtaUtc: new Date(Date.now() + 16 * 3600 * 1000).toISOString(),
  firstControllerName: '',
  observations: '',
  checkpoints: [],
});

export const createInitialIncidentForm = (masterTrackingId: number = 0): ReportTrackingIncidentRequest => ({
  masterTrackingId,
  incidentType: 'RetrasoCargaDescarga',
  severity: 'Media',
  description: '',
  reportedByUsername: '',
  latitude: 20.588,
  longitude: -100.389,
  locationName: '',
});

export const createInitialResolveForm = (incidentId: number = 0): ResolveTrackingIncidentRequest => ({
  incidentId,
  resolutionNotes: '',
  resolvedByUsername: '',
});

export const createInitialPingForm = (
  masterTrackingId: number = 0,
  speedKph: number = 80
): IngestGpsPingRequest => ({
  masterTrackingId,
  latitude: 20.588,
  longitude: -100.389,
  speedKph,
  headingDegrees: 345,
  odometerKm: 0,
  fuelLevelPercentage: 0,
  batteryVoltage: 0,
  inGeofence: true,
  geofenceName: '',
  panicButtonPressed: false,
  doorSensorOpen: false,
  jammerSignalDetected: false,
  addressReverseGeocoded: '',
  recordedAtUtc: new Date().toISOString(),
});

export const createInitialCloseForm = (masterTrackingId: number = 0): CloseTripTrackingRequest => ({
  masterTrackingId,
  actualArrivalUtc: new Date().toISOString(),
  firstControllerSignature: '',
  secondSupervisorSignature: '',
  closureNotes: '',
});
