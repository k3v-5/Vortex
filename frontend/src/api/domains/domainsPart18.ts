// Vortex ERP - API domainsPart18
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { CloseCyclicAuditRequest, ConfirmTransferReceiptRequest, CreateInterWarehouseTransferRequest, CreateWarehouseRequest, RecordCyclicAuditCountsRequest, RegisterExpressIssueRequest, ScheduleCyclicAuditRequest, WarehouseCyclicAuditDetailDto, WarehouseCyclicAuditSummaryDto, WarehouseKpiSummaryDto, WarehouseMovementDetailDto, WarehouseMovementSummaryDto, WarehouseStockItemDto, WarehouseSummaryDto } from '../../types/modular-engine';

export const domainsPart18 = {
warehouseOperations: {
    getKpiSummary: async (companyId?: number): Promise<WarehouseKpiSummaryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<WarehouseKpiSummaryDto>(`/warehouse-inventory/kpis${q}`);
    },

    getWarehouses: async (params?: { companyId?: number; activeOnly?: boolean }): Promise<WarehouseSummaryDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.activeOnly !== undefined) q.set('activeOnly', String(params.activeOnly));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<WarehouseSummaryDto[]>(`/warehouse-inventory/warehouses${query}`);
    },

    getWarehouseById: async (id: number): Promise<WarehouseSummaryDto> => {
      return request<WarehouseSummaryDto>(`/warehouse-inventory/warehouses/${id}`);
    },

    createWarehouse: async (payload: CreateWarehouseRequest): Promise<WarehouseSummaryDto> => {
      return request<WarehouseSummaryDto>('/warehouse-inventory/warehouses', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    updateWarehouse: async (id: number, payload: Partial<CreateWarehouseRequest> & { id: number; isActive?: boolean }): Promise<WarehouseSummaryDto> => {
      return request<WarehouseSummaryDto>(`/warehouse-inventory/warehouses/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    getStockItems: async (params?: { companyId?: number; warehouseId?: number; search?: string }): Promise<WarehouseStockItemDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.warehouseId) q.set('warehouseId', String(params.warehouseId));
      if (params?.search) q.set('search', params.search);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<WarehouseStockItemDto[]>(`/warehouse-inventory/stock${query}`);
    },

    getStockItemDetail: async (id: number): Promise<WarehouseStockItemDto> => {
      return request<WarehouseStockItemDto>(`/warehouse-inventory/stock/${id}`);
    },

    createOrUpdateStockItem: async (payload: any): Promise<WarehouseStockItemDto> => {
      return request<WarehouseStockItemDto>('/warehouse-inventory/stock', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getMovements: async (params?: {
      companyId?: number;
      docType?: number;
      status?: number;
      fromDate?: string;
      toDate?: string;
    }): Promise<WarehouseMovementSummaryDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.docType !== undefined) q.set('docType', String(params.docType));
      if (params?.status !== undefined) q.set('status', String(params.status));
      if (params?.fromDate) q.set('fromDate', params.fromDate);
      if (params?.toDate) q.set('toDate', params.toDate);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<WarehouseMovementSummaryDto[]>(`/warehouse-inventory/movements${query}`);
    },

    getMovementById: async (id: number): Promise<WarehouseMovementDetailDto> => {
      return request<WarehouseMovementDetailDto>(`/warehouse-inventory/movements/${id}`);
    },

    registerExpressIssue: async (payload: RegisterExpressIssueRequest): Promise<WarehouseMovementDetailDto> => {
      return request<WarehouseMovementDetailDto>('/warehouse-inventory/movements/express-issue', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    registerPurchaseReceipt: async (payload: any): Promise<WarehouseMovementDetailDto> => {
      return request<WarehouseMovementDetailDto>('/warehouse-inventory/movements/purchase-receipt', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    createTransfer: async (payload: CreateInterWarehouseTransferRequest): Promise<WarehouseMovementDetailDto> => {
      return request<WarehouseMovementDetailDto>('/warehouse-inventory/movements/transfer', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    confirmTransfer: async (payload: ConfirmTransferReceiptRequest): Promise<WarehouseMovementDetailDto> => {
      return request<WarehouseMovementDetailDto>('/warehouse-inventory/movements/confirm-transfer', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getCyclicAudits: async (params?: {
      companyId?: number;
      warehouseId?: number;
      status?: number;
    }): Promise<WarehouseCyclicAuditSummaryDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.warehouseId) q.set('warehouseId', String(params.warehouseId));
      if (params?.status !== undefined) q.set('status', String(params.status));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<WarehouseCyclicAuditSummaryDto[]>(`/warehouse-inventory/cyclic-audits${query}`);
    },

    getCyclicAuditById: async (id: number): Promise<WarehouseCyclicAuditDetailDto> => {
      return request<WarehouseCyclicAuditDetailDto>(`/warehouse-inventory/cyclic-audits/${id}`);
    },

    scheduleCyclicAudit: async (payload: ScheduleCyclicAuditRequest): Promise<WarehouseCyclicAuditDetailDto> => {
      return request<WarehouseCyclicAuditDetailDto>('/warehouse-inventory/cyclic-audits/schedule', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    recordCyclicCounts: async (payload: RecordCyclicAuditCountsRequest): Promise<WarehouseCyclicAuditDetailDto> => {
      return request<WarehouseCyclicAuditDetailDto>('/warehouse-inventory/cyclic-audits/counts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    closeCyclicAudit: async (payload: CloseCyclicAuditRequest): Promise<WarehouseCyclicAuditDetailDto> => {
      return request<WarehouseCyclicAuditDetailDto>('/warehouse-inventory/cyclic-audits/close', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
