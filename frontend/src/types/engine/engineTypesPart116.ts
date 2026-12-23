// Vortex ERP - Modular Engine Types Part 116
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface SavingsPeriodCycleDto {
  id: number;
  companyId: number;
  cycleCode: string;
  cycleName: string;
  startDateUtc: string;
  endDateUtc: string;
  settlementDateUtc: string;
  maxMonthlySavingsAmount: number;
  annualLoanInterestRatePercentage: number;
  status: string;
  presidentUserId?: string;
  treasurerUserId?: string;
  commissionerUserId?: string;
  enrolledEmployeesCount: number;
  totalAccumulatedFund: number;
  notes?: string;
}

export interface CreateSavingsPeriodCycleRequest {
  cycleCode: string;
  cycleName: string;
  startDateUtc: string;
  endDateUtc: string;
  settlementDateUtc: string;
  maxMonthlySavingsAmount: number;
  annualLoanInterestRatePercentage: number;
  presidentUserId?: string;
  treasurerUserId?: string;
  commissionerUserId?: string;
  notes?: string;
}

export interface EnrollAllEmployeesToSavingsCycleRequest {
  savingsCycleId: number;
  defaultSavingsPercentage: number;
  defaultFixedAmount: number;
  savingsDeductionType: string;
}

export interface SavingsLoanApplicationDto {
  id: number;
  companyId: number;
  loanFolio: string;
  savingsAccountId: number;
  employeeId: number;
  employeeFullName: string;
  jobPosition: string;
  requestedPrincipalAmount: number;
  annualInterestRatePercentage: number;
  totalInterestAmount: number;
  totalAmountPayable: number;
  termInstallmentsCount: number;
  installmentAmount: number;
  deductionPeriodicity: string;
  loanType: string;
  applicationDateUtc: string;
  maturityDateUtc: string;
  totalAmountPaid: number;
  outstandingBalance: number;
  status: string;
  requiresTripartiteApproval: boolean;
  presidentApproved: boolean;
  treasurerApproved: boolean;
  commissionerApproved: boolean;
  rejectionReason?: string;
}

export interface RequestSavingsLoanApplication {
  savingsAccountId: number;
  employeeId: number;
  principalAmount: number;
  termInstallmentsCount: number;
  deductionPeriodicity: string;
  loanType: string;
  notes?: string;
}

export interface TripartiteApproveLoanRequest {
  loanId: number;
  approverRole: string; 
  approverUserId: string;
  secretKey: string;
  comments?: string;
}

export interface RecordLoanPaymentRequest {
  loanId: number;
  paymentAmount: number;
  paymentSource: string;
  bankDepositReference?: string;
  notes?: string;
}

export interface FinancialRunProjectionDto {
  id: number;
  companyId: number;
  runFolio: string;
  savingsPeriodId: number;
  cycleCode: string;
  savingsAccountId: number;
  employeeId: number;
  employeeFullName: string;
  initialSavingsBalance: number;
  scheduledMonthlyContribution: number;
  employerMatchContribution: number;
  accumulatedYieldEarned: number;
  loanPrincipalBalance: number;
  loanInterestPaid: number;
  projectedFinalEquity: number;
  annualizedYieldPercentage: number;
  projectionDateUtc: string;
  status: string;
}

export interface CafeteriaMenuItemDto {
  id: number;
  companyId: number;
  itemCode: string;
  name: string;
  description: string;
  category: string;
  basePrice: number;
  employerSubsidyPercentage: number;
  employeePrice: number;
  displayOrder: number;
  isAvailable: boolean;
  status: string;
}

export interface CreateCafeteriaMenuItemRequest {
  itemCode: string;
  name: string;
  description: string;
  category: string;
  basePrice: number;
  employerSubsidyPercentage: number;
  displayOrder: number;
}

export interface UpdateCafeteriaMenuItemRequest {
  name: string;
  description: string;
  category: string;
  basePrice: number;
  employerSubsidyPercentage: number;
  displayOrder: number;
  isAvailable: boolean;
  status: string;
}

export interface CafeteriaMealTicketDto {
  id: number;
  companyId: number;
  ticketFolio: string;
  ticketToken: string;
  qrSecurityToken: string;
  employeeId?: number;
  employeeFullName?: string;
  employeePosition?: string;
  isExternalGuest: boolean;
  externalGuestName?: string;
  menuItemId?: number;
  menuItemName: string;
  quantity: number;
  unitPrice: number;
  totalCost: number;
  companySubsidyAmount: number;
  employeePayrollDeductionAmount: number;
  meetsImssExemptionRule: boolean;
  status: string;
  issueDateUtc: string;
  consumedDateUtc?: string;
  consumedConfirmedBy?: string;
  diningHallLocation?: string;
}

export interface IssueMealTicketRequest {
  employeeId?: number;
  isExternalGuest: boolean;
  externalGuestName?: string;
  externalAuthorizedBy?: string;
  menuItemId: number;
  quantity: number;
  currentUmaDaily: number;
  diningHallLocation?: string;
}

export interface ConfirmMealTicketConsumptionRequest {
  ticketTokenOrQr: string;
  confirmedBy: string;
  diningHallLocation: string;
}

export interface OperatorAnnualSocialSecurityDeductionDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  employeeId: number;
  employeeNumber: string;
  employeeFullName: string;
  socialSecurityNumber: string;
  jobPosition: string;
  dailyBaseWage: number;
  dailyIntegratedWageSbc: number;
  totalDaysWorked: number;
  annualGrossWage: number;
  totalImssWorkerDeduction: number;
  totalImssEmployerQuota: number;
  totalInfonavitRetention: number;
  totalInfonavitEmployerContribution: number;
  totalRetirementSavingsSar: number;
  totalSavingsDeductionsWorker: number;
  totalSavingsContributionsEmployer: number;
  totalCafeteriaDeductionsWorker: number;
  totalCafeteriaSubsidiesEmployer: number;
  totalNetPrevisionSocialBenefit: number;
  conciliationStatus: string;
  auditNotes?: string;
}

export interface CalculateOperatorAnnualDeductionRequest {
  fiscalYear: number;
  employeeId: number;
  totalDaysWorked: number;
  dailyBaseWage: number;
  dailyIntegratedWageSbc: number;
  accumulatedSavingsWorker: number;
  accumulatedCafeteriaWorker: number;
  umaDaily: number;
}
