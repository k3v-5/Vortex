// Vortex ERP - Modular Engine Types Part 7
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { VehicleEngineTelemetryItem } from './engineTypesPart006';

export interface VehiclePositionFixItem {
  id: number;
  companyId: number;
  unitId: number;
  unitEconomicNumber: string;
  deviceId: string;
  providerName: string;
  fixTimestampUtc: string;
  receivedTimestampUtc: string;
  latitude: number;
  longitude: number;
  speedKmH: number;
  headingDegrees: number;
  altitudeMeters: number;
  locationDescription: string;
  isIgnitionOn: boolean;
  isMoving: boolean;
  panicButtonPressed: boolean;
  engineCutOffActive: boolean;
  engineMetrics?: VehicleEngineTelemetryItem;
  activeAlertsCount: number;
}

export interface GeofenceItem {
  id: number;
  companyId: number;
  geofenceCode: string;
  name: string;
  geofenceType: string;
  centerLatitude: number;
  centerLongitude: number;
  radiusMeters: number;
  polygonCoordinatesJson?: string;
  category: string;
  speedLimitKmH?: number;
  alertOnEntry: boolean;
  alertOnExit: boolean;
  isActive: boolean;
}

export interface TelemetryAlertEventItem {
  id: number;
  companyId: number;
  unitId: number;
  unitEconomicNumber: string;
  vehiclePositionFixId?: number;
  geofenceId?: number;
  geofenceName?: string;
  alertType: string;
  severity: string;
  timestampUtc: string;
  latitude: number;
  longitude: number;
  speedKmH: number;
  message: string;
  isAcknowledged: boolean;
  acknowledgedBy?: string;
  acknowledgedAtUtc?: string;
}

export interface RecordPositionFixPayload {
  unitId: number;
  unitEconomicNumber: string;
  deviceId: string;
  providerName: string;
  latitude: number;
  longitude: number;
  speedKmH: number;
  headingDegrees: number;
  locationDescription: string;
  isIgnitionOn: boolean;
  panicButtonPressed: boolean;
  odometerKm?: number;
  fuelLevelPercent?: number;
  engineRpm?: number;
  coolantTemperatureCelsius?: number;
  batteryVoltage?: number;
}

export interface CreateGeofencePayload {
  geofenceCode: string;
  name: string;
  geofenceType: string;
  centerLatitude: number;
  centerLongitude: number;
  radiusMeters: number;
  category: string;
  speedLimitKmH?: number;
  alertOnEntry: boolean;
  alertOnExit: boolean;
}

export interface AcknowledgeAlertPayload {
  alertId: number;
  acknowledgedBy: string;
}

export interface FleetLiveSummary {
  totalUnitsTracked: number;
  unitsInMotion: number;
  unitsStopped: number;
  activePanicAlerts: number;
  activeSpeedAlerts: number;
  lowBatteryAlerts: number;
  units: VehiclePositionFixItem[];
}

export interface BorderCrossingSegmentItem {
  id: number;
  sequenceNumber: number;
  segmentName: string;
  status: string;
  startedAtUtc?: string;
  completedAtUtc?: string;
  distanceKm: number;
  notes: string;
}

export interface BorderCrossingTransferItem {
  id: number;
  companyId: number;
  folio: string;
  assignmentOrderId?: number;
  orderFolio: string;
  movementType: string;
  status: string;
  movementDateUtc: string;
  tractorEconomicNumber: string;
  trailerEconomicNumber: string;
  operatorName: string;
  isInHouseTractor: boolean;
  transferVendorName: string;
  originLocation: string;
  destinationLocation: string;
  borderPortName: string;
  customsBrokerName: string;
  entryNumberOrPedimento: string;
  distanceKm: number;
  crossingCost: number;
  currency: string;
  exchangeRate: number;
  crossingCostMxn: number;
  isDryRun: boolean;
  dryRunReason?: string;
  dryRunChargeAmount: number;
  confirmedAtUtc?: string;
  completedAtUtc?: string;
  notes: string;
  segments: BorderCrossingSegmentItem[];
}

export interface TripProfitabilityRecordItem {
  id: number;
  companyId: number;
  assignmentOrderId: number;
  orderFolio: string;
  customerName: string;
  routeName: string;
  completionDateUtc: string;
  totalDistanceKm: number;
  freightRevenueMxn: number;
  accessorialRevenueMxn: number;
  totalRevenueMxn: number;
  fuelCostMxn: number;
  tollsCostMxn: number;
  operatorWagesMxn: number;
  borderTransferCostMxn: number;
  otherDirectCostsMxn: number;
  totalDirectCostsMxn: number;
  grossProfitMxn: number;
  profitMarginPercent: number;
  revenuePerKm: number;
  costPerKm: number;
  marginPerKm: number;
  profitabilityEvaluation: string;
}

export interface CreateBorderCrossingPayload {
  assignmentOrderId?: number;
  orderFolio: string;
  movementType: string;
  originLocation: string;
  destinationLocation: string;
  borderPortName: string;
  customsBrokerName: string;
  entryNumberOrPedimento: string;
  crossingCost: number;
  currency: string;
  exchangeRate?: number;
  tractorEconomicNumber: string;
  trailerEconomicNumber: string;
  operatorName: string;
  isInHouseTractor: boolean;
  transferVendorName?: string;
}

export interface MarkDryRunPayload {
  transferId: number;
  reason: string;
}

export interface CalculateTripProfitabilityPayload {
  assignmentOrderId: number;
  orderFolio: string;
  customerName: string;
  routeName: string;
  totalDistanceKm: number;
  freightRevenueMxn: number;
  accessorialRevenueMxn: number;
  fuelCostMxn: number;
  tollsCostMxn: number;
  operatorWagesMxn: number;
  borderTransferCostMxn: number;
  otherDirectCostsMxn: number;
}

export interface ProfitabilityExecutiveSummary {
  totalTripsAnalyzed: number;
  totalRevenueMxn: number;
  totalDirectCostsMxn: number;
  totalGrossProfitMxn: number;
  averageMarginPercent: number;
  averageRevenuePerKm: number;
  averageCostPerKm: number;
  highlyProfitableTripsCount: number;
  lowMarginTripsCount: number;
  deficitTripsCount: number;
  recentTrips: TripProfitabilityRecordItem[];
}
