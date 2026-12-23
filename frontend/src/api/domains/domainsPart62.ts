// Vortex ERP - API domainsPart62
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart62 = {
isoQualityCompliance: {
    getDashboardSummary: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').IsoQualityKpiSummaryDto>(`/iso-quality-compliance/dashboard-summary${q}`);
    },
    getArchiveLocations: async (params?: { companyId?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').IsoArchiveLocationDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/iso-quality-compliance/archive-locations?${q.toString()}`);
    },
    createArchiveLocation: async (payload: import('../../types/modular-engine').CreateArchiveLocationPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').IsoArchiveLocationDto>(`/iso-quality-compliance/archive-locations${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPermissions: async (params?: { companyId?: number; userId?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.userId) q.set('userId', params.userId.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').IsoDocumentPermissionDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/iso-quality-compliance/permissions?${q.toString()}`);
    },
    grantPermission: async (payload: import('../../types/modular-engine').GrantDocumentPermissionPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').IsoDocumentPermissionDto>(`/iso-quality-compliance/permissions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDeliveryEstimates: async (params?: { companyId?: number; orderId?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.orderId) q.set('orderId', params.orderId.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').QualityDeliveryEstimateDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/iso-quality-compliance/delivery-estimates?${q.toString()}`);
    },
    estimateDeliveryDate: async (payload: import('../../types/modular-engine').EstimateDeliveryDatePayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').QualityDeliveryEstimateDto>(`/iso-quality-compliance/delivery-estimates${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getVolumetricParameters: async (params?: { companyId?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').VolumetricParameterDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/iso-quality-compliance/volumetric-parameters?${q.toString()}`);
    },
    createVolumetricParameter: async (payload: import('../../types/modular-engine').CreateVolumetricParameterPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').VolumetricParameterDto>(`/iso-quality-compliance/volumetric-parameters${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDeliveryLocations: async (params?: { companyId?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').DeliveryLocationQualityDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/iso-quality-compliance/delivery-locations?${q.toString()}`);
    },
    createDeliveryLocation: async (payload: import('../../types/modular-engine').CreateDeliveryLocationQualityPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DeliveryLocationQualityDto>(`/iso-quality-compliance/delivery-locations${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getUncontrolledCopies: async (params?: { companyId?: number; isoDocumentId?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.isoDocumentId) q.set('isoDocumentId', params.isoDocumentId.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').IsoUncontrolledCopyLogDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/iso-quality-compliance/uncontrolled-copies?${q.toString()}`);
    },
    issueUncontrolledCopy: async (payload: import('../../types/modular-engine').IssueUncontrolledCopyPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').IsoUncontrolledCopyLogDto>(`/iso-quality-compliance/uncontrolled-copies${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

imssIdse: {
    getSummaryKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ImssIdseSummaryKpiDto>(`/imss-idse-security/dashboard-summary${q}`);
    },
    getMovementsPaged: async (params?: { companyId?: number; movementType?: string; status?: string; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.movementType) q.set('movementType', params.movementType);
      if (params?.status) q.set('status', params.status);
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').ImssAfiliatoryMovementDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/imss-idse-security/afiliatory-movements?${q.toString()}`);
    },
    registerMovement: async (payload: import('../../types/modular-engine').RegisterAfiliatoryMovementPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ImssAfiliatoryMovementDto>(`/imss-idse-security/afiliatory-movements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    generateDispmagBatch: async (payload: import('../../types/modular-engine').GenerateDispmagBatchPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ImssIdseBatchResultDto>(`/imss-idse-security/dispmag-batches${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getBatchesPaged: async (params?: { companyId?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').ImssIdseBatchResultDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/imss-idse-security/dispmag-batches?${q.toString()}`);
    },
    getBatchById: async (id: number) => {
      return request<import('../../types/modular-engine').ImssIdseBatchResultDto>(`/imss-idse-security/dispmag-batches/${id}`);
    },
    getUsersPaged: async (params?: { companyId?: number; role?: string; search?: string; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.role) q.set('role', params.role);
      if (params?.search) q.set('search', params.search);
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').AppUserDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/imss-idse-security/users?${q.toString()}`);
    },
    getUserById: async (id: number) => {
      return request<import('../../types/modular-engine').AppUserDto>(`/imss-idse-security/users/${id}`);
    },
    createOrUpdateUser: async (payload: import('../../types/modular-engine').CreateOrUpdateAppUserPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AppUserDto>(`/imss-idse-security/users${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    toggleUserActive: async (id: number) => {
      return request<{ isActive: boolean }>(`/imss-idse-security/users/${id}/toggle-status`, {
        method: 'PUT',
      });
    },
    getReportSchedulesPaged: async (params?: { companyId?: number; userId?: number; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.userId) q.set('userId', params.userId.toString());
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').UserAutomaticReportScheduleDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/imss-idse-security/report-schedules?${q.toString()}`);
    },
    createReportSchedule: async (payload: import('../../types/modular-engine').CreateReportSchedulePayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UserAutomaticReportScheduleDto>(`/imss-idse-security/report-schedules${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getOperationalKpis: async (companyId?: number, period?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (period) q.set('period', period);
      return request<import('../../types/modular-engine').UserOperationalKpiMetricDto[]>(`/imss-idse-security/user-kpis?${q.toString()}`);
    },
    getMonthlyCollectionCutoff: async (companyId?: number, period?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (period) q.set('period', period);
      return request<import('../../types/modular-engine').MonthlyCollectionCutoffDto[]>(`/imss-idse-security/monthly-collection-cutoff?${q.toString()}`);
    },
    getGenericReportLogs: async (params?: { companyId?: number; reportKey?: string; pageNumber?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.reportKey) q.set('reportKey', params.reportKey);
      if (params?.pageNumber) q.set('pageNumber', params.pageNumber.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      return request<{ items: import('../../types/modular-engine').GenericReportExecutionDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/imss-idse-security/generic-report-logs?${q.toString()}`);
    },
    logGenericReport: async (params: { companyId?: number; reportKey: string; reportName: string; format?: string }) => {
      const q = new URLSearchParams();
      if (params.companyId) q.set('companyId', params.companyId.toString());
      q.set('reportKey', params.reportKey);
      q.set('reportName', params.reportName);
      if (params.format) q.set('format', params.format);
      return request<import('../../types/modular-engine').GenericReportExecutionDto>(`/imss-idse-security/generic-report-logs?${q.toString()}`, {
        method: 'POST',
      });
    },
  },
};
