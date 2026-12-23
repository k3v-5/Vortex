// Vortex ERP - API domainsPart05
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AgreementAuditEntryDto, AgreementRouteTariffDto, AssignVehicleRequest, AuthorizeB1SettlementDto, AuthorizeCustomerCommercialAgreementDto, B1FreightSettlementDto, CreateAgreementRouteTariffDto, CreateB1FreightSettlementDto, CreateCargoItemRequest, CreateCustomerCommercialAgreementDto, CreateDifferentialRateTariffDto, CreatePartnerCarrierAgreementDto, CreateShippingOrderRequest, CustomerAgreementDashboardSummaryDto, CustomerCommercialAgreementDto, DifferentialRateTariffDto, DocumentAttachmentDto, IngestEdi204Request, PagedResult, PartnerCarrierAgreementDto, RespondEdi990Request, ShippingOrderDto, ShippingOrderKpiSummaryDto, ShippingOrderListDto, UpdateShippingOrderRequest, UploadDocumentAttachmentRequest, UpsertMachinerySpecRequest } from '../../types/modular-engine';

export const domainsPart05 = {
customerAgreements: {
    getDashboard: async (): Promise<CustomerAgreementDashboardSummaryDto> => {
      return request<CustomerAgreementDashboardSummaryDto>('/customer-agreements/dashboard');
    },

    getAgreements: async (status?: string, search?: string): Promise<CustomerCommercialAgreementDto[]> => {
      const q = new URLSearchParams();
      if (status) q.set('status', status);
      if (search) q.set('search', search);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<CustomerCommercialAgreementDto[]>(`/customer-agreements${query}`);
    },

    getAgreementById: async (id: number): Promise<CustomerCommercialAgreementDto> => {
      return request<CustomerCommercialAgreementDto>(`/customer-agreements/${id}`);
    },

    createAgreement: async (payload: CreateCustomerCommercialAgreementDto): Promise<CustomerCommercialAgreementDto> => {
      return request<CustomerCommercialAgreementDto>('/customer-agreements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeAgreement: async (payload: AuthorizeCustomerCommercialAgreementDto): Promise<CustomerCommercialAgreementDto> => {
      return request<CustomerCommercialAgreementDto>('/customer-agreements/authorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getRouteTariffs: async (agreementId?: number): Promise<AgreementRouteTariffDto[]> => {
      const q = agreementId ? `?agreementId=${agreementId}` : '';
      return request<AgreementRouteTariffDto[]>(`/customer-agreements/tariffs${q}`);
    },

    createRouteTariff: async (payload: CreateAgreementRouteTariffDto): Promise<AgreementRouteTariffDto> => {
      return request<AgreementRouteTariffDto>('/customer-agreements/tariffs', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getPartners: async (status?: string): Promise<PartnerCarrierAgreementDto[]> => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<PartnerCarrierAgreementDto[]>(`/customer-agreements/partners${q}`);
    },

    createPartner: async (payload: CreatePartnerCarrierAgreementDto): Promise<PartnerCarrierAgreementDto> => {
      return request<PartnerCarrierAgreementDto>('/customer-agreements/partners', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDifferentials: async (agreementId?: number): Promise<DifferentialRateTariffDto[]> => {
      const q = agreementId ? `?agreementId=${agreementId}` : '';
      return request<DifferentialRateTariffDto[]>(`/customer-agreements/differentials${q}`);
    },

    createDifferential: async (payload: CreateDifferentialRateTariffDto): Promise<DifferentialRateTariffDto> => {
      return request<DifferentialRateTariffDto>('/customer-agreements/differentials', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getSettlements: async (status?: string): Promise<B1FreightSettlementDto[]> => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<B1FreightSettlementDto[]>(`/customer-agreements/settlements${q}`);
    },

    createSettlement: async (payload: CreateB1FreightSettlementDto): Promise<B1FreightSettlementDto> => {
      return request<B1FreightSettlementDto>('/customer-agreements/settlements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeSettlement: async (payload: AuthorizeB1SettlementDto): Promise<B1FreightSettlementDto> => {
      return request<B1FreightSettlementDto>('/customer-agreements/settlements/authorize', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAuditLog: async (id: number): Promise<AgreementAuditEntryDto[]> => {
      return request<AgreementAuditEntryDto[]>(`/customer-agreements/${id}/audit`);
    },
  },

shippingOrders: {
    getKpis: async (): Promise<ShippingOrderKpiSummaryDto> => {
      return request<ShippingOrderKpiSummaryDto>('/shipping-orders/kpis');
    },

    getPendingAssignment: async (): Promise<ShippingOrderListDto[]> => {
      return request<ShippingOrderListDto[]>('/shipping-orders/pending-assignment');
    },

    getPaged: async (
      page = 1,
      pageSize = 20,
      search?: string,
      status?: string,
      customerId?: number,
      fromDate?: string,
      toDate?: string
    ): Promise<PagedResult<ShippingOrderListDto>> => {
      const params = new URLSearchParams();
      params.set('page', page.toString());
      params.set('pageSize', pageSize.toString());
      if (search) params.set('search', search);
      if (status) params.set('status', status);
      if (customerId) params.set('customerId', customerId.toString());
      if (fromDate) params.set('fromDate', fromDate);
      if (toDate) params.set('toDate', toDate);
      return request<PagedResult<ShippingOrderListDto>>(`/shipping-orders/paged?${params.toString()}`);
    },

    getById: async (id: number): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>(`/shipping-orders/${id}`);
    },

    getByFolio: async (folio: string): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>(`/shipping-orders/by-folio/${encodeURIComponent(folio)}`);
    },

    create: async (payload: CreateShippingOrderRequest): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>('/shipping-orders', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    update: async (id: number, payload: UpdateShippingOrderRequest): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>(`/shipping-orders/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    delete: async (id: number): Promise<boolean> => {
      return request<boolean>(`/shipping-orders/${id}`, {
        method: 'DELETE',
      });
    },

    assignVehicle: async (id: number, payload: AssignVehicleRequest): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>(`/shipping-orders/${id}/assign-vehicle`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    releaseAssignment: async (id: number): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>(`/shipping-orders/${id}/release-assignment`, {
        method: 'POST',
      });
    },

    addCargoItem: async (id: number, payload: CreateCargoItemRequest): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>(`/shipping-orders/${id}/cargo-items`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    removeCargoItem: async (id: number, itemId: number): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>(`/shipping-orders/${id}/cargo-items/${itemId}`, {
        method: 'DELETE',
      });
    },

    upsertMachinery: async (id: number, payload: UpsertMachinerySpecRequest): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>(`/shipping-orders/${id}/machinery`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    ingestEdi204: async (payload: IngestEdi204Request): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>('/shipping-orders/edi/204', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    respondEdi990: async (id: number, payload: RespondEdi990Request): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>(`/shipping-orders/${id}/edi/990`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    uploadDocument: async (id: number, payload: UploadDocumentAttachmentRequest): Promise<DocumentAttachmentDto> => {
      return request<DocumentAttachmentDto>(`/shipping-orders/${id}/documents`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    deleteDocument: async (id: number, attachmentId: number): Promise<boolean> => {
      return request<boolean>(`/shipping-orders/${id}/documents/${attachmentId}`, {
        method: 'DELETE',
      });
    },

    linkUsaInvoice: async (id: number, payload: { invoiceFolio: string; invoiceDate: string }): Promise<ShippingOrderDto> => {
      return request<ShippingOrderDto>(`/shipping-orders/${id}/link-usa-invoice`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
