// Vortex ERP - Modular Engine Types Part 118
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface ExpenseToVerifyVoucherDto {
  id: string;
  companyId: number;
  voucherFolio: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  driverClassificationB1: string;
  assignmentOrderId?: string;
  assignmentOrderFolio?: string;
  unitId?: string;
  unitEcoNumber?: string;
  settlementReceiptFolio?: string;
  depositReferenceFolio: string;
  disbursementDateUtc: string;
  expenseCategory: string;
  isHighwayExpenseB1: boolean;
  isYardExpense: boolean;
  isTransferB1: boolean;
  currencyCodeB1: string;
  paymentMethodB1: string;
  advancedAmount: number;
  verifiedAmount: number;
  pendingBalanceAmount: number;
  requiresFiscalCfdi: boolean;
  efsInvoiceNumber?: string;
  convertedToAgreement: boolean;
  agreementFrequencyB1?: string;
  agreementPromissoryNotesB1: number;
  status: string;
  observations?: string;
}

export interface CreateExpenseToVerifyVoucherRequest {
  companyId: number;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  driverClassificationB1: string;
  assignmentOrderFolio?: string;
  unitEcoNumber?: string;
  settlementReceiptFolio?: string;
  depositReferenceFolio: string;
  expenseCategory: string;
  isHighwayExpenseB1: boolean;
  isYardExpense: boolean;
  isTransferB1: boolean;
  currencyCodeB1: string;
  paymentMethodB1: string;
  advancedAmount: number;
  requiresFiscalCfdi: boolean;
  efsInvoiceNumber?: string;
  observations?: string;
}

export interface VerifiedExpenseReceiptDto {
  id: string;
  companyId: number;
  receiptFolio: string;
  expenseToVerifyVoucherId: string;
  voucherFolio: string;
  employeeId: string;
  employeeName: string;
  assignmentOrderFolio?: string;
  unitEcoNumber?: string;
  vendorRfc: string;
  vendorName: string;
  documentType: string;
  documentFolio: string;
  cfdiUuid?: string;
  expenseDateUtc: string;
  subtotalAmount: number;
  vatRatePercent: number;
  vatAmount: number;
  retainedVatAmount: number;
  iepsOrOtherTaxAmount: number;
  netVerifiedAmount: number;
  isTaxExempt: boolean;
  isFiscalDeductible: boolean;
  currencyCodeB1: string;
  generatedByAutoKeyword: boolean;
  matchedKeywordRuleId?: string;
  matchedKeywordCategory?: string;
  tollBoothTicketNumber?: string;
  submittedFromMobileApp: boolean;
  authorizedByUser?: string;
  authorizedAtUtc?: string;
  authorizationTokenHmac?: string;
  status: string;
  observations?: string;
}

export interface RegisterVerifiedExpenseReceiptRequest {
  companyId: number;
  expenseToVerifyVoucherId: string;
  vendorRfc: string;
  vendorName: string;
  documentType: string;
  documentFolio: string;
  cfdiUuid?: string;
  conceptDescription: string;
  subtotalAmount: number;
  vatRatePercent: number;
  retainedVatAmount: number;
  iepsOrOtherTaxAmount: number;
  isTaxExempt: boolean;
  isFiscalDeductible: boolean;
  currencyCodeB1: string;
  tollBoothTicketNumber?: string;
  submittedFromMobileApp: boolean;
  authorizationTokenHmac?: string;
  observations?: string;
}

export interface AuthorizeVerifiedExpenseReceiptRequest {
  companyId: number;
  approved: boolean;
  authorizedByUser: string;
  authorizationTokenHmac?: string;
  comments?: string;
}

export interface CfdiAutoKeywordRuleDto {
  id: string;
  companyId: number;
  ruleCode: string;
  keywordPattern: string;
  expenseTypeClassification: string;
  ledgerAccountCode: string;
  ledgerAccountName: string;
  defaultVatRatePercent: number;
  maxAutoApproveAmountMxn: number;
  requiresXmlUuidMatch: boolean;
  matchedReceiptsCount: number;
  isActive: boolean;
  systemComments?: string;
}

export interface UpsertCfdiAutoKeywordRuleRequest {
  companyId: number;
  ruleCode: string;
  keywordPattern: string;
  expenseTypeClassification: string;
  ledgerAccountCode: string;
  ledgerAccountName: string;
  defaultVatRatePercent: number;
  maxAutoApproveAmountMxn: number;
  requiresXmlUuidMatch: boolean;
  isActive: boolean;
  systemComments?: string;
}

export interface YardMovementExpenseTypeDto {
  id: string;
  companyId: number;
  yardExpenseCode: string;
  expenseName: string;
  yardLocationName: string;
  defaultTariffAmount: number;
  isIncomeRecovery: boolean;
  isChargedToDriverAccount: boolean;
  ledgerAccountCode: string;
  accountTypeClassification: string;
  status: string;
  systemComments?: string;
}

export interface CreateYardMovementExpenseTypeRequest {
  companyId: number;
  yardExpenseCode: string;
  expenseName: string;
  yardLocationName: string;
  defaultTariffAmount: number;
  isIncomeRecovery: boolean;
  isChargedToDriverAccount: boolean;
  ledgerAccountCode: string;
  accountTypeClassification: string;
  systemComments?: string;
}

export interface EmployeeExpenseBalanceAgreementDto {
  id: string;
  companyId: number;
  agreementFolio: string;
  expenseToVerifyVoucherId: string;
  voucherFolio: string;
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  originalUnverifiedBalance: number;
  agreedPrincipalAmount: number;
  vatAmount: number;
  totalAgreementAmount: number;
  remainingBalanceAmount: number;
  deductionFrequency: string;
  totalInstallmentsCount: number;
  paidInstallmentsCount: number;
  installmentAmount: number;
  startDateUtc: string;
  chargeToDriverFlag: boolean;
  authorizedByUser: string;
  authorizationTokenHmac?: string;
  status: string;
  comments?: string;
}

export interface ConvertPendingBalanceToAgreementRequest {
  companyId: number;
  expenseToVerifyVoucherId: string;
  deductionFrequency: string;
  totalInstallmentsCount: number;
  applyVat: boolean;
  chargeToDriverFlag: boolean;
  authorizedByUser: string;
  authorizationTokenHmac?: string;
  comments?: string;
}

export interface OperationalExpenseVerificationSummaryDto {
  companyId: number;
  activePolicyCode: string;
  activePolicyName: string;
  maxDaysToVerifyExpense: number;
  maxNonDeductibleCashAllowanceMxn: number;
  amountThresholdRequiringSoxHmacMxn: number;
  totalVouchersCount: number;
  pendingVerificationCount: number;
  totalAdvancedAmountMxn: number;
  totalVerifiedAmountMxn: number;
  totalPendingBalanceMxn: number;
  totalReceiptsCount: number;
  autoClassifiedByKeywordCount: number;
  activeKeywordsCount: number;
  yardExpenseTypesCount: number;
  activeBalanceAgreementsCount: number;
  totalAgreedBalanceMxn: number;
}
