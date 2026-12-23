// Vortex ERP - API domainsPart45
// Clean Code & SOLID modularity (< 400 lines)

import { request, getActiveCompanyId } from '../baseClient';

export const domainsPart45 = {
shippingOrdersSpecialized: {
    getPricingItems: async (shippingOrderId?: number, companyId = getActiveCompanyId()) => {
      const q = shippingOrderId ? `?shippingOrderId=${shippingOrderId}` : '';
      return request<import('../../types/modular-engine').ShippingOrderPricingItemData[]>(`/shipping-orders/specialized/pricing-items${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getPricingHistory: async (shippingOrderId?: number, companyId = getActiveCompanyId()) => {
      const q = shippingOrderId ? `?shippingOrderId=${shippingOrderId}` : '';
      return request<import('../../types/modular-engine').ShippingOrderPricingHistoryData[]>(`/shipping-orders/specialized/pricing-history${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    updatePricing: async (payload: import('../../types/modular-engine').UpdateOrderPricingPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ShippingOrderPricingItemData>('/shipping-orders/specialized/pricing-items/update', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getProducts: async (shippingOrderId?: number, companyId = getActiveCompanyId()) => {
      const q = shippingOrderId ? `?shippingOrderId=${shippingOrderId}` : '';
      return request<import('../../types/modular-engine').ShippingOrderSpecializedProductData[]>(`/shipping-orders/specialized/products${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    addProduct: async (payload: import('../../types/modular-engine').AddSpecializedProductPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ShippingOrderSpecializedProductData>('/shipping-orders/specialized/products', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    registerCofepris: async (payload: import('../../types/modular-engine').RegisterCofeprisDetailPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').CofeprisSanitarySectorDetailData>('/shipping-orders/specialized/products/cofepris', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    registerInternational: async (payload: import('../../types/modular-engine').RegisterInternationalCargoPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').InternationalBondedCargoDetailData>('/shipping-orders/specialized/products/international', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    registerTanker: async (payload: import('../../types/modular-engine').RegisterTankerDetailPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').SpecializedTankerCargoDetailData>('/shipping-orders/specialized/products/tanker', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getPickupStops: async (shippingOrderId?: number, companyId = getActiveCompanyId()) => {
      const q = shippingOrderId ? `?shippingOrderId=${shippingOrderId}` : '';
      return request<import('../../types/modular-engine').OrderPickupStopData[]>(`/shipping-orders/specialized/pickup-stops${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    addPickupStop: async (payload: import('../../types/modular-engine').AddPickupStopPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').OrderPickupStopData>('/shipping-orders/specialized/pickup-stops', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getPendingInvoicing: async (search?: string, companyId = getActiveCompanyId()) => {
      const q = search ? `?search=${encodeURIComponent(search)}` : '';
      return request<import('../../types/modular-engine').PendingInvoicingOrderSummaryData[]>(`/shipping-orders/specialized/pending-invoicing${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getKpiSummary: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').ShippingOrderPricingKpiSummaryData>('/shipping-orders/specialized/kpi-summary', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
  },

warehousePartsRequisition: {
    getLocations: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehouseLocationItem[]>('/inventory/warehouse-parts/locations', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createLocation: async (payload: import('../../types/modular-engine').CreateWarehouseLocationPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehouseLocationItem>('/inventory/warehouse-parts/locations', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getPartItems: async (warehouseId?: number, search?: string, companyId = getActiveCompanyId()) => {
      const q = new URLSearchParams();
      if (warehouseId) q.set('warehouseId', warehouseId.toString());
      if (search) q.set('search', search);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').WarehousePartCatalogItem[]>(`/inventory/warehouse-parts/part-items${query}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createPartItem: async (payload: import('../../types/modular-engine').CreatePartItemPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehousePartCatalogItem>('/inventory/warehouse-parts/part-items', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getRequisitions: async (warehouseId?: number, status?: string, companyId = getActiveCompanyId()) => {
      const q = new URLSearchParams();
      if (warehouseId) q.set('warehouseId', warehouseId.toString());
      if (status) q.set('status', status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').WarehouseRequisitionItem[]>(`/inventory/warehouse-parts/requisitions${query}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createRequisition: async (payload: import('../../types/modular-engine').CreateWarehouseRequisitionPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehouseRequisitionItem>('/inventory/warehouse-parts/requisitions', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    approveRequisition: async (id: number, authorizedBy?: string, companyId = getActiveCompanyId()) => {
      const q = authorizedBy ? `?authorizedBy=${encodeURIComponent(authorizedBy)}` : '';
      return request<import('../../types/modular-engine').WarehouseRequisitionItem>(`/inventory/warehouse-parts/requisitions/${id}/approve${q}`, {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    getMovements: async (warehouseId?: number, companyId = getActiveCompanyId()) => {
      const q = warehouseId ? `?warehouseId=${warehouseId}` : '';
      return request<import('../../types/modular-engine').WarehouseStockMovementItem[]>(`/inventory/warehouse-parts/movements${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    registerMovement: async (payload: import('../../types/modular-engine').RegisterStockMovementPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehouseStockMovementItem>('/inventory/warehouse-parts/movements', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getMaterialRecoveries: async (warehouseId?: number, companyId = getActiveCompanyId()) => {
      const q = warehouseId ? `?warehouseId=${warehouseId}` : '';
      return request<import('../../types/modular-engine').WarehouseMaterialRecoveryItem[]>(`/inventory/warehouse-parts/material-recoveries${q}`, {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    registerMaterialRecovery: async (payload: import('../../types/modular-engine').RegisterMaterialRecoveryPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehouseMaterialRecoveryItem>('/inventory/warehouse-parts/material-recoveries', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getInterTransfers: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehouseInterTransferItem[]>('/inventory/warehouse-parts/inter-transfers', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createInterTransfer: async (payload: import('../../types/modular-engine').CreateInterTransferPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehouseInterTransferItem>('/inventory/warehouse-parts/inter-transfers', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getConsignments: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehouseConsignmentReconciliationItem[]>('/inventory/warehouse-parts/consignments', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
    createConsignment: async (payload: import('../../types/modular-engine').CreateConsignmentReconciliationPayload, companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehouseConsignmentReconciliationItem>('/inventory/warehouse-parts/consignments', {
        method: 'POST',
        headers: { 'X-Company-Id': companyId.toString() },
        body: JSON.stringify(payload)
      });
    },
    getKpiSummary: async (companyId = getActiveCompanyId()) => {
      return request<import('../../types/modular-engine').WarehousePartsKpiSummary>('/inventory/warehouse-parts/kpi-summary', {
        headers: { 'X-Company-Id': companyId.toString() }
      });
    },
  },
};
