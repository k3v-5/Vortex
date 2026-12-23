// Vortex ERP - Modular Engine Types Part 162
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface GenerateCrossBorderBatchPayload {
  fiscalYear: number;
  periodNumber: number;
  description: string;
  exchangeRateUsdMxn: number;
}

export interface UpsertOperatorSalaryBandPayload {
  categoryCode: string;
  categoryName: string;
  operationType: string;
  baseSalaryWeekly: number;
  guaranteedDailyRate: number;
  ratePerKilometer: number;
  performanceFuelBonusTarget: number;
  fuelBonusAmountPerTarget: number;
}

export interface CreateCorporateBankAccountPayload {
  accountNumber: string;
  clabeNumber: string;
  bankKey: string;
  bankName: string;
  branchName: string;
  currency: string;
  accountType: number;
  initialBalance: number;
  accountingLedgerCode: string;
  satBankCode: string;
  requiresDualAuthorization: boolean;
}

export interface UpdateCorporateBankAccountPayload {
  id: number;
  branchName: string;
  accountingLedgerCode: string;
  requiresDualAuthorization: boolean;
  isActive: boolean;
}

export interface BankMovementTransactionDto {
  id: number;
  companyId: number;
  corporateBankAccountId: number;
  bankAccountDisplay: string;
  movementFolio: string;
  valueDate: string;
  movementType: string;
  amount: number;
  currency: string;
  exchangeRate: number;
  referenceNumber: string;
  beneficiaryOrPayerName: string;
  beneficiaryRfc: string;
  description: string;
  isReconciled: boolean;
  manualBankReconciliationBatchId?: number | null;
  reconciledAtUtc?: string | null;
  reconciledBy?: string | null;
  accountingVoucherFolio?: string | null;
  linkedTripLogisticsId?: number | null;
}

export interface RegisterBankMovementPayload {
  corporateBankAccountId: number;
  valueDate: string;
  movementType: number;
  amount: number;
  currency: string;
  exchangeRate: number;
  referenceNumber: string;
  beneficiaryOrPayerName: string;
  beneficiaryRfc: string;
  description: string;
  linkedTripLogisticsId?: number | null;
  accountingVoucherFolio?: string | null;
}

export interface TransferBetweenAccountsPayload {
  sourceAccountId: number;
  destinationAccountId: number;
  amount: number;
  currency: string;
  concept: string;
  referenceNumber: string;
  authorizerSignature1?: string | null;
  authorizerSignature2?: string | null;
}

export interface ManualBankReconciliationBatchDto {
  id: number;
  companyId: number;
  corporateBankAccountId: number;
  accountNumber: string;
  batchFolio: string;
  fiscalYear: number;
  monthNumber: number;
  cutoffDate: string;
  bankStatementClosingBalance: number;
  bookLedgerClosingBalance: number;
  inTransitDepositsTotal: number;
  outstandingChecksAndChargesTotal: number;
  netReconciliationDifference: number;
  status: string;
  reconciliationNotes: string;
  isApproved: boolean;
  approvedAtUtc?: string | null;
  approvedBy?: string | null;
  movementsCount: number;
}

export interface CreateReconciliationBatchPayload {
  corporateBankAccountId: number;
  fiscalYear: number;
  monthNumber: number;
  cutoffDate: string;
  bankStatementClosingBalance: number;
  bookLedgerClosingBalance: number;
  inTransitDepositsTotal: number;
  outstandingChecksAndChargesTotal: number;
  reconciliationNotes: string;
}

export interface ApproveReconciliationBatchPayload {
  batchId: number;
  approvedBy: string;
  approverNotes?: string | null;
}

export interface CashFlowCategoryBudgetDto {
  id: number;
  companyId: number;
  conceptCode: string;
  conceptName: string;
  isIncome: boolean;
  classification: string;
  projectedMonthlyBudget: number;
  realAccruedAmount: number;
  varianceDelta: number;
  accountingLedgerGroup: string;
  satGroupCode: string;
  isActive: boolean;
}

export interface UpsertCashFlowBudgetPayload {
  conceptCode: string;
  conceptName: string;
  isIncome: boolean;
  classification: number;
  projectedMonthlyBudget: number;
  realAccruedAmount: number;
  accountingLedgerGroup: string;
  satGroupCode: string;
}

export interface TreasuryLayOutBatchDto {
  id: number;
  companyId: number;
  layoutFolio: string;
  corporateBankAccountId: number;
  bankDestinationProtocol: string;
  executionDate: string;
  totalTransactionsCount: number;
  totalBatchAmount: number;
  payloadSha256Hash: string;
  isDispersed: boolean;
  dispersedAtUtc?: string | null;
  dispersedBy?: string | null;
  bankDispersalTrackingCode?: string | null;
  status: string;
}

export interface GenerateTreasuryDispersalLayoutPayload {
  corporateBankAccountId: number;
  bankDestinationProtocol: string;
  executionDate: string;
  movementIds: number[];
}

export interface DisperseTreasuryLayoutPayload {
  layoutBatchId: number;
  dispersedBy: string;
  bankTrackingCode: string;
}

export interface WorkerMedicalDisabilityDto {
  id: number;
  companyId: number;
  certificateFolioImss: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  nss: string;
  riskBranch: string;
  certificateStatus: string;
  startDate: string;
  endDate: string;
  daysAuthorized: number;
  subsidyPercentage: number;
  baseDailySalary: number;
  totalEstimatedSubsidyAmount: number;
  diagnosisCodeCie10: string;
  diagnosisDescription: string;
  medicalUnitClinicNumber: string;
  attendingPhysicianName: string;
  hasDigitalEvidenceAttached: boolean;
  evidenceDocumentUrl?: string | null;
  evidenceSha256?: string | null;
  isSubsidizedByCompanyDirectly: boolean;
  isRegisteredInSuaIdse: boolean;
  suaIncidentRegistrationFolio?: string | null;
}

export interface RegisterWorkerDisabilityPayload {
  certificateFolioImss: string;
  employeeId: number;
  employeeNumber: string;
  employeeName: string;
  nss: string;
  riskBranch: number;
  certificateStatus: number;
  startDate: string;
  endDate: string;
  daysAuthorized: number;
  subsidyPercentage: number;
  baseDailySalary: number;
  diagnosisCodeCie10: string;
  diagnosisDescription: string;
  medicalUnitClinicNumber: string;
  attendingPhysicianName: string;
  evidenceDocumentUrl?: string | null;
  evidenceSha256?: string | null;
  isSubsidizedByCompanyDirectly: boolean;
}

export interface RegisterSuaDisabilityIncidentPayload {
  disabilityId: number;
  suaIncidentRegistrationFolio: string;
}

export interface TreasurySummaryKpiDto {
  totalBankAccounts: number;
  totalCorporateBalanceMxn: number;
  pendingReconciliationCount: number;
  currentMonthIncome: number;
  currentMonthExpense: number;
  activeDisabilitiesCount: number;
}
