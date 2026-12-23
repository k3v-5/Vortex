// Vortex ERP - Modular Engine Types Part 67
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import { RouteCategory } from './engineCoreTypes';
import type { GpsVerificationStatus, TollCrossingStatus, TollDiscrepancyResolution, TollDiscrepancyType, TollStatementStatus, TollTagStatus } from './engineTypesPart066';

export interface UpdateTollBoothCommand {
  id: number;
  name: string;
  sctName: string;
  concessionaireProviderId: number;
  providerName: string;
  routeType: string;
  standardAxleClass: string;
  rate2Axles: number;
  rate3Axles: number;
  rate4Axles: number;
  rate5Axles: number;
  rate6Axles: number;
  rate7Axles: number;
  rate8Axles: number;
  rate9Axles: number;
  taxRate: number;
  isActive: boolean;
  latitude: number;
  longitude: number;
  comments: string;
}

export interface TollTagDto {
  id: number;
  companyId: number;
  tagNumber: string;
  provider: string;
  serialNumber: string;
  status: TollTagStatus;
  balance: number;
  lastRechargeDateUtc?: string;
  comments: string;
}

export interface RegisterTollTagCommand {
  tagNumber: string;
  provider: string;
  serialNumber: string;
  initialBalance: number;
  comments: string;
}

export interface VehicleTagAssignmentDto {
  id: number;
  companyId: number;
  vehicleId: number;
  economicNumber: string;
  vehiclePlate: string;
  tagId: number;
  tagNumber: string;
  tagProvider: string;
  assignedDateUtc: string;
  unassignedDateUtc?: string;
  isActive: boolean;
  assignedBy: string;
  comments: string;
}

export interface AssignTagToVehicleCommand {
  vehicleId: number;
  economicNumber: string;
  vehiclePlate: string;
  tagId: number;
  tagNumber: string;
  tagProvider: string;
  comments: string;
}

export interface TollCrossingItemInput {
  tagNumber: string;
  economicNumber: string;
  crossingDateTimeUtc: string;
  boothCode: string;
  boothName: string;
  laneNumber: string;
  billedAxleClass: string;
  chargedAmount: number;
  verificationSource: string;
}

export interface ImportTollCrossingsCommand {
  verificationSource: string;
  crossings: TollCrossingItemInput[];
}

export interface TollCrossingEventDto {
  id: number;
  companyId: number;
  crossingFolio: string;
  tagNumber: string;
  economicNumber: string;
  vehicleId?: number;
  driverId?: number;
  driverName: string;
  tripAssignmentId?: number;
  tripFolio: string;
  crossingDateTimeUtc: string;
  boothId?: number;
  boothCode: string;
  boothName: string;
  laneNumber: string;
  billedAxleClass: string;
  authorizedAxleClass: string;
  chargedAmount: number;
  expectedAmount: number;
  differenceAmount: number;
  status: TollCrossingStatus;
  verificationSource: string;
  concessionaireInvoiceId?: number;
  invoiceUuid: string;
  gpsVerificationStatus: GpsVerificationStatus;
  reconciliationDateUtc?: string;
  reconciledBy: string;
  comments: string;
  auditSignatureSha256: string;
}

export interface ReconcileTollCrossingCommand {
  crossingId: number;
  tripAssignmentId: number;
  tripFolio: string;
  driverId: number;
  driverName: string;
  authorizedAxleClass: string;
  gpsStatus: GpsVerificationStatus;
  notes: string;
}

export interface TollDiscrepancyAuditDto {
  id: number;
  companyId: number;
  crossingEventId: number;
  crossingFolio: string;
  discrepancyType: TollDiscrepancyType;
  expectedValue: string;
  billedValue: string;
  financialImpact: number;
  operatorId?: number;
  operatorName: string;
  subcontractorCarrierId?: number;
  carrierName: string;
  resolution: TollDiscrepancyResolution;
  resolvedBy: string;
  resolvedAtUtc?: string;
  settlementFolio: string;
  notes: string;
}

export interface ResolveDiscrepancyCommand {
  discrepancyId: number;
  resolution: TollDiscrepancyResolution;
  settlementFolio: string;
  notes: string;
}

export interface TollConcessionaireStatementDto {
  id: number;
  companyId: number;
  providerId: number;
  providerName: string;
  statementFolio: string;
  statementDateUtc: string;
  invoiceUuid: string;
  totalGrossAmount: number;
  totalVatAmount: number;
  totalNetAmount: number;
  crossingCount: number;
  reconciledCount: number;
  discrepancyCount: number;
  status: TollStatementStatus;
  reconciledAtUtc?: string;
  closedAtUtc?: string;
  notes: string;
}

export interface CreateConcessionaireStatementCommand {
  providerId: number;
  providerName: string;
  statementFolio: string;
  statementDateUtc: string;
  invoiceUuid: string;
  totalGrossAmount: number;
  totalVatAmount: number;
  totalNetAmount: number;
  crossingCount: number;
  notes: string;
}

export interface ReconcileStatementWithInvoiceCommand {
  statementId: number;
  invoiceUuid: string;
  crossingEventIds: number[];
  notes: string;
}

export interface TollAuditKpisDto {
  totalBooths: number;
  activeTags: number;
  totalCrossingsMonth: number;
  totalChargedMonth: number;
  reconciledCrossings: number;
  pendingDiscrepancies: number;
  financialImpactDiscrepancies: number;
  deductedToOperatorsMonth: number;
}

export interface MasterRouteDto {
  id: number;
  companyId: number;
  routeCode: string;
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
  approvedByUser: string;
  approvalDateUtc?: string;
  comments: string;
  auditSignatureSha256: string;
}

export interface CreateMasterRouteCommand {
  routeCode: string;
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
  comments?: string;
}
