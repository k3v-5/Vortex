// Vortex ERP - Modular Engine Types Part 150
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface SavingsWorkerAccountDto {
  id: number;
  companyId: number;
  savingsPeriodId: number;
  workerId: number;
  workerNumber: string;
  workerFullName: string;
  enrollmentDate: string;
  biweeklyContributionAmount: number;
  totalContributed: number;
  totalWithdrawn: number;
  totalYieldEarned: number;
  currentBalance: number;
  status: string;
  beneficiaryName?: string | null;
  beneficiaryRelationship?: string | null;
}

export interface EnrollWorkerSavingsRequest {
  id?: number | null;
  savingsPeriodId: number;
  workerId: number;
  workerNumber: string;
  workerFullName: string;
  biweeklyContributionAmount: number;
  workerSalary: number;
  beneficiaryName?: string | null;
  beneficiaryRelationship?: string | null;
}

export interface SavingsAndLoansContributionDto {
  id: number;
  companyId: number;
  accountId: number;
  workerId: number;
  contributionType: string;
  amount: number;
  contributionDate: string;
  payrollPeriodCode?: string | null;
  status: string;
  notes?: string | null;
}

export interface RegisterSavingsContributionRequest {
  accountId: number;
  workerId: number;
  contributionType: string;
  amount: number;
  contributionDate: string;
  payrollPeriodCode?: string | null;
  notes?: string | null;
}

export interface SavingsAndLoansLoanDto {
  id: number;
  companyId: number;
  accountId: number;
  workerId: number;
  workerFullName: string;
  savingsPeriodId: number;
  loanFolio: string;
  principalAmount: number;
  interestRatePercent: number;
  totalInterest: number;
  totalAmountToPay: number;
  biweeklyDeductionAmount: number;
  numberOfInstallments: number;
  remainingInstallments: number;
  currentBalance: number;
  requestDate: string;
  approvalDate?: string | null;
  authorizedBy?: string | null;
  loanType: string;
  status: string;
  notes?: string | null;
}

export interface ApplySavingsLoanRequest {
  accountId: number;
  workerId: number;
  workerFullName: string;
  savingsPeriodId: number;
  principalAmount: number;
  numberOfInstallments: number;
  loanType: string;
  notes?: string | null;
}

export interface AuthorizeSavingsLoanRequest {
  loanId: number;
  approve: boolean;
  authorizedBy: string;
  notes?: string | null;
}

export interface SavingsAndLoansPaymentDto {
  id: number;
  companyId: number;
  loanId: number;
  workerId: number;
  paymentDate: string;
  principalAmountPaid: number;
  interestAmountPaid: number;
  totalAmountPaid: number;
  paymentMethod: string;
  payrollPeriodCode?: string | null;
  status: string;
  notes?: string | null;
}

export interface RegisterLoanPaymentRequest {
  loanId: number;
  workerId: number;
  amountPaid: number;
  paymentMethod: string;
  payrollPeriodCode?: string | null;
  notes?: string | null;
}

export interface OperatorEconomicSupportDto {
  id: number;
  companyId: number;
  supportCode: string;
  workerId: number;
  workerFullName: string;
  supportType: string;
  totalAmountApproved: number;
  monthlyRecoveryAmount: number;
  recoveredAmount: number;
  balanceDue: number;
  isNonRefundable: boolean;
  approvalDate: string;
  approvedBy: string;
  status: string;
  justification?: string | null;
}

export interface CreateEconomicSupportRequest {
  id?: number | null;
  supportCode: string;
  workerId: number;
  workerFullName: string;
  supportType: string;
  totalAmountApproved: number;
  monthlyRecoveryAmount: number;
  isNonRefundable: boolean;
  approvedBy: string;
  justification?: string | null;
}

export interface SupplierCommercialAgreementDto {
  id: number;
  companyId: number;
  agreementCode: string;
  supplierId: number;
  supplierName: string;
  startDate: string;
  endDate: string;
  currency: string;
  exchangeRate: number;
  discountPercent: number;
  creditDays: number;
  category: string;
  status: string;
  notes?: string | null;
}

export interface CreateOrUpdateSupplierAgreementRequest {
  id?: number | null;
  agreementCode: string;
  supplierId: number;
  supplierName: string;
  startDate: string;
  endDate: string;
  currency: string;
  exchangeRate: number;
  discountPercent: number;
  creditDays: number;
  category: string;
  status: string;
  notes?: string | null;
}

export interface AgreementVehicleRateDto {
  id: number;
  companyId: number;
  agreementId: number;
  vehicleCategoryCode: string;
  vehicleCategoryName: string;
  agreedRate: number;
  overtimeRatePerHour: number;
  maneuverCost: number;
  status: string;
}

export interface CreateOrUpdateVehicleRateRequest {
  id?: number | null;
  agreementId: number;
  vehicleCategoryCode: string;
  vehicleCategoryName: string;
  agreedRate: number;
  overtimeRatePerHour: number;
  maneuverCost: number;
  status: string;
}

export interface SavingsAndLoansSummaryDto {
  activePeriodsCount: number;
  enrolledWorkersCount: number;
  totalSavingsFundBalance: number;
  activeLoansCount: number;
  totalActiveLoansBalance: number;
  activeSupportsCount: number;
  totalSupportsDisbursed: number;
  activeSupplierAgreementsCount: number;
}

export interface ProcurementSupplierPriceListDto {
  id: number;
  companyId: number;
  listCode: string;
  supplierId: number;
  supplierName: string;
  supplierRfc: string;
  startDate: string;
  endDate: string;
  currency: string;
  defaultDiscountPercent: number;
  status: string;
  notes?: string | null;
  totalItemsCount: number;
}

export interface CreateOrUpdateSupplierPriceListRequest {
  id?: number | null;
  listCode: string;
  supplierId: number;
  supplierName: string;
  supplierRfc: string;
  startDate: string;
  endDate: string;
  currency: string;
  defaultDiscountPercent: number;
  status: string;
  notes?: string | null;
}
