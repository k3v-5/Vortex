// Vortex ERP - Modular Engine Types Part 114
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface IndividualBonusDeductionAdjustmentDto {
  id: number;
  companyId: number;
  scheduledBonusDeductionId: number;
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  adjustmentType: string;
  adjustmentAmount: number;
  previousBalance: number;
  newBalance: number;
  payrollPeriodId?: number;
  periodCode: string;
  reason: string;
  authorizedBy: string;
  authorizedAtUtc: string;
  status: string;
}

export interface ApplyIndividualAdjustmentRequest {
  scheduledBonusDeductionId: number;
  adjustmentType: string;
  adjustmentAmount: number;
  payrollPeriodId?: number;
  periodCode: string;
  reason: string;
  authorizedBy: string;
  hmacToken?: string;
}

export interface PayrollConceptLayoutBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  payrollPeriodId: number;
  periodCode: string;
  fileName: string;
  layoutType: string;
  totalRows: number;
  validRows: number;
  errorRows: number;
  totalAmountPerceptions: number;
  totalAmountDeductions: number;
  status: string;
  validationNotes?: string;
  createdAtUtc: string;
}

export interface PayrollConceptLayoutItemDto {
  id: number;
  batchId: number;
  rowNumber: number;
  employeeCode: string;
  employeeFullName?: string;
  conceptCode: string;
  conceptName?: string;
  conceptType: string;
  amount: number;
  hoursOrDays: number;
  reference?: string;
  isValid: boolean;
  errorMessage?: string;
}

export interface ProcessPayrollLayoutRequest {
  payrollPeriodId: number;
  periodCode: string;
  fileName: string;
  layoutType: string;
  rows: ProcessPayrollLayoutRowItem[];
}

export interface ProcessPayrollLayoutRowItem {
  rowNumber: number;
  employeeCode: string;
  employeeFullName?: string;
  conceptCode: string;
  conceptName?: string;
  conceptType: string;
  amount: number;
  hoursOrDays: number;
  reference?: string;
}

export interface NonFiscalPayrollTreasuryDisbursementDto {
  id: number;
  companyId: number;
  folio: string;
  payrollPeriodId: number;
  periodCode: string;
  disbursementDate: string;
  totalAmount: number;
  bankAccountId?: number;
  bankAccountNumber: string;
  paymentMethod: string;
  disbursementStatus: string;
  disbursedBy: string;
  disbursedAtUtc?: string;
  comments?: string;
}

export interface CreateNonFiscalTreasuryDisbursementRequest {
  payrollPeriodId: number;
  periodCode: string;
  disbursementDate: string;
  totalAmount: number;
  bankAccountId?: number;
  bankAccountNumber: string;
  paymentMethod: string;
  disbursedBy: string;
  comments?: string;
}

export interface NonFiscalPayrollAccountPayableDto {
  id: number;
  companyId: number;
  folio: string;
  payrollPeriodId: number;
  periodCode: string;
  beneficiaryName: string;
  accountingAccountId: number;
  accountingAccountCode: string;
  concept: string;
  totalAmount: number;
  dueDate: string;
  status: string;
  hmacSignature?: string;
}

export interface DepartmentPayrollSummaryDto {
  departmentName: string;
  totalEmployees: number;
  totalPerceptions: number;
  totalDeductions: number;
  netPayable: number;
  totalHoursOvertime: number;
  totalAbsences: number;
}

export interface CostCenterPayrollSummaryDto {
  costCenterCode: string;
  costCenterName: string;
  totalEmployees: number;
  directLaborAmount: number;
  indirectLaborAmount: number;
  totalCost: number;
}

export interface PayrollIncidentsKpiSummaryDto {
  activeIncidentTypes: number;
  scheduledDeductionsActive: number;
  totalScheduledBalanceOutstanding: number;
  totalLayoutBatchesProcessed: number;
  totalNonFiscalDisbursedMonth: number;
  pendingIncidentApprovalsCount: number;
}

export interface EmployeeTerminationCauseDto {
  id: number;
  companyId: number;
  code: string;
  description: string;
  legalBasisLft: string;
  isVoluntaryResignation: boolean;
  requiresSeveranceIndemnity: boolean;
  requiresSeniorityPremium: boolean;
  isActive: boolean;
  status: string;
}

export interface CreateEmployeeTerminationCauseRequest {
  code: string;
  description: string;
  legalBasisLft: string;
  isVoluntaryResignation: boolean;
  requiresSeveranceIndemnity: boolean;
  requiresSeniorityPremium: boolean;
}

export interface EmployeeTerminationRequestDto {
  id: number;
  companyId: number;
  folio: string;
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  departmentName: string;
  positionTitle: string;
  hireDate: string;
  terminationDate: string;
  terminationCauseId: number;
  terminationCauseName: string;
  resignationLetterProof: string;
  assetsReturned: boolean;
  assetsChecklistNotes: string;
  supervisorApprovalStatus: string;
  supervisorApprovedBy?: string;
  supervisorApprovedAtUtc?: string;
  hrApprovalStatus: string;
  hrApprovedBy?: string;
  hrApprovedAtUtc?: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateEmployeeTerminationRequest {
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  departmentName: string;
  positionTitle: string;
  hireDate: string;
  terminationDate: string;
  terminationCauseId: number;
  resignationLetterProof: string;
  assetsReturned: boolean;
  assetsChecklistNotes: string;
}

export interface AuthorizeEmployeeTerminationRequest {
  requestId: number;
  approvalType: string;
  approvedBy: string;
  comments?: string;
}

export interface SeveranceSettlementConceptItemDto {
  id: number;
  companyId: number;
  severanceSettlementId: number;
  conceptCode: string;
  conceptName: string;
  satConceptCode: string;
  conceptType: string;
  unitsOrDays: number;
  amount: number;
  taxableAmount: number;
  exemptAmount: number;
  isFiscal: boolean;
  notes: string;
}
