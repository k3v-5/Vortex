// Vortex ERP - Modular Engine Types Part 107
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface TrailerDemurrageResultDto {
  movementId: number;
  movementFolio: string;
  trailerNumber: string;
  lineName: string;
  daysInYard: number;
  freeDaysGranted: number;
  billableDemurrageDays: number;
  dailyPerDiemRateUsd: number;
  totalDemurrageUsd: number;
  status: string;
  calculationTokenSha256: string;
}

export interface InterchangeAuthorizedTractorDto {
  id: number;
  companyId: number;
  unitEconomicNumber: string;
  vinNumber: string;
  plateNumber: string;
  dotNumber?: string;
  mcNumber?: string;
  hasCtpatCertification: boolean;
  hasFastApprovedPermit: boolean;
  axleCount: number;
  isActive: boolean;
  notes?: string;
}

export interface RegisterAuthorizedTractorDto {
  companyId: number;
  unitEconomicNumber: string;
  vinNumber: string;
  plateNumber: string;
  dotNumber?: string;
  mcNumber?: string;
  hasCtpatCertification: boolean;
  hasFastApprovedPermit: boolean;
  axleCount: number;
  notes?: string;
}

export interface TrailerAvailabilityDto {
  trailerNumber: string;
  lineCode: string;
  lineName: string;
  currentBay: string;
  yardStatus: string;
  daysInYard: number;
  isInDemurrage: boolean;
  lastMovementDateUtc: string;
}

export interface AccountingBudgetAndXmlLedgerSummaryDto {
  companyId: number;
  totalAnnualBudgetAllocated: number;
  totalBudgetExecutedYtd: number;
  globalExecutionPercentage: number;
  openFiscalPeriodsCount: number;
  closedFiscalPeriodsCount: number;
  satXmlSubmissionsCount: number;
  policyRegenerationBatchesCount: number;
  activeTenantPolicyName: string;
}

export interface AccountingAnnualBudgetDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  accountId: number;
  accountCode: string;
  accountName: string;
  costCenterCode: string;
  januaryBudget: number;
  februaryBudget: number;
  marchBudget: number;
  aprilBudget: number;
  mayBudget: number;
  juneBudget: number;
  julyBudget: number;
  augustBudget: number;
  septemberBudget: number;
  octoberBudget: number;
  novemberBudget: number;
  decemberBudget: number;
  totalAnnualBudget: number;
  executedAmountYtd: number;
  remainingBudgetAmount: number;
  executionPercentage: number;
  status: string;
  notes?: string;
  createdAtUtc: string;
}

export interface CreateAccountingAnnualBudgetDto {
  companyId: number;
  fiscalYear: number;
  accountId: number;
  accountCode: string;
  accountName: string;
  costCenterCode: string;
  monthlyBaseBudget: number;
  executedAmountYtd: number;
  notes?: string;
}

export interface AccountingPeriodBalanceRecordDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  accountId: number;
  accountCode: string;
  accountName: string;
  satGroupCode: string;
  openingBalance: number;
  totalDebits: number;
  totalCredits: number;
  closingBalance: number;
  isFiscalReconciled: boolean;
  periodLockStatus: string;
  lockedModulesList: string;
  createdAtUtc: string;
}

export interface CreateOrUpdatePeriodBalanceDto {
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  accountId: number;
  accountCode: string;
  accountName: string;
  satGroupCode: string;
  openingBalance: number;
  totalDebits: number;
  totalCredits: number;
  periodLockStatus: string;
  lockedModulesList: string;
  authorizedBySupervisor?: string;
}

export interface CompanyAccountingParameterRecordDto {
  id: number;
  companyId: number;
  parameterGroup: string;
  parameterKey: string;
  parameterValue: string;
  possibleValues?: string;
  requiresAccountingAccount: boolean;
  linkedAccountId?: number;
  linkedAccountCode?: string;
  description: string;
  allowManualOverride: boolean;
  isActive: boolean;
}

export interface UpsertCompanyAccountingParameterDto {
  companyId: number;
  parameterGroup: string;
  parameterKey: string;
  parameterValue: string;
  linkedAccountCode?: string;
  description: string;
  allowManualOverride: boolean;
}

export interface EmployerContributionAccountMappingDto {
  id: number;
  companyId: number;
  payrollConceptCode: string;
  contributionName: string;
  debitAccountCode: string;
  creditAccountCode: string;
  contributionRatePercentage: number;
  isActive: boolean;
  notes?: string;
}

export interface CreateEmployerContributionMappingDto {
  companyId: number;
  payrollConceptCode: string;
  contributionName: string;
  debitAccountCode: string;
  creditAccountCode: string;
  contributionRatePercentage: number;
  notes?: string;
}

export interface SatElectronicAccountingXmlSubmissionDto {
  id: number;
  companyId: number;
  submissionFolio: string;
  rfc: string;
  fiscalYear: number;
  fiscalMonth: number;
  documentType: string;
  sendType: string;
  requestType: string;
  orderNumber?: string;
  procedureNumber?: string;
  schemaVersion: string;
  totalAccountsOrPolicies: number;
  xmlPayloadHashSha256: string;
  xmlContentPreview: string;
  satDigitalSeal: string;
  status: string;
  createdAtUtc: string;
}

export interface GenerateSatElectronicXmlDto {
  companyId: number;
  rfc: string;
  fiscalYear: number;
  fiscalMonth: number;
  documentType: string;
  sendType: string;
  requestType: string;
  orderNumber?: string;
  procedureNumber?: string;
  totalAccountsOrPolicies: number;
}

export interface JournalPolicyRegenerationBatchDto {
  id: number;
  companyId: number;
  batchFolio: string;
  operationType: string;
  sourceModule: string;
  fiscalYear: number;
  fiscalMonth: number;
  totalPoliciesProcessed: number;
  totalDebitsAmount: number;
  totalCreditsAmount: number;
  isBalanced: boolean;
  validationErrorsCount: number;
  executionLog: string;
  integritySignatureSha256: string;
  status: string;
  createdAtUtc: string;
}
