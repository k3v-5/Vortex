// Vortex ERP - API domainsPart36
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart36 = {
operatorSettlements: {
    getDashboardKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperatorTripSettlementDashboardKpisDto>(
        `/operator-trip-settlements/dashboard-kpis${q}`
      );
    },
    getSettlements: async (params?: {
      companyId?: number;
      periodId?: number;
      status?: string;
      search?: string;
      page?: number;
      pageSize?: number;
    }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.periodId) q.set('periodId', String(params.periodId));
      if (params?.status) q.set('status', params.status);
      if (params?.search) q.set('search', params.search);
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').OperatorTripSettlementDto>>(
        `/operator-trip-settlements/settlements${query}`
      );
    },
    getSettlementById: async (id: number) => {
      return request<import('../../types/modular-engine').OperatorTripSettlementDto>(
        `/operator-trip-settlements/settlements/${id}`
      );
    },
    calculatePreview: async (
      payload: import('../../types/modular-engine').CalculateSettlementPreviewRequest
    ) => {
      return request<import('../../types/modular-engine').CalculateSettlementPreviewResult>(
        '/operator-trip-settlements/settlements/preview',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    createSettlement: async (
      payload: import('../../types/modular-engine').CreateOperatorTripSettlementRequest
    ) => {
      return request<import('../../types/modular-engine').OperatorTripSettlementDto>(
        '/operator-trip-settlements/settlements',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    authorizeSettlement: async (
      id: number,
      payload: import('../../types/modular-engine').AuthorizeOperatorTripSettlementRequest
    ) => {
      return request<import('../../types/modular-engine').OperatorTripSettlementDto>(
        `/operator-trip-settlements/settlements/${id}/authorize`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    processMassSettlement: async (
      payload: import('../../types/modular-engine').MassSettlementProcessRequest
    ) => {
      return request<import('../../types/modular-engine').MassSettlementProcessResult>(
        '/operator-trip-settlements/settlements/mass-process',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getPeriods: async (companyId?: number, fiscalYear?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (fiscalYear) q.set('fiscalYear', String(fiscalYear));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').OperatorTripSettlementPeriodDto[]>(
        `/operator-trip-settlements/periods${query}`
      );
    },
    createPeriod: async (
      payload: import('../../types/modular-engine').CreateSettlementPeriodRequest
    ) => {
      return request<import('../../types/modular-engine').OperatorTripSettlementPeriodDto>(
        '/operator-trip-settlements/periods',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    closePeriod: async (id: number, closedBy: string) => {
      return request<{ success: boolean; message: string }>(
        `/operator-trip-settlements/periods/${id}/close?closedBy=${encodeURIComponent(closedBy)}`,
        {
          method: 'POST',
        }
      );
    },
    getUnsettledTrips: async (companyId?: number, operatorId?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (operatorId) q.set('operatorId', String(operatorId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CreateSettlementLineItem[]>(
        `/operator-trip-settlements/unsettled-trips${query}`
      );
    },
    getDocumentHolds: async (params?: { companyId?: number; settlementId?: number; onlyPending?: boolean }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.settlementId) q.set('settlementId', String(params.settlementId));
      if (params?.onlyPending !== undefined) q.set('onlyPending', String(params.onlyPending));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').OperatorTripSettlementDocumentHoldDto[]>(
        `/operator-trip-settlements/document-holds${query}`
      );
    },
    releaseDocumentHold: async (
      id: number,
      payload: import('../../types/modular-engine').ReleaseDocumentHoldRequest
    ) => {
      return request<{ success: boolean; message: string }>(
        `/operator-trip-settlements/document-holds/${id}/release`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getComments: async (settlementId: number) => {
      return request<import('../../types/modular-engine').OperatorTripSettlementAuditCommentDto[]>(
        `/operator-trip-settlements/settlements/${settlementId}/comments`
      );
    },
    addComment: async (
      settlementId: number,
      payload: import('../../types/modular-engine').AddSettlementCommentRequest
    ) => {
      return request<import('../../types/modular-engine').OperatorTripSettlementAuditCommentDto>(
        `/operator-trip-settlements/settlements/${settlementId}/comments`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getNonFiscalLayouts: async (companyId?: number, periodId?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (periodId) q.set('periodId', String(periodId));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').OperatorTripSettlementNonFiscalLayoutDto[]>(
        `/operator-trip-settlements/layouts-nf${query}`
      );
    },
    generateNonFiscalLayout: async (
      payload: import('../../types/modular-engine').GenerateNonFiscalLayoutRequest
    ) => {
      return request<import('../../types/modular-engine').OperatorTripSettlementNonFiscalLayoutDto>(
        '/operator-trip-settlements/layouts-nf/generate',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
  },
};
