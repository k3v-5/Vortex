// Vortex ERP - Modular Engine Types Part 110
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AuthorizeIdleUnitDispatchDto {
  recordId: number;
  authorizedBy: string;
  remarks: string;
}

export interface FixedAssetKpiSummaryDto {
  totalAssetsTracked: number;
  operationalAssetsCount: number;
  idleAssetsCount: number;
  totalMoiValue: number;
  totalAccumulatedDepreciation: number;
  monthlyDepreciationExpense: number;
  totalDisposalInvoicesYtd: number;
  totalDisposalSalesAmount: number;
  totalAccountingGainLoss: number;
}

export interface YearEndBonusCalculationDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  jobPosition: string;
  hireDate: string;
  dailySalary: number;
  integratedSalarySbc: number;
  daysWorkedInYear: number;
  statutoryBonusDays: number;
  proportionalBonusDays: number;
  grossBonusAmountFiscal: number;
  exemptAmountUmas: number;
  taxableAmount: number;
  withheldIsrAmount: number;
  netFiscalBonusPayable: number;
  nonFiscalBonusAmount: number;
  totalNetBonusPayable: number;
  paymentStatus: string;
  disbursementDateUtc?: string | null;
  bankAccountOrClabe: string;
  bankName: string;
  treasuryDisbursementFolio: string;
  fiscalUuid: string;
  stampedAtUtc?: string | null;
  notes: string;
  createdAtUtc: string;
}

export interface CalculateYearEndBonusRequest {
  fiscalYear: number;
  employeeId?: number | null;
  overrideStatutoryBonusDays?: number | null;
  notes?: string | null;
}

export interface AdjustYearEndBonusRecordRequest {
  recordId: number;
  daysWorkedInYear: number;
  dailySalary: number;
  nonFiscalBonusAmount: number;
  reason: string;
}

export interface DisburseYearEndBonusBatchRequest {
  fiscalYear: number;
  recordIds: number[];
  paymentMethod: string;
  approvalToken?: string | null;
}

export interface PtuProfitSharingCalculationDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  daysWorkedInFiscalYear: number;
  annualAccruedSalary: number;
  ptuPortionDaysFactor: number;
  ptuPortionSalaryFactor: number;
  rawPtuAmount: number;
  threeMonthsSalaryCap: number;
  threeYearsPtuAverageCap: number;
  finalCappedPtuAmount: number;
  exemptAmountUmas: number;
  taxableAmount: number;
  withheldIsrAmount: number;
  netPtuPayable: number;
  paymentStatus: string;
  disbursementDateUtc?: string | null;
  bankAccountOrClabe: string;
  treasuryDisbursementFolio: string;
  fiscalUuid: string;
  stampedAtUtc?: string | null;
  remarks: string;
  createdAtUtc: string;
}

export interface CalculatePtuBatchRequest {
  fiscalYear: number;
  totalDistributablePtuAmount: number;
  notes?: string | null;
}

export interface AdjustPtuRecordRequest {
  recordId: number;
  daysWorkedInFiscalYear: number;
  annualAccruedSalary: number;
  reason: string;
}

export interface DisbursePtuBatchRequest {
  fiscalYear: number;
  recordIds: number[];
  approvalToken?: string | null;
}

export interface EmployeeCourtOrderedAlimonyDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  courtOrderNumber: string;
  familyCourtName: string;
  beneficiaryName: string;
  discountType: string;
  discountPercentage: number;
  fixedDiscountAmount: number;
  applyToOrdinaries: boolean;
  applyToBonusAndPtu: boolean;
  payInCash: boolean;
  beneficiaryBankName: string;
  beneficiaryAccountNumber: string;
  beneficiaryClabe: string;
  status: string;
  observations: string;
  createdAtUtc: string;
}

export interface RegisterCourtOrderedAlimonyRequest {
  employeeId: number;
  courtOrderNumber: string;
  familyCourtName: string;
  beneficiaryName: string;
  discountType: string;
  discountPercentage: number;
  fixedDiscountAmount: number;
  applyToOrdinaries: boolean;
  applyToBonusAndPtu: boolean;
  payInCash: boolean;
  beneficiaryBankName: string;
  beneficiaryAccountNumber: string;
  beneficiaryClabe: string;
  observations?: string | null;
  approvalToken?: string | null;
}

export interface UpdateCourtOrderedAlimonyStatusRequest {
  alimonyId: number;
  status: string;
  reason: string;
  approvalToken?: string | null;
}

export interface EmployeeFonacotCreditDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  creditNumber: string;
  monthlyRetentionAmount: number;
  periodRetentionAmount: number;
  totalCreditAmount: number;
  outstandingBalance: number;
  totalTermsMonths: number;
  monthsPaid: number;
  status: string;
  remarks: string;
  createdAtUtc: string;
}

export interface RegisterFonacotCreditRequest {
  employeeId: number;
  creditNumber: string;
  monthlyRetentionAmount: number;
  totalCreditAmount: number;
  totalTermsMonths: number;
  remarks?: string | null;
}

export interface FonacotLayoutBatchImportDto {
  id: number;
  companyId: number;
  batchFolio: string;
  year: number;
  month: number;
  totalCreditsCount: number;
  totalBilledByFonacot: number;
  totalWithheldByPayroll: number;
  discrepancyAmount: number;
  discrepancyStatus: string;
  fileName: string;
  status: string;
  createdAtUtc: string;
}

export interface ImportFonacotLayoutBatchRequest {
  year: number;
  month: number;
  fileName: string;
  totalBilledByFonacot: number;
  totalCreditsCount: number;
}

export interface PayrollLaborLiabilityProvisionRuleDto {
  id: number;
  companyId: number;
  provisionCode: string;
  name: string;
  description: string;
  monthlyAccrualPercentage: number;
  debitAccountingAccountId?: number | null;
  creditAccountingAccountId?: number | null;
  accountingAccountCode: string;
  liabilityAccountCode: string;
  departmentScope: string;
  autoGenerateMonthlyLedgerPolicy: boolean;
  status: string;
  createdAtUtc: string;
}

export interface CreatePayrollProvisionRuleRequest {
  provisionCode: string;
  name: string;
  description?: string | null;
  monthlyAccrualPercentage: number;
  accountingAccountCode?: string | null;
  liabilityAccountCode?: string | null;
  departmentScope: string;
  autoGenerateMonthlyLedgerPolicy: boolean;
}
