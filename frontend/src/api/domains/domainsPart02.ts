// Vortex ERP - API domainsPart02
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AccountsReceivableInvoiceDto, AgingReportSummaryDto, AttachRetailAddendaRequest, AttachVendorCarrierComplementRequest, AuthorizeVendorInvoiceRequest, BatchPostResultDto, BatchPostVendorInvoicesRequest, BillingFrequencyRuleDto, CashFlowCollectionForecastDto, CashFlowForecastDetailDto, CloseCollectionForecastRequest, CollectionsDashboardSummaryDto, CreateAccountsReceivableInvoiceRequest, CreateCollectionForecastRequest, ReconcileForecastCollectionRequest, RecordVendorInvoiceCancellationRequest, RegisterVendorInvoiceRequest, RetailInvoiceAddendaDto, UpsertBillingFrequencyRuleRequest, ValidateVendorInvoiceSatRequest, VendorCarrierComplementDto, VendorInvoiceSummaryKpiDto, VendorTaxInvoiceDto } from '../../types/modular-engine';

export const domainsPart02 = {
collections: {
    getDashboardSummary: async (): Promise<CollectionsDashboardSummaryDto> => {
      return request<CollectionsDashboardSummaryDto>('/collections/dashboard-summary');
    },

    getAgingSummary: async (asOfDateUtc?: string): Promise<AgingReportSummaryDto> => {
      const q = asOfDateUtc ? `?asOfDateUtc=${encodeURIComponent(asOfDateUtc)}` : '';
      return request<AgingReportSummaryDto>(`/collections/aging-summary${q}`);
    },

    getInvoices: async (params?: { customerId?: number; bucket?: string; onlyOutstanding?: boolean }): Promise<AccountsReceivableInvoiceDto[]> => {
      const q = new URLSearchParams();
      if (params?.customerId) q.set('customerId', String(params.customerId));
      if (params?.bucket) q.set('bucket', params.bucket);
      if (params?.onlyOutstanding !== undefined) q.set('onlyOutstanding', String(params.onlyOutstanding));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<AccountsReceivableInvoiceDto[]>(`/collections/invoices${query}`);
    },

    getInvoiceById: async (id: number): Promise<AccountsReceivableInvoiceDto> => {
      return request<AccountsReceivableInvoiceDto>(`/collections/invoices/${id}`);
    },

    createInvoice: async (payload: CreateAccountsReceivableInvoiceRequest): Promise<AccountsReceivableInvoiceDto> => {
      return request<AccountsReceivableInvoiceDto>('/collections/invoices', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    recalculateAging: async (): Promise<number> => {
      return request<number>('/collections/invoices/recalculate-aging', {
        method: 'POST',
      });
    },

    getForecasts: async (params?: { isClosed?: boolean }): Promise<CashFlowCollectionForecastDto[]> => {
      const q = new URLSearchParams();
      if (params?.isClosed !== undefined) q.set('isClosed', String(params.isClosed));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<CashFlowCollectionForecastDto[]>(`/collections/forecasts${query}`);
    },

    getForecastById: async (id: number): Promise<CashFlowCollectionForecastDto> => {
      return request<CashFlowCollectionForecastDto>(`/collections/forecasts/${id}`);
    },

    createForecast: async (payload: CreateCollectionForecastRequest): Promise<CashFlowCollectionForecastDto> => {
      return request<CashFlowCollectionForecastDto>('/collections/forecasts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    reconcileForecast: async (payload: ReconcileForecastCollectionRequest): Promise<CashFlowForecastDetailDto> => {
      return request<CashFlowForecastDetailDto>('/collections/forecasts/reconcile', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    closeForecast: async (payload: CloseCollectionForecastRequest): Promise<CashFlowCollectionForecastDto> => {
      return request<CashFlowCollectionForecastDto>('/collections/forecasts/close', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAddendaByInvoiceId: async (invoiceId: number): Promise<RetailInvoiceAddendaDto> => {
      return request<RetailInvoiceAddendaDto>(`/collections/addendas/invoice/${invoiceId}`);
    },

    attachAddenda: async (payload: AttachRetailAddendaRequest): Promise<RetailInvoiceAddendaDto> => {
      return request<RetailInvoiceAddendaDto>('/collections/addendas', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getBillingRules: async (): Promise<BillingFrequencyRuleDto[]> => {
      return request<BillingFrequencyRuleDto[]>('/collections/frequency-rules');
    },

    upsertBillingRule: async (payload: UpsertBillingFrequencyRuleRequest): Promise<BillingFrequencyRuleDto> => {
      return request<BillingFrequencyRuleDto>('/collections/frequency-rules', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

vendorInvoicing: {
    getDashboardSummary: async (): Promise<VendorInvoiceSummaryKpiDto> => {
      return request<VendorInvoiceSummaryKpiDto>('/vendor-invoicing/dashboard-summary');
    },

    getInvoices: async (params?: { vendorId?: number; status?: string; category?: string }): Promise<VendorTaxInvoiceDto[]> => {
      const q = new URLSearchParams();
      if (params?.vendorId) q.set('vendorId', String(params.vendorId));
      if (params?.status) q.set('status', params.status);
      if (params?.category) q.set('category', params.category);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<VendorTaxInvoiceDto[]>(`/vendor-invoicing/invoices${query}`);
    },

    getInvoiceById: async (id: number): Promise<VendorTaxInvoiceDto> => {
      return request<VendorTaxInvoiceDto>(`/vendor-invoicing/invoices/${id}`);
    },

    getInvoiceByUuid: async (uuid: string): Promise<VendorTaxInvoiceDto> => {
      return request<VendorTaxInvoiceDto>(`/vendor-invoicing/invoices/uuid/${encodeURIComponent(uuid)}`);
    },

    registerInvoice: async (payload: RegisterVendorInvoiceRequest): Promise<VendorTaxInvoiceDto> => {
      return request<VendorTaxInvoiceDto>('/vendor-invoicing/invoices', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    validateSat: async (payload: ValidateVendorInvoiceSatRequest): Promise<VendorTaxInvoiceDto> => {
      return request<VendorTaxInvoiceDto>('/vendor-invoicing/invoices/validate-sat', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeInvoice: async (payload: AuthorizeVendorInvoiceRequest): Promise<VendorTaxInvoiceDto> => {
      return request<VendorTaxInvoiceDto>('/vendor-invoicing/invoices/authorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    batchPost: async (payload: BatchPostVendorInvoicesRequest): Promise<BatchPostResultDto> => {
      return request<BatchPostResultDto>('/vendor-invoicing/invoices/batch-post', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    attachCarrierComplement: async (payload: AttachVendorCarrierComplementRequest): Promise<VendorCarrierComplementDto> => {
      return request<VendorCarrierComplementDto>('/vendor-invoicing/invoices/carrier-complement', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    recordCancellation: async (payload: RecordVendorInvoiceCancellationRequest): Promise<VendorTaxInvoiceDto> => {
      return request<VendorTaxInvoiceDto>('/vendor-invoicing/invoices/cancel', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
