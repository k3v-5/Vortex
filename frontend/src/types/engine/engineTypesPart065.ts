// Vortex ERP - Modular Engine Types Part 65
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface AccountsPayableStatsDto {
  companyId: number;
  totalInvoicesCount: number;
  pendingValidationCount: number;
  pendingPaymentAuthorizationCount: number;
  totalPendingAccountsPayableAmount: number;
  neteosCount: number;
  totalNeteadoAmount: number;
  activeAdvancesCount: number;
  totalPendingAdvancesAmount: number;
}

export type JournalEntryType = 1 | 2 | 3 | 4 | 5;

export type JournalEntryStatus = 1 | 2 | 3;

export type AccountNature = 1 | 2;

export type AccountClassification = 1 | 2 | 3 | 4 | 5 | 6;

export type GeneralLedgerPeriodStatus = 1 | 2 | 3;

export type DiotThirdPartyType = 1 | 2 | 3;

export type DiotOperationType = 1 | 2 | 3;

export interface JournalEntrySummaryDto {
  id: number;
  companyId: number;
  folio: string;
  series: string;
  entryType: JournalEntryType;
  entryDateUtc: string;
  fiscalYear: number;
  fiscalMonth: number;
  concept: string;
  totalDebits: number;
  totalCredits: number;
  isBalanced: boolean;
  status: JournalEntryStatus;
  sourceModule?: string;
  beneficiaryName?: string;
  cryptographicHash: string;
}

export interface JournalEntryItemDto {
  id: number;
  lineNumber: number;
  accountCode: string;
  accountName: string;
  costCenterCode?: string;
  debit: number;
  credit: number;
  reference: string;
  lineConcept: string;
}

export interface JournalEntryVoucherDto {
  id: number;
  fiscalUuid: string;
  issuerRfc: string;
  receiverRfc: string;
  amount: number;
  voucherDateUtc: string;
  paymentMethodSat?: string;
}

export interface JournalEntryDetailDto {
  summary: JournalEntrySummaryDto;
  items: JournalEntryItemDto[];
  vouchers: JournalEntryVoucherDto[];
}

export interface CreateJournalEntryItemRequest {
  lineNumber: number;
  accountCode: string;
  accountName: string;
  costCenterCode?: string;
  debit: number;
  credit: number;
  reference: string;
  lineConcept: string;
}

export interface CreateJournalEntryVoucherRequest {
  fiscalUuid: string;
  issuerRfc: string;
  receiverRfc: string;
  amount: number;
  voucherDateUtc: string;
  paymentMethodSat?: string;
}

export interface CreateJournalEntryCommand {
  companyId: number;
  series: string;
  entryType: JournalEntryType;
  entryDateUtc: string;
  fiscalYear: number;
  fiscalMonth: number;
  concept: string;
  sourceModule?: string;
  sourceEntityId?: number;
  beneficiaryName?: string;
  bankAccount?: string;
  items: CreateJournalEntryItemRequest[];
  vouchers?: CreateJournalEntryVoucherRequest[];
}

export interface ApplyJournalEntryCommand {
  journalEntryId: number;
  appliedByUser: string;
}

export interface CancelJournalEntryCommand {
  journalEntryId: number;
  cancellationReason: string;
  cancelledByUser: string;
}

export interface AccountingAccountDto {
  id: number;
  companyId: number;
  accountCode: string;
  accountName: string;
  parentAccountCode?: string;
  level: number;
  nature: AccountNature;
  classification: AccountClassification;
  isPostable: boolean;
  satGroupCode: string;
  satGroupDescription?: string;
  isActive: boolean;
}

export interface CreateAccountingAccountCommand {
  companyId: number;
  accountCode: string;
  accountName: string;
  parentAccountCode?: string;
  level: number;
  nature: AccountNature;
  classification: AccountClassification;
  isPostable: boolean;
  satGroupCode: string;
  satGroupDescription?: string;
}

export interface UpdatePeriodStatusAndLocksCommand {
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  status: GeneralLedgerPeriodStatus;
  isBankingClosed: boolean;
  isAccountsPayableClosed: boolean;
  isAccountsReceivableClosed: boolean;
  isPayrollClosed: boolean;
  isBillingClosed: boolean;
  updatedByUser: string;
}

export interface DiotRecordDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  vendorId: number;
  vendorName: string;
  vendorRfc: string;
  thirdPartyType: DiotThirdPartyType;
  operationType: DiotOperationType;
  basePaidAt16Vat: number;
  basePaidAt8VatBorder: number;
  basePaidAt0Vat: number;
  exemptAmount: number;
  retainedVatAmount: number;
  totalPaidAmount: number;
  fiscalUuid: string;
  cryptographicHash: string;
}

export interface GenerateDiotLayoutCommand {
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
}

export interface DiotLayoutResultDto {
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  totalRecords: number;
  totalErogaciones: number;
  pipeDelimitedLayoutText: string;
}

export interface TrialBalanceAccountDto {
  accountCode: string;
  accountName: string;
  level: number;
  initialDebit: number;
  initialCredit: number;
  periodDebits: number;
  periodCredits: number;
  finalDebit: number;
  finalCredit: number;
  satGroupCode: string;
}

export interface GeneralLedgerStatsDto {
  totalJournalEntries: number;
  totalDebits: number;
  totalCredits: number;
  balancedEntriesPercentage: number;
  openPeriodsCount: number;
  closedPeriodsCount: number;
  diotMonthlyTotal: number;
}

export type SubcontractorCarrierStatus = 1 | 2 | 3 | 4;

export type SubcontractorAgreementStatus = 1 | 2 | 3 | 4 | 5 | 6 | 7;

export type SubcontractorAdvanceStatus = 1 | 2 | 3 | 4 | 5;

export interface SubcontractorCarrierDto {
  id: number;
  companyId: number;
  code: string;
  legalName: string;
  tradeName: string;
  rfc: string;
  taxRegime: string;
  postalCode: string;
  street: string;
  exteriorNumber: string;
  interiorNumber?: string;
  neighborhood: string;
  municipality: string;
  state: string;
  country: string;
  phoneNumber: string;
  email: string;
  sctPermitType: string;
  sctPermitNumber: string;
  defaultCommissionPercentage: number;
  allowsAdvances: boolean;
  allowsFuelVouchers: boolean;
  status: SubcontractorCarrierStatus;
  bankAccountsCount: number;
  activeAgreementsCount: number;
  createdAtUtc: string;
  securityHashSha256: string;
}
