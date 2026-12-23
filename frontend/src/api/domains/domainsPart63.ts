// Vortex ERP - API domainsPart63
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart63 = {
billingSat: {
    getKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BillingAndSatKpiDto>(`/billing-sat/kpis${q}`);
    },
    getCreditDebitNotes: async (companyId?: number, noteType?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (noteType) q.set('noteType', noteType);
      return request<import('../../types/modular-engine').CreditDebitNoteDto[]>(`/billing-sat/credit-debit-notes?${q.toString()}`);
    },
    createCreditDebitNote: async (payload: import('../../types/modular-engine').CreateCreditDebitNotePayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CreditDebitNoteDto>(`/billing-sat/credit-debit-notes${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    stampCreditDebitNote: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CreditDebitNoteDto>(`/billing-sat/credit-debit-notes/${id}/stamp${q}`, {
        method: 'POST',
      });
    },
    getBillingConcepts: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BillingConceptItemDto[]>(`/billing-sat/billing-concepts${q}`);
    },
    createBillingConcept: async (payload: import('../../types/modular-engine').CreateBillingConceptPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').BillingConceptItemDto>(`/billing-sat/billing-concepts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPaymentTerms: async (companyId?: number, termType?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (termType) q.set('termType', termType);
      return request<import('../../types/modular-engine').SatPaymentMethodTermDto[]>(`/billing-sat/payment-terms?${q.toString()}`);
    },
    createPaymentTerm: async (payload: import('../../types/modular-engine').CreateSatPaymentMethodTermPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SatPaymentMethodTermDto>(`/billing-sat/payment-terms${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getClientPolicies: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ClientBillingSchedulePolicyDto[]>(`/billing-sat/client-policies${q}`);
    },
    createClientPolicy: async (payload: import('../../types/modular-engine').CreateClientBillingSchedulePolicyPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ClientBillingSchedulePolicyDto>(`/billing-sat/client-policies${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCancellations: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FiscalCancellationNoticeDto[]>(`/billing-sat/cancellations${q}`);
    },
    createCancellation: async (payload: import('../../types/modular-engine').CreateFiscalCancellationNoticePayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FiscalCancellationNoticeDto>(`/billing-sat/cancellations${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getComplements: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InvoiceComplementAttachmentRecordDto[]>(`/billing-sat/complements${q}`);
    },
    createComplement: async (payload: import('../../types/modular-engine').CreateInvoiceComplementAttachmentPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').InvoiceComplementAttachmentRecordDto>(`/billing-sat/complements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

workshopWarehouse: {
    getKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkshopAndWarehouseKpisDto>(`/workshop-warehouse/kpis${q}`);
    },
    getWorkOrders: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkshopWorkOrderDto[]>(`/workshop-warehouse/work-orders${q}`);
    },
    getWorkOrderById: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkshopWorkOrderDto>(`/workshop-warehouse/work-orders/${id}${q}`);
    },
    createWorkOrder: async (payload: import('../../types/modular-engine').CreateWorkshopWorkOrderPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkshopWorkOrderDto>(`/workshop-warehouse/work-orders${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    completeWorkOrder: async (id: number, resolutionNotes: string, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkshopWorkOrderDto>(`/workshop-warehouse/work-orders/${id}/complete${q}`, {
        method: 'POST',
        body: JSON.stringify({ resolutionNotes }),
      });
    },
    getPartRequisitions: async (workOrderId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkOrderPartRequisitionDto[]>(`/workshop-warehouse/work-orders/${workOrderId}/parts${q}`);
    },
    requestPart: async (payload: import('../../types/modular-engine').CreatePartRequisitionPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkOrderPartRequisitionDto>(`/workshop-warehouse/part-requisitions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    dispatchPart: async (id: number, quantityToDispatch: number, dispatchedBy: string, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkOrderPartRequisitionDto>(`/workshop-warehouse/part-requisitions/${id}/dispatch${q}`, {
        method: 'POST',
        body: JSON.stringify({ quantityToDispatch, dispatchedBy }),
      });
    },
    getMechanicActions: async (workOrderId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').MechanicLaborActionDto[]>(`/workshop-warehouse/work-orders/${workOrderId}/mechanic-actions${q}`);
    },
    recordMechanicAction: async (payload: import('../../types/modular-engine').CreateMechanicLaborActionPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').MechanicLaborActionDto>(`/workshop-warehouse/mechanic-actions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getWarehouseLocations: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarehouseStorageLocationDto[]>(`/workshop-warehouse/warehouse-locations${q}`);
    },
    createWarehouseLocation: async (payload: import('../../types/modular-engine').CreateWarehouseStorageLocationPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarehouseStorageLocationDto>(`/workshop-warehouse/warehouse-locations${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCatalogParts: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CatalogPartProductItemDto[]>(`/workshop-warehouse/catalog-parts${q}`);
    },
    createCatalogPart: async (payload: import('../../types/modular-engine').CreateCatalogPartProductPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CatalogPartProductItemDto>(`/workshop-warehouse/catalog-parts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getMaintenanceKits: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PreconfiguredMaintenanceKitDto[]>(`/workshop-warehouse/maintenance-kits${q}`);
    },
    createMaintenanceKit: async (payload: import('../../types/modular-engine').CreateMaintenanceKitPayload, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PreconfiguredMaintenanceKitDto>(`/workshop-warehouse/maintenance-kits${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
