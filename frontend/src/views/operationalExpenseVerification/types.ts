export interface OperationalExpenseVerificationViewProps {
  companyId?: number;
}

export interface NewVoucherFormState {
  employeeId: string;
  employeeCode: string;
  employeeName: string;
  driverClassificationB1: string;
  assignmentOrderFolio: string;
  unitEcoNumber: string;
  depositReferenceFolio: string;
  expenseCategory: string;
  currencyCodeB1: string;
  advancedAmount: string;
  efsInvoiceNumber: string;
  observations: string;
}

export interface NewReceiptFormState {
  voucherId: string;
  vendorRfc: string;
  vendorName: string;
  documentType: string;
  documentFolio: string;
  cfdiUuid: string;
  conceptDescription: string;
  subtotalAmount: string;
  vatRatePercent: string;
  authorizationTokenHmac: string;
}

export interface NewKeywordFormState {
  ruleCode: string;
  keywordPattern: string;
  expenseTypeClassification: string;
  ledgerAccountCode: string;
  ledgerAccountName: string;
  maxAutoApproveAmountMxn: string;
}

export interface NewAgreementFormState {
  voucherId: string;
  deductionFrequency: string;
  totalInstallmentsCount: string;
  authorizedByUser: string;
  authorizationTokenHmac: string;
  comments: string;
}
