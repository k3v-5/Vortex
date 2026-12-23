// Vortex ERP - Modular Engine Types Part 119
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface FinancialStatementConfigurationDto {
  id: number;
  companyId: number;
  name: string;
  statementType: string;
  accountantName: string;
  professionalLicense: string;
  authorizerName: string;
  authorizerPosition: string;
  reportLegend?: string;
  compareAgainstBudget: boolean;
  status: string;
  approvalSealSha256?: string;
  sectionsCount: number;
  mappedAccountsCount: number;
  createdAtUtc: string;
}

export interface FinancialStatementLineItemReportDto {
  accountCode: string;
  accountName: string;
  currentMonthActualMxn: number;
  currentMonthBudgetMxn: number;
  currentMonthVarianceMxn: number;
  currentMonthVariancePercent: number;
  yearToDateActualMxn: number;
  yearToDateBudgetMxn: number;
  yearToDateVarianceMxn: number;
  yearToDateVariancePercent: number;
}

export interface FinancialStatementSectionReportDto {
  sectionId: number;
  sectionTitle: string;
  sectionClassification: string;
  orderIndex: number;
  isCalculatedTotal: boolean;
  sectionTotalCurrentMonthMxn: number;
  sectionTotalYearToDateMxn: number;
  lineItems: FinancialStatementLineItemReportDto[];
}

export interface FinancialStatementReportResultDto {
  configurationId: number;
  statementName: string;
  statementType: string;
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  periodLabel: string;
  accountantName: string;
  professionalLicense: string;
  authorizerName: string;
  authorizerPosition: string;
  reportLegend?: string;
  totalRevenuesMxn: number;
  totalCostOfSalesMxn: number;
  grossProfitMxn: number;
  totalOperatingExpensesMxn: number;
  operatingIncomeMxn: number;
  netIncomeMxn: number;
  totalAssetsMxn: number;
  totalLiabilitiesMxn: number;
  totalEquityMxn: number;
  isBalanced: boolean;
  approvalSealSha256?: string;
  sections: FinancialStatementSectionReportDto[];
}

export interface TrialBalanceLineItemDto {
  accountCode: string;
  accountName: string;
  satGroupingCode: string;
  accountLevel: number;
  nature: string;
  initialBalanceMxn: number;
  debitMxn: number;
  creditMxn: number;
  finalBalanceMxn: number;
}

export interface TrialBalanceReportResultDto {
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  totalInitialBalanceMxn: number;
  totalDebitsMxn: number;
  totalCreditsMxn: number;
  totalFinalBalanceMxn: number;
  isBalanced: boolean;
  items: TrialBalanceLineItemDto[];
}

export interface AccountingPeriodControlDto {
  id: number;
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  monthName: string;
  status: string;
  closedAtUtc?: string;
  closedByUser?: string;
  totalDebitsMxn: number;
  totalCreditsMxn: number;
  netIncomeMxn: number;
  closingHashSha256?: string;
}

export interface CompanyAccountingParameterDto {
  id: number;
  companyId: number;
  grouping: string;
  parameterKey: string;
  possibleValues?: string;
  captureValueAllowed: boolean;
  manualCaptureAllowed: boolean;
  parameterValue: string;
  requiresAccountCode: boolean;
  accountId?: number;
  accountCode?: string;
  accountName?: string;
  description: string;
  status: string;
  updatedAtUtc?: string;
}

export interface AccountingAuxiliaryLedgerLineDto {
  id: number;
  journalEntryId: number;
  journalEntryFolio: string;
  journalEntryType: string;
  entryDateUtc: string;
  accountCode: string;
  accountName: string;
  beneficiaryName?: string;
  reference?: string;
  concept: string;
  debitMxn: number;
  creditMxn: number;
  runningBalanceMxn: number;
  isFiscal: boolean;
  cfdiUuid?: string;
}

export interface AccountingAuxiliaryLedgerResultDto {
  startAccountCode: string;
  endAccountCode: string;
  startDateUtc: string;
  endDateUtc: string;
  totalInitialBalanceMxn: number;
  totalDebitsMxn: number;
  totalCreditsMxn: number;
  totalFinalBalanceMxn: number;
  entries: AccountingAuxiliaryLedgerLineDto[];
}

export interface FinancialStatementKpisDto {
  companyId: number;
  fiscalYear: number;
  fiscalMonth: number;
  netRevenueMxn: number;
  grossMarginPercent: number;
  operatingMarginPercent: number;
  netIncomeMxn: number;
  totalAssetsMxn: number;
  totalLiabilitiesMxn: number;
  totalEquityMxn: number;
  currentRatio: number;
  openPeriodsCount: number;
  closedPeriodsCount: number;
  isFiscalTrialBalanced: boolean;
}

export interface ServiceDeskDashboardKpisDto {
  totalActiveTickets: number;
  newTicketsCount: number;
  inProgressTicketsCount: number;
  resolvedTicketsCount: number;
  closedThisMonthCount: number;
  slaBreachedCount: number;
  slaCompliancePercentage: number;
  averageResolutionHours: number;
  criticalHaltsCount: number;
  averageUserSatisfactionScore: number;
}

export interface ServiceDeskTicketDto {
  id: number;
  companyId: number;
  ticketFolio: string;
  title: string;
  description: string;
  ticketType: string;
  priority: string;
  status: string;
  requesterUserName: string;
  requesterEmail: string;
  requesterDepartment: string;
  requesterWorkstationOrDevice: string;
  systemModuleCategory: string;
  assignedEngineerUserName?: string;
  assignedAtUtc?: string;
  reportedAtUtc: string;
  workStartedAtUtc?: string;
  workFinishedAtUtc?: string;
  resolvedAtUtc?: string;
  closedAtUtc?: string;
  closedByUserName?: string;
  slaCommittedHours: number;
  slaDueAtUtc: string;
  isSlaBreached: boolean;
  isCriticalSystemHalt: boolean;
  estimatedLaborHours: number;
  actualLaborHours: number;
  resolutionNotes?: string;
  rootCauseAnalysis?: string;
  userRatingScore: number;
  userFeedbackComments?: string;
  digitalClosingSealSha256?: string;
  parentTicketId: number;
  reworkCount: number;
  tasksCount: number;
  attachmentsCount: number;
}

export interface CreateTicketRequest {
  companyId: number;
  title: string;
  description: string;
  ticketType: string;
  priority: string;
  requesterUserName: string;
  requesterEmail: string;
  requesterDepartment: string;
  requesterWorkstationOrDevice: string;
  systemModuleCategory: string;
  isCriticalSystemHalt: boolean;
  estimatedLaborHours: number;
  parentTicketId?: number;
}
