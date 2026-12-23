// Vortex ERP - Modular Engine Types Part 58
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { DispatchDocumentTypeEnum, YardDepartureTypeEnum } from './engineCoreTypes';
import type { FuelChargeDto } from './engineTypesPart059';

export interface CreateTripDispatchAuthorizationDto {
  companyId: number;
  freightOrderId: number;
  freightOrderFolio: string;
  assignmentOrderId: number;
  assignmentOrderFolio: string;
  driverEmployeeId: number;
  driverFullName: string;
  tractorUnitCode: string;
  trailer1Code: string;
  trailer2Code?: string;
  routeOrigin: string;
  routeDestination: string;
  scheduledDepartureTimeUtc: string;
  cartaPorteInvoiced: boolean;
  cartaPorteFiscalUuid?: string;
  securitySealNumber1?: string;
  securitySealNumber2?: string;
  notes?: string;
}

export interface AuthorizeTripDispatchDto {
  dispatchId: number;
  authorizerUser: string;
  approved: boolean;
  securitySealNumber1?: string;
  securitySealNumber2?: string;
  notes?: string;
}

export interface ReleaseTripDispatchDto {
  dispatchId: number;
  gateOfficerUser: string;
  departureOdometerKm: number;
  securitySealVerified: string;
  notes?: string;
}

export interface DispatchDocumentRequirementDto {
  id: number;
  companyId: number;
  documentType: DispatchDocumentTypeEnum;
  documentName: string;
  description: string;
  isMandatory: boolean;
  appliesToHazmatOnly: boolean;
  appliesToCrossBorderOnly: boolean;
  fileExtensionAllowed: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface SaveDispatchDocumentRequirementDto {
  companyId: number;
  documentType: DispatchDocumentTypeEnum;
  documentName: string;
  description: string;
  isMandatory: boolean;
  appliesToHazmatOnly: boolean;
  appliesToCrossBorderOnly: boolean;
  fileExtensionAllowed: string;
  isActive: boolean;
}

export interface TripRouteStretchLogDto {
  id: number;
  companyId: number;
  dispatchAuthorizationId: number;
  dispatchFolio: string;
  stretchOrder: number;
  originLocationName: string;
  destinationLocationName: string;
  distanceKm: number;
  estimatedHours: number;
  isTollHighway: boolean;
  isCriticalRiskRoute: boolean;
  checkpointArrivalUtc?: string | null;
  checkpointComments?: string | null;
  createdAtUtc: string;
}

export interface AddTripRouteStretchDto {
  dispatchAuthorizationId: number;
  dispatchFolio: string;
  stretchOrder: number;
  originLocationName: string;
  destinationLocationName: string;
  distanceKm: number;
  estimatedHours: number;
  isTollHighway?: boolean;
  isCriticalRiskRoute?: boolean;
}

export interface RecordCheckpointArrivalDto {
  stretchLogId: number;
  arrivalTimeUtc: string;
  checkpointComments: string;
  reportedByUser: string;
}

export interface TripDispatchExceptionDto {
  id: number;
  companyId: number;
  dispatchAuthorizationId: number;
  dispatchFolio: string;
  exceptionReasonCode: string;
  description: string;
  delayMinutes: number;
  reportedByUser: string;
  reportedAtUtc: string;
  isResolved: boolean;
  resolutionNotes?: string | null;
  createdAtUtc: string;
}

export interface ReportDispatchExceptionDto {
  companyId: number;
  dispatchAuthorizationId: number;
  dispatchFolio: string;
  exceptionReasonCode: string;
  description: string;
  delayMinutes: number;
  reportedByUser: string;
}

export interface ResolveDispatchExceptionDto {
  exceptionId: number;
  resolutionNotes: string;
  resolvedByUser: string;
}

export interface YardExpressDepartureDto {
  id: number;
  companyId: number;
  departureFolio: string;
  dispatchAuthorizationId: number;
  dispatchFolio: string;
  departureType: YardDepartureTypeEnum;
  tractorUnitCode: string;
  trailerCode: string;
  driverEmployeeId: number;
  driverFullName: string;
  departureOdometerKm: number;
  securitySealNumber: string;
  gateOfficerUser: string;
  departureTimestampUtc: string;
  yardGateLocationCode: string;
  departureHashSha256?: string | null;
  createdAtUtc: string;
}

export interface RegisterYardExpressDepartureDto {
  companyId: number;
  dispatchAuthorizationId: number;
  dispatchFolio: string;
  departureType: YardDepartureTypeEnum;
  tractorUnitCode: string;
  trailerCode: string;
  driverEmployeeId: number;
  driverFullName: string;
  departureOdometerKm: number;
  securitySealNumber: string;
  gateOfficerUser: string;
  yardGateLocationCode?: string;
}

export interface TripDispatchSummaryDto {
  totalDispatchesCount: number;
  pendingDocumentationCount: number;
  readyForDispatchCount: number;
  dispatchedInRouteCount: number;
  retainedAtGateCount: number;
  expressDeparturesCount: number;
  activeExceptionsCount: number;
  totalDispatchedKilometers: number;
}

export type FuelVoucherStatusEnum = 1 | 2 | 3 | 4 | 5 | 6;

export type FuelChargeStatusEnum = 1 | 2 | 3 | 4 | 5;

export type FuelReconciliationStatusEnum = 1 | 2 | 3 | 4;

export type FuelProviderTypeEnum = 1 | 2 | 3 | 4 | 5;

export interface FuelVoucherDto {
  id: number;
  companyId: number;
  folio: string;
  unitId: number;
  unitCode: string;
  driverId: number;
  driverFullName: string;
  tripId?: number | null;
  tripFolio?: string | null;
  stationId: number;
  stationName: string;
  fuelType: string;
  authorizedLiters: number;
  unitPrice: number;
  subtotalAmount: number;
  iepsAmount: number;
  ivaAmount: number;
  estimatedTotalAmount: number;
  odometer: number;
  isFullTankAllowed: boolean;
  requiresApproval: boolean;
  approvalReason?: string | null;
  approvedBy?: string | null;
  approvedAtUtc?: string | null;
  status: FuelVoucherStatusEnum;
  cancellationReason?: string | null;
  notes?: string | null;
  digitalSecurityHashSha256?: string | null;
  createdAtUtc: string;
  charges?: FuelChargeDto[] | null;
}

export interface CreateFuelVoucherDto {
  companyId: number;
  unitId: number;
  unitCode: string;
  driverId: number;
  driverFullName: string;
  tripId?: number | null;
  tripFolio?: string | null;
  stationId: number;
  stationName: string;
  fuelType: string;
  authorizedLiters: number;
  unitPrice: number;
  odometer: number;
  isFullTankAllowed: boolean;
  notes?: string | null;
}

export interface AuthorizeFuelVoucherDto {
  voucherId: number;
  approved: boolean;
  authorizedBy: string;
  reason?: string | null;
}

export interface CancelFuelVoucherDto {
  voucherId: number;
  cancellationReason: string;
  user: string;
}
