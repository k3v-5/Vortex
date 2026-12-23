// Vortex ERP - API domainsPart16
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AssignTollToTripLiquidationRequest, AuthorizeTollTransactionRequest, CreateTollBoothMasterRequest, IaveTagTransactionDto, ImportIaveTagTransactionRequest, ReconcileTollWithCfdiRequest, RegisterTollDisputeRequest, ResolveTollDisputeRequest, TollBoothAuditLogDto, TollBoothDashboardMetricsDto, TollBoothMasterDto, TollClearanceDisputeDto, TollConcessionCfdiReconciliationDto, TollTripLiquidationAssignmentDto, UpdateTollBoothMasterRequest } from '../../types/modular-engine';

export const domainsPart16 = {
tollBoothsAndIave: {
    getDashboard: async (companyId?: number): Promise<TollBoothDashboardMetricsDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TollBoothDashboardMetricsDto>(`/toll-booths-iave/dashboard${q}`);
    },

    getBooths: async (search?: string, concessionaire?: string, companyId?: number): Promise<TollBoothMasterDto[]> => {
      const q = new URLSearchParams();
      if (search) q.append('search', search);
      if (concessionaire) q.append('concessionaire', concessionaire);
      if (companyId) q.append('companyId', companyId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<TollBoothMasterDto[]>(`/toll-booths-iave/booths${query}`);
    },

    getBoothById: async (id: number, companyId?: number): Promise<TollBoothMasterDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TollBoothMasterDto>(`/toll-booths-iave/booths/${id}${q}`);
    },

    createBooth: async (payload: CreateTollBoothMasterRequest, companyId?: number): Promise<TollBoothMasterDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TollBoothMasterDto>(`/toll-booths-iave/booths${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateBooth: async (id: number, payload: UpdateTollBoothMasterRequest, companyId?: number): Promise<TollBoothMasterDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TollBoothMasterDto>(`/toll-booths-iave/booths/${id}${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    getTransactions: async (params?: { status?: string; tagNumber?: string; unitNumber?: string; fromUtc?: string; toUtc?: string; companyId?: number }): Promise<IaveTagTransactionDto[]> => {
      const q = new URLSearchParams();
      if (params?.status) q.append('status', params.status);
      if (params?.tagNumber) q.append('tagNumber', params.tagNumber);
      if (params?.unitNumber) q.append('unitNumber', params.unitNumber);
      if (params?.fromUtc) q.append('fromUtc', params.fromUtc);
      if (params?.toUtc) q.append('toUtc', params.toUtc);
      if (params?.companyId) q.append('companyId', params.companyId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<IaveTagTransactionDto[]>(`/toll-booths-iave/transactions${query}`);
    },

    batchImportTransactions: async (transactions: ImportIaveTagTransactionRequest[], companyId?: number): Promise<{ importedCount: number }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ importedCount: number }>(`/toll-booths-iave/transactions/batch-import${q}`, {
        method: 'POST',
        body: JSON.stringify(transactions),
      });
    },

    authorizeTransaction: async (id: number, payload: AuthorizeTollTransactionRequest, companyId?: number): Promise<IaveTagTransactionDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<IaveTagTransactionDto>(`/toll-booths-iave/transactions/${id}/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    reconcileCfdi: async (payload: ReconcileTollWithCfdiRequest, companyId?: number): Promise<TollConcessionCfdiReconciliationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TollConcessionCfdiReconciliationDto>(`/toll-booths-iave/reconciliations/cfdi${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getCfdiReconciliations: async (status?: string, companyId?: number): Promise<TollConcessionCfdiReconciliationDto[]> => {
      const q = new URLSearchParams();
      if (status) q.append('status', status);
      if (companyId) q.append('companyId', companyId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<TollConcessionCfdiReconciliationDto[]>(`/toll-booths-iave/reconciliations/cfdi${query}`);
    },

    registerDispute: async (payload: RegisterTollDisputeRequest, companyId?: number): Promise<TollClearanceDisputeDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TollClearanceDisputeDto>(`/toll-booths-iave/disputes${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    resolveDispute: async (id: number, payload: ResolveTollDisputeRequest, companyId?: number): Promise<TollClearanceDisputeDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TollClearanceDisputeDto>(`/toll-booths-iave/disputes/${id}/resolve${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDisputes: async (status?: string, companyId?: number): Promise<TollClearanceDisputeDto[]> => {
      const q = new URLSearchParams();
      if (status) q.append('status', status);
      if (companyId) q.append('companyId', companyId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<TollClearanceDisputeDto[]>(`/toll-booths-iave/disputes${query}`);
    },

    assignToLiquidation: async (payload: AssignTollToTripLiquidationRequest, companyId?: number): Promise<TollTripLiquidationAssignmentDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TollTripLiquidationAssignmentDto>(`/toll-booths-iave/liquidations/assign${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTripAssignments: async (tripId: number, companyId?: number): Promise<TollTripLiquidationAssignmentDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<TollTripLiquidationAssignmentDto[]>(`/toll-booths-iave/liquidations/${tripId}${q}`);
    },

    getAuditLogs: async (companyId?: number, entityId?: number, entityType?: string): Promise<TollBoothAuditLogDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (entityId) q.append('entityId', entityId.toString());
      if (entityType) q.append('entityType', entityType);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<TollBoothAuditLogDto[]>(`/toll-booths-iave/audit-logs${query}`);
    },
  },
};
