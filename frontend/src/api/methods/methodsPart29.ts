// Vortex ERP - API methodsPart29
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { ApplyCreditNoteToInvoiceCommand, AuthorizeCommercialQuotationDto, AuthorizeCreditNoteCommand, CalculateRoutePricingQuoteDto, CancelFreightInvoiceCommand, CancelFreightInvoiceResult, CollectionForecastItem, CommercialManeuverRateDto, CommercialPricingQuotationDto, CommercialQuotationTemplateClauseDto, ConvertToCommercialAgreementDto, CreateCommercialManeuverRateDto, CreateCommercialPricingQuotationDto, CreateCreditNoteCommand, CreateFreightInvoiceCommand, CreatePaymentReceiptCommand, CreatePricingRateConfigDto, CreateQuotationClauseDto, CreateVendorInvoiceCommand, CreditNoteApplicationResult, CreditNoteDetail, CreditNoteSummary, CreditNotesAndRepStats, CustomerAddendaDefinition, FreightBillingConfig, FreightBillingStats, FreightInvoiceDetail, FreightInvoiceStatus, FreightInvoiceSummary, InjectAddendaCommand, InjectAddendaResult, PaymentReceiptDetail, PaymentReceiptSummary, PendingTripToBill, PricingRatePerKilometerConfigDto, RejectCommercialQuotationDto, RoutePricingCalculationResultDto, StampCreditNoteCommand, StampCreditNoteResult, StampFreightInvoiceCommand, StampFreightInvoiceResult, StampPaymentReceiptCommand, StampPaymentReceiptResult, UpdateFreightBillingConfigCommand, VendorInvoiceDetailDto, VendorInvoiceSummaryDto } from '../../types/modular-engine';

export const methodsPart29 = {
getCommercialQuotations: async (params?: { companyId?: number; filtro?: string; customerCode?: string; status?: string }): Promise<CommercialPricingQuotationDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.filtro) q.set('filtro', params.filtro);
    if (params?.customerCode) q.set('customerCode', params.customerCode);
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<CommercialPricingQuotationDto[]>(`/commercial-pricing/quotations${query}`);
  },

getCommercialQuotationById: async (id: number, companyId?: number): Promise<CommercialPricingQuotationDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CommercialPricingQuotationDto>(`/commercial-pricing/quotations/${id}${q}`);
  },

