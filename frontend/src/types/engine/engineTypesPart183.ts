// Vortex ERP - Modular Engine Types Part 183
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface InterAccountFundTransferDto {
  id: number;
  companyId: number;
  transferFolio: string;
  sourceBankAccountId: number;
  sourceAccountNumber: string;
  destinationBankAccountId: number;
  destinationAccountNumber: string;
  transferAmountMxn: number;
  currencyCode: string;
  exchangeRate: number;
  transferDateUtc: string;
  bankingReference: string;
  status: string;
  authorizationUser: string;
  remarks: string;
  createdAtUtc: string;
}

export interface ExecuteInterAccountTransferRequest {
  transferFolio: string;
  sourceBankAccountId: number;
  sourceAccountNumber: string;
  destinationBankAccountId: number;
  destinationAccountNumber: string;
  transferAmountMxn: number;
  currencyCode: string;
  bankingReference: string;
  authorizationUser: string;
  remarks: string;
}

export interface FinancialBillingCutoffDto {
  id: number;
  companyId: number;
  cutoffFolio: string;
  cutoffDateUtc: string;
  cutoffType: string;
  periodYear: number;
  totalOrdersCount: number;
  totalBilledMxn: number;
  totalCollectedMxn: number;
  pendingBalanceMxn: number;
  status: string;
  approvedBy: string;
  createdAtUtc: string;
}

export interface CreateFinancialBillingCutoffRequest {
  cutoffFolio: string;
  cutoffDateUtc: string;
  cutoffType: string;
  periodYear: number;
  totalOrdersCount: number;
  totalBilledMxn: number;
  totalCollectedMxn: number;
  approvedBy: string;
}

export interface LogisticsAgingBalanceItemDto {
  id: number;
  companyId: number;
  clientId: number;
  clientName: string;
  invoiceId: number;
  invoiceFolio: string;
  fiscalUuid: string;
  invoiceDateUtc: string;
  dueDateUtc: string;
  totalAmountMxn: number;
  currentBalanceMxn: number;
  daysOverdue: number;
  agingBucket: string;
  lastPaymentDateUtc?: string | null;
  createdAtUtc: string;
}

export interface RegisterLogisticsAgingBalanceRequest {
  clientId: number;
  clientName: string;
  invoiceId: number;
  invoiceFolio: string;
  fiscalUuid: string;
  invoiceDateUtc: string;
  dueDateUtc: string;
  totalAmountMxn: number;
  currentBalanceMxn: number;
}

export interface CorporateExpenseCardDto {
  id: number;
  companyId: number;
  cardNumberMasked: string;
  bankOrVendorName: string;
  cardType: string;
  creditLimitMxn: number;
  currentBalanceMxn: number;
  assignedEmployeeId?: number | null;
  assignedEmployeeName: string;
  expirationDateUtc: string;
  status: string;
  createdAtUtc: string;
}

export interface CreateCorporateExpenseCardRequest {
  cardNumberMasked: string;
  bankOrVendorName: string;
  cardType: string;
  creditLimitMxn: number;
  expirationDateUtc: string;
}

export interface ExpenseCardAssignmentDto {
  id: number;
  companyId: number;
  cardId: number;
  cardNumberMasked: string;
  employeeId: number;
  employeeName: string;
  assignmentDateUtc: string;
  releaseDateUtc?: string | null;
  assignedBy: string;
  dailySpendingLimitMxn: number;
  isPrimaryCard: boolean;
  notes: string;
  createdAtUtc: string;
}

export interface AssignExpenseCardRequest {
  cardId: number;
  employeeId: number;
  employeeName: string;
  assignedBy: string;
  dailySpendingLimitMxn: number;
  notes: string;
}

export interface CorporateGovernanceKpisDto {
  totalShareholders: number;
  totalShareholdingPercentageRepresented: number;
  totalCompanyGroups: number;
  configuredParametersCount: number;
  activeOperatingBasesCount: number;
  totalDepartmentsCount: number;
  totalJobPositionsCount: number;
  pendingRequisitionsCount: number;
  approvedRequisitionsCount: number;
  totalActiveVacanciesRequested: number;
}

export interface CorporateShareholderDto {
  id: number;
  companyId: number;
  fullName: string;
  rfc: string;
  postalCode: string;
  nationality: string;
  shareholdingPercentage: number;
  sharesCount: number;
  votingPowerPercentage: number;
  status: string;
  boardRole: string;
  createdAtUtc: string;
}

export interface CreateCorporateShareholderRequest {
  fullName: string;
  rfc: string;
  postalCode: string;
  nationality: string;
  shareholdingPercentage: number;
  sharesCount: number;
  votingPowerPercentage: number;
  boardRole: string;
}

export interface CorporateCompanyGroupDto {
  id: number;
  companyId: number;
  groupCode: string;
  groupName: string;
  groupType: string;
  description: string;
  shareData: boolean;
  shareCompanies: boolean;
  status: string;
  createdAtUtc: string;
}

export interface CreateCorporateCompanyGroupRequest {
  groupCode: string;
  groupName: string;
  groupType: string;
  description: string;
  shareData: boolean;
  shareCompanies: boolean;
}

export interface CompanyParameterSettingDto {
  id: number;
  companyId: number;
  parameterKey: string;
  parameterName: string;
  parameterValue: string;
  dataType: string;
  category: string;
  description: string;
  isEditable: boolean;
  createdAtUtc: string;
}

export interface SaveCompanyParameterSettingRequest {
  parameterKey: string;
  parameterName: string;
  parameterValue: string;
  dataType: string;
  category: string;
  description: string;
  isEditable: boolean;
}

export interface OperatingBaseParameterDto {
  id: number;
  companyId: number;
  baseId: number;
  baseName: string;
  parameterKey: string;
  parameterName: string;
  parameterValue: string;
  dataType: string;
  description: string;
  createdAtUtc: string;
}

export interface SaveOperatingBaseParameterRequest {
  baseId: number;
  parameterKey: string;
  parameterName: string;
  parameterValue: string;
  dataType: string;
  description: string;
}
