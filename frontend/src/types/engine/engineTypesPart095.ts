// Vortex ERP - Modular Engine Types Part 95
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { SpecializedPartnerExpenseItemDto, SpecializedPartnerTripItemDto } from './engineTypesPart096';

export interface TripScheduleAdjustmentDto {
  id: number;
  companyId: number;
  tripAssignmentId: number;
  tripLogId?: number;
  segmentId?: number;
  waybillNumber: string;
  scheduleEventType: string;
  originalDateTimeUtc?: string;
  adjustedDateTimeUtc: string;
  deviationHours: number;
  adjustmentLocationType: string;
  justification: string;
  delayReasonCode: string;
  clientNotified: boolean;
  clientNotificationMethod?: string;
  isCancelledArrival: boolean;
  cancellationReason?: string;
  auditDigestSha256: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateTripScheduleAdjustmentRequest {
  companyId: number;
  tripAssignmentId: number;
  tripLogId?: number;
  segmentId?: number;
  waybillNumber: string;
  scheduleEventType: string;
  originalDateTimeUtc?: string;
  adjustedDateTimeUtc: string;
  adjustmentLocationType: string;
  justification: string;
  delayReasonCode: string;
  clientNotified: boolean;
  clientNotificationMethod?: string;
}

export interface CancelRealArrivalRequest {
  tripAssignmentId: number;
  tripLogId?: number;
  waybillNumber: string;
  reason: string;
  performedBy: string;
}

export interface TripRequiredSupplyDto {
  id: number;
  companyId: number;
  productId?: number;
  itemCode: string;
  itemName: string;
  defaultRequiredQuantity: number;
  unitOfMeasure: string;
  itemCategory: string;
  requiresSerialNumberAudit: boolean;
  isActive: boolean;
  remarks?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateTripRequiredSupplyRequest {
  companyId: number;
  productId?: number;
  itemCode: string;
  itemName: string;
  defaultRequiredQuantity: number;
  unitOfMeasure: string;
  itemCategory: string;
  requiresSerialNumberAudit: boolean;
  remarks?: string;
}

export interface TripSupplyDispersionDto {
  id: number;
  companyId: number;
  tripAssignmentId: number;
  waybillNumber: string;
  requiredSupplyId: number;
  supplyName: string;
  dispersedQuantity: number;
  unitOfMeasure: string;
  serialNumbersOrTags?: string;
  dispersedToOperatorId?: number;
  dispersedToOperatorName?: string;
  dispersedToSubcontractorVendorId?: number;
  subcontractorVendorName?: string;
  dispersionStatus: string;
  dispersionDateUtc: string;
  dispersedBy: string;
  auditNotes?: string;
  createdAtUtc: string;
  createdBy: string;
}

export interface DisperseSupplyToTripRequest {
  companyId: number;
  tripAssignmentId: number;
  waybillNumber: string;
  requiredSupplyId: number;
  supplyName: string;
  dispersedQuantity: number;
  unitOfMeasure: string;
  serialNumbersOrTags?: string;
  dispersedToOperatorId?: number;
  dispersedToOperatorName?: string;
  dispersedToSubcontractorVendorId?: number;
  subcontractorVendorName?: string;
  dispersedBy: string;
  auditNotes?: string;
}

export interface TripMovementTypeDto {
  id: number;
  companyId: number;
  movementCode: string;
  description: string;
  operatorRateAmount: number;
  isLoaded: boolean;
  requiresCustomerOrder: boolean;
  isActive: boolean;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateTripMovementTypeRequest {
  companyId: number;
  movementCode: string;
  description: string;
  operatorRateAmount: number;
  isLoaded: boolean;
  requiresCustomerOrder: boolean;
}

export interface TripEmptyConceptDto {
  id: number;
  companyId: number;
  conceptCode: string;
  description: string;
  isPayableToDriver: boolean;
  isBillableToCustomer: boolean;
  defaultRate: number;
  isActive: boolean;
  createdAtUtc: string;
  createdBy: string;
}

export interface CreateTripEmptyConceptRequest {
  companyId: number;
  conceptCode: string;
  description: string;
  isPayableToDriver: boolean;
  isBillableToCustomer: boolean;
  defaultRate: number;
}

export interface TripInTransitAuditLogDto {
  id: number;
  companyId: number;
  tripAssignmentId: number;
  waybillNumber: string;
  fieldName: string;
  previousValue?: string;
  newValue?: string;
  actionType: string;
  performedBy: string;
  eventTimestampUtc: string;
  comments: string;
  integrityHash: string;
}

export interface RecordTripAuditLogRequest {
  companyId: number;
  tripAssignmentId: number;
  waybillNumber: string;
  fieldName: string;
  previousValue?: string;
  newValue?: string;
  actionType: string;
  performedBy: string;
  comments: string;
}

export interface ReleaseTripResourceRequest {
  companyId: number;
  tripAssignmentId: number;
  waybillNumber: string;
  resourceType: string;
  resourceId: number;
  resourceCode: string;
  reason: string;
  performedBy: string;
}

export interface TripInTransitSummaryDto {
  totalTripsInTransit: number;
  pendingModificationsCount: number;
  authorizedModificationsCount: number;
  scheduleAdjustmentsCount: number;
  delaysOver4HoursCount: number;
  activeSealsDispersedCount: number;
  unassignedUnitsCount: number;
  activePolicyName: string;
  maxScheduleDeviationTolerated: number;
  requiresCtpatProtocol: boolean;
}

export interface SpecializedPartnerSettlementDto {
  id: number;
  companyId: number;
  folio: string;
  partnerId: number;
  partnerName: string;
  partnerRfc: string;
  tractorId: number;
  tractorEconomicNumber: string;
  periodStartUtc: string;
  periodEndUtc: string;
  totalFreightRevenue: number;
  fuelDeductionsAmount: number;
  tollDeductionsAmount: number;
  maintenanceDeductionsAmount: number;
  otherExpensesAmount: number;
  managementFeePercentage: number;
  managementFeeAmount: number;
  netPayableAmount: number;
  settlementStatus: string;
  isAuthorized: boolean;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  rejectionReason?: string;
  deauthorizedBy?: string;
  deauthorizedAtUtc?: string;
  deauthorizationReason?: string;
  auditDigestSha256: string;
  voucherToken: string;
  treasuryLayoutBatchId?: number;
  bankDisbursementFolio?: string;
  createdAtUtc: string;
  createdBy: string;
  tripDetails?: SpecializedPartnerTripItemDto[];
  deductibleExpenses?: SpecializedPartnerExpenseItemDto[];
}
