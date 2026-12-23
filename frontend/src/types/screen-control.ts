export type ScreenSensitivityLevel = 'PUBLIC' | 'INTERNAL' | 'PII' | 'RESTRICTED';

export type CopilotLlmMode = 'LOCAL_RULE_ONLY' | 'LOCAL_LLM' | 'CLOUD_HYBRID';

export interface ScreenFieldSpecDto {
  id: number;
  fieldKey: string;
  domTargetId: string;
  labelEs: string;
  labelEn: string;
  dataType: string;
  isRequired: boolean;
  validationRuleExpr?: string | null;
  helpTextEs?: string | null;
  helpTextEn?: string | null;
  sensitivityLevel: ScreenSensitivityLevel;
  displayOrder: number;
}

export interface ScreenActionSpecDto {
  id: number;
  actionKey: string;
  domTargetId: string;
  labelEs: string;
  labelEn: string;
  requiredRbacAction: string;
  preconditionsJson?: string | null;
  displayOrder: number;
  isPermitted: boolean;
}

export interface ScreenBusinessRuleBindingDto {
  id: number;
  companyId: number;
  ruleKey: string;
  friendlyTitleEs: string;
  friendlyTitleEn: string;
  explanationEs: string;
  explanationEn: string;
  expectedErrorMessageEs?: string | null;
  expectedErrorMessageEn?: string | null;
  isActive: boolean;
  isCompanyOverride: boolean;
}

export interface EffectiveFeatureFlagEntryDto {
  flagKey: string;
  isEnabled: boolean;
  flagValue: string;
  category: string;
  sourceScope: 'GLOBAL' | 'TENANT_OVERRIDE' | string;
  sourceCompanyId: number;
  descriptionEs: string;
  descriptionEn: string;
}

export interface EffectiveFeatureFlagsDto {
  companyId: number;
  llmMode: CopilotLlmMode | string;
  ragEnabled: boolean;
  uiFocusEnabled: boolean;
  visualGuidesEnabled: boolean;
  allowRecordLevelLookup: boolean;
  piiMaskingRequired: boolean;
  flags: EffectiveFeatureFlagEntryDto[];
}

export interface EffectiveScreenManifestDto {
  screenKey: string;
  menuNodeId?: number | null;
  moduleCode: string;
  routePath: string;
  titleEs: string;
  titleEn: string;
  purposeEs: string;
  purposeEn: string;
  requiredPermission: string;
  minSensitivityLevel: ScreenSensitivityLevel;
  callerSensitivityLevel: ScreenSensitivityLevel;
  filteredOutFieldCount: number;
  version: string;
  fields: ScreenFieldSpecDto[];
  actions: ScreenActionSpecDto[];
  businessRules: ScreenBusinessRuleBindingDto[];
  effectiveFlags: EffectiveFeatureFlagsDto;
}

export interface ScreenManifestSummaryDto {
  id: number;
  screenKey: string;
  menuNodeId?: number | null;
  moduleCode: string;
  routePath: string;
  titleEs: string;
  titleEn: string;
  purposeEs: string;
  purposeEn: string;
  requiredPermission: string;
  minSensitivityLevel: ScreenSensitivityLevel;
  version: string;
  isActive: boolean;
  fieldCount: number;
  restrictedOrPiiFieldCount: number;
  actionCount: number;
  ruleCount: number;
}

export interface ScreenManifestDetailDto {
  id: number;
  screenKey: string;
  menuNodeId?: number | null;
  moduleCode: string;
  routePath: string;
  titleEs: string;
  titleEn: string;
  purposeEs: string;
  purposeEn: string;
  requiredPermission: string;
  minSensitivityLevel: ScreenSensitivityLevel;
  version: string;
  isActive: boolean;
  fields: ScreenFieldSpecDto[];
  actions: ScreenActionSpecDto[];
  businessRules: ScreenBusinessRuleBindingDto[];
}

export interface TenantFeatureFlagDto {
  flagKey: string;
  category: string;
  descriptionEs: string;
  descriptionEn: string;
  globalIsEnabled: boolean;
  globalValue: string;
  hasTenantOverride: boolean;
  tenantIsEnabled?: boolean | null;
  tenantValue?: string | null;
  effectiveIsEnabled: boolean;
  effectiveValue: string;
  effectiveScope: 'GLOBAL' | 'TENANT_OVERRIDE' | string;
  updatedAtUtc?: string | null;
}

export interface UpsertScreenManifestRequest {
  menuNodeId?: number | null;
  moduleCode: string;
  routePath: string;
  titleEs: string;
  titleEn: string;
  purposeEs: string;
  purposeEn: string;
  requiredPermission: string;
  minSensitivityLevel: ScreenSensitivityLevel;
  version: string;
  isActive: boolean;
  fields?: Array<Omit<ScreenFieldSpecDto, 'id'>>;
  actions?: Array<Omit<ScreenActionSpecDto, 'id' | 'isPermitted'>>;
  businessRules?: Array<{
    ruleKey: string;
    friendlyTitleEs: string;
    friendlyTitleEn: string;
    explanationEs: string;
    explanationEn: string;
    expectedErrorMessageEs?: string | null;
    expectedErrorMessageEn?: string | null;
    isActive: boolean;
  }>;
}

