// Vortex ERP - Modular Engine Types Part 120
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AssignTicketRequest {
  assignedEngineerUserName: string;
  assignedByUserName: string;
  estimatedLaborHours?: number;
}

export interface ResolveTicketRequest {
  resolvedByUserName: string;
  resolutionNotes: string;
  rootCauseAnalysis?: string;
  actualLaborHours: number;
}

export interface CloseTicketRequest {
  closedByUserName: string;
  closingTokenHmac?: string;
  userRatingScore: number;
  userFeedbackComments?: string;
}

export interface ServiceDeskTaskDto {
  id: number;
  ticketId: number;
  taskFolio: string;
  title: string;
  description?: string;
  kanbanColumn: string; 
  priority: string;
  assignedToUserName: string;
  estimatedHours: number;
  actualHours: number;
  dueDateUtc?: string;
  isCompleted: boolean;
  orderIndex: number;
}

export interface CreateTaskRequest {
  ticketId: number;
  title: string;
  description?: string;
  kanbanColumn: string;
  priority: string;
  assignedToUserName: string;
  estimatedHours: number;
  dueDateUtc?: string;
}

export interface UpdateTaskKanbanRequest {
  newKanbanColumn: string;
  actualHoursSpent?: number;
}

export interface ServiceDeskKnowledgeArticleDto {
  id: number;
  companyId: number;
  articleCode: string;
  title: string;
  systemModuleCategory: string;
  contentMarkdown: string;
  searchKeywords: string;
  helpfulVotesCount: number;
  totalViewsCount: number;
  status: string;
  createdAtUtc: string;
}

export interface CreateKnowledgeArticleRequest {
  companyId: number;
  title: string;
  systemModuleCategory: string;
  contentMarkdown: string;
  searchKeywords: string;
}

export interface ServiceDeskModuleClassificationDto {
  id: number;
  companyId: number;
  moduleCode: string;
  moduleName: string;
  description: string;
  defaultAssignedLeadEngineer: string;
  defaultSlaHoursCritical: number;
  defaultSlaHoursStandard: number;
  isActive: boolean;
}

export interface ServiceDeskPreventiveTaskDto {
  id: number;
  companyId: number;
  taskCode: string;
  taskName: string;
  classificationCategory: string;
  description: string;
  frequencyDays: number;
  lastExecutionDateUtc?: string;
  nextScheduledDateUtc: string;
  responsibleEngineer: string;
  status: string;
}

export interface OperatorTripSettlementDashboardKpisDto {
  totalDispersedAmountMxn: number;
  totalDispersedAmountUsd: number;
  totalSettlementsCount: number;
  pendingAuthorizationCount: number;
  activeDocumentHoldsCount: number;
  totalRetainedAmount: number;
  settledTripsCount: number;
  totalFuelDeductionsAmount: number;
  totalAdvancesDeducted: number;
  activePeriodsCount: number;
}

export interface OperatorTripSettlementLineDto {
  id: number;
  operatorTripSettlementId: number;
  tripAssignmentOrderId: number;
  tripFolio: string;
  waybillNumber: string;
  originLocation: string;
  destinationLocation: string;
  clientName: string;
  tripStartDateUtc: string;
  tripEndDateUtc: string;
  loadedKm: number;
  emptyKm: number;
  baseFreightAmount: number;
  driverCommissionRate: number;
  driverTripPayAmount: number;
  safetyBonusAmount: number;
  maneuverBonusAmount: number;
  isB1CrossBorder: boolean;
  b1CrossBorderBonusUsd: number;
  trailerPlate?: string;
}

export interface OperatorTripSettlementExpenseDto {
  id: number;
  operatorTripSettlementId: number;
  conceptCode: string;
  conceptName: string;
  expenseCategory: string;
  amount: number;
  currency: string;
  hasProofVoucher: boolean;
  voucherNumberOrUuid?: string;
  vendorName?: string;
  isTaxDeductible: boolean;
  expenseDateUtc: string;
  comments?: string;
}

export interface OperatorTripSettlementPeriodDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  month: number;
  periodNumber: number;
  periodType: string;
  periodName: string;
  startDateUtc: string;
  endDateUtc: string;
  cutoffDateUtc: string;
  isClosed: boolean;
  closedDateUtc?: string;
  closedBy?: string;
  digitalClosureStamp?: string;
  totalSettlementsCount: number;
  totalDispersedAmount: number;
}

export interface OperatorTripSettlementAuditCommentDto {
  id: number;
  operatorTripSettlementId: number;
  commentType: string;
  commentText: string;
  statusBefore?: string;
  statusAfter?: string;
  authorUserName: string;
  authorRole?: string;
  createdAtUtc: string;
}

export interface OperatorTripSettlementDocumentHoldDto {
  id: number;
  operatorTripSettlementId: number;
  tripAssignmentOrderId: number;
  tripFolio: string;
  documentType: string;
  documentDescription: string;
  isDelivered: boolean;
  deliveredDateUtc?: string;
  receivedBy?: string;
  retentionAmount: number;
  isReleased: boolean;
  releaseDateUtc?: string;
  releasedBy?: string;
  reasonOrNotes?: string;
}

export interface OperatorTripSettlementNonFiscalLayoutDto {
  id: number;
  companyId: number;
  batchFolio: string;
  settlementPeriodId: number;
  bankName: string;
  layoutFormat: string;
  totalRecords: number;
  totalDispersedAmount: number;
  status: string;
  generatedBy: string;
  generatedDateUtc: string;
  fileChecksumSha256?: string;
  bankAckReference?: string;
}
