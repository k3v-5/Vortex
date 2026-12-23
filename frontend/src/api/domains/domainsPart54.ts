// Vortex ERP - API domainsPart54
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart54 = {
procurementSuppliers: {
    getSummary: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ProcurementSummaryDto>(`/procurement-suppliers/summary${q}`);
    },
    getPriceLists: async (companyId?: number, supplierId?: number) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (supplierId) q.set('supplierId', supplierId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ProcurementSupplierPriceListDto[]>(`/procurement-suppliers/price-lists${query}`);
    },
    savePriceList: async (payload: import('../../types/modular-engine').CreateOrUpdateSupplierPriceListRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ProcurementSupplierPriceListDto>(`/procurement-suppliers/price-lists${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPriceListItems: async (priceListId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ProcurementPriceListItemDto[]>(`/procurement-suppliers/price-lists/${priceListId}/items${q}`);
    },
    savePriceListItem: async (payload: import('../../types/modular-engine').CreateOrUpdatePriceListItemRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ProcurementPriceListItemDto>(`/procurement-suppliers/price-lists/items${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSupplyItems: async (companyId?: number, category?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (category) q.set('category', category);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').OperationalSupplyItemDto[]>(`/procurement-suppliers/supply-items${query}`);
    },
    saveSupplyItem: async (payload: import('../../types/modular-engine').CreateOrUpdateSupplyItemRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').OperationalSupplyItemDto>(`/procurement-suppliers/supply-items${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRequisitions: async (companyId?: number, status?: string, priority?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (status) q.set('status', status);
      if (priority) q.set('priority', priority);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').SupplyRequisitionDto[]>(`/procurement-suppliers/requisitions${query}`);
    },
    createRequisition: async (payload: import('../../types/modular-engine').CreateSupplyRequisitionRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SupplyRequisitionDto>(`/procurement-suppliers/requisitions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeRequisition: async (payload: import('../../types/modular-engine').AuthorizeRequisitionRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SupplyRequisitionDto>(`/procurement-suppliers/requisitions/authorize${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRequisitionItems: async (requisitionId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SupplyRequisitionItemDto[]>(`/procurement-suppliers/requisitions/${requisitionId}/items${q}`);
    },
    dispenseRequisitionItem: async (payload: import('../../types/modular-engine').DispenseRequisitionItemRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SupplyRequisitionItemDto>(`/procurement-suppliers/requisitions/dispense${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getWarehouseReceipts: async (companyId?: number, fromDate?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (fromDate) q.set('fromDate', fromDate);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').DirectWarehouseReceiptDto[]>(`/procurement-suppliers/warehouse-receipts${query}`);
    },
    createWarehouseReceipt: async (payload: import('../../types/modular-engine').CreateDirectWarehouseReceiptRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DirectWarehouseReceiptDto>(`/procurement-suppliers/warehouse-receipts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getInvoiceMatches: async (companyId?: number, paymentStatus?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (paymentStatus) q.set('paymentStatus', paymentStatus);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').SupplierInvoiceMatchRecordDto[]>(`/procurement-suppliers/invoice-matches${query}`);
    },
    matchInvoice: async (payload: import('../../types/modular-engine').MatchSupplierInvoiceRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SupplierInvoiceMatchRecordDto>(`/procurement-suppliers/invoice-matches${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateInvoicePaymentStatus: async (payload: import('../../types/modular-engine').UpdateInvoicePaymentStatusRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SupplierInvoiceMatchRecordDto>(`/procurement-suppliers/invoice-matches/payment-status${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

tripLogistics: {
    getSummary: async () => {
      return request<import('../../types/modular-engine').TripLogisticsSummaryDto>('/trip-logistics/summary');
    },
    getMasterLogs: async () => {
      return request<import('../../types/modular-engine').TripMasterLogDto[]>('/trip-logistics/master-logs');
    },
    getMasterLogById: async (id: number) => {
      return request<import('../../types/modular-engine').TripMasterLogDto>(`/trip-logistics/master-logs/${id}`);
    },
    createMasterLog: async (payload: import('../../types/modular-engine').CreateTripMasterLogRequest) => {
      return request<import('../../types/modular-engine').TripMasterLogDto>('/trip-logistics/master-logs', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateMasterLogStatus: async (id: number, payload: import('../../types/modular-engine').UpdateTripMasterLogStatusRequest) => {
      return request<import('../../types/modular-engine').TripMasterLogDto>(`/trip-logistics/master-logs/${id}/status`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getTrackingRecords: async (tripMasterLogId?: number) => {
      const q = tripMasterLogId ? `?tripMasterLogId=${tripMasterLogId}` : '';
      return request<import('../../types/modular-engine').TripLogisticsTrackingRecordDto[]>(`/trip-logistics/tracking${q}`);
    },
    createTrackingRecord: async (payload: import('../../types/modular-engine').CreateTripTrackingRecordRequest) => {
      return request<import('../../types/modular-engine').TripLogisticsTrackingRecordDto>('/trip-logistics/tracking', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLashingAssignments: async (tripMasterLogId?: number) => {
      const q = tripMasterLogId ? `?tripMasterLogId=${tripMasterLogId}` : '';
      return request<import('../../types/modular-engine').CargoLashingAssignmentDto[]>(`/trip-logistics/lashing${q}`);
    },
    createLashingAssignment: async (payload: import('../../types/modular-engine').CreateCargoLashingAssignmentRequest) => {
      return request<import('../../types/modular-engine').CargoLashingAssignmentDto>('/trip-logistics/lashing', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getEmptyLegs: async (tripMasterLogId?: number) => {
      const q = tripMasterLogId ? `?tripMasterLogId=${tripMasterLogId}` : '';
      return request<import('../../types/modular-engine').TripEmptyLegRecordDto[]>(`/trip-logistics/empty-legs${q}`);
    },
    createEmptyLeg: async (payload: import('../../types/modular-engine').CreateTripEmptyLegRequest) => {
      return request<import('../../types/modular-engine').TripEmptyLegRecordDto>('/trip-logistics/empty-legs', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    authorizeEmptyLeg: async (id: number, payload: import('../../types/modular-engine').AuthorizeTripEmptyLegRequest) => {
      return request<import('../../types/modular-engine').TripEmptyLegRecordDto>(`/trip-logistics/empty-legs/${id}/authorize`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getCancellations: async () => {
      return request<import('../../types/modular-engine').TripLogCancellationRecordDto[]>('/trip-logistics/cancellations');
    },
    createCancellation: async (payload: import('../../types/modular-engine').CreateTripCancellationRequest) => {
      return request<import('../../types/modular-engine').TripLogCancellationRecordDto>('/trip-logistics/cancellations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    dictamineCancellation: async (id: number, payload: import('../../types/modular-engine').DictamineTripCancellationRequest) => {
      return request<import('../../types/modular-engine').TripLogCancellationRecordDto>(`/trip-logistics/cancellations/${id}/dictamine`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getFuelConciliations: async (tripMasterLogId?: number) => {
      const q = tripMasterLogId ? `?tripMasterLogId=${tripMasterLogId}` : '';
      return request<import('../../types/modular-engine').TripFuelConciliationRecordDto[]>(`/trip-logistics/fuel-conciliations${q}`);
    },
    createFuelConciliation: async (payload: import('../../types/modular-engine').CreateTripFuelConciliationRequest) => {
      return request<import('../../types/modular-engine').TripFuelConciliationRecordDto>('/trip-logistics/fuel-conciliations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCustomerOrders: async (tripMasterLogId?: number) => {
      const q = tripMasterLogId ? `?tripMasterLogId=${tripMasterLogId}` : '';
      return request<import('../../types/modular-engine').TripCustomerOrderLinkDto[]>(`/trip-logistics/customer-orders${q}`);
    },
    createCustomerOrder: async (payload: import('../../types/modular-engine').CreateTripCustomerOrderLinkRequest) => {
      return request<import('../../types/modular-engine').TripCustomerOrderLinkDto>('/trip-logistics/customer-orders', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getObservations: async (tripMasterLogId?: number) => {
      const q = tripMasterLogId ? `?tripMasterLogId=${tripMasterLogId}` : '';
      return request<import('../../types/modular-engine').TripEventObservationRecordDto[]>(`/trip-logistics/observations${q}`);
    },
    createObservation: async (payload: import('../../types/modular-engine').CreateTripEventObservationRequest) => {
      return request<import('../../types/modular-engine').TripEventObservationRecordDto>('/trip-logistics/observations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
