// Vortex ERP - Modular Engine Types Part 194
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface SystemAdministrationKpisDto {
  totalActiveModulesCount: number;
  registeredSecurityProfilesCount: number;
  activeSystemNoticesCount: number;
  todayPageVisitsCount: number;
  activeValidationRulesCount: number;
}

export interface SystemModuleItemDto {
  id: number;
  companyId: number;
  moduleCode: string;
  displayName: string;
  description?: string;
  navigationPath?: string;
  targetFrame?: string;
  parentModuleId?: number;
  parentModuleName?: string;
  displayOrder: number;
  implementationStatus: string;
  classification: string;
  ponderationPoints: number;
  releasedForClient: boolean;
  releasedForQa: boolean;
  iconName?: string;
}

export interface CreateSystemModuleCommand {
  companyId: number;
  moduleCode: string;
  displayName: string;
  description?: string;
  navigationPath?: string;
  targetFrame?: string;
  parentModuleId?: number;
  displayOrder: number;
  classification: string;
  ponderationPoints: number;
  iconName?: string;
}

export interface SecurityProfileRoleDto {
  id: number;
  companyId: number;
  profileCode: string;
  profileName: string;
  description?: string;
  securityLevel: string;
  canAuthorizeExpenses: boolean;
  canModifyAgreements: boolean;
  canCancelInvoices: boolean;
  isRestrictedToAssignedBranch: boolean;
  assignedUsersCount: number;
  isActive: boolean;
}

export interface CreateSecurityProfileCommand {
  companyId: number;
  profileCode: string;
  profileName: string;
  description?: string;
  securityLevel: string;
  canAuthorizeExpenses: boolean;
  canModifyAgreements: boolean;
  canCancelInvoices: boolean;
  isRestrictedToAssignedBranch: boolean;
}

export interface ScreenPonderationWeightDto {
  id: number;
  companyId: number;
  systemModuleId: number;
  screenReference: string;
  menuOptionName: string;
  menuParentName: string;
  menuGrandparentName: string;
  ponderationPoints: number;
  operationalRiskLevel: string;
  functionalArea: string;
  responsiblePerson: string;
}

export interface CreateScreenPonderationCommand {
  companyId: number;
  systemModuleId: number;
  screenReference: string;
  menuOptionName: string;
  menuParentName: string;
  menuGrandparentName: string;
  ponderationPoints: number;
  operationalRiskLevel: string;
  functionalArea: string;
  responsiblePerson: string;
}

export interface SystemBroadcastNoticeDto {
  id: number;
  companyId: number;
  noticeCode: string;
  title: string;
  messageBody: string;
  severity: string;
  validFromUtc: string;
  validToUtc: string;
  requiresAcknowledgment: boolean;
  targetAudience: string;
  isActive: boolean;
  acknowledgmentsCount: number;
}

export interface CreateBroadcastNoticeCommand {
  companyId: number;
  title: string;
  messageBody: string;
  severity: string;
  validityDays: number;
  requiresAcknowledgment: boolean;
  targetAudience: string;
}

export interface TechnicalDocumentationDto {
  id: number;
  companyId: number;
  systemModuleId: number;
  moduleCode: string;
  documentTitle: string;
  documentSummary: string;
  technicalArchitectureNotes: string;
  primaryStoredProceduresList: string;
  versionNumber: string;
  authorEngineer: string;
  lastUpdatedDateUtc: string;
}

export interface CreateTechnicalDocumentationCommand {
  companyId: number;
  systemModuleId: number;
  moduleCode: string;
  documentTitle: string;
  documentSummary: string;
  technicalArchitectureNotes: string;
  primaryStoredProceduresList: string;
  versionNumber: string;
  authorEngineer: string;
}

export interface PageVisitAuditLogDto {
  id: number;
  companyId: number;
  screenReference: string;
  menuOptionName: string;
  username: string;
  userIpAddress: string;
  accessTimestampUtc: string;
  durationSeconds: number;
  httpMethod: string;
  responseStatusCode: number;
}

export interface RecordPageVisitCommand {
  companyId: number;
  screenReference: string;
  menuOptionName: string;
  username: string;
  userIpAddress: string;
  userAgent: string;
  durationSeconds: number;
}

export interface CompanyConfigurationParameterDto {
  id: number;
  companyId: number;
  parameterKey: string;
  parameterValue: string;
  valueType: string;
  parameterCategory: string;
  description?: string;
  requiresSuperAdmin: boolean;
}

export interface UpdateConfigurationParameterCommand {
  companyId: number;
  parameterKey: string;
  parameterValue: string;
}

export interface WorkflowActiveValidationRuleDto {
  id: number;
  companyId: number;
  workflowArea: string;
  validationRuleCode: string;
  validationRuleName: string;
  validationBehavior: string;
  isActiveForCompany: boolean;
  errorMessageText: string;
}

export interface ToggleValidationRuleCommand {
  companyId: number;
  validationRuleCode: string;
  isActive: boolean;
}

export interface StatusColorPaletteSchemeDto {
  id: number;
  companyId: number;
  contextCategory: string;
  statusCode: string;
  statusLabel: string;
  hexColorCode: string;
  hexBackgroundCode: string;
  badgeVariant: string;
  priorityOrder: number;
}

export interface CreateStatusColorCommand {
  companyId: number;
  contextCategory: string;
  statusCode: string;
  statusLabel: string;
  hexColorCode: string;
  hexBackgroundCode: string;
  badgeVariant: string;
  priorityOrder: number;
}

export interface PasswordRecoveryRequestCommand {
  companyId: number;
  username: string;
  email: string;
  clientIp: string;
}

export interface PasswordRecoveryResultDto {
  success: boolean;
  message: string;
  tokenHash?: string;
  expiresAtUtc?: string;
}

export interface AdvancedBillingKpisDto {
  totalMasterInvoicesCount: number;
  totalMasterBillingAmount: number;
  totalXmlBatchesProcessed: number;
  pendingDocumentsAlertCount: number;
  reconciledPaymentsAmount: number;
  pendingDebitNotesAmount: number;
}
