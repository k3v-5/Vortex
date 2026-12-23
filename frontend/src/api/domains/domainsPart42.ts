// Vortex ERP - API domainsPart42
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart42 = {
yardManagement: {
    getDashboardKpis: async (terminalId?: number) => {
      const q = terminalId ? `?terminalId=${terminalId}` : '';
      return request<import('../../types/modular-engine').YardDashboardKpisDto>(`/yard-management/dashboard-kpis${q}`);
    },
    getTerminals: async () => {
      return request<import('../../types/modular-engine').YardTerminalDto[]>('/yard-management/terminals');
    },
    getTerminalById: async (id: number) => {
      return request<import('../../types/modular-engine').YardTerminalDto>(`/yard-management/terminals/${id}`);
    },
    createTerminal: async (payload: import('../../types/modular-engine').CreateYardTerminalRequest) => {
      return request<import('../../types/modular-engine').YardTerminalDto>('/yard-management/terminals', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getZoneBlocks: async (terminalId: number) => {
      return request<import('../../types/modular-engine').YardZoneBlockDto[]>(`/yard-management/terminals/${terminalId}/blocks`);
    },
    createZoneBlock: async (terminalId: number, payload: import('../../types/modular-engine').CreateYardZoneBlockRequest) => {
      return request<import('../../types/modular-engine').YardZoneBlockDto>(`/yard-management/terminals/${terminalId}/blocks`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getParkingBaySlots: async (terminalId: number, zoneBlockId?: number, occupancyStatus?: string) => {
      const q = new URLSearchParams();
      if (zoneBlockId) q.set('zoneBlockId', zoneBlockId.toString());
      if (occupancyStatus) q.set('occupancyStatus', occupancyStatus);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').YardParkingBaySlotDto[]>(`/yard-management/terminals/${terminalId}/slots${query}`);
    },
    assignBaySlot: async (payload: import('../../types/modular-engine').AssignBaySlotRequest) => {
      return request<import('../../types/modular-engine').YardParkingBaySlotDto>('/yard-management/slots/assign', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    releaseBaySlot: async (slotId: number) => {
      return request<import('../../types/modular-engine').YardParkingBaySlotDto>(`/yard-management/slots/${slotId}/release`, {
        method: 'POST',
      });
    },
    getVehicleStays: async (terminalId?: number, status?: string, search?: string) => {
      const q = new URLSearchParams();
      if (terminalId) q.set('terminalId', terminalId.toString());
      if (status) q.set('status', status);
      if (search) q.set('search', search);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').YardVehicleStayRecordDto[]>(`/yard-management/stays${query}`);
    },
    getVehicleStayById: async (id: number) => {
      return request<import('../../types/modular-engine').YardVehicleStayRecordDto>(`/yard-management/stays/${id}`);
    },
    registerVehicleEntry: async (payload: import('../../types/modular-engine').RegisterVehicleEntryRequest) => {
      return request<import('../../types/modular-engine').YardVehicleStayRecordDto>('/yard-management/stays/entry', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    registerVehicleExit: async (payload: import('../../types/modular-engine').RegisterVehicleExitRequest) => {
      return request<import('../../types/modular-engine').YardVehicleStayRecordDto>('/yard-management/stays/exit', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getInternalMoveOrders: async (terminalId?: number, status?: string) => {
      const q = new URLSearchParams();
      if (terminalId) q.set('terminalId', terminalId.toString());
      if (status) q.set('status', status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').YardInternalMoveOrderDto[]>(`/yard-management/moves${query}`);
    },
    createInternalMoveOrder: async (payload: import('../../types/modular-engine').CreateInternalMoveOrderRequest) => {
      return request<import('../../types/modular-engine').YardInternalMoveOrderDto>('/yard-management/moves', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    completeInternalMoveOrder: async (payload: import('../../types/modular-engine').CompleteInternalMoveOrderRequest) => {
      return request<import('../../types/modular-engine').YardInternalMoveOrderDto>('/yard-management/moves/complete', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getManeuverVouchers: async (terminalId?: number, status?: string) => {
      const q = new URLSearchParams();
      if (terminalId) q.set('terminalId', terminalId.toString());
      if (status) q.set('status', status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').YardManeuverVoucherDto[]>(`/yard-management/vouchers${query}`);
    },
    createManeuverVoucher: async (payload: import('../../types/modular-engine').CreateYardManeuverVoucherRequest) => {
      return request<import('../../types/modular-engine').YardManeuverVoucherDto>('/yard-management/vouchers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getYardServiceCatalogs: async () => {
      return request<import('../../types/modular-engine').YardServiceCatalogDto[]>('/yard-management/services-catalog');
    },
    createYardServiceCatalog: async (payload: import('../../types/modular-engine').CreateYardServiceCatalogRequest) => {
      return request<import('../../types/modular-engine').YardServiceCatalogDto>('/yard-management/services-catalog', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getYardServiceExecutions: async (terminalId?: number) => {
      const q = terminalId ? `?terminalId=${terminalId}` : '';
      return request<import('../../types/modular-engine').YardServiceExecutionDto[]>(`/yard-management/service-executions${q}`);
    },
    executeYardService: async (payload: import('../../types/modular-engine').ExecuteYardServiceRequest) => {
      return request<import('../../types/modular-engine').YardServiceExecutionDto>('/yard-management/service-executions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getInventoryChecks: async (stayRecordId: number) => {
      return request<import('../../types/modular-engine').YardInventoryCheckRecordDto[]>(`/yard-management/stays/${stayRecordId}/checks`);
    },
    createInventoryCheckRecord: async (payload: import('../../types/modular-engine').CreateInventoryCheckRecordRequest) => {
      return request<import('../../types/modular-engine').YardInventoryCheckRecordDto>('/yard-management/checks', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getManeuverInvoiceReconciliations: async () => {
      return request<import('../../types/modular-engine').YardManeuverInvoiceReconciliationDto[]>('/yard-management/reconciliations');
    },
    reconcileManeuverInvoice: async (payload: import('../../types/modular-engine').ReconcileManeuverInvoiceRequest) => {
      return request<import('../../types/modular-engine').YardManeuverInvoiceReconciliationDto>('/yard-management/reconciliations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
