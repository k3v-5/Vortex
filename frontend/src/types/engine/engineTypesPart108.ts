// Vortex ERP - Modular Engine Types Part 108
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ExecutePolicyRegenerationBatchDto {
  companyId: number;
  operationType: string;
  sourceModule: string;
  fiscalYear: number;
  fiscalMonth: number;
  totalPoliciesProcessed: number;
  totalDebitsAmount: number;
  totalCreditsAmount: number;
  executionNotes?: string;
}

export interface BankingInstitutionDto {
  id: number;
  companyId: number;
  bankCode: string;
  name: string;
  businessName: string;
  rfc: string;
  taxName: string;
  fiscalCodeXml: string;
  status: string;
  showInCatalogList: boolean;
  comments: string;
}

export interface UpsertBankingInstitutionDto {
  bankCode: string;
  name: string;
  businessName: string;
  rfc: string;
  taxName?: string;
  fiscalCodeXml?: string;
  comments?: string;
}

export interface UpsertCorporateBankAccountDto {
  bankId: number;
  accountNumber: string;
  clabe: string;
  currency: string;
  alias: string;
  accountType: string;
  accountingAccount: string;
  complementaryAccountingAccount?: string;
  initialBalance: number;
  contactName?: string;
  contactPhone?: string;
  affinityGroup?: string;
  visibleInMobile: boolean;
  visibleInPayrollFiscal: boolean;
  visibleInPayables: boolean;
  comments?: string;
}

export interface BeneficiaryBankAccountDto {
  id: number;
  companyId: number;
  beneficiaryType: string;
  beneficiaryId: number;
  beneficiaryName: string;
  bankId: number;
  bankName: string;
  accountNumber: string;
  clabe: string;
  currency: string;
  branch: string;
  contact: string;
  phone: string;
  email: string;
  reference: string;
  concept: string;
  alias: string;
  status: string;
}

export interface UpsertBeneficiaryBankAccountDto {
  beneficiaryType: string;
  beneficiaryId: number;
  beneficiaryName: string;
  bankId: number;
  accountNumber: string;
  clabe: string;
  currency: string;
  branch?: string;
  contact?: string;
  phone?: string;
  email?: string;
  reference?: string;
  concept?: string;
  alias?: string;
}

export interface TreasuryMovementDto {
  id: number;
  companyId: number;
  bankAccountId: number;
  accountAlias: string;
  accountNumber: string;
  folio: string;
  movementDate: string;
  operationDate: string;
  movementType: string;
  amount: number;
  currency: string;
  exchangeRate: number;
  amountInPesos: number;
  reference: string;
  concept: string;
  checkNumber?: number;
  beneficiaryRfc: string;
  beneficiaryName: string;
  isReconciled: boolean;
  reconciledAtUtc?: string;
  reconciledBy?: string;
  reconciliationNotes: string;
  status: string;
  policyToken: string;
  uuidCfdi: string;
  satStatus: string;
}

export interface RegisterTreasuryMovementDto {
  bankAccountId: number;
  operationDate: string;
  movementType: string;
  amount: number;
  currency: string;
  exchangeRate: number;
  reference?: string;
  concept: string;
  checkNumber?: number;
  beneficiaryRfc?: string;
  beneficiaryName?: string;
}

export interface InterbankTransferDto {
  id: number;
  companyId: number;
  transferFolio: string;
  transferDate: string;
  sourceBankAccountId: number;
  sourceAccountAlias: string;
  sourceAccountNumber: string;
  targetBankAccountId: number;
  targetAccountAlias: string;
  targetAccountNumber: string;
  sourceAmount: number;
  sourceCurrency: string;
  targetAmount: number;
  targetCurrency: string;
  exchangeRate: number;
  bankFee: number;
  bankFeeVat: number;
  reference: string;
  concept: string;
  status: string;
  confirmedBy: string;
  confirmedAtUtc?: string;
  sourceMovementId?: number;
  targetMovementId?: number;
}

export interface ExecuteInterbankTransferDto {
  sourceBankAccountId: number;
  targetBankAccountId: number;
  amount: number;
  currency: string;
  exchangeRate: number;
  bankFee: number;
  reference?: string;
  concept: string;
}

export interface BankReconciliationPeriodDto {
  id: number;
  companyId: number;
  bankAccountId: number;
  accountAlias: string;
  accountNumber: string;
  year: number;
  month: number;
  periodStartDate: string;
  periodEndDate: string;
  statementOpeningBalance: number;
  statementClosingBalance: number;
  ledgerOpeningBalance: number;
  ledgerClosingBalance: number;
  totalDepositsInTransit: number;
  totalOutstandingChecks: number;
  totalBankFees: number;
  reconciliationDiscrepancy: number;
  reconciliationType: string;
  status: string;
  closedBy: string;
  closedAtUtc?: string;
  supervisorApprovalToken: string;
}

export interface OpenBankReconciliationPeriodDto {
  bankAccountId: number;
  year: number;
  month: number;
  statementOpeningBalance: number;
  statementClosingBalance: number;
  ledgerOpeningBalance: number;
  ledgerClosingBalance: number;
}

export interface CloseBankReconciliationPeriodDto {
  periodId: number;
  supervisorToken?: string;
}

export interface BankStatementImportItemDto {
  id: number;
  companyId: number;
  reconciliationPeriodId: number;
  bankAccountId: number;
  operationDate: string;
  valueDate?: string;
  reference: string;
  transactionCode: string;
  description: string;
  debitAmount: number;
  creditAmount: number;
  balance: number;
  movementType: string;
  isReconciled: boolean;
  matchedMovementId?: number;
  matchScorePercent: number;
  matchToken: string;
}

export interface BankStatementRowDto {
  operationDate: string;
  reference?: string;
  transactionCode?: string;
  description: string;
  debitAmount: number;
  creditAmount: number;
  balance: number;
}
