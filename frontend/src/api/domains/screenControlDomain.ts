// Vortex ERP - Screen Control, Feature Flags & Visual Guides API Domain
import { fetchWithAuth, request } from '../baseClient';
import type {
  EffectiveFeatureFlagsDto,
  EffectiveScreenManifestDto,
  McpToolDescriptorDto,
  McpToolInvocationAuditDto,
  RagIndexRunResultDto,
  RagIndexStatusDto,
  RagSearchRequest,
  RagSearchResponseDto,
  ScreenManifestDetailDto,
  ScreenManifestSummaryDto,
  ScreenVisualGuideDto,
  TenantCopilotQuotaDto,
  TenantFeatureFlagDto,
  UpsertScreenManifestRequest,
  UpsertTenantCopilotQuotaRequest,
  UpsertTenantFeatureFlagRequest,
  UpsertVisualGuideRequest,
  VisualGuideApprovalStatus,
} from '../../types/screen-control';

export const screenControlDomain = {
  screenControl: {
    getEffectiveManifest: async (screenKey: string): Promise<EffectiveScreenManifestDto> => {
      return request<EffectiveScreenManifestDto>(
        `/navigation/screen-control/effective/${encodeURIComponent(screenKey)}`
      );
    },
    getEffectiveFlags: async (): Promise<EffectiveFeatureFlagsDto> => {
      return request<EffectiveFeatureFlagsDto>('/navigation/screen-control/flags');
    },
    getScreenGuides: async (screenKey: string): Promise<ScreenVisualGuideDto[]> => {
      return request<ScreenVisualGuideDto[]>(
        `/navigation/screen-control/guides/screen/${encodeURIComponent(screenKey)}`
      );
    },
    getGuideByCode: async (guideCode: string): Promise<ScreenVisualGuideDto> => {
      return request<ScreenVisualGuideDto>(
        `/navigation/screen-control/guides/by-code/${encodeURIComponent(guideCode)}`
      );
    },
    fetchGuideAssetBlobUrl: async (guideId: number): Promise<string | null> => {
      const response = await fetchWithAuth(`/navigation/screen-control/guides/${guideId}/asset`);
      if (!response.ok) return null;
      const blob = await response.blob();
      return URL.createObjectURL(blob);
    },
    listManifests: async (companyId?: number): Promise<ScreenManifestSummaryDto[]> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<ScreenManifestSummaryDto[]>(`/screen-control/manifests${q}`);
    },
    getManifestDetail: async (screenKey: string, companyId?: number): Promise<ScreenManifestDetailDto> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<ScreenManifestDetailDto>(
        `/screen-control/manifests/${encodeURIComponent(screenKey)}${q}`
      );
    },
    saveManifest: async (
      screenKey: string,
      payload: UpsertScreenManifestRequest,
      companyId?: number
    ): Promise<ScreenManifestDetailDto> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<ScreenManifestDetailDto>(
        `/screen-control/manifests/${encodeURIComponent(screenKey)}${q}`,
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    listAdminFlags: async (companyId?: number): Promise<TenantFeatureFlagDto[]> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<TenantFeatureFlagDto[]>(`/screen-control/flags${q}`);
    },
    saveFlag: async (
      flagKey: string,
      payload: UpsertTenantFeatureFlagRequest,
      companyId?: number
    ): Promise<TenantFeatureFlagDto> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<TenantFeatureFlagDto>(
        `/screen-control/flags/${encodeURIComponent(flagKey)}${q}`,
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    deleteTenantFlagOverride: async (flagKey: string, companyId?: number): Promise<boolean> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<boolean>(`/screen-control/flags/${encodeURIComponent(flagKey)}${q}`, {
        method: 'DELETE',
      });
    },
    listAdminGuides: async (companyId?: number, screenKey?: string): Promise<ScreenVisualGuideDto[]> => {
      const params = new URLSearchParams();
      if (companyId && companyId > 0) params.set('companyId', String(companyId));
      if (screenKey) params.set('screenKey', screenKey);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<ScreenVisualGuideDto[]>(`/screen-control/guides${q}`);
    },
    saveGuide: async (
      screenKey: string,
      payload: UpsertVisualGuideRequest,
      companyId?: number
    ): Promise<ScreenVisualGuideDto> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<ScreenVisualGuideDto>(
        `/screen-control/guides/${encodeURIComponent(screenKey)}${q}`,
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    setGuideApproval: async (
      guideId: number,
      approvalStatus: VisualGuideApprovalStatus,
      companyId?: number
    ): Promise<ScreenVisualGuideDto> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<ScreenVisualGuideDto>(
        `/screen-control/guides/${guideId}/approval${q}`,
        {
          method: 'POST',
          body: JSON.stringify({ approvalStatus }),
        }
      );
    },
    searchRag: async (query: string, screenKey?: string, topK = 5): Promise<RagSearchResponseDto> => {
      const params = new URLSearchParams({ q: query, topK: String(topK) });
      if (screenKey) params.set('screenKey', screenKey);
      return request<RagSearchResponseDto>(`/navigation/screen-control/rag/search?${params.toString()}`);
    },
    getRagStatus: async (companyId?: number): Promise<RagIndexStatusDto> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<RagIndexStatusDto>(`/screen-control/rag/status${q}`);
    },
    reindexRag: async (companyId?: number): Promise<RagIndexRunResultDto> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<RagIndexRunResultDto>(`/screen-control/rag/reindex${q}`, {
        method: 'POST',
      });
    },
    adminSearchRag: async (
      payload: RagSearchRequest,
      companyId?: number
    ): Promise<RagSearchResponseDto> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<RagSearchResponseDto>(`/screen-control/rag/search${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    listMcpTools: async (): Promise<McpToolDescriptorDto[]> => {
      return request<McpToolDescriptorDto[]>('/navigation/screen-control/mcp/tools');
    },
    callMcpTool: async (method: string, params?: Record<string, unknown>): Promise<unknown> => {
      return request<unknown>('/navigation/screen-control/mcp', {
        method: 'POST',
        body: JSON.stringify({ jsonrpc: '2.0', id: Date.now(), method, params }),
      });
    },
    getQuota: async (companyId?: number): Promise<TenantCopilotQuotaDto> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<TenantCopilotQuotaDto>(`/screen-control/quotas${q}`);
    },
    saveQuota: async (
      payload: UpsertTenantCopilotQuotaRequest,
      companyId?: number
    ): Promise<TenantCopilotQuotaDto> => {
      const q = companyId && companyId > 0 ? `?companyId=${companyId}` : '';
      return request<TenantCopilotQuotaDto>(`/screen-control/quotas${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    listMcpAudits: async (companyId?: number, take = 50): Promise<McpToolInvocationAuditDto[]> => {
      const params = new URLSearchParams({ take: String(take) });
      if (companyId && companyId > 0) params.set('companyId', String(companyId));
      return request<McpToolInvocationAuditDto[]>(`/screen-control/mcp/audit?${params.toString()}`);
    },
  },
};
