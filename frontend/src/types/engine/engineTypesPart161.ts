// Vortex ERP - Modular Engine Types Part 161
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { PayrollPeriodType, PayrollReceiptStatus } from './engineTypesPart070';
import type { ConfrontaDifferenceType, CrossBorderPaymentStatus, PayrollRunStatus, VariabilityBiMonth } from './engineTypesPart160';

export interface PayrollRunHeaderDto {
  id: number;
  companyId: number;
  folio: string;
  fiscalYear: number;
  periodNumber: number;
  periodType: PayrollPeriodType;
  description: string;
  startDate: string;
  endDate: string;
  paymentDate: string;
  cutoffDate: string;
  status: PayrollRunStatus;
  totalEmployees: number;
  totalGrossSalary: number;
  totalTaxablePerceptions: number;
  totalExemptPerceptions: number;
  totalOtherPayments: number;
  totalIsrWithheld: number;
  totalImssWorkerWithheld: number;
  totalOtherDeductions: number;
  totalNetPayable: number;
  totalStatePayrollTax: number;
  isAuthorized: boolean;
  authorizedAtUtc?: string | null;
  authorizedBy?: string | null;
  authorizationNotes?: string | null;
  isDispersed: boolean;
  dispersedAtUtc?: string | null;
  bankingDispersalReference?: string | null;
  createdAtUtc: string;
}

export interface PayrollRunReceiptDto {
  id: number;
  payrollRunHeaderId: number;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  rfc: string;
  curp: string;
  nss: string;
  jobPosition: string;
  department: string;
  costCenterId?: number | null;
  baseDailySalary: number;
  integratedDailySalary: number;
  daysWorked: number;
  daysAbsence: number;
  daysIncapacity: number;
  regularSalaryAmount: number;
  overtimeAmount: number;
  sundayBonusAmount: number;
  holidayBonusAmount: number;
  productivityBonusAmount: number;
  otherPerceptionsAmount: number;
  grossPerceptionsTotal: number;
  isrWithheld: number;
  imssWorkerQuota: number;
  infonavitAmortization: number;
  fonacotWithheld: number;
  alimonyWithheld: number;
  scheduledDeductionsWithheld: number;
  totalDeductions: number;
  employmentSubsidy: number;
  netPayableAmount: number;
  status: PayrollReceiptStatus;
  cfdiUuid?: string | null;
  stampedAtUtc?: string | null;
  bankName?: string | null;
  bankClabe?: string | null;
  isDispersed: boolean;
}

export interface PayrollImssVariabilityRecordDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  biMonth: VariabilityBiMonth;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  nss: string;
  fixedBaseDailySalary: number;
  seniorityFactor: number;
  fixedSbc: number;
  variablePerceptionsTotal: number;
  daysWorkedInBiMonth: number;
  averageDailyVariableAmount: number;
  calculatedTotalSbc: number;
  cappedSbcApplied: number;
  previousSbc: number;
  sbcVarianceDelta: number;
  isApproved: boolean;
  approvedAtUtc?: string | null;
  approvedBy?: string | null;
  isNotifiedToImssIdse: boolean;
  idseFolioLote?: string | null;
}

export interface PayrollSuaInfonavitConfrontaDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  monthNumber: number;
  employerRegistrationNumber: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  nss: string;
  infonavitCreditNumber?: string | null;
  internalPayrollAmount: number;
  suaEmittedAmount: number;
  imssCedulaAmount: number;
  infonavitEbaAmount: number;
  netDifferenceAmount: number;
  differenceType: ConfrontaDifferenceType;
  explanationNotes: string;
  isResolved: boolean;
  resolvedAtUtc?: string | null;
  resolvedBy?: string | null;
}

export interface StatePayrollTaxConfigDto {
  id: number;
  companyId: number;
  stateCode: string;
  stateName: string;
  taxRatePercentage: number;
  surchargeOrEcologicalRatePercentage: number;
  totalEffectiveRate: number;
  allowsExemptBonuses: boolean;
  legalTreasuryKey: string;
  isActive: boolean;
}

export interface CrossBorderPayrollBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  fiscalYear: number;
  periodNumber: number;
  description: string;
  exchangeRateUsdMxn: number;
  totalDriversCount: number;
  totalGrossUsd: number;
  totalGrossMxnEquivalent: number;
  totalWithholdingUsd: number;
  totalNetPayableUsd: number;
  paymentStatus: CrossBorderPaymentStatus;
  achPaymentBatchReference?: string | null;
  createdAtUtc: string;
}

export interface OperatorSalaryBandCategoryDto {
  id: number;
  companyId: number;
  categoryCode: string;
  categoryName: string;
  operationType: string;
  baseSalaryWeekly: number;
  guaranteedDailyRate: number;
  ratePerKilometer: number;
  performanceFuelBonusTarget: number;
  fuelBonusAmountPerTarget: number;
  isActive: boolean;
}

export interface PayrollCostCenterItemDto {
  id: number;
  companyId: number;
  costCenterCode: string;
  costCenterName: string;
  departmentCode: string;
  totalPerceptionsAllocated: number;
  totalDeductionsAllocated: number;
  totalNetAllocated: number;
  accountingLedgerAccount: string;
  isActive: boolean;
}

export interface CreatePayrollRunPayload {
  fiscalYear: number;
  periodNumber: number;
  periodType: number;
  description: string;
  startDate: string;
  endDate: string;
  paymentDate: string;
  cutoffDate: string;
}

export interface CalculatePayrollRunPayload {
  runHeaderId: number;
  stateCode?: string;
  umaValue?: number;
}

export interface AuthorizePayrollRunPayload {
  runHeaderId: number;
  authorizedBy: string;
  authorizationNotes: string;
}

export interface DispersePayrollRunPayload {
  runHeaderId: number;
  bankingDispersalReference: string;
}

export interface CalculateVariabilityPayload {
  fiscalYear: number;
  biMonth: number;
  umaDailyValue?: number;
}

export interface ImportSuaConfrontaPayload {
  fiscalYear: number;
  monthNumber: number;
  employerRegistrationNumber: string;
  items: {
    employeeId: number;
    employeeNumber: string;
    employeeName: string;
    nss: string;
    infonavitCreditNumber?: string | null;
    internalPayrollAmount: number;
    suaEmittedAmount: number;
    imssCedulaAmount: number;
    infonavitEbaAmount: number;
    explanationNotes: string;
  }[];
}

export interface UpsertStateTaxConfigPayload {
  stateCode: string;
  stateName: string;
  taxRatePercentage: number;
  surchargeOrEcologicalRatePercentage: number;
  allowsExemptBonuses: boolean;
  legalTreasuryKey: string;
}
