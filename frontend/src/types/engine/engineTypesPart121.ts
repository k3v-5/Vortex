// Vortex ERP - Modular Engine Types Part 121
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { OperatorTripSettlementAuditCommentDto, OperatorTripSettlementDocumentHoldDto, OperatorTripSettlementExpenseDto, OperatorTripSettlementLineDto } from './engineTypesPart120';
import type { ProfitSharingReceiptItemDto } from './engineTypesPart122';

export interface OperatorTripSettlementDto {
  id: number;
  companyId: number;
  settlementFolio: string;
  settlementPeriodId: number;
  periodName: string;
  operatorId: number;
  operatorName: string;
  tractorId: number;
  tractorEconomicNumber: string;
  settlementType: string;
  status: string;
  settlementDateUtc: string;
  totalFreightAmount: number;
  totalLoadedKm: number;
  totalEmptyKm: number;
  grossPayAmount: number;
  totalBonusesAmount: number;
  totalAdvancesDeduction: number;
  totalExpensesDeduction: number;
  totalFuelExcessDeduction: number;
  totalOtherDeductions: number;
  netPayableAmount: number;
  currency: string;
  exchangeRate: number;
  bankAccount?: string;
  bankClabe?: string;
  bankCode?: string;
  hasDocumentHold: boolean;
  pendingDocumentHoldCount: number;
  authorizedBy?: string;
  authorizedDateUtc?: string;
  digitalStamp?: string;
  observations?: string;
  lines: OperatorTripSettlementLineDto[];
  expenses: OperatorTripSettlementExpenseDto[];
  documentHolds: OperatorTripSettlementDocumentHoldDto[];
  comments: OperatorTripSettlementAuditCommentDto[];
}

export interface CreateSettlementLineItem {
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
  isB1CrossBorder: boolean;
  trailerPlate?: string;
  actualFuelLiters: number;
  standardFuelLiters: number;
}

export interface CreateSettlementExpenseItem {
  conceptCode: string;
  conceptName: string;
  expenseCategory: string;
  amount: number;
  currency: string;
  hasProofVoucher: boolean;
  voucherNumberOrUuid?: string;
  vendorName?: string;
  isTaxDeductible: boolean;
  comments?: string;
}

export interface CreateSettlementDocumentHoldItem {
  tripAssignmentOrderId: number;
  tripFolio: string;
  documentType: string;
  documentDescription: string;
  retentionAmount: number;
  reasonOrNotes?: string;
}

export interface CalculateSettlementPreviewRequest {
  companyId: number;
  operatorId: number;
  tractorId: number;
  isB1CrossBorder: boolean;
  loadedKm: number;
  emptyKm: number;
  baseFreightAmount: number;
  actualFuelLiters: number;
  standardFuelLiters: number;
  dieselPricePerLiter: number;
  expenses: CreateSettlementExpenseItem[];
  documentHolds: CreateSettlementDocumentHoldItem[];
}

export interface CalculateSettlementPreviewResult {
  grossPayAmount: number;
  safetyBonusAmount: number;
  crossBorderBonusAmount: number;
  totalAdvancesDeduction: number;
  totalExpensesDeduction: number;
  fuelDeductionAmount: number;
  totalRetainedDocumentAmount: number;
  netPayableAmount: number;
  hasPendingPodHold: boolean;
  fuelExceededTolerance: boolean;
  fuelVariancePercent: number;
}

export interface CreateOperatorTripSettlementRequest {
  companyId: number;
  settlementPeriodId: number;
  operatorId: number;
  operatorName: string;
  tractorId: number;
  tractorEconomicNumber: string;
  settlementType: string;
  currency: string;
  exchangeRate: number;
  bankAccount?: string;
  bankClabe?: string;
  bankCode?: string;
  observations?: string;
  lines: CreateSettlementLineItem[];
  expenses: CreateSettlementExpenseItem[];
  documentHolds: CreateSettlementDocumentHoldItem[];
}

export interface AuthorizeOperatorTripSettlementRequest {
  settlementId: number;
  authorizingUser: string;
  authorizationToken?: string;
  notes?: string;
}

export interface MassSettlementProcessRequest {
  companyId: number;
  settlementPeriodId: number;
  assignmentOrderIds: number[];
  processedBy: string;
  comments?: string;
}

export interface MassSettlementProcessResult {
  processedCount: number;
  successCount: number;
  failedCount: number;
  totalDispersedAmount: number;
  generatedSettlementFolios: string[];
  errors: string[];
}

export interface CreateSettlementPeriodRequest {
  companyId: number;
  fiscalYear: number;
  month: number;
  periodNumber: number;
  periodType: string;
  periodName: string;
  startDateUtc: string;
  endDateUtc: string;
  cutoffDateUtc: string;
}

export interface AddSettlementCommentRequest {
  settlementId: number;
  commentType: string;
  commentText: string;
  authorUserName: string;
  authorRole?: string;
}

export interface ReleaseDocumentHoldRequest {
  documentHoldId: number;
  releasedBy: string;
  receivedBy?: string;
  notes?: string;
}

export interface GenerateNonFiscalLayoutRequest {
  companyId: number;
  settlementPeriodId: number;
  bankName: string;
  layoutFormat: string;
  generatedBy: string;
}

export interface ProfitSharingDashboardKpisDto {
  totalEmployeesCalculated: number;
  totalGrossPtuDistributed: number;
  totalPtuExemptAmount: number;
  totalIncomeTaxWithheld: number;
  totalNetPtuDispersed: number;
  pendingAuthorizationsCount: number;
  pendingMarbetesCount: number;
  totalAccruedProvisionsYtd: number;
}

export interface ProfitSharingReceiptDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  series: string;
  folio: number;
  folioNumber: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  departmentName: string;
  jobPosition: string;
  hireDate: string;
  terminationDate?: string;
  isActiveEmployee: boolean;
  dailyWage: number;
  monthlyWage: number;
  daysWorkedInYear: number;
  salariesEarnedInYear: number;
  ptuAmountByDays: number;
  ptuAmountBySalaries: number;
  rawPtuAmount: number;
  threeMonthsSalaryCap: number;
  threeYearsAveragePtuCap: number;
  appliedPtuCap: number;
  wasCapApplied: boolean;
  grossPtuPayable: number;
  exemptAmount: number;
  taxableAmount: number;
  withheldIncomeTax: number;
  otherDeductions: number;
  netPtuToPay: number;
  fiscalPaymentAmount: number;
  nonFiscalPaymentAmount: number;
  status: string;
  subStatus: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  authorizationTokenHmac?: string;
  bankLayoutFolio?: string;
  dispersedAtUtc?: string;
  marbeteFolio?: string;
  hasSignedPhysicalReceipt: boolean;
  fiscalUuid?: string;
  stampedAtUtc?: string;
  items: ProfitSharingReceiptItemDto[];
}
