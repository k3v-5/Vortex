// Vortex ERP - Modular Engine Types Part 200
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface PersonnelChecklistItemDto {
  id: number;
  companyId: number;
  sectionId: number;
  sectionName: string;
  itemCode: string;
  requirementName: string;
  isMandatory: boolean;
  requiresExpirationDate: boolean;
  validityPeriodMonths: number;
  alertThresholdDays: number;
  appliesToCategory: string;
  status: string;
}

export interface PersonnelChecklistItemDto {
  id: number;
  companyId: number;
  sectionId: number;
  itemCode: string;
  itemDescription: string;
  documentType: string;
  isMandatory: boolean;
  requiresFileAttachment: boolean;
  expiryValidationRequired: boolean;
  order: number;
  status: string;
  createdAtUtc: string;
}

export interface CorporateBankAccountDto {
  id: number;
  companyId: number;
  bankId: number;
  bankCode: string;
  bankName: string;
  accountNumber: string;
  clabe: string;
  currency: string;
  alias: string;
  accountType: string;
  accountingAccount: string;
  complementaryAccountingAccount: string;
  initialBalance: number;
  currentBalance: number;
  ledgerBalance: number;
  contactName: string;
  contactPhone: string;
  affinityGroup: string;
  status: string;
  visibleInMobile: boolean;
  visibleInPayrollFiscal: boolean;
  visibleInPayables: boolean;
  comments: string;
}

export interface CorporateBankAccountDto {
  id: number;
  companyId: number;
  accountNumber: string;
  clabeNumber: string;
  bankKey: string;
  bankName: string;
  branchName: string;
  currency: string;
  accountType: string;
  initialBalance: number;
  currentBalance: number;
  accountingLedgerCode: string;
  satBankCode: string;
  requiresDualAuthorization: boolean;
  isActive: boolean;
}
