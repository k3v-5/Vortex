// Vortex ERP - API domainsPart68
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart68 = {
crossBorder: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').CrossBorderForeignTradeKpiDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrossBorderForeignTradeKpiDto>(`/cross-border/kpis${q}`);
    },
    createDeclaration: async (payload: import('../../types/modular-engine').CreateCustomsDeclarationRequest, companyId?: number): Promise<import('../../types/modular-engine').ForeignTradeCustomsDeclarationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ForeignTradeCustomsDeclarationDto>(`/cross-border/declarations${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateDeclarationStatus: async (id: number, payload: import('../../types/modular-engine').UpdateCustomsDeclarationStatusRequest, companyId?: number): Promise<import('../../types/modular-engine').ForeignTradeCustomsDeclarationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ForeignTradeCustomsDeclarationDto>(`/cross-border/declarations/${id}/status${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getDeclarations: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').ForeignTradeCustomsDeclarationDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ForeignTradeCustomsDeclarationDto[]>(`/cross-border/declarations${query}`);
    },
    getDeclarationById: async (id: number, companyId?: number): Promise<import('../../types/modular-engine').ForeignTradeCustomsDeclarationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ForeignTradeCustomsDeclarationDto>(`/cross-border/declarations/${id}${q}`);
    },
    createTariff: async (payload: import('../../types/modular-engine').CreateTariffClassificationRequest, companyId?: number): Promise<import('../../types/modular-engine').CrossBorderTariffClassificationItemDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrossBorderTariffClassificationItemDto>(`/cross-border/tariffs${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTariffs: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').CrossBorderTariffClassificationItemDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CrossBorderTariffClassificationItemDto[]>(`/cross-border/tariffs${query}`);
    },
    createInvoice: async (payload: import('../../types/modular-engine').CreateForeignTradeInvoiceRequest, companyId?: number): Promise<import('../../types/modular-engine').ForeignTradeCommercialInvoiceDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ForeignTradeCommercialInvoiceDto>(`/cross-border/invoices${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    stampInvoice: async (id: number, payload: import('../../types/modular-engine').StampForeignTradeInvoiceRequest, companyId?: number): Promise<import('../../types/modular-engine').ForeignTradeCommercialInvoiceDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ForeignTradeCommercialInvoiceDto>(`/cross-border/invoices/${id}/stamp${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getInvoices: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').ForeignTradeCommercialInvoiceDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ForeignTradeCommercialInvoiceDto[]>(`/cross-border/invoices${query}`);
    },
    getInvoiceById: async (id: number, companyId?: number): Promise<import('../../types/modular-engine').ForeignTradeCommercialInvoiceDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ForeignTradeCommercialInvoiceDto>(`/cross-border/invoices/${id}${q}`);
    },
    createInterchange: async (payload: import('../../types/modular-engine').CreateCarrierInterchangeRequest, companyId?: number): Promise<import('../../types/modular-engine').CrossBorderCarrierInterchangeDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrossBorderCarrierInterchangeDto>(`/cross-border/interchanges${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    recordInterchangeDamage: async (id: number, payload: import('../../types/modular-engine').RecordInterchangeDamageRequest, companyId?: number): Promise<import('../../types/modular-engine').CrossBorderCarrierInterchangeDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrossBorderCarrierInterchangeDto>(`/cross-border/interchanges/${id}/damage${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getInterchanges: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').CrossBorderCarrierInterchangeDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CrossBorderCarrierInterchangeDto[]>(`/cross-border/interchanges${query}`);
    },
    createAgency: async (payload: import('../../types/modular-engine').CreateCustomsBrokerAgencyRequest, companyId?: number): Promise<import('../../types/modular-engine').CustomsBrokerAgencyRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CustomsBrokerAgencyRecordDto>(`/cross-border/agencies${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAgencies: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').CustomsBrokerAgencyRecordDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CustomsBrokerAgencyRecordDto[]>(`/cross-border/agencies${query}`);
    },
    applyReceivablePayment: async (id: number, payload: import('../../types/modular-engine').ApplyReceivablePaymentRequest, companyId?: number): Promise<import('../../types/modular-engine').CrossBorderReceivableAccountDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrossBorderReceivableAccountDto>(`/cross-border/receivables/${id}/pay${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getReceivables: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').CrossBorderReceivableAccountDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CrossBorderReceivableAccountDto[]>(`/cross-border/receivables${query}`);
    },
    calculateExchangeRate: async (payload: import('../../types/modular-engine').CalculateExchangeRateRequest, companyId?: number): Promise<import('../../types/modular-engine').ExchangeRateCalculationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ExchangeRateCalculationDto>(`/cross-border/exchange-rate/calculate${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
