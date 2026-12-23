// Vortex ERP - Modular Engine Types Part 100
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface IaveTagTransactionDto {
  id: number;
  companyId: number;
  tagNumber: string;
  vehicleUnitNumber: string;
  tripAssignmentId?: number;
  tollBoothMasterId?: number;
  tollBoothName: string;
  laneNumber: string;
  crossingDateTimeUtc: string;
  debitedAmount: number;
  axlesDetected: number;
  tagProvider: string;
  reconciliationStatus: string;
  invoicedAmount?: number;
  invoiceNumber?: string;
  cfdiUuid?: string;
  securityDigest?: string;
  operatorName?: string;
  isAuthorized: boolean;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  authorizationNotes?: string;
}

export interface ImportIaveTagTransactionRequest {
  tagNumber: string;
  vehicleUnitNumber: string;
  tripAssignmentId?: number;
  tollBoothMasterId?: number;
  tollBoothName: string;
  laneNumber?: string;
  crossingDateTimeUtc: string;
  debitedAmount: number;
  axlesDetected: number;
  tagProvider: string;
  operatorName?: string;
}

export interface AuthorizeTollTransactionRequest {
  isAuthorized: boolean;
  authorizationNotes?: string;
}

export interface TollConcessionCfdiReconciliationDto {
  id: number;
  companyId: number;
  iaveTagTransactionId: number;
  tollBoothMasterId?: number;
  concessionaireRfc: string;
  concessionaireName: string;
  cfdiUuid: string;
  invoiceSeriesFolio: string;
  invoiceDate: string;
  expectedAmount: number;
  invoicedAmount: number;
  differenceAmount: number;
  taxAmount: number;
  reconciliationStatus: string;
  cxpInvoiceId?: number;
  notes?: string;
}

export interface ReconcileTollWithCfdiRequest {
  iaveTagTransactionId: number;
  tollBoothMasterId?: number;
  concessionaireRfc: string;
  concessionaireName: string;
  cfdiUuid: string;
  invoiceSeriesFolio: string;
  invoiceDate: string;
  invoicedAmount: number;
  taxAmount: number;
  notes?: string;
}

export interface TollClearanceDisputeDto {
  id: number;
  companyId: number;
  iaveTagTransactionId: number;
  disputeFolio: string;
  disputeType: string;
  claimedAmount: number;
  refundedAmount?: number;
  status: string;
  filingDateUtc: string;
  resolutionDateUtc?: string;
  concessionaireTicketNumber?: string;
  resolutionNotes?: string;
  registeredBy?: string;
}

export interface RegisterTollDisputeRequest {
  iaveTagTransactionId: number;
  disputeType: string;
  claimedAmount: number;
  concessionaireTicketNumber?: string;
  notes?: string;
}

export interface ResolveTollDisputeRequest {
  status: string;
  refundedAmount?: number;
  resolutionNotes: string;
}

export interface TollTripLiquidationAssignmentDto {
  id: number;
  companyId: number;
  tripAssignmentId: number;
  iaveTagTransactionId: number;
  assignmentType: string;
  amountApplied: number;
  isDeductibleInLiquidation: boolean;
  liquidationStatus: string;
  settlementNotes?: string;
}

export interface AssignTollToTripLiquidationRequest {
  tripAssignmentId: number;
  iaveTagTransactionId: number;
  assignmentType: string;
  amountApplied: number;
  isDeductibleInLiquidation: boolean;
  settlementNotes?: string;
}

export interface TollBoothDashboardMetricsDto {
  totalRegisteredBooths: number;
  totalMonthlyCrossings: number;
  totalTollDebitedAmount: number;
  pendingReconciliationsCount: number;
  autoReconciledCount: number;
  activeDisputesCount: number;
  totalDisputedAmount: number;
  pendingAuthorizationsCount: number;
}

export interface TollBoothAuditLogDto {
  id: number;
  companyId: number;
  entityType: string;
  entityId: number;
  action: string;
  details: string;
  performedBy: string;
  performedAtUtc: string;
  securityHash: string;
}

export interface FleetAccessorySummaryDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  category: number; 
  familyClassification: string;
  subClassification: string;
  isLightOrElectrical: boolean;
  defaultLocation: string;
  requiredQuantityInspection: number;
  inspectionOrder: number;
  isMandatoryNom068: boolean;
  isMandatoryCtpat: boolean;
  estimatedValueMxn: number;
  observations: string;
  status: number; 
}

export interface CreateFleetAccessoryRequest {
  code: string;
  name: string;
  category: number;
  familyClassification?: string;
  subClassification?: string;
  isLightOrElectrical: boolean;
  defaultLocation?: string;
  requiredQuantityInspection: number;
  inspectionOrder: number;
  isMandatoryNom068: boolean;
  isMandatoryCtpat: boolean;
  estimatedValueMxn: number;
  observations?: string;
}

export interface UpdateFleetAccessoryRequest {
  name: string;
  category: number;
  familyClassification?: string;
  subClassification?: string;
  isLightOrElectrical: boolean;
  defaultLocation?: string;
  requiredQuantityInspection: number;
  inspectionOrder: number;
  isMandatoryNom068: boolean;
  isMandatoryCtpat: boolean;
  estimatedValueMxn: number;
  observations?: string;
  status: number;
}

export interface VehicleAccessoryAssignmentDto {
  id: number;
  companyId: number;
  folio: string;
  accessoryId: number;
  accessoryCode: string;
  accessoryName: string;
  targetType: number; 
  vehicleUnitId?: number;
  vehicleEcoNumber: string;
  operatorId?: number;
  operatorName: string;
  custodianEmployeeId?: number;
  custodianEmployeeName: string;
  serialNumber: string;
  brandModel: string;
  mountingDateUtc: string;
  installedKilometers: number;
  physicalCondition: number; 
  assignedQuantity: number;
  acquisitionCostMxn: number;
  warrantyExpirationUtc?: string;
  status: number; 
  notes: string;
}

export interface AssignAccessoryRequest {
  accessoryId: number;
  targetType: number;
  vehicleUnitId?: number;
  vehicleEcoNumber?: string;
  operatorId?: number;
  operatorName?: string;
  custodianEmployeeId?: number;
  custodianEmployeeName?: string;
  serialNumber: string;
  brandModel: string;
  installedKilometers: number;
  physicalCondition: number;
  assignedQuantity: number;
  acquisitionCostMxn: number;
  warrantyExpirationUtc?: string;
  notes?: string;
}
