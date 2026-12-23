// Vortex ERP - Modular Engine Types Part 68
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { RouteBillingType, RouteCategory, RouteExecutionStatus } from './engineCoreTypes';

export interface UpdateMasterRouteCommand {
  id: number;
  routeName: string;
  originLocationId: number;
  originLocationName: string;
  destinationLocationId: number;
  destinationLocationName: string;
  totalDistanceKm: number;
  estimatedDurationMinutes: number;
  tollBoothsCount: number;
  estimatedTollCostSingle: number;
  estimatedTollCostFull: number;
  routeType: RouteCategory;
  isCriticalRoute: boolean;
  isActive: boolean;
  comments?: string;
}

export interface ApproveRouteCommand {
  routeId: number;
  approvedByUser: string;
  comments?: string;
}

export interface RouteLegDto {
  id: number;
  companyId: number;
  legCode: string;
  legName: string;
  originLocationId: number;
  originLocationName: string;
  destinationLocationId: number;
  destinationLocationName: string;
  distanceKm: number;
  standardTimeMinutes: number;
  fullTimeMinutes: number;
  singleFuelEfficiencyKmpl: number;
  fullFuelEfficiencyKmpl: number;
  isCriticalLeg: boolean;
  isAuthorized: boolean;
  roadType: string;
  maxSpeedLimitKmH: number;
  comments: string;
}

export interface CreateRouteLegCommand {
  legCode: string;
  legName: string;
  originLocationId: number;
  originLocationName: string;
  destinationLocationId: number;
  destinationLocationName: string;
  distanceKm: number;
  standardTimeMinutes: number;
  fullTimeMinutes: number;
  singleFuelEfficiencyKmpl: number;
  fullFuelEfficiencyKmpl: number;
  isCriticalLeg: boolean;
  roadType: string;
  maxSpeedLimitKmH: number;
  comments?: string;
}

export interface UpdateRouteLegCommand {
  id: number;
  legName: string;
  originLocationId: number;
  originLocationName: string;
  destinationLocationId: number;
  destinationLocationName: string;
  distanceKm: number;
  standardTimeMinutes: number;
  fullTimeMinutes: number;
  singleFuelEfficiencyKmpl: number;
  fullFuelEfficiencyKmpl: number;
  isCriticalLeg: boolean;
  isAuthorized: boolean;
  roadType: string;
  maxSpeedLimitKmH: number;
  comments?: string;
}

export interface RouteLegSequenceItem {
  routeLegId: number;
  sequenceOrder: number;
  cumulativeDistanceKm: number;
  estimatedLegDurationMinutes: number;
  isMandatoryLeg: boolean;
}

export interface RouteLegSequenceDto {
  id: number;
  companyId: number;
  masterRouteId: number;
  routeLegId: number;
  legCode: string;
  legName: string;
  sequenceOrder: number;
  cumulativeDistanceKm: number;
  estimatedLegDurationMinutes: number;
  isMandatoryLeg: boolean;
}

export interface ConfigureRouteLegsSequenceCommand {
  masterRouteId: number;
  legs: RouteLegSequenceItem[];
}

export interface ClientCommercialRouteDto {
  id: number;
  companyId: number;
  masterRouteId: number;
  routeCode: string;
  routeName: string;
  customerId: number;
  customerName: string;
  agreementFolio: string;
  billingType: RouteBillingType;
  ratePerKm: number;
  ratePerTrip: number;
  ratePerPassenger: number;
  additionalChargeAmount: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  isActive: boolean;
  comments: string;
}

export interface CreateClientCommercialRouteCommand {
  masterRouteId: number;
  customerId: number;
  customerName: string;
  agreementFolio: string;
  billingType: RouteBillingType;
  ratePerKm: number;
  ratePerTrip: number;
  ratePerPassenger: number;
  additionalChargeAmount: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  comments?: string;
}

export interface UpdateClientCommercialRouteCommand {
  id: number;
  billingType: RouteBillingType;
  ratePerKm: number;
  ratePerTrip: number;
  ratePerPassenger: number;
  additionalChargeAmount: number;
  effectiveStartDateUtc: string;
  effectiveEndDateUtc: string;
  isActive: boolean;
  comments?: string;
}

export interface RouteOperationalParameterDto {
  id: number;
  companyId: number;
  masterRouteId: number;
  parameterType: string;
  vehicleAssetType: string;
  isHazardousMaterialAllowed: boolean;
  maxAllowedStops: number;
  gpsGeofenceRadiusMeters: number;
  allowNightDriving: boolean;
  mandatoryCheckpointsCount: number;
}

export interface SaveRouteOperationalParametersCommand {
  masterRouteId: number;
  parameterType: string;
  vehicleAssetType: string;
  isHazardousMaterialAllowed: boolean;
  maxAllowedStops: number;
  gpsGeofenceRadiusMeters: number;
  allowNightDriving: boolean;
  mandatoryCheckpointsCount: number;
}

export interface RouteLegExecutionLogDto {
  id: number;
  companyId: number;
  tripAssignmentId: number;
  tripFolio: string;
  routeLegId: number;
  legName: string;
  actualStartTimeUtc: string;
  actualEndTimeUtc?: string;
  recordedDistanceKm: number;
  fuelConsumedLiters: number;
  calculatedEfficiencyKmpl: number;
  driverId: number;
  driverName: string;
  vehicleEconomicNumber: string;
  executionStatus: RouteExecutionStatus;
  deviationReason: string;
  logSignatureSha256: string;
}

export interface RecordRouteLegExecutionCommand {
  tripAssignmentId: number;
  tripFolio: string;
  routeLegId: number;
  actualStartTimeUtc: string;
  actualEndTimeUtc?: string;
  recordedDistanceKm: number;
  fuelConsumedLiters: number;
  driverId: number;
  driverName: string;
  vehicleEconomicNumber: string;
  executionStatus: RouteExecutionStatus;
  deviationReason?: string;
}

export interface RoutePlanningKpisDto {
  totalRoutes: number;
  totalLegs: number;
  activeClientAgreements: number;
  criticalRoutesCount: number;
  executedLegsMonth: number;
  averageEfficiencyKmpl: number;
}

export interface YardFacilityDto {
  id: number;
  companyId: number;
  yardCode: string;
  yardName: string;
  baseLocationId: number;
  baseLocationName: string;
  latitude: number;
  longitude: number;
  totalSlotCapacity: number;
  totalDockBays: number;
  isCrossDockFacility: boolean;
  isActive: boolean;
  address: string;
  securityContactPhone: string;
  comments: string;
  yardSignatureSha256: string;
}
