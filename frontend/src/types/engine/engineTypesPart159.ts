// Vortex ERP - Modular Engine Types Part 159
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { AdditionalChargeStatus, EdiBatchStatus, EdiTransactionType, FreightOrderPlanStatus } from './engineTypesPart158';

export interface EdiTransactionBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  tradingPartnerCode: string;
  tradingPartnerName: string;
  transactionType: EdiTransactionType;
  originalFileName: string;
  storageUrl: string;
  fileSha256Checksum: string;
  totalRecordsCount: number;
  successfulOrdersGeneratedCount: number;
  errorRecordsCount: number;
  status: EdiBatchStatus;
  processingSummary?: string | null;
  ingestionTimestampUtc: string;
  processedAtUtc?: string | null;
  createdAtUtc: string;
}

export interface EdiTransactionErrorDto {
  id: number;
  companyId: number;
  ediBatchId: number;
  recordLineNumber: number;
  segmentIdentifier: string;
  errorCode: string;
  errorDescription: string;
  rawSegmentContent?: string | null;
  isResolved: boolean;
  resolutionNotes?: string | null;
  resolvedAtUtc?: string | null;
  createdAtUtc: string;
}

export interface FreightOrderPlanHeaderDto {
  id: number;
  companyId: number;
  planFolio: string;
  planName: string;
  commercialAccountId: number;
  commercialAccountName: string;
  originHubName: string;
  destinationHubName: string;
  programmedStartDateUtc: string;
  programmedEndDateUtc: string;
  totalTargetShipments: number;
  generatedOrdersCount: number;
  estimatedTotalWeightTons: number;
  estimatedTotalFreightRevenue: number;
  status: FreightOrderPlanStatus;
  specialOperatingInstructions?: string | null;
  createdAtUtc: string;
  items: FreightOrderPlanItemDto[];
}

export interface FreightOrderPlanItemDto {
  id: number;
  companyId: number;
  planHeaderId: number;
  sequenceOrder: number;
  productDescription: string;
  productSkuCode: string;
  cargoWeightKg: number;
  packageCount: number;
  packagingType: string;
  requiredDeliveryAppointmentUtc: string;
  customerPurchaseOrderNumber: string;
  generatedFreightOrderFolio?: string | null;
  isOrderGenerated: boolean;
  createdAtUtc: string;
}

export interface FreightOrderAdditionalChargeRequestDto {
  id: number;
  companyId: number;
  folio: string;
  freightOrderFolio: string;
  commercialAccountId: number;
  commercialAccountName: string;
  chargeConceptCode: string;
  chargeConceptName: string;
  requestedAmount: number;
  currency: string;
  justificationReason: string;
  requestedBy: string;
  status: AdditionalChargeStatus;
  authorizedBy?: string | null;
  authorizedAtUtc?: string | null;
  managerComments?: string | null;
  generatedInvoiceFolio?: string | null;
  createdAtUtc: string;
}

export interface FreightOrderDispatchAuditItemDto {
  id: number;
  companyId: number;
  freightOrderFolio: string;
  auditCategory: string;
  commercialAccountId: number;
  commercialAccountName: string;
  dispatchTractorUnitNumber: string;
  operatorFullName: string;
  freightTotalAmount: number;
  currency: string;
  dispatchTimestampUtc: string;
  riskLevel: string;
  detectionFindings: string;
  isRegularized: boolean;
  regularizationNotes?: string | null;
  regularizedAtUtc?: string | null;
  createdAtUtc: string;
}

export interface AdvancedFreightOrdersKpiDto {
  totalEdiBatchesReceived: number;
  totalPendingLoadPlans: number;
  pendingAdditionalChargesCount: number;
  totalAdditionalChargesAmount: number;
  highRiskUnbilledDispatchesCount: number;
}

export interface UploadEdiBatchRequest {
  tradingPartnerCode: string;
  tradingPartnerName: string;
  transactionType: EdiTransactionType;
  originalFileName: string;
  storageUrl: string;
  fileSha256Checksum: string;
  totalRecordsCount: number;
  successfulOrdersGeneratedCount: number;
  errorRecordsCount: number;
  processingSummary?: string | null;
  errorRecords?: CreateEdiErrorRequest[] | null;
}

export interface CreateEdiErrorRequest {
  recordLineNumber: number;
  segmentIdentifier: string;
  errorCode: string;
  errorDescription: string;
  rawSegmentContent?: string | null;
}

export interface ResolveEdiErrorRequest {
  resolutionNotes: string;
  resolvedBy: string;
}

export interface CreateFreightOrderPlanRequest {
  planName: string;
  commercialAccountId: number;
  commercialAccountName: string;
  originHubName: string;
  destinationHubName: string;
  programmedStartDateUtc: string;
  programmedEndDateUtc: string;
  specialOperatingInstructions?: string | null;
  items: CreateFreightOrderPlanItemRequest[];
}

export interface CreateFreightOrderPlanItemRequest {
  sequenceOrder: number;
  productDescription: string;
  productSkuCode: string;
  cargoWeightKg: number;
  packageCount: number;
  packagingType: string;
  requiredDeliveryAppointmentUtc: string;
  customerPurchaseOrderNumber: string;
}

export interface ExecuteFreightOrderPlanRequest {
  planHeaderId: number;
  executedBy: string;
}

export interface CreateAdditionalChargeRequest {
  freightOrderFolio: string;
  commercialAccountId: number;
  commercialAccountName: string;
  chargeConceptCode: string;
  chargeConceptName: string;
  requestedAmount: number;
  currency: string;
  justificationReason: string;
  requestedBy: string;
}

export interface EvaluateAdditionalChargeDecisionRequest {
  approved: boolean;
  decisionBy: string;
  comments?: string | null;
  generatedInvoiceFolio?: string | null;
}

export interface RegisterDispatchAuditItemRequest {
  freightOrderFolio: string;
  auditCategory: string;
  commercialAccountId: number;
  commercialAccountName: string;
  dispatchTractorUnitNumber: string;
  operatorFullName: string;
  freightTotalAmount: number;
  currency: string;
  dispatchTimestampUtc: string;
  riskLevel: string;
  detectionFindings: string;
}

export interface RegularizeDispatchAuditItemRequest {
  regularizationNotes: string;
  regularizedBy: string;
}

export interface PayrollCompensationKpiSummary {
  totalBonusProjected: number;
  totalBonusStampedPercentage: number;
  totalSeveranceSettlementsCount: number;
  totalActiveDeductionsBalance: number;
  averageSeniorityYears: number;
}

export interface AnnualBonusBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  fiscalYear: number;
  calculationType: string;
  cutoffDate: string;
  totalEmployees: number;
  totalGrossAmount: number;
  totalExemptAmount: number;
  totalTaxableAmount: number;
  totalIsrWithheld: number;
  totalNetAmount: number;
  status: string;
  authorizedBy?: string | null;
  authorizedAtUtc?: string | null;
  cfdiTimbreUuid?: string | null;
  stampedAtUtc?: string | null;
  provisionAccountingVoucher?: string | null;
  notes?: string | null;
  createdAtUtc: string;
}