createCommercialQuotation: async (dto: CreateCommercialPricingQuotationDto): Promise<CommercialPricingQuotationDto> => {
    return request<CommercialPricingQuotationDto>('/commercial-pricing/quotations', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

calculateRouteQuote: async (dto: CalculateRoutePricingQuoteDto): Promise<RoutePricingCalculationResultDto> => {
    return request<RoutePricingCalculationResultDto>('/commercial-pricing/calculate-route-quote', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

authorizeQuotation: async (dto: AuthorizeCommercialQuotationDto): Promise<CommercialPricingQuotationDto> => {
    return request<CommercialPricingQuotationDto>('/commercial-pricing/quotations/authorize', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

rejectQuotation: async (dto: RejectCommercialQuotationDto): Promise<CommercialPricingQuotationDto> => {
    return request<CommercialPricingQuotationDto>('/commercial-pricing/quotations/reject', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

convertToAgreement: async (dto: ConvertToCommercialAgreementDto): Promise<CommercialPricingQuotationDto> => {
    return request<CommercialPricingQuotationDto>('/commercial-pricing/quotations/convert-agreement', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getPricingRateConfigs: async (companyId?: number, activeOnly: boolean = true): Promise<PricingRatePerKilometerConfigDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    q.set('activeOnly', String(activeOnly));
    return request<PricingRatePerKilometerConfigDto[]>(`/commercial-pricing/rate-configs?${q.toString()}`);
  },

createPricingRateConfig: async (dto: CreatePricingRateConfigDto): Promise<PricingRatePerKilometerConfigDto> => {
    return request<PricingRatePerKilometerConfigDto>('/commercial-pricing/rate-configs', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getCommercialManeuverRates: async (companyId?: number, activeOnly: boolean = true): Promise<CommercialManeuverRateDto[]> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    q.set('activeOnly', String(activeOnly));
    return request<CommercialManeuverRateDto[]>(`/commercial-pricing/maneuver-rates?${q.toString()}`);
  },

createCommercialManeuverRate: async (dto: CreateCommercialManeuverRateDto): Promise<CommercialManeuverRateDto> => {
    return request<CommercialManeuverRateDto>('/commercial-pricing/maneuver-rates', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getCommercialQuotationClauses: async (companyId?: number): Promise<CommercialQuotationTemplateClauseDto[]> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CommercialQuotationTemplateClauseDto[]>(`/commercial-pricing/clauses${q}`);
  },

createCommercialQuotationClause: async (dto: CreateQuotationClauseDto): Promise<CommercialQuotationTemplateClauseDto> => {
    return request<CommercialQuotationTemplateClauseDto>('/commercial-pricing/clauses', {
      method: 'POST',
      body: JSON.stringify(dto),
    });
  },

getFreightInvoices: async (
    companyId: number,
    page: number = 1,
    pageSize: number = 10,
    search?: string,
    status?: FreightInvoiceStatus
  ): Promise<{ items: FreightInvoiceSummary[]; totalCount: number; pageIndex: number; pageSize: number }> => {
    const q = new URLSearchParams({
      companyId: String(companyId),
      page: String(page),
      pageSize: String(pageSize),
    });
    if (search) q.set('search', search);
    if (status) q.set('status', status);
    return request(`/freight-billing/invoices?${q.toString()}`);
  },

getFreightInvoiceById: async (id: number): Promise<FreightInvoiceDetail> => {
    return request<FreightInvoiceDetail>(`/freight-billing/invoices/${id}`);
  },

getPendingTripsToBill: async (companyId: number): Promise<PendingTripToBill[]> => {
    return request<PendingTripToBill[]>(`/freight-billing/pending-trips?companyId=${companyId}`);
  },

createFreightInvoice: async (cmd: CreateFreightInvoiceCommand): Promise<FreightInvoiceSummary> => {
    return request<FreightInvoiceSummary>('/freight-billing/invoices', {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

stampFreightInvoice: async (id: number, cmd: StampFreightInvoiceCommand): Promise<StampFreightInvoiceResult> => {
    return request<StampFreightInvoiceResult>(`/freight-billing/invoices/${id}/stamp`, {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

cancelFreightInvoice: async (id: number, cmd: CancelFreightInvoiceCommand): Promise<CancelFreightInvoiceResult> => {
    return request<CancelFreightInvoiceResult>(`/freight-billing/invoices/${id}/cancel`, {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

injectAddenda: async (id: number, cmd: InjectAddendaCommand): Promise<InjectAddendaResult> => {
    return request<InjectAddendaResult>(`/freight-billing/invoices/${id}/addenda`, {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

getAddendaDefinitions: async (companyId: number): Promise<CustomerAddendaDefinition[]> => {
    return request<CustomerAddendaDefinition[]>(`/freight-billing/addenda-definitions?companyId=${companyId}`);
  },

getFreightBillingConfig: async (companyId: number): Promise<FreightBillingConfig> => {
    return request<FreightBillingConfig>(`/freight-billing/config?companyId=${companyId}`);
  },

updateFreightBillingConfig: async (cmd: UpdateFreightBillingConfigCommand): Promise<FreightBillingConfig> => {
    return request<FreightBillingConfig>('/freight-billing/config', {
      method: 'PUT',
      body: JSON.stringify(cmd),
    });
  },

getFreightBillingStats: async (companyId: number): Promise<FreightBillingStats> => {
    return request<FreightBillingStats>(`/freight-billing/stats?companyId=${companyId}`);
  },

getCreditNotes: async (companyId: number, customerId?: number): Promise<CreditNoteSummary[]> => {
    const query = customerId ? `?companyId=${companyId}&customerId=${customerId}` : `?companyId=${companyId}`;
    return request<CreditNoteSummary[]>(`/credit-notes-rep/credit-notes${query}`);
  },

getCreditNoteById: async (id: number): Promise<CreditNoteDetail> => {
    return request<CreditNoteDetail>(`/credit-notes-rep/credit-notes/${id}`);
  },

createCreditNote: async (cmd: CreateCreditNoteCommand): Promise<CreditNoteDetail> => {
    return request<CreditNoteDetail>('/credit-notes-rep/credit-notes', {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

authorizeCreditNote: async (id: number, cmd: AuthorizeCreditNoteCommand): Promise<CreditNoteSummary> => {
    return request<CreditNoteSummary>(`/credit-notes-rep/credit-notes/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

stampCreditNote: async (id: number, cmd: StampCreditNoteCommand): Promise<StampCreditNoteResult> => {
    return request<StampCreditNoteResult>(`/credit-notes-rep/credit-notes/${id}/stamp`, {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

applyCreditNoteToInvoice: async (id: number, cmd: ApplyCreditNoteToInvoiceCommand): Promise<CreditNoteApplicationResult> => {
    return request<CreditNoteApplicationResult>('/credit-notes-rep/credit-notes/apply', {
      method: 'POST',
      body: JSON.stringify(cmd.creditNoteId ? cmd : { ...cmd, creditNoteId: id }),
    });
  },

getPaymentReceipts: async (companyId: number, customerId?: number): Promise<PaymentReceiptSummary[]> => {
    const query = customerId ? `?companyId=${companyId}&customerId=${customerId}` : `?companyId=${companyId}`;
    return request<PaymentReceiptSummary[]>(`/credit-notes-rep/payment-receipts${query}`);
  },

getPaymentReceiptById: async (id: number): Promise<PaymentReceiptDetail> => {
    return request<PaymentReceiptDetail>(`/credit-notes-rep/payment-receipts/${id}`);
  },

createPaymentReceipt: async (cmd: CreatePaymentReceiptCommand): Promise<PaymentReceiptDetail> => {
    return request<PaymentReceiptDetail>('/credit-notes-rep/payment-receipts', {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

stampPaymentReceipt: async (id: number, cmd: StampPaymentReceiptCommand): Promise<StampPaymentReceiptResult> => {
    return request<StampPaymentReceiptResult>(`/credit-notes-rep/payment-receipts/${id}/stamp`, {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },

getCollectionForecast: async (companyId: number): Promise<CollectionForecastItem[]> => {
    return request<CollectionForecastItem[]>(`/credit-notes-rep/collection-forecast?companyId=${companyId}`);
  },

getCreditNotesRepStats: async (companyId: number): Promise<CreditNotesAndRepStats> => {
    return request<CreditNotesAndRepStats>(`/credit-notes-rep/stats?companyId=${companyId}`);
  },

getVendorFiscalInvoices: async (companyId: number, vendorId?: number): Promise<VendorInvoiceSummaryDto[]> => {
    const q = vendorId ? `?companyId=${companyId}&vendorId=${vendorId}` : `?companyId=${companyId}`;
    return request<VendorInvoiceSummaryDto[]>(`/vendor-accounts-payable/invoices${q}`);
  },

getVendorFiscalInvoiceById: async (id: number): Promise<VendorInvoiceDetailDto> => {
    return request<VendorInvoiceDetailDto>(`/vendor-accounts-payable/invoices/${id}`);
  },

createVendorFiscalInvoice: async (cmd: CreateVendorInvoiceCommand): Promise<VendorInvoiceDetailDto> => {
    return request<VendorInvoiceDetailDto>('/vendor-accounts-payable/invoices', {
      method: 'POST',
      body: JSON.stringify(cmd),
    });
  },
};
