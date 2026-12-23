// Vortex ERP - Modular Engine Types Part 115
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { SeveranceSettlementConceptItemDto } from './engineTypesPart114';

export interface PayrollEmployeeSeveranceDto {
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
  yearsOfService: number;
  dailySalary: number;
  integratedDailySalary: number;
  monthlySalary: number;
  terminationCauseId: number;
  terminationCauseName: string;
  isFullSeveranceIndemnity: boolean;
  workedDaysInPeriod: number;
  pendingSalaryAmount: number;
  proportionalAguinaldoDays: number;
  proportionalAguinaldoAmount: number;
  proportionalVacationDays: number;
  proportionalVacationAmount: number;
  proportionalVacationPremiumAmount: number;
  constitutionalIndemnityAmount: number;
  twentyDaysPerYearAmount: number;
  seniorityPremiumAmount: number;
  otherCompensationsAmount: number;
  totalGrossPerceptions: number;
  exemptPerceptions: number;
  taxablePerceptions: number;
  isrOrdinaryRetained: number;
  isrSeveranceRetained: number;
  imssEmployeeDeduction: number;
  infonavitPendingDeduction: number;
  scheduledLoansDeduction: number;
  otherDeductionsAmount: number;
  totalDeductions: number;
  netFiscalPayable: number;
  netNonFiscalPayable: number;
  totalNetPayable: number;
  isStampedCfdi: boolean;
  fiscalUuid?: string;
  stampedAtUtc?: string;
  pacProvider?: string;
  cfdiXmlUrl?: string;
  hmacAuthorizationToken?: string;
  authorizedBy?: string;
  authorizedAtUtc?: string;
  laborConciliationRatificationFolio?: string;
  settlementStatus: string;
  createdAtUtc: string;
  conceptItems: SeveranceSettlementConceptItemDto[];
}

export interface CalculateEmployeeSeveranceRequest {
  employeeId: number;
  employeeCode: string;
  employeeFullName: string;
  departmentName: string;
  positionTitle: string;
  hireDate: string;
  terminationDate: string;
  dailySalary: number;
  integratedDailySalary: number;
  terminationCauseId: number;
  isFullSeveranceIndemnity: boolean;
  workedDaysInPeriod: number;
  scheduledLoansDeduction: number;
  otherDeductionsAmount: number;
  nonFiscalCompensationBonus: number;
  laborConciliationRatificationFolio?: string;
}

export interface AuthorizeEmployeeSeveranceRequest {
  settlementId: number;
  authorizedBy: string;
  hmacToken?: string;
  laborConciliationFolio?: string;
}

export interface StampSeveranceSettlementRequest {
  settlementId: number;
  pacProvider: string;
}

export interface AddSeveranceConceptItemRequest {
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

export interface SeveranceTreasuryDisbursementDto {
  id: number;
  companyId: number;
  disbursementFolio: string;
  severanceSettlementId: number;
  settlementFolio: string;
  employeeId: number;
  employeeFullName: string;
  amountDisbursed: number;
  disbursementType: string;
  paymentMethod: string;
  bankAccountSource: string;
  employeeDestinationClabe: string;
  speiTrackingKey: string;
  disbursementDate: string;
  disbursedBy: string;
  status: string;
}

export interface CreateSeveranceDisbursementRequest {
  severanceSettlementId: number;
  disbursementType: string;
  paymentMethod: string;
  bankAccountSource: string;
  employeeDestinationClabe: string;
  disbursedBy: string;
}

export interface SeveranceEmployerObligationItemDto {
  id: number;
  companyId: number;
  severanceSettlementId: number;
  settlementFolio: string;
  employeeId: number;
  employeeFullName: string;
  obligationCode: string;
  obligationName: string;
  baseAmount: number;
  contributionPercentage: number;
  totalAmount: number;
  status: string;
}

export interface SeveranceKpiSummaryDto {
  totalSettlementsCalculated: number;
  totalSettlementsAuthorized: number;
  totalSettlementsDisbursed: number;
  totalSettlementsStamped: number;
  totalDisbursedFiscalAmount: number;
  totalDisbursedNonFiscalAmount: number;
  totalRetainedIsrAmount: number;
  pendingTerminationRequestsCount: number;
}

export interface SeveranceDepartmentSummaryDto {
  departmentName: string;
  totalEmployeesSettled: number;
  totalPerceptions: number;
  totalIndemnities: number;
  totalDeductions: number;
  netDisbursedAmount: number;
}

export interface SeverancePayrollListReportDto {
  id: number;
  folio: string;
  employeeCode: string;
  employeeFullName: string;
  departmentName: string;
  positionTitle: string;
  hireDate: string;
  terminationDate: string;
  yearsOfService: number;
  dailySalary: number;
  isFullSeveranceIndemnity: boolean;
  ordinaryPerceptionsAmount: number;
  indemnityPerceptionsAmount: number;
  totalPerceptionsAmount: number;
  ordinaryIsrRetained: number;
  severanceIsrRetained: number;
  totalDeductionsAmount: number;
  netPayableAmount: number;
  settlementStatus: string;
  isStampedCfdi: boolean;
  fiscalUuid?: string;
}

export interface SavingsContributionRecordDto {
  id: number;
  companyId: number;
  contributionFolio: string;
  savingsAccountId: number;
  employeeId: number;
  employeeFullName: string;
  contributionType: string;
  requestedAmount: number;
  authorizedAmount: number;
  employerMatchAmount: number;
  totalContributionAmount: number;
  contributionDateUtc: string;
  status: string;
  notes?: string;
  authorizedBy?: string;
  authorizedDateUtc?: string;
}

export interface CreateSavingsContributionRequest {
  savingsAccountId: number;
  employeeId: number;
  contributionType: string;
  requestedAmount: number;
  monthlySalary: number;
  umaDailyValue: number;
  notes?: string;
}

export interface AuthorizeSavingsContributionRequest {
  contributionId: number;
  authorizedAmount: number;
  approvedBy: string;
  approvalNotes?: string;
}

export interface BatchAuthorizeContributionsRequest {
  contributionIds: number[];
  approvedBy: string;
}
