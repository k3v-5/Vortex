// Vortex ERP - Modular Engine Types Part 44
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ProfitSharingDistributionResponseDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  employeeId: number;
  employeeFullName: string;
  daysWorkedInYear: number;
  annualWagesEarned: number;
  amountByDaysWorked: number;
  amountByWagesEarned: number;
  totalPtuGrossAmount: number;
  ptuCappedAmount: number;
  exemptPtuAmount: number;
  taxablePtuAmount: number;
  isrWithholdingAmount: number;
  netPtuAmountToPay: number;
  status: 'CALCULADO' | 'AUTORIZADO' | 'DISPERSADO' | string;
  bankDisbursementReference?: string;
  disbursedAtUtc?: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CalculateProfitSharingDto {
  companyId: number;
  fiscalYear: number;
  employeeId: number;
  employeeFullName: string;
  daysWorkedInYear: number;
  annualWagesEarned: number;
  totalDistributablePool: number;
  totalCompanyDaysWorked: number;
  totalCompanyWagesEarned: number;
  umaDailyValue: number;
  notes?: string;
}

export interface DisburseProfitSharingDto {
  ptuId: number;
  bankDisbursementReference: string;
  notes?: string;
}

export interface HumanResourcesDashboardSummaryDto {
  totalEmployeesWithVacationBalance: number;
  totalPendingVacationRequests: number;
  totalEmployeesCurrentlyOnVacation: number;
  totalIncidentsReportedThisMonth: number;
  totalUnjustifiedAbsencesThisMonth: number;
  totalActiveMedicalDisabilities: number;
  totalAnnualBonusPayable: number;
  totalProfitSharingPayable: number;
  staffOperationalAvailabilityPercentage: number;
}

export interface VacationRequestFilterDto {
  companyId?: number;
  employeeId?: number;
  status?: string;
  searchTerm?: string;
  page?: number;
  pageSize?: number;
}

export interface LaborIncidentFilterDto {
  companyId?: number;
  employeeId?: number;
  incidentType?: string;
  status?: string;
  searchTerm?: string;
  startDate?: string;
  endDate?: string;
  page?: number;
  pageSize?: number;
}

export interface EmployeeSeveranceSettlementDto {
  id: number;
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  jobPosition: string;
  settlementFolio: string;
  hireDateUtc: string;
  terminationDateUtc: string;
  seniorityYears: number;
  seniorityDaysInLastYear: number;
  terminationType: string;
  status: string;
  dailyBaseSalary: number;
  integratedDailySalarySdi: number;
  proportionalVacationDays: number;
  proportionalVacationAmount: number;
  proportionalVacationBonusAmount: number;
  proportionalAnnualBonusDays: number;
  proportionalAnnualBonusAmount: number;
  workedDaysPendingAmount: number;
  constitutionalIndemnityDays: number;
  constitutionalIndemnityAmount: number;
  seniorityIndemnityDaysPerYear: number;
  seniorityIndemnityAmount: number;
  seniorityPremiumDays: number;
  seniorityPremiumAmount: number;
  additionalGratificationAmount: number;
  grossSeveranceAmount: number;
  exemptSeveranceAmount: number;
  taxableSeveranceAmount: number;
  isrWithholdingAmount: number;
  totalDeductionsAmount: number;
  netSeveranceAmountToPay: number;
  approvedByHR?: string;
  approvedByHRAtUtc?: string;
  authorizedByLegal?: string;
  authorizedByLegalAtUtc?: string;
  disbursedByTreasury?: string;
  disbursedAtUtc?: string;
  bankDisbursementReference?: string;
  cfcrlRatificationFolio?: string;
  cfcrlRatificationDateUtc?: string;
  notes: string;
  createdAtUtc: string;
  perceptions: EmployeeSeverancePerceptionItemDto[];
  deductions: EmployeeSeveranceDeductionItemDto[];
  agreements: SeveranceConciliationAgreementDto[];
}

export interface EmployeeSeverancePerceptionItemDto {
  id: number;
  severanceSettlementId: number;
  perceptionConceptCode: string;
  conceptDescription: string;
  satPerceptionCode: string;
  factorDays: number;
  grossAmount: number;
  exemptAmount: number;
  taxableAmount: number;
  notes: string;
}

export interface EmployeeSeveranceDeductionItemDto {
  id: number;
  severanceSettlementId: number;
  deductionConceptCode: string;
  conceptDescription: string;
  satDeductionCode: string;
  amount: number;
  referenceDocumentNumber?: string;
  isInfonavitOrLoan: boolean;
  notes: string;
}

export interface SeveranceConciliationAgreementDto {
  id: number;
  severanceSettlementId: number;
  agreementFolio: string;
  cfcrlBranchOffice: string;
  conciliatorOfficialName: string;
  scheduledAudienciaUtc: string;
  ratificationStatus: string;
  digitalSignatureToken?: string;
  signedSettlementLetterPdfToken?: string;
  notes: string;
  createdAtUtc: string;
}

export interface CalculateSeveranceSettlementDto {
  companyId: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  department: string;
  jobPosition: string;
  hireDateUtc: string;
  terminationDateUtc: string;
  terminationType: number; 
  dailyBaseSalary: number;
  integratedDailySalarySdi: number;
  workedDaysPendingAmount: number;
  notes?: string;
}

export interface ApproveSeveranceSettlementDto {
  settlementId: number;
  approverUser: string;
  isLegalApproval: boolean;
  notes?: string;
}

export interface DisburseSeveranceSettlementDto {
  settlementId: number;
  disbursedBy: string;
  bankDisbursementReference: string;
  notes?: string;
}

export interface AddSeveranceDeductionDto {
  settlementId: number;
  deductionConceptCode: string;
  conceptDescription: string;
  satDeductionCode: string;
  amount: number;
  referenceDocumentNumber?: string;
  isInfonavitOrLoan: boolean;
  notes?: string;
}

export interface ScheduleCfcrlAgreementDto {
  settlementId: number;
  cfcrlBranchOffice: string;
  conciliatorOfficialName: string;
  scheduledAudienciaUtc: string;
  notes?: string;
}

export interface UpdateCfcrlAgreementStatusDto {
  agreementId: number;
  ratificationStatus: number; 
  digitalSignatureToken?: string;
  signedSettlementLetterPdfToken?: string;
  notes?: string;
}

export interface SeveranceSeparationCauseCatalogDto {
  id: number;
  causeCode: string;
  causeName: string;
  legalArticleReference: string;
  requiresConstitutionalIndemnity: boolean;
  requires20DaysPerYear: boolean;
  requiresSeniorityPremium: boolean;
  isActive: boolean;
  description: string;
}

export interface SeveranceDashboardSummaryDto {
  totalSettlements: number;
  pendingApprovalCount: number;
  pendingLegalCount: number;
  pendingDisbursementCount: number;
  ratifiedCfcrlCount: number;
  totalNetDisbursedAmount: number;
  totalTaxableSeveranceAmount: number;
  totalIsrWithheldAmount: number;
}
