// Vortex ERP - API domainsPart87
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart87 = {
operationsCompliance: {
    getKpiSummary: async (): Promise<import('../../types/modular-engine').OperationsExcellenceKpiSummaryDto> => {
      return request<import('../../types/modular-engine').OperationsExcellenceKpiSummaryDto>('/operations-compliance/kpi-summary');
    },
    getIncidents: async (): Promise<import('../../types/modular-engine').OperationalIncidentReportDto[]> => {
      return request<import('../../types/modular-engine').OperationalIncidentReportDto[]>('/operations-compliance/incidents');
    },
    createIncident: async (payload: import('../../types/modular-engine').CreateIncidentReportRequest): Promise<import('../../types/modular-engine').OperationalIncidentReportDto> => {
      return request<import('../../types/modular-engine').OperationalIncidentReportDto>('/operations-compliance/incidents', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getChecklists: async (): Promise<import('../../types/modular-engine').VehicleInspectionChecklistDto[]> => {
      return request<import('../../types/modular-engine').VehicleInspectionChecklistDto[]>('/operations-compliance/checklists');
    },
    createChecklist: async (payload: import('../../types/modular-engine').CreateInspectionChecklistRequest): Promise<import('../../types/modular-engine').VehicleInspectionChecklistDto> => {
      return request<import('../../types/modular-engine').VehicleInspectionChecklistDto>('/operations-compliance/checklists', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getEvidenceAttachments: async (moduleName?: string): Promise<import('../../types/modular-engine').DigitalEvidenceAttachmentDto[]> => {
      const q = moduleName ? `?moduleName=${encodeURIComponent(moduleName)}` : '';
      return request<import('../../types/modular-engine').DigitalEvidenceAttachmentDto[]>(`/operations-compliance/evidences${q}`);
    },
    uploadEvidence: async (payload: import('../../types/modular-engine').UploadEvidenceAttachmentRequest): Promise<import('../../types/modular-engine').DigitalEvidenceAttachmentDto> => {
      return request<import('../../types/modular-engine').DigitalEvidenceAttachmentDto>('/operations-compliance/evidences', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSatUnits: async (): Promise<import('../../types/modular-engine').UnitOfMeasurementSatDto[]> => {
      return request<import('../../types/modular-engine').UnitOfMeasurementSatDto[]>('/operations-compliance/sat-units');
    },
    getSatHazmat: async (): Promise<import('../../types/modular-engine').HazmatPackagingSatCatalogDto[]> => {
      return request<import('../../types/modular-engine').HazmatPackagingSatCatalogDto[]>('/operations-compliance/hazmat-packaging');
    },
    getSavingsFundEnrollments: async (): Promise<import('../../types/modular-engine').SavingsFundPeriodEnrollmentDto[]> => {
      return request<import('../../types/modular-engine').SavingsFundPeriodEnrollmentDto[]>('/operations-compliance/savings-fund');
    },
    enrollSavingsFund: async (payload: import('../../types/modular-engine').EnrollEmployeeSavingsFundRequest): Promise<import('../../types/modular-engine').SavingsFundPeriodEnrollmentDto> => {
      return request<import('../../types/modular-engine').SavingsFundPeriodEnrollmentDto>('/operations-compliance/savings-fund', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTravelAdvances: async (): Promise<import('../../types/modular-engine').TravelAdvanceConsolidationDto[]> => {
      return request<import('../../types/modular-engine').TravelAdvanceConsolidationDto[]>('/operations-compliance/travel-advances');
    },
    consolidateTravelAdvances: async (payload: import('../../types/modular-engine').ConsolidateTravelAdvancesRequest): Promise<import('../../types/modular-engine').TravelAdvanceConsolidationDto> => {
      return request<import('../../types/modular-engine').TravelAdvanceConsolidationDto>('/operations-compliance/travel-advances', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSupplements: async (): Promise<import('../../types/modular-engine').CommercialAgreementSupplementDto[]> => {
      return request<import('../../types/modular-engine').CommercialAgreementSupplementDto[]>('/operations-compliance/supplements');
    },
    createSupplement: async (payload: import('../../types/modular-engine').CreateAgreementSupplementRequest): Promise<import('../../types/modular-engine').CommercialAgreementSupplementDto> => {
      return request<import('../../types/modular-engine').CommercialAgreementSupplementDto>('/operations-compliance/supplements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getHelpArticles: async (): Promise<import('../../types/modular-engine').SystemChangelogAndHelpArticleDto[]> => {
      return request<import('../../types/modular-engine').SystemChangelogAndHelpArticleDto[]>('/operations-compliance/help-articles');
    },
    createHelpArticle: async (payload: import('../../types/modular-engine').CreateHelpArticleRequest): Promise<import('../../types/modular-engine').SystemChangelogAndHelpArticleDto> => {
      return request<import('../../types/modular-engine').SystemChangelogAndHelpArticleDto>('/operations-compliance/help-articles', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

supportCopilot: {
    evaluateScreenDiagnostics: async (payload: import('../../types/support-copilot').EvaluateScreenDiagnosticsRequest): Promise<import('../../types/support-copilot').ScreenDiagnosticEvaluationResult> => {
      return request<import('../../types/support-copilot').ScreenDiagnosticEvaluationResult>('/navigation/support-copilot/diagnostics/evaluate', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getScreenKnowledge: async (screenKey: string): Promise<import('../../types/support-copilot').ScreenKnowledge[]> => {
      return request<import('../../types/support-copilot').ScreenKnowledge[]>(`/navigation/support-copilot/knowledge/${encodeURIComponent(screenKey)}`);
    },
    getUserSessions: async (): Promise<import('../../types/support-copilot').SupportChatSessionDetail[]> => {
      return request<import('../../types/support-copilot').SupportChatSessionDetail[]>('/navigation/support-copilot/user/sessions');
    },
    getUserSessionById: async (sessionId: number): Promise<import('../../types/support-copilot').SupportChatSessionDetail> => {
      return request<import('../../types/support-copilot').SupportChatSessionDetail>(`/navigation/support-copilot/user/sessions/${sessionId}`);
    },
    createUserSession: async (payload: import('../../types/support-copilot').CreateSupportSessionRequest): Promise<import('../../types/support-copilot').SupportChatSessionDetail> => {
      return request<import('../../types/support-copilot').SupportChatSessionDetail>('/navigation/support-copilot/user/sessions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    sendUserMessage: async (sessionId: number, payload: import('../../types/support-copilot').SendSupportMessageRequest): Promise<import('../../types/support-copilot').SupportChatMessage> => {
      return request<import('../../types/support-copilot').SupportChatMessage>(`/navigation/support-copilot/user/sessions/${sessionId}/messages`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    escalateUserSession: async (sessionId: number, payload: import('../../types/support-copilot').EscalateSupportSessionRequest): Promise<import('../../types/support-copilot').SupportChatSessionDetail> => {
      return request<import('../../types/support-copilot').SupportChatSessionDetail>(`/navigation/support-copilot/user/sessions/${sessionId}/escalate`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    submitUserFeedback: async (payload: import('../../types/support-copilot').SubmitUserSupportFeedbackRequest): Promise<boolean> => {
      return request<boolean>('/navigation/support-copilot/user/feedback', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCompanyQueue: async (status?: string, companyId?: number): Promise<import('../../types/support-copilot').SupportChatSessionDetail[]> => {
      const params = new URLSearchParams();
      if (status) params.set('status', status);
      if (companyId !== undefined && companyId > 0) params.set('filterCompanyId', String(companyId));
      const qs = params.toString();
      return request<import('../../types/support-copilot').SupportChatSessionDetail[]>(`/views/support-copilot/company/queue${qs ? `?${qs}` : ''}`);
    },
    claimCompanySession: async (sessionId: number, companyId?: number): Promise<import('../../types/support-copilot').SupportChatSessionDetail> => {
      const q = companyId && companyId > 0 ? `?filterCompanyId=${companyId}` : '';
      return request<import('../../types/support-copilot').SupportChatSessionDetail>(`/views/support-copilot/company/sessions/${sessionId}/claim${q}`, {
        method: 'POST',
      });
    },
    sendExecutiveReply: async (sessionId: number, payload: import('../../types/support-copilot').ExecutiveReplyRequest, companyId?: number): Promise<import('../../types/support-copilot').SupportChatMessage> => {
      const q = companyId && companyId > 0 ? `?filterCompanyId=${companyId}` : '';
      return request<import('../../types/support-copilot').SupportChatMessage>(`/views/support-copilot/company/sessions/${sessionId}/reply${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    submitCompanyLlmAudit: async (payload: import('../../types/support-copilot').SubmitCompanyLlmAuditRequest, companyId?: number): Promise<boolean> => {
      const q = companyId && companyId > 0 ? `?filterCompanyId=${companyId}` : '';
      return request<boolean>(`/views/support-copilot/company/audit-llm${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getGovernanceDashboard: async (companyId?: number): Promise<import('../../types/support-copilot').SupportGovernanceDashboard> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/support-copilot').SupportGovernanceDashboard>(`/executive-bi/support-copilot/dashboard${q}`);
    },
    getTenantCopilotSettings: async (companyId?: number): Promise<import('../../types/support-copilot').TenantCopilotSettings> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/support-copilot').TenantCopilotSettings>(`/executive-bi/support-copilot/settings${q}`);
    },
    updateTenantCopilotSettings: async (payload: import('../../types/support-copilot').TenantCopilotSettings): Promise<import('../../types/support-copilot').TenantCopilotSettings> => {
      return request<import('../../types/support-copilot').TenantCopilotSettings>('/executive-bi/support-copilot/settings', {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
  },
};
