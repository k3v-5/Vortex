// Vortex ERP - Modular Engine Types Part 186
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ExtraordinaryExpenseReceiptDetailDto {
  id: number;
  receiptMasterId: number;
  companyId: number;
  expenseConceptId: number;
  conceptCode: string;
  conceptName: string;
  amountMxn: number;
  taxAmountMxn: number;
  ticketOrInvoiceRef?: string;
  fiscalUuid?: string;
  providerName?: string;
  justification?: string;
}

export interface ExtraordinaryExpenseReceiptDto {
  id: number;
  companyId: number;
  receiptFolio: string;
  receiptDateUtc: string;
  driverEmployeeId: number;
  driverFullName: string;
  tractorUnitCode: string;
  trailerCode?: string;
  tripAssignmentId?: number;
  tripFolio?: string;
  subtotalAmountMxn: number;
  taxesAmountMxn: number;
  totalAmountMxn: number;
  status: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  rejectionReason?: string;
  notes?: string;
  digitalSignatureSha256?: string;
  details: ExtraordinaryExpenseReceiptDetailDto[];
}

export interface CreateExtraordinaryExpenseReceiptDetailRequest {
  expenseConceptId: number;
  conceptCode: string;
  conceptName: string;
  amountMxn: number;
  taxAmountMxn: number;
  ticketOrInvoiceRef?: string;
  fiscalUuid?: string;
  providerName?: string;
  justification?: string;
}

export interface CreateExtraordinaryExpenseReceiptRequest {
  companyId: number;
  driverEmployeeId: number;
  driverFullName: string;
  tractorUnitCode: string;
  trailerCode?: string;
  tripAssignmentId?: number;
  tripFolio?: string;
  notes?: string;
  details: CreateExtraordinaryExpenseReceiptDetailRequest[];
}

export interface AuthorizeExpenseReceiptRequest {
  receiptId: number;
  approved: boolean;
  rejectionReason?: string;
  authorizedByUser: string;
}

export interface TripSettlementAuditLogDto {
  id: number;
  companyId: number;
  auditFolio: string;
  tripAssignmentId: number;
  tripFolio: string;
  driverEmployeeId: number;
  driverFullName: string;
  eventType: string;
  previousStatus: string;
  newStatus: string;
  netSettlementAmountMxn: number;
  performedByUser: string;
  performedAtUtc: string;
  justificationReason: string;
  hashValidationSha256?: string;
}

export interface CreateTripSettlementAuditLogRequest {
  companyId: number;
  tripAssignmentId: number;
  tripFolio: string;
  driverEmployeeId: number;
  driverFullName: string;
  eventType: string;
  previousStatus: string;
  newStatus: string;
  netSettlementAmountMxn: number;
  performedByUser: string;
  justificationReason: string;
}

export interface TripSettlementCommentDto {
  id: number;
  companyId: number;
  tripAssignmentId: number;
  tripFolio: string;
  authorUserName: string;
  category: string;
  commentText: string;
  requiresSupervisorResolution: boolean;
  isResolved: boolean;
  resolvedBy?: string;
  resolvedAtUtc?: string;
  createdAtUtc: string;
}

export interface CreateTripSettlementCommentRequest {
  companyId: number;
  tripAssignmentId: number;
  tripFolio: string;
  authorUserName: string;
  category: string;
  commentText: string;
  requiresSupervisorResolution: boolean;
}

export interface OperationCancellationReasonDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  moduleCategory: string;
  requiresSupervisorAuthorization: boolean;
  isActive: boolean;
  description?: string;
}

export interface CreateOperationCancellationReasonRequest {
  companyId: number;
  code: string;
  name: string;
  moduleCategory: string;
  requiresSupervisorAuthorization: boolean;
  description?: string;
}

export interface ReasonToExpenseConceptMappingDto {
  id: number;
  companyId: number;
  cancellationReasonId: number;
  reasonCode: string;
  reasonName: string;
  expenseConceptId: number;
  conceptCode: string;
  conceptName: string;
  isDeductible: boolean;
  notes?: string;
}

export interface CreateReasonToExpenseConceptMappingRequest {
  companyId: number;
  cancellationReasonId: number;
  reasonCode: string;
  reasonName: string;
  expenseConceptId: number;
  conceptCode: string;
  conceptName: string;
  isDeductible: boolean;
  notes?: string;
}

export interface OperationalStatusAuditLogDto {
  id: number;
  companyId: number;
  entityType: string;
  entityId: number;
  entityFolio: string;
  previousStatus: string;
  newStatus: string;
  changedByUser: string;
  changedAtUtc: string;
  cancellationReasonId?: number;
  reasonDescription?: string;
  isAccidentOrCasualty: boolean;
  notes?: string;
}

export interface CreateOperationalStatusAuditLogRequest {
  companyId: number;
  entityType: string;
  entityId: number;
  entityFolio: string;
  previousStatus: string;
  newStatus: string;
  changedByUser: string;
  cancellationReasonId?: number;
  reasonDescription?: string;
  isAccidentOrCasualty: boolean;
  notes?: string;
}

export interface OperationalMovementCatalogTypeDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  signNature: string;
  affectsCashBalance: boolean;
  isActive: boolean;
  notes?: string;
}

export interface CreateOperationalMovementCatalogTypeRequest {
  companyId: number;
  code: string;
  name: string;
  signNature: string;
  affectsCashBalance: boolean;
  notes?: string;
}

export interface OperationalAccountMovementDto {
  id: number;
  companyId: number;
  movementFolio: string;
  movementTypeId: number;
  movementTypeCode: string;
  movementTypeName: string;
  movementDateUtc: string;
  referenceFolio: string;
  amountMxn: number;
  signNature: string;
  status: string;
  beneficiaryOrSubject: string;
  notes: string;
}

export interface CreateOperationalAccountMovementRequest {
  companyId: number;
  movementTypeId: number;
  movementTypeCode: string;
  movementTypeName: string;
  referenceFolio: string;
  amountMxn: number;
  signNature: string;
  beneficiaryOrSubject: string;
  notes: string;
}
