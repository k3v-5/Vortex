// Vortex ERP - API domainsPart85
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart85 = {
advancedBillingReconciliation: {
    getKpis: async (): Promise<import('../../types/modular-engine').AdvancedBillingKpisDto> => {
      return request<import('../../types/modular-engine').AdvancedBillingKpisDto>('/advanced-billing/kpis');
    },
    getMasterInvoices: async (params?: { pageNumber?: number; pageSize?: number; searchTerm?: string; status?: string }): Promise<{ items: import('../../types/modular-engine').AdvancedBillingMasterInvoiceDto[]; totalCount: number; pageNumber: number; pageSize: number }> => {
      const q = new URLSearchParams();
      if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.searchTerm) q.set('searchTerm', params.searchTerm);
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').AdvancedBillingMasterInvoiceDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/advanced-billing/master-invoices${query}`);
    },
    getMasterInvoiceById: async (id: number): Promise<import('../../types/modular-engine').AdvancedBillingMasterInvoiceDto> => {
      return request<import('../../types/modular-engine').AdvancedBillingMasterInvoiceDto>(`/advanced-billing/master-invoices/${id}`);
    },
    createMasterInvoice: async (payload: import('../../types/modular-engine').CreateMasterInvoiceCommand): Promise<import('../../types/modular-engine').AdvancedBillingMasterInvoiceDto> => {
      return request<import('../../types/modular-engine').AdvancedBillingMasterInvoiceDto>('/advanced-billing/master-invoices', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    stampMasterInvoice: async (id: number, satUuid: string): Promise<import('../../types/modular-engine').AdvancedBillingMasterInvoiceDto> => {
      return request<import('../../types/modular-engine').AdvancedBillingMasterInvoiceDto>(`/advanced-billing/master-invoices/${id}/stamp`, {
        method: 'POST',
        body: JSON.stringify({ id, satUuid }),
      });
    },
    cancelMasterInvoice: async (id: number, cancellationReason: string): Promise<import('../../types/modular-engine').AdvancedBillingMasterInvoiceDto> => {
      return request<import('../../types/modular-engine').AdvancedBillingMasterInvoiceDto>(`/advanced-billing/master-invoices/${id}/cancel`, {
        method: 'POST',
        body: JSON.stringify({ id, cancellationReason }),
      });
    },
    addInvoiceLineItem: async (id: number, payload: import('../../types/modular-engine').CreateMasterInvoiceLineItemCommand): Promise<import('../../types/modular-engine').AdvancedBillingInvoiceLineItemDto> => {
      return request<import('../../types/modular-engine').AdvancedBillingInvoiceLineItemDto>(`/advanced-billing/master-invoices/${id}/lines`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getXmlBatches: async (params?: { pageNumber?: number; pageSize?: number }): Promise<{ items: import('../../types/modular-engine').XmlIngestionBatchPackageDto[]; totalCount: number; pageNumber: number; pageSize: number }> => {
      const q = new URLSearchParams();
      if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').XmlIngestionBatchPackageDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/advanced-billing/xml-batches${query}`);
    },
    createXmlBatch: async (payload: import('../../types/modular-engine').CreateXmlIngestionBatchCommand): Promise<import('../../types/modular-engine').XmlIngestionBatchPackageDto> => {
      return request<import('../../types/modular-engine').XmlIngestionBatchPackageDto>('/advanced-billing/xml-batches', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPendingDocumentAlerts: async (params?: { pageNumber?: number; pageSize?: number; onlyUnresolved?: boolean }): Promise<{ items: import('../../types/modular-engine').PendingDocumentAuditAlertDto[]; totalCount: number; pageNumber: number; pageSize: number }> => {
      const q = new URLSearchParams();
      if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      if (params?.onlyUnresolved !== undefined) q.set('onlyUnresolved', String(params.onlyUnresolved));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').PendingDocumentAuditAlertDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/advanced-billing/pending-document-alerts${query}`);
    },
    createPendingDocumentAlert: async (payload: import('../../types/modular-engine').CreatePendingDocumentAlertCommand): Promise<import('../../types/modular-engine').PendingDocumentAuditAlertDto> => {
      return request<import('../../types/modular-engine').PendingDocumentAuditAlertDto>('/advanced-billing/pending-document-alerts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    resolvePendingDocumentAlert: async (id: number, resolutionActionNotes: string): Promise<import('../../types/modular-engine').PendingDocumentAuditAlertDto> => {
      return request<import('../../types/modular-engine').PendingDocumentAuditAlertDto>(`/advanced-billing/pending-document-alerts/${id}/resolve`, {
        method: 'POST',
        body: JSON.stringify({ id, resolutionActionNotes }),
      });
    },
    getPaymentReconciliations: async (params?: { pageNumber?: number; pageSize?: number }): Promise<{ items: import('../../types/modular-engine').PaymentReconciliationApplicationDto[]; totalCount: number; pageNumber: number; pageSize: number }> => {
      const q = new URLSearchParams();
      if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').PaymentReconciliationApplicationDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/advanced-billing/payment-reconciliations${query}`);
    },
    createPaymentReconciliation: async (payload: import('../../types/modular-engine').CreatePaymentReconciliationCommand): Promise<import('../../types/modular-engine').PaymentReconciliationApplicationDto> => {
      return request<import('../../types/modular-engine').PaymentReconciliationApplicationDto>('/advanced-billing/payment-reconciliations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDebitNotes: async (params?: { pageNumber?: number; pageSize?: number }): Promise<{ items: import('../../types/modular-engine').CustomerDebitNoteItemDto[]; totalCount: number; pageNumber: number; pageSize: number }> => {
      const q = new URLSearchParams();
      if (params?.pageNumber) q.set('pageNumber', String(params.pageNumber));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<{ items: import('../../types/modular-engine').CustomerDebitNoteItemDto[]; totalCount: number; pageNumber: number; pageSize: number }>(`/advanced-billing/debit-notes${query}`);
    },
    createDebitNote: async (payload: import('../../types/modular-engine').CreateCustomerDebitNoteCommand): Promise<import('../../types/modular-engine').CustomerDebitNoteItemDto> => {
      return request<import('../../types/modular-engine').CustomerDebitNoteItemDto>('/advanced-billing/debit-notes', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    approveDebitNote: async (id: number, approvedBy: string): Promise<import('../../types/modular-engine').CustomerDebitNoteItemDto> => {
      return request<import('../../types/modular-engine').CustomerDebitNoteItemDto>(`/advanced-billing/debit-notes/${id}/approve`, {
        method: 'POST',
        body: JSON.stringify({ id, approvedBy }),
      });
    },
    getFrequencies: async (): Promise<import('../../types/modular-engine').BillingFrequencyScheduleDto[]> => {
      return request<import('../../types/modular-engine').BillingFrequencyScheduleDto[]>('/advanced-billing/frequencies');
    },
    createFrequency: async (payload: import('../../types/modular-engine').CreateBillingFrequencyCommand): Promise<import('../../types/modular-engine').BillingFrequencyScheduleDto> => {
      return request<import('../../types/modular-engine').BillingFrequencyScheduleDto>('/advanced-billing/frequencies', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPaymentTerms: async (): Promise<import('../../types/modular-engine').PaymentTermsCategoryDto[]> => {
      return request<import('../../types/modular-engine').PaymentTermsCategoryDto[]>('/advanced-billing/payment-terms');
    },
    getVendorObservations: async (): Promise<import('../../types/modular-engine').VendorBillingObservationIncidentDto[]> => {
      return request<import('../../types/modular-engine').VendorBillingObservationIncidentDto[]>('/advanced-billing/vendor-observations');
    },
    createVendorObservation: async (payload: import('../../types/modular-engine').CreateVendorObservationCommand): Promise<import('../../types/modular-engine').VendorBillingObservationIncidentDto> => {
      return request<import('../../types/modular-engine').VendorBillingObservationIncidentDto>('/advanced-billing/vendor-observations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
