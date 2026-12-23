// Vortex ERP - Modular Engine Types Part 71
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { PayrollDeductionTypeSat, PayrollPerceptionTypeSat, PayrollPeriodStatus, PayrollPeriodType, PayrollReceiptStatus } from './engineTypesPart070';

export interface PayrollEnginePeriodDto {
  id: number;
  companyId: number;
  periodCode: string;
  fiscalYear: number;
  periodNumber: number;
  periodType: PayrollPeriodType;
  startDateUtc: string;
  endDateUtc: string;
  paymentDateUtc: string;
  daysCount: number;
  status: PayrollPeriodStatus;
  totalGrossPerceptions: number;
  totalDeductions: number;
  totalNetDisbursed: number;
  totalEmployeesCount: number;
  authorizedByUser?: string;
  authorizedDateUtc?: string;
  secondAuthorizedByUser?: string;
  secondAuthorizedDateUtc?: string;
  digitalAuthorizationSealSha256?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreatePayrollEnginePeriodRequest {
  periodCode: string;
  fiscalYear: number;
  periodNumber: number;
  periodType: PayrollPeriodType;
  startDateUtc: string;
  endDateUtc: string;
  paymentDateUtc: string;
  notes?: string;
}

export interface AuthorizePayrollEnginePeriodRequest {
  authorizedByUser: string;
  secondAuthorizedByUser?: string;
}

export interface PayrollEngineReceiptPerceptionItemDto {
  id: number;
  payrollReceiptId: number;
  perceptionCode: string;
  satPerceptionKey: string;
  description: string;
  totalAmount: number;
  taxableAmount: number;
  exemptAmount: number;
  accountingAccountCode: string;
}

export interface PayrollEngineReceiptDeductionItemDto {
  id: number;
  payrollReceiptId: number;
  deductionCode: string;
  satDeductionKey: string;
  description: string;
  amount: number;
  accountingAccountCode: string;
}

export interface PayrollEngineReceiptDto {
  id: number;
  companyId: number;
  payrollPeriodId: number;
  receiptFolio: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  employeeRfc: string;
  employeeCurp: string;
  employeeNss: string;
  jobPosition: string;
  department: string;
  dailySalary: number;
  integratedDailySalarySbc: number;
  daysWorked: number;
  daysIncurredAbsence: number;
  totalGrossPerceptions: number;
  totalTaxablePerceptions: number;
  totalExemptPerceptions: number;
  totalDeductions: number;
  totalTaxWithheldIsr: number;
  employmentSubsidyApplied: number;
  socialSecurityEmployeeWithheldImss: number;
  netSalaryToPay: number;
  socialSecurityEmployerContributionImss: number;
  infonavitEmployerContribution: number;
  statePayrollTaxAmount: number;
  totalCompanyLaborCost: number;
  bankName: string;
  bankClabe: string;
  dispersionReference: string;
  status: PayrollReceiptStatus;
  fiscalUuid?: string;
  stampedDateTimeUtc?: string;
  pacProviderName?: string;
  digitalSealCfd?: string;
  digitalSealSat?: string;
  originalChainSha256?: string;
  createdAtUtc: string;
  perceptions: PayrollEngineReceiptPerceptionItemDto[];
  deductions: PayrollEngineReceiptDeductionItemDto[];
}

export interface CalculatePayrollEngineReceiptRequest {
  payrollPeriodId: number;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  employeeRfc: string;
  employeeCurp: string;
  employeeNss: string;
  jobPosition: string;
  department: string;
  dailySalary: number;
  yearsSeniority: number;
  daysWorked: number;
  bankName: string;
  bankClabe: string;
  additionalBonuses: number;
  overtimePay: number;
  additionalDeductions: number;
}

export interface PayrollEnginePerceptionCatalogDto {
  id: number;
  companyId: number;
  code: string;
  satKey: string;
  name: string;
  category: PayrollPerceptionTypeSat;
  isTaxable: boolean;
  umaExemptCap: number;
  defaultAccountingAccount: string;
  isActive: boolean;
}

export interface CreatePayrollEnginePerceptionRequest {
  code: string;
  satKey: string;
  name: string;
  category: PayrollPerceptionTypeSat;
  isTaxable: boolean;
  umaExemptCap: number;
  defaultAccountingAccount: string;
}

export interface PayrollEngineDeductionCatalogDto {
  id: number;
  companyId: number;
  code: string;
  satKey: string;
  name: string;
  category: PayrollDeductionTypeSat;
  defaultAccountingAccount: string;
  isActive: boolean;
}

export interface CreatePayrollEngineDeductionRequest {
  code: string;
  satKey: string;
  name: string;
  category: PayrollDeductionTypeSat;
  defaultAccountingAccount: string;
}

export interface PayrollEngineGrossNetSimulationRequest {
  targetAmount: number;
  isNetTarget: boolean;
  periodType: PayrollPeriodType;
  yearsSeniority: number;
}

export interface PayrollEngineGrossNetSimulationResponse {
  grossSalary: number;
  sbc: number;
  isrWithheld: number;
  employmentSubsidy: number;
  employeeImss: number;
  netSalary: number;
  employerImss: number;
  stateTax: number;
  totalEmployerCost: number;
}

export interface StampPayrollEngineReceiptResponse {
  receiptId: number;
  receiptFolio: string;
  fiscalUuid: string;
  stampedDateTimeUtc: string;
  pacProvider: string;
  digitalSealCfd: string;
  digitalSealSat: string;
  originalChainSha256: string;
}

export interface PayrollEngineDashboardSummaryDto {
  companyId: number;
  activePeriodsCount: number;
  totalEmployeesInPayroll: number;
  totalGrossPerceptionsDisbursed: number;
  totalIsrWithheld: number;
  totalImssEmployerEmployee: number;
  totalNetDisbursed: number;
  stampedReceiptsCount: number;
  pendingApprovalReceiptsCount: number;
}

export interface WorkshopTaskSparePartRequirementDto {
  id: number;
  workshopStandardTaskId: number;
  productPartId: number;
  partCode: string;
  partDescription: string;
  quantityRequired: number;
  unitOfMeasure: string;
  estimatedUnitCost: number;
}

export interface CreateWorkshopTaskSparePartRequirementRequest {
  productPartId: number;
  partCode: string;
  partDescription: string;
  quantityRequired: number;
  unitOfMeasure: string;
  estimatedUnitCost: number;
}

export interface WorkshopStandardTaskDto {
  id: number;
  companyId: number;
  maintenanceRoutinePlanId?: number;
  taskCode: string;
  taskName: string;
  specialtyCategory: string;
  description: string;
  standardMinutes: number;
  standardLaborRatePerHour: number;
  requiresSpareParts: boolean;
  isMandatorySecurityPoint: boolean;
  isActive: boolean;
  requiredParts: WorkshopTaskSparePartRequirementDto[];
}
