// Vortex ERP - Modular Engine Types Part 160
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AnnualBonusEmployeeReceiptDto {
  id: number;
  companyId: number;
  batchId: number;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  rfc: string;
  curp: string;
  seniorityYears: number;
  daysWorkedInYear: number;
  daysAbsenceUnexcused: number;
  eligibleDays: number;
  dailyBaseSalary: number;
  integratedDailySalary: number;
  contractBonusDays: number;
  grossBonusAmount: number;
  exemptBonusAmount: number;
  taxableBonusAmount: number;
  calculatedIsr: number;
  adjustmentAmount: number;
  adjustmentReason?: string | null;
  netBonusAmount: number;
  status: string;
  cfdiReceiptUuid?: string | null;
}

export interface CalculateBonusBatchRequest {
  fiscalYear: number;
  calculationType: number; 
  cutoffDate: string;
  notes?: string | null;
}

export interface AdjustBonusReceiptRequest {
  receiptId: number;
  adjustmentAmount: number;
  adjustmentReason: string;
}

export interface EmploymentSeveranceSettlementDto {
  id: number;
  companyId: number;
  settlementFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  department: string;
  jobTitle: string;
  hireDate: string;
  terminationDate: string;
  reason: string;
  baseDailySalary: number;
  integratedDailySalary: number;
  seniorityYears: number;
  seniorityDays: number;
  proportionalBonusAmount: number;
  proportionalVacationAmount: number;
  proportionalVacationPremiumAmount: number;
  constitutionalIndemnityAmount: number;
  seniorityPremiumAmount: number;
  twentyDaysPerYearAmount: number;
  otherPerceptionsAmount: number;
  totalGrossAmount: number;
  taxableAmount: number;
  exemptAmount: number;
  isrSettlementWithheld: number;
  loansOrDamagesDeduction: number;
  totalDeductionsAmount: number;
  netPayableAmount: number;
  paymentDate?: string | null;
  bankDispersalReference?: string | null;
  status: string;
  legalRatificationAuthority?: string | null;
  ratificationActNumber?: string | null;
  hasRatificationAct: boolean;
  notes?: string | null;
}

export interface CalculateSeveranceRequest {
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  department: string;
  jobTitle: string;
  hireDate: string;
  terminationDate: string;
  reason: number; 
  baseDailySalary: number;
  integratedDailySalary: number;
  loansOrDamagesDeduction: number;
  notes?: string | null;
}

export interface ApproveSeveranceRequest {
  settlementId: number;
  approvedBy: string;
  legalAuthority?: string | null;
  ratificationActNumber?: string | null;
}

export interface DisperseSeveranceRequest {
  settlementId: number;
  bankDispersalReference: string;
}

export interface PayrollScheduledDeductionDto {
  id: number;
  companyId: number;
  deductionCode: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  deductionType: string;
  description: string;
  totalDebtAmount: number;
  balanceRemaining: number;
  scheduledPeriodAmount: number;
  frequency: string;
  totalPeriods: number;
  periodsPaid: number;
  isActive: boolean;
  priorityOrder: number;
  startDate: string;
  endDate?: string | null;
}

export interface UpdateDeductionBalanceRequest {
  deductionId: number;
  newBalance: number;
  scheduledPeriodAmount: number;
}

export interface ChildSupportAlimonyRetentionDto {
  id: number;
  companyId: number;
  retentionFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  judicialCourtNumber: string;
  courtCaseNumber: string;
  beneficiaryName: string;
  beneficiaryRfc?: string | null;
  beneficiaryBankName: string;
  beneficiaryClabe: string;
  retentionType: string;
  percentageOrAmount: number;
  deductFromAnnualBonus: boolean;
  deductFromSeverance: boolean;
  isActive: boolean;
}

export interface CreateAlimonyRetentionRequest {
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  judicialCourtNumber: string;
  courtCaseNumber: string;
  beneficiaryName: string;
  beneficiaryRfc?: string | null;
  beneficiaryBankName: string;
  beneficiaryClabe: string;
  retentionType: number;
  percentageOrAmount: number;
  deductFromAnnualBonus: boolean;
  deductFromSeverance: boolean;
}

export interface PayrollFonacotCreditDto {
  id: number;
  companyId: number;
  layoutBatchNumber: string;
  creditNumber: string;
  fonacotWorkerId: string;
  rfc: string;
  employeeName: string;
  employeeId?: number | null;
  monthlyRetentionFee: number;
  realWithheldFee: number;
  termMonths: number;
  installmentsPaid: number;
  totalDebt: number;
  totalPaid: number;
  status: string;
}

export interface ImportFonacotLayoutRequest {
  layoutBatchNumber: string;
  items: {
    creditNumber: string;
    fonacotWorkerId: string;
    rfc: string;
    employeeName: string;
    employeeId?: number | null;
    monthlyRetentionFee: number;
    termMonths: number;
    installmentsPaid: number;
    totalDebt: number;
  }[];
}

export interface SeniorityBenefitMatrixDto {
  id: number;
  companyId: number;
  seniorityYears: number;
  vacationDays: number;
  vacationPremiumPercentage: number;
  bonusDays: number;
  integrationFactor: number;
  effectiveDateFrom: string;
  effectiveDateTo?: string | null;
  isProgressive: boolean;
}

export type PayrollRunStatus = 'Borrador' | 'Calculado' | 'Autorizado' | 'Timbrado' | 'Dispersado' | 'Cancelado';

export type VariabilityBiMonth = 'EneFeb' | 'MarAbr' | 'MayJun' | 'JulAgo' | 'SepOct' | 'NovDic';

export type ConfrontaDifferenceType = 'Coincidente' | 'DiferenciaDias' | 'DiferenciaSbc' | 'TrabajadorFaltante' | 'DiferenciaAmortizacionInfonavit' | 'DiferenciaCuotaObreroPatronal';

export type CrossBorderPaymentStatus = 'Pendiente' | 'LayoutGenerado' | 'DispersadoAch' | 'Rechazado';

export interface PayrollRunKpiSummaryDto {
  totalOrdinaryPayrollMonth: number;
  totalActiveEmployeesInRun: number;
  stampedCfdiPercentage: number;
  totalStateTaxAccrued: number;
  totalImssVariabilityAdjusted: number;
  unresolvedSuaDifferencesCount: number;
  crossBorderDispersalUsd: number;
}
