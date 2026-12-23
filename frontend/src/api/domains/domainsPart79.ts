// Vortex ERP - API domainsPart79
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart79 = {
extraordinaryExpenseAudit: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').ExtraordinaryExpenseAuditKpis> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ExtraordinaryExpenseAuditKpis>(`/extraordinary-expenses-audit/kpis${q}`);
    },
    getReceipts: async (companyId?: number, driverId?: number): Promise<import('../../types/modular-engine').ExtraordinaryExpenseReceiptDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (driverId) params.append('driverId', driverId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').ExtraordinaryExpenseReceiptDto[]>(`/extraordinary-expenses-audit/receipts${q}`);
    },
    getReceiptById: async (id: number): Promise<import('../../types/modular-engine').ExtraordinaryExpenseReceiptDto> => {
      return request<import('../../types/modular-engine').ExtraordinaryExpenseReceiptDto>(`/extraordinary-expenses-audit/receipts/${id}`);
    },
    createReceipt: async (payload: import('../../types/modular-engine').CreateExtraordinaryExpenseReceiptRequest): Promise<import('../../types/modular-engine').ExtraordinaryExpenseReceiptDto> => {
      return request<import('../../types/modular-engine').ExtraordinaryExpenseReceiptDto>('/extraordinary-expenses-audit/receipts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeReceipt: async (id: number, payload: import('../../types/modular-engine').AuthorizeExpenseReceiptRequest): Promise<import('../../types/modular-engine').ExtraordinaryExpenseReceiptDto> => {
      return request<import('../../types/modular-engine').ExtraordinaryExpenseReceiptDto>(`/extraordinary-expenses-audit/receipts/${id}/authorize`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSettlementAuditLogs: async (companyId?: number, tripAssignmentId?: number): Promise<import('../../types/modular-engine').TripSettlementAuditLogDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (tripAssignmentId) params.append('tripAssignmentId', tripAssignmentId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').TripSettlementAuditLogDto[]>(`/extraordinary-expenses-audit/settlements/audit-logs${q}`);
    },
    createSettlementAuditLog: async (payload: import('../../types/modular-engine').CreateTripSettlementAuditLogRequest): Promise<import('../../types/modular-engine').TripSettlementAuditLogDto> => {
      return request<import('../../types/modular-engine').TripSettlementAuditLogDto>('/extraordinary-expenses-audit/settlements/audit-logs', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSettlementComments: async (tripAssignmentId: number, companyId?: number): Promise<import('../../types/modular-engine').TripSettlementCommentDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TripSettlementCommentDto[]>(`/extraordinary-expenses-audit/settlements/${tripAssignmentId}/comments${q}`);
    },
    createSettlementComment: async (payload: import('../../types/modular-engine').CreateTripSettlementCommentRequest): Promise<import('../../types/modular-engine').TripSettlementCommentDto> => {
      return request<import('../../types/modular-engine').TripSettlementCommentDto>('/extraordinary-expenses-audit/settlements/comments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCancellationReasons: async (companyId?: number, moduleCategory?: string): Promise<import('../../types/modular-engine').OperationCancellationReasonDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (moduleCategory) params.append('moduleCategory', moduleCategory);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').OperationCancellationReasonDto[]>(`/extraordinary-expenses-audit/cancellation-reasons${q}`);
    },
    createCancellationReason: async (payload: import('../../types/modular-engine').CreateOperationCancellationReasonRequest): Promise<import('../../types/modular-engine').OperationCancellationReasonDto> => {
      return request<import('../../types/modular-engine').OperationCancellationReasonDto>('/extraordinary-expenses-audit/cancellation-reasons', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getReasonMappings: async (companyId?: number): Promise<import('../../types/modular-engine').ReasonToExpenseConceptMappingDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ReasonToExpenseConceptMappingDto[]>(`/extraordinary-expenses-audit/reason-mappings${q}`);
    },
    createReasonMapping: async (payload: import('../../types/modular-engine').CreateReasonToExpenseConceptMappingRequest): Promise<import('../../types/modular-engine').ReasonToExpenseConceptMappingDto> => {
      return request<import('../../types/modular-engine').ReasonToExpenseConceptMappingDto>('/extraordinary-expenses-audit/reason-mappings', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getStatusAuditLogs: async (companyId?: number, entityType?: string, entityId?: number): Promise<import('../../types/modular-engine').OperationalStatusAuditLogDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (entityType) params.append('entityType', entityType);
      if (entityId) params.append('entityId', entityId.toString());
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').OperationalStatusAuditLogDto[]>(`/extraordinary-expenses-audit/status-audit-logs${q}`);
    },
    createStatusAuditLog: async (payload: import('../../types/modular-engine').CreateOperationalStatusAuditLogRequest): Promise<import('../../types/modular-engine').OperationalStatusAuditLogDto> => {
      return request<import('../../types/modular-engine').OperationalStatusAuditLogDto>('/extraordinary-expenses-audit/status-audit-logs', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getMovementTypes: async (companyId?: number): Promise<import('../../types/modular-engine').OperationalMovementCatalogTypeDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperationalMovementCatalogTypeDto[]>(`/extraordinary-expenses-audit/movement-types${q}`);
    },
    createMovementType: async (payload: import('../../types/modular-engine').CreateOperationalMovementCatalogTypeRequest): Promise<import('../../types/modular-engine').OperationalMovementCatalogTypeDto> => {
      return request<import('../../types/modular-engine').OperationalMovementCatalogTypeDto>('/extraordinary-expenses-audit/movement-types', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAccountMovements: async (companyId?: number): Promise<import('../../types/modular-engine').OperationalAccountMovementDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperationalAccountMovementDto[]>(`/extraordinary-expenses-audit/account-movements${q}`);
    },
    createAccountMovement: async (payload: import('../../types/modular-engine').CreateOperationalAccountMovementRequest): Promise<import('../../types/modular-engine').OperationalAccountMovementDto> => {
      return request<import('../../types/modular-engine').OperationalAccountMovementDto>('/extraordinary-expenses-audit/account-movements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getReplenishments: async (companyId?: number): Promise<import('../../types/modular-engine').AutomaticReplenishmentMovementDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AutomaticReplenishmentMovementDto[]>(`/extraordinary-expenses-audit/replenishments${q}`);
    },
    createReplenishment: async (payload: import('../../types/modular-engine').CreateAutomaticReplenishmentMovementRequest): Promise<import('../../types/modular-engine').AutomaticReplenishmentMovementDto> => {
      return request<import('../../types/modular-engine').AutomaticReplenishmentMovementDto>('/extraordinary-expenses-audit/replenishments', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeReplenishment: async (id: number, authorizedByUser: string, approvedAmount: number): Promise<import('../../types/modular-engine').AutomaticReplenishmentMovementDto> => {
      return request<import('../../types/modular-engine').AutomaticReplenishmentMovementDto>(`/extraordinary-expenses-audit/replenishments/${id}/authorize?authorizedByUser=${encodeURIComponent(authorizedByUser)}&approvedAmount=${approvedAmount}`, {
        method: 'POST',
      });
    },
    disapproveReplenishment: async (payload: import('../../types/modular-engine').DisapproveReplenishmentRequest): Promise<import('../../types/modular-engine').AutomaticReplenishmentMovementDto> => {
      return request<import('../../types/modular-engine').AutomaticReplenishmentMovementDto>('/extraordinary-expenses-audit/replenishments/disapprove', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
