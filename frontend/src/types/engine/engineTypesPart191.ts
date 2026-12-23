// Vortex ERP - Modular Engine Types Part 191
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

import type { CreateReportFilterParameterRequest, CreateReportRecipientRequest } from './engineTypesPart190';

export interface CreateAutomatedReportScheduleRequest {
  scheduleCode: string;
  reportName: string;
  reportType: string;
  exportFormat: string;
  frequency: string;
  executionTime: string;
  dayOfWeek?: number | null;
  dayOfMonth?: number | null;
  description?: string | null;
  recipients: CreateReportRecipientRequest[];
  filterParameters: CreateReportFilterParameterRequest[];
}

export interface UpdateAutomatedReportScheduleRequest {
  id: number;
  reportName: string;
  reportType: string;
  exportFormat: string;
  frequency: string;
  executionTime: string;
  dayOfWeek?: number | null;
  dayOfMonth?: number | null;
  isActive: boolean;
  description?: string | null;
}

export interface AsyncReportExecutionRequestDto {
  id: number;
  companyId: number;
  requestFolio: string;
  reportIdentifier: string;
  reportTitle: string;
  requestedByUsername: string;
  requestParametersJson: string;
  desiredFormat: 'EXCEL' | 'PDF' | 'CSV' | 'ZIP' | string;
  status: 'EN_COLA' | 'PROCESANDO' | 'COMPLETADO' | 'FALLIDO' | 'CANCELADO' | string;
  progressPercent: number;
  totalRowsProcessed: number;
  fileSizeBytes?: number | null;
  outputFileUrl?: string | null;
  errorDetails?: string | null;
  executionDurationMs: number;
  completedAtUtc?: string | null;
  createdAtUtc: string;
}

export interface EnqueueAsyncReportRequest {
  reportIdentifier: string;
  reportTitle: string;
  requestedByUsername: string;
  requestParametersJson: string;
  desiredFormat: string;
}

export interface GraphicDashboardItemDto {
  id: number;
  groupId: number;
  itemCode: string;
  title: string;
  chartType: 'BAR' | 'LINE' | 'DOUGHNUT' | 'AREA' | 'KPI_SPARK' | string;
  metricSourceKey: string;
  refreshIntervalMinutes: string;
  sortOrder: number;
  isVisible: boolean;
  chartConfigJson?: string | null;
}

export interface GraphicDashboardGroupDto {
  id: number;
  companyId: number;
  groupCode: string;
  name: string;
  operationalArea: string;
  description: string;
  displayOrder: number;
  isActive: boolean;
  items: GraphicDashboardItemDto[];
}

export interface CreateGraphicDashboardGroupRequest {
  groupCode: string;
  name: string;
  operationalArea: string;
  description: string;
  displayOrder: number;
}

export interface CreateGraphicDashboardItemRequest {
  groupId: number;
  itemCode: string;
  title: string;
  chartType: string;
  metricSourceKey: string;
  refreshIntervalMinutes: string;
  sortOrder: number;
  chartConfigJson?: string | null;
}

export interface AnalyticsMetricDefinitionDto {
  id: number;
  companyId: number;
  metricCode: string;
  name: string;
  businessCategory: string;
  formulaExpression: string;
  unitOfMeasure: string;
  targetBenchmarkValue: number;
  warningThresholdValue: number;
  criticalThresholdValue: number;
  isActive: boolean;
}

export interface CreateAnalyticsMetricRequest {
  metricCode: string;
  name: string;
  businessCategory: string;
  formulaExpression: string;
  unitOfMeasure: string;
  targetBenchmarkValue: number;
  warningThresholdValue: number;
  criticalThresholdValue: number;
}

export interface UpdateAnalyticsMetricRequest {
  id: number;
  name: string;
  businessCategory: string;
  formulaExpression: string;
  unitOfMeasure: string;
  targetBenchmarkValue: number;
  warningThresholdValue: number;
  criticalThresholdValue: number;
  isActive: boolean;
}

export interface NotificationOutboxAttachmentDto {
  id: number;
  outboxMessageId: number;
  fileName: string;
  mimeType: string;
  fileSizeBytes: number;
  storagePathOrUrl: string;
}

export interface NotificationOutboxMessageDto {
  id: number;
  companyId: number;
  messageTrackingId: string;
  subject: string;
  senderEmail: string;
  recipientsTo: string;
  recipientsCc?: string | null;
  recipientsBcc?: string | null;
  bodyHtml: string;
  priority: 'ALTA' | 'NORMAL' | 'BAJA' | string;
  status: 'PENDIENTE' | 'ENVIADO' | 'ERROR_REINTENTO' | 'FALLIDO_DEFINITIVO' | string;
  attemptCount: number;
  sentAtUtc?: string | null;
  lastErrorLog?: string | null;
  hasAttachments: boolean;
  createdAtUtc: string;
  attachments: NotificationOutboxAttachmentDto[];
}

export interface QueueNotificationAttachmentRequest {
  fileName: string;
  mimeType: string;
  fileSizeBytes: number;
  storagePathOrUrl: string;
}

export interface QueueNotificationMessageRequest {
  subject: string;
  senderEmail: string;
  recipientsTo: string;
  recipientsCc?: string | null;
  recipientsBcc?: string | null;
  bodyHtml: string;
  priority: string;
  attachments?: QueueNotificationAttachmentRequest[];
}

export interface BusinessIntelligenceInsightQueryDto {
  id: number;
  companyId: number;
  queryCode: string;
  userPrompt: string;
  analysisCategory: string;
  generatedExecutiveSummary: string;
  keyMetricsJson: string;
  processingDurationMs: number;
  status: string;
  createdAtUtc: string;
}

export interface ExecuteBiInsightQueryRequest {
  userPrompt: string;
  analysisCategory: string;
}

export interface AutomatedReportsBiKpisDto {
  totalActiveSchedules: number;
  queuedAsyncReports: number;
  sentEmailsToday: number;
  failedEmailsToday: number;
  totalBiQueries: number;
  totalMetricsDefined: number;
}

export interface CustomerPortalAccountDto {
  id: number;
  companyId: number;
  username: string;
  email: string;
  customerId: number;
  customerName: string;
  contactName: string;
  phoneNumber: string;
  isActive: boolean;
  lastLoginUtc?: string | null;
  allowedModules: string;
  restrictToOwnBranches: boolean;
  allowedBranchCodes: string;
}

export interface CreateCustomerPortalAccountRequest {
  username: string;
  email: string;
  password?: string;
  customerId: number;
  customerName: string;
  contactName: string;
  phoneNumber: string;
  allowedModules: string;
  restrictToOwnBranches: boolean;
  allowedBranchCodes: string;
}
