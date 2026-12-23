// Vortex ERP - Modular Engine Types Part 144
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { PettyCashFundDto, PettyCashMovementDto } from './engineTypesPart143';

export interface PettyCashSummaryDto {
  totalActiveFunds: number;
  totalAssignedCapitalMxn: number;
  totalAvailableBalanceMxn: number;
  pendingReplenishmentsCount: number;
  monthlyMovementsCount: number;
  monthlyDisbursementsMxn: number;
  extraordinaryExpensesCount: number;
  extraordinaryExpensesMxn: number;
  fiscalCfdiComplianceRate: number;
}

export interface PettyCashFundDetailDto {
  fund: PettyCashFundDto;
  recentMovements: PettyCashMovementDto[];
  needsReplenishment: boolean;
  maxCashLimitAllowedMxn: number;
}

export interface CreateOrUpdatePettyCashFundPayload {
  fundCode: string;
  fundName: string;
  terminalOrHub: string;
  custodianEmployeeId: number;
  custodianEmployeeName: string;
  assignedAmount: number;
  currency: string;
  bankAccountCode: string;
  accountingAccountCode: string;
}

export interface CreatePettyCashMovementPayload {
  fundId: number;
  movementType: string;
  movementDate: string;
  requestingEmployeeId?: number | null;
  requestingEmployeeName?: string;
  subtotalAmount: number;
  taxesAmount: number;
  totalAmount: number;
  beneficiaryOrPayee?: string;
  conceptReason: string;
  referenceFolio?: string;
  notes?: string | null;
}

export interface AddVoucherDetailPayload {
  movementId: number;
  expenseConceptId: number;
  expenseConceptCode?: string;
  expenseConceptName: string;
  fiscalUuid?: string;
  invoiceFolio?: string;
  supplierTaxId?: string;
  supplierName?: string;
  subtotal: number;
  taxes: number;
  total: number;
  isDeductibleSat: boolean;
  attachmentFileName?: string | null;
  notes?: string | null;
}

export interface RegisterExtraordinaryExpensePayload {
  tripAssignmentId?: number | null;
  tripFolio?: string;
  driverEmployeeId: number;
  driverName: string;
  vehicleEconomicNumber: string;
  expenseDate: string;
  expenseCategory: string;
  amount: number;
  currency?: string;
  exchangeRate?: number;
  justification: string;
  highwayLocationOrZone?: string;
  isMassiveLoad?: boolean;
  fiscalUuid?: string;
  receiptFolio?: string;
}

export interface AuthorizeMovementOrExpensePayload {
  targetId: number;
  targetType: string;
  isApproved: boolean;
  reasonOrNotes?: string | null;
}

export interface InterFundTransferPayload {
  sourceFundId: number;
  targetFundId: number;
  transferAmount: number;
  reason: string;
}

export interface HighwaySegmentDto {
  id: number;
  companyId: number;
  segmentCode: string;
  segmentName: string;
  originLocalityId: number;
  originLocalityName: string;
  destinationLocalityId: number;
  destinationLocalityName: string;
  distanceKm: number;
  distanceMiles: number;
  standardTransitHours: number;
  fullTransitHours: number;
  fuelEfficiencySingle: number;
  fuelEfficiencyFull: number;
  isCriticalRoute: boolean;
  isEmptyReturn: boolean;
  avoidTollBooths: boolean;
  sctHighwayConfiguration: string;
  isHazmatCertified: boolean;
  encodedPolyline: string;
  highwayGroup: string;
  tollBoothSummary: string;
  estimatedTollCostMxn: number;
  status: string;
  notes: string;
  createdAtUtc: string;
}

export interface GeographicLocalityDto {
  id: number;
  companyId: number;
  localityCode: string;
  name: string;
  state: string;
  municipality: string;
  postalCode: string;
  latitude: number;
  longitude: number;
  hubType: string;
  contactPhone: string;
  hasOperatingGeofence: boolean;
  geofenceRadiusMeters: number;
  isActive: boolean;
  createdAtUtc: string;
}

export interface SegmentMovementClassificationDto {
  id: number;
  companyId: number;
  classificationCode: string;
  description: string;
  movementType: string;
  driverPayRateMultiplier: number;
  fuelAllowanceFactor: number;
  requiresAuthorizedSecurityEscort: boolean;
  isActive: boolean;
  createdAtUtc: string;
}

export interface RouteTrajectoryGeometryDto {
  id: number;
  companyId: number;
  segmentId: number;
  trajectoryName: string;
  routeType: string;
  originLat: number;
  originLon: number;
  originName: string;
  destLat: number;
  destLon: number;
  destName: string;
  distanceKm: number;
  durationFormatted: string;
  encodedWaypointsJson: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface RouteMapCheckpointDto {
  id: number;
  companyId: number;
  segmentId: number;
  checkpointName: string;
  latitude: number;
  longitude: number;
  radiusMeters: number;
  geofenceCategory: string;
  isMandatoryReport: boolean;
  maxDwellTimeMinutes: number;
  isActive: boolean;
  createdAtUtc: string;
}

export interface RoutePlanningSummaryDto {
  totalHighwaySegments: number;
  totalGeographicLocalities: number;
  criticalRoutesCount: number;
  averageDistanceKm: number;
  hazmatCertifiedSegmentsCount: number;
  activeTrajectoryGeometriesCount: number;
  activeCheckpointsCount: number;
  estimatedFleetDieselEfficiencyKmPerLiter: number;
}

export interface CreateOrUpdateHighwaySegmentPayload {
  segmentCode: string;
  segmentName: string;
  originLocalityId: number;
  destinationLocalityId: number;
  distanceKm: number;
  distanceMiles?: number | null;
  standardTransitHours: number;
  fullTransitHours?: number | null;
  fuelEfficiencySingle?: number | null;
  fuelEfficiencyFull?: number | null;
  isCriticalRoute: boolean;
  isEmptyReturn: boolean;
  avoidTollBooths: boolean;
  sctHighwayConfiguration: string;
  isHazmatCertified: boolean;
  encodedPolyline?: string | null;
  highwayGroup?: string | null;
  tollBoothSummary?: string | null;
  estimatedTollCostMxn?: number | null;
  notes?: string | null;
}

export interface CreateOrUpdateGeographicLocalityPayload {
  localityCode: string;
  name: string;
  state: string;
  municipality: string;
  postalCode: string;
  latitude: number;
  longitude: number;
  hubType: string;
  contactPhone?: string | null;
  hasOperatingGeofence: boolean;
  geofenceRadiusMeters?: number | null;
}

export interface RegisterMovementClassificationPayload {
  classificationCode: string;
  description: string;
  movementType: string;
  driverPayRateMultiplier: number;
  fuelAllowanceFactor: number;
  requiresAuthorizedSecurityEscort: boolean;
}
