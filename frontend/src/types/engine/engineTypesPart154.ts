// Vortex ERP - Modular Engine Types Part 154
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface CreateMinimumWageRateRequest {
  effectiveYear: number;
  zoneType: string;
  dailyWage: number;
  umaDailyValue: number;
  umiDailyValue: number;
  legalDecreeReference?: string;
}

export interface AlimonyPensionOrderDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  courtFileNumber: string;
  judicialAuthority: string;
  beneficiaryName: string;
  beneficiaryRfc?: string;
  beneficiaryBank?: string;
  beneficiaryClabe?: string;
  pensionCalculationType: string;
  percentageOrAmount: number;
  appliesToBonuses: boolean;
  orderStartDate: string;
  orderEndDate?: string;
  status: string;
  observations?: string;
  createdAtUtc: string;
}

export interface CreateAlimonyPensionOrderRequest {
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  courtFileNumber: string;
  judicialAuthority: string;
  beneficiaryName: string;
  beneficiaryRfc?: string;
  beneficiaryBank?: string;
  beneficiaryClabe?: string;
  pensionCalculationType: string;
  percentageOrAmount: number;
  appliesToBonuses: boolean;
  orderStartDate: string;
  orderEndDate?: string;
  observations?: string;
}

export interface UpdateAlimonyPensionStatusRequest {
  status: string;
  observations?: string;
}

export interface ImssAffiliationSummaryDto {
  totalMovements: number;
  pendingMovements: number;
  activeDisabilities: number;
  totalSalaryCategories: number;
  activeAlimonyOrders: number;
  totalDeductionRules: number;
  currentGeneralMinimumWage: number;
  currentBorderMinimumWage: number;
}

export interface ExpenseVoucherAuditHeaderDto {
  id: number;
  companyId: number;
  folio: string;
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  authorizedById?: number;
  authorizedByName?: string;
  requestDate: string;
  authorizationDate?: string;
  returnDate?: string;
  verificationDate?: string;
  purpose: string;
  destination: string;
  vehicleCode: string;
  tripFolio: string;
  requestedAmount: number;
  disbursedAmount: number;
  verifiedAmount: number;
  balanceRefundAmount: number;
  status: string; 
  comments?: string;
  cancellationReason?: string;
  isConsolidated: boolean;
  consolidatedBatchId?: number;
  detailsCount: number;
  attachmentsCount: number;
  createdAtUtc: string;
}

export interface ExpenseVoucherAuditDetailDto {
  id: number;
  companyId: number;
  expenseHeaderId: number;
  documentType: string;
  documentFolio: string;
  documentSeries?: string;
  fiscalUuid?: string;
  supplierRfc?: string;
  supplierName?: string;
  documentDate: string;
  expenseCategory: string;
  isTaxDeductible: boolean;
  subtotalAmount: number;
  vatPercentage: number;
  vatAmount: number;
  vatRetainedAmount: number;
  otherTaxesAmount: number;
  netTotalAmount: number;
  authorizedAmount: number;
  immediateBossAuditor?: string;
  immediateBossAuditDate?: string;
  accountingAuditor?: string;
  accountingAuditDate?: string;
  status: string; 
  notes?: string;
  xmlFileId?: number;
  pdfFileId?: number;
}

export interface ExpenseDigitalAttachmentDto {
  id: number;
  companyId: number;
  expenseHeaderId: number;
  voucherDetailId?: number;
  fileName: string;
  fileExtension: string;
  contentType: string;
  fileSizeBytes: number;
  storagePath: string;
  hashSha256: string;
  attachmentCategory: string;
  createdAtUtc: string;
}

export interface ExpenseConsolidatedBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  employeeId: number;
  employeeFullName: string;
  consolidatedRequestsCount: number;
  totalRequestedAmount: number;
  totalVerifiedAmount: number;
  consolidatedNetBalance: number;
  status: string;
  consolidationReason: string;
  processedBy: string;
  createdAtUtc: string;
}

export interface ExtraordinaryExpenseAuthorizationDto {
  id: number;
  companyId: number;
  incidentFolio: string;
  tripFolio: string;
  employeeId: number;
  employeeFullName: string;
  expenseConcept: string;
  amountRequested: number;
  amountApproved: number;
  justification: string;
  locationHighway?: string;
  approvalStatus: string; 
  authorizedBy?: string;
  approvalDate?: string;
  createdAtUtc: string;
}

export interface ExpenseVoucherSummaryKpisDto {
  totalActiveRequests: number;
  pendingVerificationCount: number;
  pendingAccountingAuditCount: number;
  totalDisbursedMonth: number;
  totalVerifiedMonth: number;
  totalRefundBalance: number;
  extraordinaryPendingCount: number;
}

export interface CreateExpenseVoucherRequest {
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  purpose: string;
  destination: string;
  vehicleCode: string;
  tripFolio: string;
  requestedAmount: number;
  returnDate?: string;
  comments?: string;
}

export interface AddExpenseVoucherDetailRequest {
  expenseHeaderId: number;
  documentType: string;
  documentFolio: string;
  documentSeries?: string;
  fiscalUuid?: string;
  supplierRfc?: string;
  supplierName?: string;
  documentDate: string;
  expenseCategory: string;
  isTaxDeductible: boolean;
  subtotalAmount: number;
  vatPercentage: number;
  vatAmount: number;
  vatRetainedAmount: number;
  otherTaxesAmount: number;
  netTotalAmount: number;
  notes?: string;
}

export interface AuditExpenseVoucherDetailRequest {
  isApprovedByImmediateBoss: boolean;
  isApprovedByAccounting: boolean;
  authorizedAmount: number;
  auditorName: string;
  notes?: string;
}

export interface UploadDigitalAttachmentRequest {
  expenseHeaderId: number;
  voucherDetailId?: number;
  fileName: string;
  fileExtension: string;
  contentType: string;
  fileSizeBytes: number;
  attachmentCategory: string;
  base64Content?: string;
}

export interface ConsolidateExpenseRequestsPayload {
  employeeId: number;
  expenseHeaderIds: number[];
  consolidationReason: string;
  processedBy: string;
}
