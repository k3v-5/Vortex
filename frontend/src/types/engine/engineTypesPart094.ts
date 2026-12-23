// Vortex ERP - Modular Engine Types Part 94
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface VendorSubcontractorAdvanceDto {
  id: number;
  companyId: number;
  advanceNumber: string;
  vendorId: number;
  vendorBusinessName: string;
  assignmentOrderId?: number;
  tripFolio?: string;
  bankName: string;
  bankAccountNumber: string;
  clabe: string;
  amount: number;
  currency: string;
  exchangeRate: number;
  authorizationStatus: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  authorizationToken?: string;
  rejectionReason?: string;
  bankDisbursementReference?: string;
  notes?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateVendorSubcontractorAdvanceRequest {
  companyId: number;
  vendorId: number;
  vendorBusinessName: string;
  assignmentOrderId?: number;
  tripFolio?: string;
  bankName: string;
  bankAccountNumber: string;
  clabe: string;
  amount: number;
  currency: string;
  exchangeRate: number;
  notes?: string;
}

export interface AuthorizeVendorAdvanceRequest {
  advanceId: number;
  approve: boolean;
  rejectionReason?: string;
  authorizedBy: string;
}

export interface TeamDriverAdvanceSettlementDto {
  id: number;
  companyId: number;
  settlementNumber: string;
  assignmentOrderId: number;
  tripFolio: string;
  conceptId: number;
  conceptName: string;
  primaryDriverId: number;
  primaryDriverName: string;
  secondaryDriverId: number;
  secondaryDriverName: string;
  totalAdvanceAmount: number;
  primaryDriverSplitPercentage: number;
  secondaryDriverSplitPercentage: number;
  primaryDriverDeductionAmount: number;
  secondaryDriverDeductionAmount: number;
  status: string;
  settledAtUtc?: string;
  settledBy?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateTeamDriverAdvanceSettlementRequest {
  companyId: number;
  assignmentOrderId: number;
  tripFolio: string;
  conceptId: number;
  conceptName: string;
  primaryDriverId: number;
  primaryDriverName: string;
  secondaryDriverId: number;
  secondaryDriverName: string;
  totalAdvanceAmount: number;
  primaryDriverSplitPercentage: number;
  secondaryDriverSplitPercentage: number;
  notes?: string;
}

export interface RouteFixedCashAdvancePolicyDto {
  id: number;
  companyId: number;
  policyCode: string;
  routeId: number;
  routeName: string;
  originCity: string;
  destinationCity: string;
  vehicleTypeId?: number;
  vehicleTypeName: string;
  cargoType: string;
  fixedAdvanceAmount: number;
  maxAdvanceAllowed: number;
  currency: string;
  isActive: boolean;
  effectiveStartDate: string;
  effectiveEndDate?: string;
  notes?: string;
}

export interface UpsertRouteFixedCashAdvancePolicyRequest {
  id?: number;
  companyId: number;
  policyCode: string;
  routeId: number;
  routeName: string;
  originCity: string;
  destinationCity: string;
  vehicleTypeId?: number;
  vehicleTypeName: string;
  cargoType: string;
  fixedAdvanceAmount: number;
  maxAdvanceAllowed: number;
  currency: string;
  isActive: boolean;
  notes?: string;
}

export interface TripCashAdvanceKpisDto {
  pendingOperatorAdvancesCount: number;
  pendingOperatorAdvancesAmount: number;
  disbursedBatchesThisMonthCount: number;
  disbursedBatchesThisMonthAmount: number;
  pendingVendorAdvancesCount: number;
  pendingVendorAdvancesAmount: number;
  teamDriverSettlementsPendingCount: number;
  teamDriverSettlementsPendingAmount: number;
  activeFixedPoliciesCount: number;
}

export interface CashAdvanceAuditLogDto {
  id: number;
  companyId: number;
  entityName: string;
  entityId: number;
  action: string;
  details: string;
  performedBy: string;
  performedAtUtc: string;
  ipAddress?: string;
}

export interface TripInTransitModificationDto {
  id: number;
  companyId: number;
  tripAssignmentId: number;
  waybillNumber: string;
  orderId?: number;
  previousTractorId?: number;
  previousTractorCode: string;
  previousTrailerId?: number;
  previousTrailerCode: string;
  previousSecondaryTrailerId?: number;
  previousSecondaryTrailerCode?: string;
  previousOperatorId?: number;
  previousOperatorName: string;
  previousRouteId?: number;
  previousRouteName: string;
  newTractorId?: number;
  newTractorCode: string;
  newTrailerId?: number;
  newTrailerCode: string;
  newSecondaryTrailerId?: number;
  newSecondaryTrailerCode?: string;
  newOperatorId?: number;
  newOperatorName: string;
  newRouteId?: number;
  newRouteName: string;
  modificationType: string;
  reason: string;
  operationalStatus: string;
  requiresSupervisorAuthorization: boolean;
  isAuthorized: boolean;
  authorizedBy?: string;
  authorizationTimestampUtc?: string;
  rejectionReason?: string;
  auditDigestSha256: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateTripInTransitModificationRequest {
  companyId: number;
  tripAssignmentId: number;
  waybillNumber: string;
  orderId?: number;
  previousTractorId?: number;
  previousTractorCode: string;
  previousTrailerId?: number;
  previousTrailerCode: string;
  previousSecondaryTrailerId?: number;
  previousSecondaryTrailerCode?: string;
  previousOperatorId?: number;
  previousOperatorName: string;
  previousRouteId?: number;
  previousRouteName: string;
  newTractorId?: number;
  newTractorCode: string;
  newTrailerId?: number;
  newTrailerCode: string;
  newSecondaryTrailerId?: number;
  newSecondaryTrailerCode?: string;
  newOperatorId?: number;
  newOperatorName: string;
  newRouteId?: number;
  newRouteName: string;
  modificationType: string;
  reason: string;
  hasCustomsClearance: boolean;
  isUnderActiveGpsEscort: boolean;
}

export interface AuthorizeTripModificationRequest {
  modificationId: number;
  approve: boolean;
  performedBy: string;
  rejectionReason?: string;
}

export interface ReopenTripRequest {
  tripAssignmentId: number;
  waybillNumber: string;
  daysSinceCompletion: number;
  isSettledOrInvoiced: boolean;
  reason: string;
  performedBy: string;
}
