// Vortex ERP - API domainsPart19
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { BillingKpisSummaryDto, CfdiBillingDocumentDetailDto, CfdiBillingDocumentSummaryDto, CfdiCancellationRequestDto, CfdiCartaPorteSupplementDto, CfdiCatalogUsoDto, CfdiRetentionPaymentSummaryDto, CreateCancellationRequest, CreateCartaPorteRequest, CreateCfdiDocumentRequest, CreateRetentionPaymentRequest, PagedResult } from '../../types/modular-engine';

export const domainsPart19 = {
billingCfdi: {
    getKpis: async (companyId?: number): Promise<BillingKpisSummaryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<BillingKpisSummaryDto>(`/billing-cfdi/kpis${q}`);
    },

    getDocuments: async (params?: {
      companyId?: number;
      tipoComprobante?: string;
      estadoTimbrado?: string;
      searchTerm?: string;
      page?: number;
      pageSize?: number;
    }): Promise<PagedResult<CfdiBillingDocumentSummaryDto>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.tipoComprobante) q.set('tipoComprobante', params.tipoComprobante);
      if (params?.estadoTimbrado) q.set('estadoTimbrado', params.estadoTimbrado);
      if (params?.searchTerm) q.set('searchTerm', params.searchTerm);
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<CfdiBillingDocumentSummaryDto>>(`/billing-cfdi/documents${query}`);
    },

    getDocumentById: async (id: number): Promise<CfdiBillingDocumentDetailDto> => {
      return request<CfdiBillingDocumentDetailDto>(`/billing-cfdi/documents/${id}`);
    },

    createDocument: async (payload: CreateCfdiDocumentRequest): Promise<CfdiBillingDocumentDetailDto> => {
      return request<CfdiBillingDocumentDetailDto>('/billing-cfdi/documents', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    stampDocument: async (id: number, performedBy?: string): Promise<CfdiBillingDocumentDetailDto> => {
      const q = performedBy ? `?performedBy=${encodeURIComponent(performedBy)}` : '';
      return request<CfdiBillingDocumentDetailDto>(`/billing-cfdi/documents/${id}/stamp${q}`, {
        method: 'POST',
      });
    },

    getCartaPorteSupplements: async (params?: {
      companyId?: number;
      searchTerm?: string;
      page?: number;
      pageSize?: number;
    }): Promise<PagedResult<CfdiCartaPorteSupplementDto>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.searchTerm) q.set('searchTerm', params.searchTerm);
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<CfdiCartaPorteSupplementDto>>(`/billing-cfdi/carta-porte${query}`);
    },

    getCartaPorteById: async (id: number): Promise<CfdiCartaPorteSupplementDto> => {
      return request<CfdiCartaPorteSupplementDto>(`/billing-cfdi/carta-porte/${id}`);
    },

    createCartaPorte: async (payload: CreateCartaPorteRequest): Promise<CfdiCartaPorteSupplementDto> => {
      return request<CfdiCartaPorteSupplementDto>('/billing-cfdi/carta-porte', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    stampCartaPorte: async (id: number, performedBy?: string): Promise<CfdiCartaPorteSupplementDto> => {
      const q = performedBy ? `?performedBy=${encodeURIComponent(performedBy)}` : '';
      return request<CfdiCartaPorteSupplementDto>(`/billing-cfdi/carta-porte/${id}/stamp${q}`, {
        method: 'POST',
      });
    },

    getRetentions: async (params?: {
      companyId?: number;
      ejercicio?: number;
      cveRetenc?: string;
      page?: number;
      pageSize?: number;
    }): Promise<PagedResult<CfdiRetentionPaymentSummaryDto>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.ejercicio) q.set('ejercicio', String(params.ejercicio));
      if (params?.cveRetenc) q.set('cveRetenc', params.cveRetenc);
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<CfdiRetentionPaymentSummaryDto>>(`/billing-cfdi/retentions${query}`);
    },

    getRetentionById: async (id: number): Promise<CfdiRetentionPaymentSummaryDto> => {
      return request<CfdiRetentionPaymentSummaryDto>(`/billing-cfdi/retentions/${id}`);
    },

    createRetention: async (payload: CreateRetentionPaymentRequest): Promise<CfdiRetentionPaymentSummaryDto> => {
      return request<CfdiRetentionPaymentSummaryDto>('/billing-cfdi/retentions', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    stampRetention: async (id: number, performedBy?: string): Promise<CfdiRetentionPaymentSummaryDto> => {
      const q = performedBy ? `?performedBy=${encodeURIComponent(performedBy)}` : '';
      return request<CfdiRetentionPaymentSummaryDto>(`/billing-cfdi/retentions/${id}/stamp${q}`, {
        method: 'POST',
      });
    },

    getCancellations: async (params?: {
      companyId?: number;
      estatus?: string;
      page?: number;
      pageSize?: number;
    }): Promise<PagedResult<CfdiCancellationRequestDto>> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.estatus) q.set('estatus', params.estatus);
      if (params?.page) q.set('page', String(params.page));
      if (params?.pageSize) q.set('pageSize', String(params.pageSize));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<CfdiCancellationRequestDto>>(`/billing-cfdi/cancellations${query}`);
    },

    createCancellation: async (payload: CreateCancellationRequest): Promise<CfdiCancellationRequestDto> => {
      return request<CfdiCancellationRequestDto>('/billing-cfdi/cancellations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    processSatCancellation: async (
      id: number,
      params: { estatusSat: string; acuseXml?: string; rejectReason?: string }
    ): Promise<CfdiCancellationRequestDto> => {
      const q = new URLSearchParams({ estatusSat: params.estatusSat });
      if (params.acuseXml) q.set('acuseXml', params.acuseXml);
      if (params.rejectReason) q.set('rejectReason', params.rejectReason);
      return request<CfdiCancellationRequestDto>(`/billing-cfdi/cancellations/${id}/process-sat?${q.toString()}`, {
        method: 'POST',
      });
    },

    getUsoCfdiCatalog: async (): Promise<CfdiCatalogUsoDto[]> => {
      return request<CfdiCatalogUsoDto[]>('/billing-cfdi/uso-cfdi');
    },

    getUsoCfdiById: async (id: number): Promise<CfdiCatalogUsoDto> => {
      return request<CfdiCatalogUsoDto>(`/billing-cfdi/uso-cfdi/${id}`);
    },
  },
};
