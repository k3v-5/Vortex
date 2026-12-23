// Vortex ERP - Modular Engine Types Part 51
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { IncidentCategory, IncidentStatus } from './engineTypesPart050';

export interface WorkIncidentTypeDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  description?: string | null;
  category: IncidentCategory;
  categoryName: string;
  affectsPayrollAttendance: boolean;
  requiresJustificationFile: boolean;
  isActive: boolean;
}

export interface CreateWorkIncidentTypeRequest {
  companyId: number;
  code: string;
  name: string;
  description?: string | null;
  category: IncidentCategory;
  affectsPayrollAttendance: boolean;
  requiresJustificationFile: boolean;
}

export interface EmployeeWorkIncidentDto {
  id: number;
  companyId: number;
  folio: string;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  employeePosition?: string | null;
  incidentTypeId: number;
  incidentTypeCode: string;
  incidentTypeName: string;
  incidentDate: string;
  incidentEndDate?: string | null;
  daysCount: number;
  supervisorNotes?: string | null;
  justificationEvidenceUrl?: string | null;
  status: IncidentStatus;
  statusName: string;
  authorizedBy?: string | null;
  authorizedAtUtc?: string | null;
}

export interface CreateEmployeeWorkIncidentRequest {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  employeePosition?: string | null;
  incidentTypeId: number;
  incidentDate: string;
  incidentEndDate?: string | null;
  daysCount: number;
  supervisorNotes?: string | null;
  justificationEvidenceUrl?: string | null;
}

export interface ApproveEmployeeWorkIncidentRequest {
  incidentId: number;
  companyId: number;
  authorizedBy: string;
}

export interface OfficialHolidayCalendarDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  holidayDate: string;
  name: string;
  description?: string | null;
  isMandatoryLftArt74: boolean;
  isContractualUnionDay: boolean;
  overtimePremiumMultiplier: number;
}

export interface CreateOfficialHolidayRequest {
  companyId: number;
  fiscalYear: number;
  holidayDate: string;
  name: string;
  description?: string | null;
  isMandatoryLftArt74: boolean;
  isContractualUnionDay: boolean;
  overtimePremiumMultiplier: number;
}

export interface VacationIncidentSummaryKpisDto {
  totalActiveWorkersWithVacation: number;
  pendingApprovalVacationRequests: number;
  totalDaysTakenThisYear: number;
  totalVacationBonusPaidYear: number;
  activeWorkIncidentsMonth: number;
  upcomingHolidaysCount: number;
}

export type LoanDeductionFrequency = 'Semanal' | 'Quincenal' | 'Mensual' | 1 | 2 | 3;

export type PersonalLoanStatus = 'Solicitado' | 'AprobadoJefe' | 'AutorizadoFinanzas' | 'ActivoEnCobro' | 'Liquidado' | 'Rechazado' | 'Cancelado';

export type InstallmentStatus = 'Pendiente' | 'Pagado' | 'Vencido' | 'Condonado';

export type SalaryAdvanceStatus = 'Solicitado' | 'Autorizado' | 'DescontadoEnNomina' | 'Rechazado' | 'Cancelado';

export interface LoanAgreementTypeDto {
  id: number;
  companyId: number;
  code: string;
  conceptName: string;
  description?: string | null;
  maxAmount: number;
  maxInstallments: number;
  defaultAnnualInterestRatePercentage: number;
  deductionFrequency: LoanDeductionFrequency;
  requiresGuarantor: boolean;
  isFiscalDeductible: boolean;
  accountingExpenseAccountId?: string | null;
  isActive: boolean;
}

export interface CreateLoanAgreementTypeDto {
  companyId: number;
  code: string;
  conceptName: string;
  description?: string | null;
  maxAmount: number;
  maxInstallments: number;
  defaultAnnualInterestRatePercentage: number;
  deductionFrequency: LoanDeductionFrequency;
  requiresGuarantor: boolean;
  isFiscalDeductible: boolean;
  accountingExpenseAccountId?: string | null;
}

export interface PersonalLoanInstallmentDto {
  id: number;
  companyId: number;
  employeePersonalLoanId: number;
  installmentNumber: number;
  dueDateUtc: string;
  principalAmount: number;
  interestAmount: number;
  totalInstallmentAmount: number;
  amountPaid: number;
  remainingBalance: number;
  paymentDateUtc?: string | null;
  payrollFolio?: string | null;
  status: InstallmentStatus;
  notes?: string | null;
}

export interface EmployeePersonalLoanDto {
  id: number;
  companyId: number;
  folio: string;
  employeeId: number;
  employeeFullName: string;
  employeeRfc: string;
  employeePosition: string;
  employeeDailySalary: number;
  loanAgreementTypeId: number;
  loanAgreementTypeName: string;
  requestDateUtc: string;
  startDateUtc: string;
  principalAmount: number;
  annualInterestRatePercentage: number;
  totalInterestAmount: number;
  totalAmountPayable: number;
  totalInstallments: number;
  installmentAmount: number;
  deductionFrequency: LoanDeductionFrequency;
  totalAmountRepaid: number;
  outstandingBalance: number;
  status: PersonalLoanStatus;
  purposeNotes?: string | null;
  promissoryNoteNumber: string;
  promissoryNoteSignedHash?: string | null;
  supervisorApprovalUserId?: string | null;
  supervisorApprovalDateUtc?: string | null;
  financeApprovalUserId?: string | null;
  financeApprovalDateUtc?: string | null;
  rejectionReason?: string | null;
  installments?: PersonalLoanInstallmentDto[] | null;
}

export interface CreatePersonalLoanRequestDto {
  companyId: number;
  employeeId: number;
  employeeFullName: string;
  employeeRfc: string;
  employeePosition: string;
  employeeDailySalary: number;
  loanAgreementTypeId: number;
  principalAmount: number;
  totalInstallments: number;
  deductionFrequency: LoanDeductionFrequency;
  startDateUtc: string;
  purposeNotes?: string | null;
  createdBy: string;
}

export interface SimulateLoanScheduleDto {
  companyId: number;
  employeeId: number;
  principalAmount: number;
  totalInstallments: number;
  deductionFrequency: LoanDeductionFrequency;
  loanAgreementTypeId?: number | null;
  startDateUtc?: string | null;
}

export interface SimulatedInstallmentDto {
  installmentNumber: number;
  dueDateUtc: string;
  principalAmount: number;
  interestAmount: number;
  totalInstallmentAmount: number;
  remainingBalance: number;
}

export interface SimulatedLoanScheduleResultDto {
  principalAmount: number;
  annualInterestRatePercentage: number;
  totalInterestAmount: number;
  totalAmountPayable: number;
  totalInstallments: number;
  installmentAmount: number;
  deductionFrequency: LoanDeductionFrequency;
  employeeDebtCapacityPercentage: number;
  maxAllowedPeriodicDeduction: number;
  isWithinDebtCapacity: boolean;
  installments: SimulatedInstallmentDto[];
}

export interface ApprovePersonalLoanDto {
  loanId: number;
  approvalStage: 'Supervisor' | 'Finance';
  approverUserId: string;
  approverRole: string;
  notes?: string | null;
}

export interface RejectPersonalLoanDto {
  loanId: number;
  rejectorUserId: string;
  rejectionReason: string;
}