export interface UpsertTenantFeatureFlagRequest {
  isEnabled: boolean;
  flagValue: string;
  scope?: 'GLOBAL' | 'TENANT';
  category?: string;
  descriptionEs?: string;
  descriptionEn?: string;
}

export type VisualGuideApprovalStatus = 'DRAFT' | 'APPROVED' | 'ARCHIVED';

export interface ScreenVisualGuideStepDto {
  id: number;
  stepOrder: number;
  domTargetId: string;
  titleEs: string;
  titleEn: string;
  instructionEs: string;
  instructionEn: string;
  hotspotXPercent: number;
  hotspotYPercent: number;
  hotspotWidthPercent: number;
  hotspotHeightPercent: number;
  sensitivityLevel: ScreenSensitivityLevel;
}

export interface ScreenVisualGuideDto {
  id: number;
  screenManifestId: number;
  screenKey: string;
  screenTitleEs: string;
  companyId: number;
  guideCode: string;
  titleEs: string;
  titleEn: string;
  summaryEs: string;
  summaryEn: string;
  assetUrl: string;
  assetObjectKey: string;
  viewportWidth: number;
  viewportHeight: number;
  approvalStatus: VisualGuideApprovalStatus | string;
  approvedBy?: string | null;
  approvedAtUtc?: string | null;
  filteredOutStepCount: number;
  steps: ScreenVisualGuideStepDto[];
}

export interface UpsertVisualGuideRequest {
  guideCode: string;
  titleEs: string;
  titleEn: string;
  summaryEs: string;
  summaryEn: string;
  assetObjectKey?: string;
  viewportWidth: number;
  viewportHeight: number;
  approvalStatus?: VisualGuideApprovalStatus;
  steps: Array<Omit<ScreenVisualGuideStepDto, 'id'>>;
}

export interface RagSearchRequest {
  query: string;
  activeScreenKey?: string | null;
  topK?: number;
}

export interface RagChunkHitDto {
  chunkId: number;
  companyId: number;
  screenKey: string;
  sourceType: string;
  sourceKey: string;
  sensitivityLevel: ScreenSensitivityLevel;
  titleEs: string;
  titleEn: string;
  contentEs: string;
  contentEn: string;
  citationLabel: string;
  uiActionHint?: string | null;
  uiActionHintEn?: string | null;
  score: number;
  vectorScore: number;
  lexicalScore: number;
  wasPiiRedacted: boolean;
}

export interface RagSearchResponseDto {
  query: string;
  sanitizedQuery: string;
  callerSensitivityLevel: ScreenSensitivityLevel;
  llmMode: string;
  piiMaskingApplied: boolean;
  totalCandidateChunks: number;
  filteredOutBySecurityCount: number;
  redactionCount: number;
  hits: RagChunkHitDto[];
}

export interface RagIndexRunResultDto {
  companyId: number;
  chunksInserted: number;
  chunksUpdated: number;
  chunksUnchanged: number;
  chunksDeactivated: number;
  totalActiveChunks: number;
  indexedAtUtc: string;
}

export interface RagIndexStatusDto {
  companyId: number;
  totalActiveChunks: number;
  globalChunks: number;
  tenantChunks: number;
  manifestChunks: number;
  ruleChunks: number;
  guideChunks: number;
  auditedKnowledgeChunks: number;
  lastIndexedAtUtc?: string | null;
  embeddingModel?: string;
  vectorEngine?: string;
  coveredScreenCount?: number;
  degradedFallbackChunks?: number;
  isDegraded?: boolean;
  activeProviderType?: string;
  activeDimensions?: number;
}

export interface TenantCopilotQuotaDto {
  companyId: number;
  monthlyTokenLimit: number;
  monthlyTokensUsed: number;
  dailyRequestLimit: number;
  dailyRequestsUsed: number;
  periodYearMonth: string;
  alertThresholdPercent: number;
  blockOnQuotaExceeded: boolean;
  isNearLimit: boolean;
  isExceeded: boolean;
}

export interface UpsertTenantCopilotQuotaRequest {
  monthlyTokenLimit: number;
  dailyRequestLimit: number;
  alertThresholdPercent: number;
  blockOnQuotaExceeded: boolean;
}

export interface McpToolInvocationAuditDto {
  id: number;
  companyId: number;
  userId: number;
  username: string;
  toolName: string;
  screenKey?: string | null;
  callerSensitivityLevel: ScreenSensitivityLevel;
  succeeded: boolean;
  errorCode?: string | null;
  estimatedTokens: number;
  redactionCount: number;
  latencyMs: number;
  invokedAtUtc: string;
}

export interface McpToolDescriptorDto {
  name: string;
  description: string;
}


