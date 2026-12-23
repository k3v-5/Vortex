// Vortex ERP - API domainsPart84
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart84 = {
systemAdministration: {
    getKpis: async (): Promise<import('../../types/modular-engine').SystemAdministrationKpisDto> => {
      return request<import('../../types/modular-engine').SystemAdministrationKpisDto>('/system-administration/kpis');
    },
    getModules: async (): Promise<import('../../types/modular-engine').SystemModuleItemDto[]> => {
      return request<import('../../types/modular-engine').SystemModuleItemDto[]>('/system-administration/modules');
    },
    createModule: async (payload: import('../../types/modular-engine').CreateSystemModuleCommand): Promise<import('../../types/modular-engine').SystemModuleItemDto> => {
      return request<import('../../types/modular-engine').SystemModuleItemDto>('/system-administration/modules', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSecurityProfiles: async (): Promise<import('../../types/modular-engine').SecurityProfileRoleDto[]> => {
      return request<import('../../types/modular-engine').SecurityProfileRoleDto[]>('/system-administration/security-profiles');
    },
    createSecurityProfile: async (payload: import('../../types/modular-engine').CreateSecurityProfileCommand): Promise<import('../../types/modular-engine').SecurityProfileRoleDto> => {
      return request<import('../../types/modular-engine').SecurityProfileRoleDto>('/system-administration/security-profiles', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getScreenPonderations: async (): Promise<import('../../types/modular-engine').ScreenPonderationWeightDto[]> => {
      return request<import('../../types/modular-engine').ScreenPonderationWeightDto[]>('/system-administration/screen-ponderations');
    },
    createScreenPonderation: async (payload: import('../../types/modular-engine').CreateScreenPonderationCommand): Promise<import('../../types/modular-engine').ScreenPonderationWeightDto> => {
      return request<import('../../types/modular-engine').ScreenPonderationWeightDto>('/system-administration/screen-ponderations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getNotices: async (): Promise<import('../../types/modular-engine').SystemBroadcastNoticeDto[]> => {
      return request<import('../../types/modular-engine').SystemBroadcastNoticeDto[]>('/system-administration/notices');
    },
    createNotice: async (payload: import('../../types/modular-engine').CreateBroadcastNoticeCommand): Promise<import('../../types/modular-engine').SystemBroadcastNoticeDto> => {
      return request<import('../../types/modular-engine').SystemBroadcastNoticeDto>('/system-administration/notices', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    acknowledgeNotice: async (id: number, username?: string): Promise<{ success: boolean }> => {
      const q = username ? `?username=${encodeURIComponent(username)}` : '';
      return request<{ success: boolean }>(`/system-administration/notices/${id}/acknowledge${q}`, {
        method: 'POST',
      });
    },
    getTechnicalDocumentation: async (): Promise<import('../../types/modular-engine').TechnicalDocumentationDto[]> => {
      return request<import('../../types/modular-engine').TechnicalDocumentationDto[]>('/system-administration/technical-documentation');
    },
    createTechnicalDocumentation: async (payload: import('../../types/modular-engine').CreateTechnicalDocumentationCommand): Promise<import('../../types/modular-engine').TechnicalDocumentationDto> => {
      return request<import('../../types/modular-engine').TechnicalDocumentationDto>('/system-administration/technical-documentation', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPageVisits: async (limit?: number): Promise<import('../../types/modular-engine').PageVisitAuditLogDto[]> => {
      const q = limit ? `?limit=${limit}` : '';
      return request<import('../../types/modular-engine').PageVisitAuditLogDto[]>(`/system-administration/page-visits${q}`);
    },
    recordPageVisit: async (payload: import('../../types/modular-engine').RecordPageVisitCommand): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>('/system-administration/page-visits', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getParameters: async (): Promise<import('../../types/modular-engine').CompanyConfigurationParameterDto[]> => {
      return request<import('../../types/modular-engine').CompanyConfigurationParameterDto[]>('/system-administration/parameters');
    },
    updateParameter: async (payload: import('../../types/modular-engine').UpdateConfigurationParameterCommand): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>('/system-administration/parameters', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getValidationRules: async (): Promise<import('../../types/modular-engine').WorkflowActiveValidationRuleDto[]> => {
      return request<import('../../types/modular-engine').WorkflowActiveValidationRuleDto[]>('/system-administration/validation-rules');
    },
    toggleValidationRule: async (payload: import('../../types/modular-engine').ToggleValidationRuleCommand): Promise<{ success: boolean }> => {
      return request<{ success: boolean }>('/system-administration/validation-rules/toggle', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getStatusColors: async (): Promise<import('../../types/modular-engine').StatusColorPaletteSchemeDto[]> => {
      return request<import('../../types/modular-engine').StatusColorPaletteSchemeDto[]>('/system-administration/status-colors');
    },
    createStatusColor: async (payload: import('../../types/modular-engine').CreateStatusColorCommand): Promise<import('../../types/modular-engine').StatusColorPaletteSchemeDto> => {
      return request<import('../../types/modular-engine').StatusColorPaletteSchemeDto>('/system-administration/status-colors', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    requestPasswordRecovery: async (payload: import('../../types/modular-engine').PasswordRecoveryRequestCommand): Promise<import('../../types/modular-engine').PasswordRecoveryResultDto> => {
      return request<import('../../types/modular-engine').PasswordRecoveryResultDto>('/system-administration/password-recovery', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
