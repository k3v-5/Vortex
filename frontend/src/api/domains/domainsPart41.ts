// Vortex ERP - API domainsPart41
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart41 = {
advancedInventory: {
    getDashboardKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AdvancedInventoryDashboardKpis>(
        `/advanced-inventory/kpis${q}`
      );
    },
    getPhysicalAudits: async (params?: { companyId?: number; page?: number; pageSize?: number; status?: string; warehouseId?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.page) q.set('page', params.page.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      if (params?.status) q.set('status', params.status);
      if (params?.warehouseId) q.set('warehouseId', params.warehouseId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').AdvancedPhysicalInventoryAuditDto[]; totalCount: number; pageIndex: number; pageSize: number }>(
        `/advanced-inventory/audits${query}`
      );
    },
    getPhysicalAuditById: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AdvancedPhysicalInventoryAuditDto>(
        `/advanced-inventory/audits/${id}${q}`
      );
    },
    createPhysicalAudit: async (payload: import('../../types/modular-engine').CreatePhysicalInventoryAuditRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AdvancedPhysicalInventoryAuditDto>(
        `/advanced-inventory/audits${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getAuditDetails: async (auditId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PhysicalInventoryDetailDto[]>(
        `/advanced-inventory/audits/${auditId}/details${q}`
      );
    },
    recordPhysicalCountItem: async (auditId: number, payload: import('../../types/modular-engine').RecordPhysicalCountItemRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PhysicalInventoryDetailDto>(
        `/advanced-inventory/audits/${auditId}/items${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    reconcileAudit: async (auditId: number, payload: import('../../types/modular-engine').ReconcileAuditRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AdvancedPhysicalInventoryAuditDto>(
        `/advanced-inventory/audits/${auditId}/reconcile${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    applyAuditAdjustment: async (auditId: number, payload: import('../../types/modular-engine').ApplyAuditAdjustmentRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AdvancedPhysicalInventoryAuditDto>(
        `/advanced-inventory/audits/${auditId}/apply${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getStockTransfers: async (params?: { companyId?: number; page?: number; pageSize?: number; status?: string }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.page) q.set('page', params.page.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').WarehouseStockTransferDto[]; totalCount: number; pageIndex: number; pageSize: number }>(
        `/advanced-inventory/transfers${query}`
      );
    },
    getStockTransferById: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarehouseStockTransferDto>(
        `/advanced-inventory/transfers/${id}${q}`
      );
    },
    createStockTransfer: async (payload: import('../../types/modular-engine').CreateStockTransferRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarehouseStockTransferDto>(
        `/advanced-inventory/transfers${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    receiveStockTransfer: async (transferId: number, payload: import('../../types/modular-engine').ReceiveStockTransferRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarehouseStockTransferDto>(
        `/advanced-inventory/transfers/${transferId}/receive${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getUreaDispersions: async (params?: { companyId?: number; page?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.page) q.set('page', params.page.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').UreaTransferDispersionDto[]; totalCount: number; pageIndex: number; pageSize: number }>(
        `/advanced-inventory/urea${query}`
      );
    },
    dispatchUrea: async (payload: import('../../types/modular-engine').DispatchUreaRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UreaTransferDispersionDto>(
        `/advanced-inventory/urea/dispatch${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getValuations: async (params?: { companyId?: number; page?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.page) q.set('page', params.page.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').InventoryValuationBatchDto[]; totalCount: number; pageIndex: number; pageSize: number }>(
        `/advanced-inventory/valuations${query}`
      );
    },
    runValuation: async (payload: import('../../types/modular-engine').RunInventoryValuationRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InventoryValuationBatchDto>(
        `/advanced-inventory/valuations/run${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getCriticalStockItems: async (companyId?: number, warehouseId?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (warehouseId) q.set('warehouseId', warehouseId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').InventoryValuationItemDto[]>(
        `/advanced-inventory/critical-stock${query}`
      );
    },
    getProductKits: async (params?: { companyId?: number; page?: number; pageSize?: number; category?: string }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.page) q.set('page', params.page.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      if (params?.category) q.set('category', params.category);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').WarehouseProductKitDto[]; totalCount: number; pageIndex: number; pageSize: number }>(
        `/advanced-inventory/kits${query}`
      );
    },
    createProductKit: async (payload: import('../../types/modular-engine').CreateProductKitRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarehouseProductKitDto>(
        `/advanced-inventory/kits${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getAdjustmentReceipts: async (params?: { companyId?: number; page?: number; pageSize?: number; adjustmentType?: string }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.page) q.set('page', params.page.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      if (params?.adjustmentType) q.set('adjustmentType', params.adjustmentType);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').WarehouseAdjustmentReceiptDto[]; totalCount: number; pageIndex: number; pageSize: number }>(
        `/advanced-inventory/adjustments${query}`
      );
    },
    createAdjustmentReceipt: async (payload: import('../../types/modular-engine').CreateAdjustmentReceiptRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarehouseAdjustmentReceiptDto>(
        `/advanced-inventory/adjustments${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getEvidenceDocuments: async (entityType: string, entityId: number, companyId?: number) => {
      const q = new URLSearchParams({ entityType, entityId: entityId.toString() });
      if (companyId) q.set('companyId', companyId.toString());
      return request<import('../../types/modular-engine').WarehouseEvidenceDocumentDto[]>(
        `/advanced-inventory/evidences?${q.toString()}`
      );
    },
    attachEvidenceDocument: async (payload: import('../../types/modular-engine').AttachEvidenceDocumentRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarehouseEvidenceDocumentDto>(
        `/advanced-inventory/evidences${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    simulateReorder: async (payload: import('../../types/modular-engine').StockReorderSimulationRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').StockReorderSimulationResult>(
        `/advanced-inventory/simulate-reorder${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
  },
};
