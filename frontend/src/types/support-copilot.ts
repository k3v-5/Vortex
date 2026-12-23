export interface ScreenFieldIssue {
  fieldName: string;
  fieldLabel: string;
  ruleType: string;
  errorCode: string;
  severity: 'ERROR' | 'WARNING' | 'PRECONDITION';
  errorMessage: string;
  currentRawValue?: string | null;
  remediationHint?: string | null;
}

export interface EvaluateScreenDiagnosticsRequest {
  screenKey: string;
  screenTitle: string;
  issues: ScreenFieldIssue[];
  recordTelemetry?: boolean;
}

export interface ScreenDiagnosticEvaluationResult {
  screenKey: string;
  isReadyForSubmission: boolean;
  errorCount: number;
  warningCount: number;
  summaryStatus: string;
  enrichedIssues: ScreenFieldIssue[];
  activeBusinessRulesSummary: string[];
}

export interface ScreenKnowledge {
  id: number;
  companyId: number;
  screenKey: string;
  domain: string;
  topicCode: string;
  questionPattern: string;
  officialGuidanceEn: string;
  officialGuidanceEs?: string | null;
  requiredFieldsChecklist: string[];
  commonValidationFixes: string[];
  isCompanyVerifiedOverride: boolean;
}

export interface LiveScreenSnapshotPayload {
  activeTab?: string;
  activeFiltersSummary?: Record<string, string>;
  missingRequiredFields: string[];
  selectedEntityLabel?: string;
  updatedAtIso?: string;
}

export interface CreateSupportSessionRequest {
  screenKey: string;
  screenTitle: string;
  subject: string;
  initialMessage: string;
  activeScreenIssues?: ScreenFieldIssue[];
  language?: string;
  liveSnapshot?: LiveScreenSnapshotPayload;
}

export interface SendSupportMessageRequest {
  sessionId: number;
  messageText: string;
  screenKey: string;
  activeScreenIssues?: ScreenFieldIssue[];
  language?: string;
  liveSnapshot?: LiveScreenSnapshotPayload;
}

export interface EscalateSupportSessionRequest {
  sessionId: number;
  reason: string;
  activeScreenIssues?: ScreenFieldIssue[];
  language?: string;
}

export interface SubmitUserSupportFeedbackRequest {
  sessionId: number;
  messageId?: number | null;
  isHelpfulByUser?: boolean | null;
  userReactionNote?: string | null;
  sessionCsatRating?: number | null;
  sessionFeedbackComment?: string | null;
  language?: string;
}

export interface SubmitCompanyLlmAuditRequest {
  sessionId: number;
  messageId?: number | null;
  llmQualityRating: number;
  evaluationTag: string;
  auditNotes?: string | null;
  questionPattern?: string | null;
  correctedOfficialAnswer?: string | null;
  correctedOfficialAnswerEs?: string | null;
  correctedOfficialAnswerEn?: string | null;
}

export type SubmitCompanyLlmAuditRequestDto = SubmitCompanyLlmAuditRequest;

export interface ExecutiveReplyRequest {
  sessionId: number;
  messageText: string;
  markAsResolved?: boolean;
}

export interface TenantCopilotSettings {
  companyId: number;
  activeProvider: string;
  modelName: string;
  endpointUrl?: string | null;
  confidenceThreshold: number;
  maxAiTurnsBeforeEscalation: number;
  autoEscalateOnNegativeFeedback: boolean;
  autoEscalateOnProviderOffline: boolean;
  systemPromptTemplate: string;
  isActive: boolean;
}

export interface ScreenErrorHeatmapItem {
  screenKey: string;
  fieldName: string;
  fieldLabel: string;
  ruleType: string;
  occurrenceCount: number;
  escalatedCount: number;
  escalationRatePercentage: number;
  lastOccurredAtUtc: string;
}

export interface SupportGovernanceDashboard {
  totalScreenIssuesDetected: number;
  tier1ContainedCount: number;
  tier1ContainmentRate: number;
  tier2AiHandledCount: number;
  tier2ResolutionRate: number;
  tier3ExecutiveEscalatedCount: number;
  tier3EscalationRate: number;
  averageUserCsatRating: number;
  totalCsatResponses: number;
  averageCompanyLlmGrade: number;
  totalCompanyLlmAudits: number;
  screenErrorHeatmap: ScreenErrorHeatmapItem[];
  companySettings: TenantCopilotSettings[];
}

export interface SupportChatMessage {
  id: number;
  sessionId: number;
  companyId: number;
  senderType: 'USER' | 'AI_COPILOT' | 'HUMAN_EXECUTIVE' | 'SYSTEM_HANDOFF';
  senderUserId?: number | null;
  senderDisplayName: string;
  messageText: string;
  aiProviderName?: string | null;
  aiConfidenceScore?: number | null;
  aiLatencyMs?: number | null;
  matchedRuleOrKnowledgeCode?: string | null;
  isHelpfulByUser?: boolean | null;
  userReactionNote?: string | null;
  companyMessageGrade?: number | null;
  companyDiagnosticTag?: string | null;
  correctedOfficialAnswer?: string | null;
  sentAtUtc: string;
}

export interface SupportChatSessionDetail {
  id: number;
  companyId: number;
  userId: number;
  username: string;
  userFullName: string;
  assignedExecutiveUserId?: number | null;
  assignedExecutiveName?: string | null;
  screenKey: string;
  screenTitle: string;
  subject: string;
  currentTier: 'TIER1_VALIDATOR' | 'TIER2_AI_COPILOT' | 'TIER3_HUMAN_EXECUTIVE';
  status: 'AI_ACTIVE' | 'ESCALATED_PENDING' | 'EXECUTIVE_ACTIVE' | 'RESOLVED' | 'CLOSED';
  priority: 'LOW' | 'NORMAL' | 'HIGH' | 'CRITICAL';
  escalationReason?: string | null;
  activeScreenErrors: ScreenFieldIssue[];
  userCsatRating?: number | null;
  userFeedbackComment?: string | null;
  userRatedAtUtc?: string | null;
  companyLlmQualityRating?: number | null;
  companyLlmEvaluationTag?: string | null;
  companyLlmAuditNotes?: string | null;
  auditedByExecutiveUserId?: number | null;
  companyAuditedAtUtc?: string | null;
  lastActivityAtUtc: string;
  escalatedAtUtc?: string | null;
  resolvedAtUtc?: string | null;
  messages: SupportChatMessage[];
}
