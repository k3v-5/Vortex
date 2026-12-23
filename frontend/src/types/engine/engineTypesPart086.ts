// Vortex ERP - Modular Engine Types Part 86
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ShippingOrderKpiSummaryDto {
  totalOrders: number;
  pendingAssignmentOrders: number;
  assignedInTransitOrders: number;
  ediIntegratedOrders: number;
  usaCommercialInvoiceOrders: number;
  certifiedDigitalSealsCount: number;
  totalFreightRevenueMxn: number;
  totalFreightRevenueUsd: number;
  companyId: number;
}

export interface OperationalRouteDto {
  id: number;
  routeCode: string;
  name: string;
  description: string;
  originLocationId: number;
  originLocationName: string;
  destinationLocationId: number;
  destinationLocationName: string;
  distanceKm: number;
  estimatedTransitHours: number;
  standardTollCost: number;
  fullTollCost: number;
  routeType: string;
  sctAuthorizedRouteCode: string;
  isSecurityCorridor: boolean;
  hasDangerousMaterialsRestriction: boolean;
  status: string;
  approvedBy?: string;
  approvedAtUtc?: string;
  digitalSealSha256?: string;
  companyId: number;
  createdAtUtc: string;
  subSegmentsCount: number;
  checkpointsCount: number;
  geofencesCount: number;
}

export interface CreateOperationalRouteRequest {
  routeCode: string;
  name: string;
  description: string;
  originLocationId: number;
  originLocationName: string;
  destinationLocationId: number;
  destinationLocationName: string;
  distanceKm: number;
  estimatedTransitHours: number;
  standardTollCost: number;
  fullTollCost: number;
  routeType: string;
  sctAuthorizedRouteCode: string;
  isSecurityCorridor: boolean;
  hasDangerousMaterialsRestriction: boolean;
}

export interface UpdateOperationalRouteRequest {
  name: string;
  description: string;
  distanceKm: number;
  estimatedTransitHours: number;
  standardTollCost: number;
  fullTollCost: number;
  routeType: string;
  sctAuthorizedRouteCode: string;
  isSecurityCorridor: boolean;
  hasDangerousMaterialsRestriction: boolean;
  status: string;
}

export interface RouteSubSegmentDto {
  id: number;
  routeId: number;
  sequenceOrder: number;
  segmentCode: string;
  originPointName: string;
  destinationPointName: string;
  distanceKm: number;
  estimatedDurationMinutes: number;
  roadType: string;
  hasTollPlaza: boolean;
  tollCost: number;
  highwayName: string;
  concessionaireName: string;
  maxAllowedSpeedKmH: number;
}

export interface CreateRouteSubSegmentRequest {
  routeId: number;
  sequenceOrder: number;
  segmentCode: string;
  originPointName: string;
  destinationPointName: string;
  distanceKm: number;
  estimatedDurationMinutes: number;
  roadType: string;
  hasTollPlaza: boolean;
  tollCost: number;
  highwayName: string;
  concessionaireName: string;
  maxAllowedSpeedKmH: number;
}

export interface RouteCheckpointDto {
  id: number;
  routeId: number;
  checkpointCode: string;
  name: string;
  checkpointType: string;
  latitude: number;
  longitude: number;
  sequenceOrder: number;
  isMandatoryStop: boolean;
  maxAllowedStayMinutes: number;
  hasArmedSecurityGuard: boolean;
  hasCctvSurveillance: boolean;
  hasFuelStation: boolean;
  hasSafeParking: boolean;
  tagIaveIdentifier: string;
}

export interface CreateRouteCheckpointRequest {
  routeId: number;
  checkpointCode: string;
  name: string;
  checkpointType: string;
  latitude: number;
  longitude: number;
  sequenceOrder: number;
  isMandatoryStop: boolean;
  maxAllowedStayMinutes: number;
  hasArmedSecurityGuard: boolean;
  hasCctvSurveillance: boolean;
  hasFuelStation: boolean;
  hasSafeParking: boolean;
  tagIaveIdentifier: string;
}

export interface RouteGeofenceDto {
  id: number;
  routeId: number;
  geofenceCode: string;
  name: string;
  geofenceType: string;
  centerLatitude: number;
  centerLongitude: number;
  radiusMeters: number;
  polygonCoordinatesGeoJson: string;
  maxAllowedDeviationMeters: number;
  actionOnDeviation: string;
  isActive: boolean;
}

export interface CreateRouteGeofenceRequest {
  routeId: number;
  geofenceCode: string;
  name: string;
  geofenceType: string;
  centerLatitude: number;
  centerLongitude: number;
  radiusMeters: number;
  polygonCoordinatesGeoJson: string;
  maxAllowedDeviationMeters: number;
  actionOnDeviation: string;
}

export interface RouteTransitTimeMatrixDto {
  id: number;
  routeId: number;
  vehicleConfigurationType: string;
  cargoType: string;
  minTransitHours: number;
  maxTransitHours: number;
  maxSpeedHighwayKmH: number;
  maxSpeedUrbanKmH: number;
  maxContinuousDrivingHours: number;
  mandatoryRestMinutes: number;
  nightDrivingAllowed: boolean;
  restrictedHoursStart: string;
  restrictedHoursEnd: string;
  isActive: boolean;
}

export interface CreateRouteTransitTimeMatrixRequest {
  routeId: number;
  vehicleConfigurationType: string;
  cargoType: string;
  minTransitHours: number;
  maxTransitHours: number;
  maxSpeedHighwayKmH: number;
  maxSpeedUrbanKmH: number;
  maxContinuousDrivingHours: number;
  mandatoryRestMinutes: number;
  nightDrivingAllowed: boolean;
  restrictedHoursStart: string;
  restrictedHoursEnd: string;
}

export interface RouteSafetyRestrictionDto {
  id: number;
  routeId: number;
  restrictionCode: string;
  restrictionType: string;
  severityLevel: string;
  description: string;
  requiresSecurityEscort: boolean;
  requiresArmedConvoy: boolean;
  validFromUtc?: string;
  validToUtc?: string;
  isActive: boolean;
}

export interface CreateRouteSafetyRestrictionRequest {
  routeId: number;
  restrictionCode: string;
  restrictionType: string;
  severityLevel: string;
  description: string;
  requiresSecurityEscort: boolean;
  requiresArmedConvoy: boolean;
  validFromUtc?: string;
  validToUtc?: string;
}

export interface VerifyRouteComplianceRequest {
  routeId: number;
  currentLatitude: number;
  currentLongitude: number;
  deviationMeters: number;
  currentSpeedKmH: number;
  vehicleConfigurationType: string;
  currentTime: string;
  hasArmedEscort: boolean;
}
