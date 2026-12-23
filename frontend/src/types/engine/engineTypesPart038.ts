// Vortex ERP - Modular Engine Types Part 38
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TollCrossRecordDto {
  id: number;
  companyId: number;
  crossFolio: string;
  tagNumber: string;
  tollBoothId?: number;
  tollBoothName: string;
  highwayName: string;
  vehicleEconomicNumber: string;
  driverFullName?: string;
  tripAssignmentFolio?: string;
  crossDateUtc: string;
  axleConfigurationKey: string;
  debitedAmount: number;
  matchedStatus: string;
  satInvoiceUuid?: string;
  disputedReason?: string;
  isApprovedForSettlement: boolean;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateTollCrossRecordDto {
  crossFolio?: string;
  tagNumber: string;
  tollBoothId?: number;
  tollBoothName: string;
  highwayName: string;
  vehicleEconomicNumber: string;
  driverFullName?: string;
  tripAssignmentFolio?: string;
  crossDateUtc: string;
  axleConfigurationKey: string;
  debitedAmount: number;
  notes?: string;
}

export interface ReconcileTollCrossDto {
  tripAssignmentFolio: string;
  driverFullName?: string;
  vehicleEconomicNumber?: string;
  notes?: string;
}

export interface AssociateSatInvoiceUuidDto {
  satInvoiceUuid: string;
  notes?: string;
}

export interface TollDisputeClaimDto {
  id: number;
  companyId: number;
  claimFolio: string;
  crossRecordId: number;
  tagNumber: string;
  disputeReason: string;
  claimStatus: string;
  claimAmount: number;
  refundAmount: number;
  concessionaireTicketNumber?: string;
  resolutionNotes?: string;
  createdAtUtc: string;
}

export interface CreateTollDisputeClaimDto {
  crossRecordId: number;
  disputeReason: string;
  claimAmount: number;
  concessionaireTicketNumber?: string;
  resolutionNotes?: string;
}

export interface ResolveTollDisputeClaimDto {
  claimStatus: string;
  refundAmount: number;
  concessionaireTicketNumber?: string;
  resolutionNotes: string;
}

export interface TollAndTagDashboardSummaryDto {
  totalActiveBooths: number;
  totalActiveTags: number;
  totalCrossesToday: number;
  totalTollAmountToday: number;
  pendingReconciliationCount: number;
  reconciledCrossesCount: number;
  offRouteOrDisputedCount: number;
  totalDisputedAmount: number;
}

export interface SavingsFundCycleDto {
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
  notes?: string;
  createdAtUtc: string;
}

export interface CreateSavingsFundCycleDto {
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

export interface UpdateSavingsFundCycleDto {
  cycleName: string;
  settlementDateUtc: string;
  maxMonthlySavingsAmount: number;
  annualLoanInterestRatePercentage: number;
  status: string;
  presidentUserId?: string;
  treasurerUserId?: string;
  commissionerUserId?: string;
  notes?: string;
}

export interface EmployeeSavingsAccountDto {
  id: number;
  companyId: number;
  accountNumber: string;
  employeeId: number;
  employeeFullName: string;
  employeeRfc: string;
  employeePosition: string;
  savingsCycleId: number;
  enrollmentDateUtc: string;
  savingsDeductionType: string;
  scheduledDeductionAmount: number;
  totalAccumulatedSavings: number;
  totalAccumulatedInterest: number;
  totalLoansBorrowed: number;
  currentOutstandingLoanBalance: number;
  status: string;
  notes?: string;
  createdAtUtc: string;
}

export interface EnrollEmployeeSavingsAccountDto {
  employeeId: number;
  employeeFullName: string;
  employeeRfc: string;
  employeePosition: string;
  savingsCycleId: number;
  savingsDeductionType: string;
  scheduledDeductionAmount: number;
  notes?: string;
}

export interface UpdateEmployeeSavingsAccountDto {
  savingsDeductionType: string;
  scheduledDeductionAmount: number;
  status: string;
  notes?: string;
}

export interface SavingsBeneficiaryDto {
  id: number;
  companyId: number;
  savingsAccountId: number;
  fullName: string;
  relationship: string;
  age: number;
  allocationPercentage: number;
  contactPhone?: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateSavingsBeneficiaryDto {
  savingsAccountId: number;
  fullName: string;
  relationship: string;
  age: number;
  allocationPercentage: number;
  contactPhone?: string;
}

export interface SavingsContributionDto {
  id: number;
  companyId: number;
  contributionFolio: string;
  savingsAccountId: number;
  employeeId: number;
  contributionType: string;
  contributionAmount: number;
  contributionDateUtc: string;
  paymentModule: string;
  payrollReceiptFolio?: string;
  settlementFolio?: string;
  status: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateSavingsContributionDto {
  savingsAccountId: number;
  employeeId: number;
  contributionType: string;
  contributionAmount: number;
  paymentModule: string;
  payrollReceiptFolio?: string;
  settlementFolio?: string;
  notes?: string;
}
