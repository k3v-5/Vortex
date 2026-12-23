// Vortex ERP - API domainsPart22
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AddTrailerDamageDto, CalculateTrailerDemurrageDto, CancelPaymentComplementRepRequest, CfdiPaymentComplementRepDto, CloseTrailerInterchangeDto, CreateCustomerPaymentApplicationRequest, CreateTrailerInterchangeDto, CreateTrailerLineOwnerDto, CustomerBankDepositDto, CustomerPaymentApplicationDto, CustomerPaymentKpisDto, DepositDocumentAttachmentDto, ForeignTrailerYardMovementDto, GeneratePaymentComplementRepRequest, InterchangeAuthorizedTractorDto, PagedResult, PendingInvoiceForPaymentDto, ReconcileDepositSpeiRequest, RegisterAuthorizedTractorDto, RegisterCustomerBankDepositRequest, RegisterYardMovementDto, TrailerAvailabilityDto, TrailerDamageRecordDto, TrailerDemurrageResultDto, TrailerInterchangeRecordDto, TrailerInterchangeSummaryDto, TrailerLineOwnerDto } from '../../types/modular-engine';

export const domainsPart22 = {
customerPaymentApplications: {
    getKpis: async (companyId?: number): Promise<CustomerPaymentKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<CustomerPaymentKpisDto>(`/customer-payment-applications/kpis${q}`);
    },

    getDeposits: async (companyId?: number, beneficiarioId?: number, estatus?: string, search?: string): Promise<CustomerBankDepositDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (beneficiarioId) q.set('beneficiarioId', String(beneficiarioId));
      if (estatus) q.set('estatus', estatus);
      if (search) q.set('search', search);
      const queryStr = q.toString() ? `?${q.toString()}` : '';
      return request<CustomerBankDepositDto[]>(`/customer-payment-applications/deposits${queryStr}`);
    },

    getDepositById: async (id: number): Promise<CustomerBankDepositDto> => {
      return request<CustomerBankDepositDto>(`/customer-payment-applications/deposits/${id}`);
    },

    createDeposit: async (payload: RegisterCustomerBankDepositRequest, companyId: number, user?: string): Promise<CustomerBankDepositDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<CustomerBankDepositDto>(`/customer-payment-applications/deposits?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    reconcileSpei: async (payload: ReconcileDepositSpeiRequest, companyId: number, user?: string): Promise<CustomerBankDepositDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<CustomerBankDepositDto>(`/customer-payment-applications/deposits/reconcile-spei?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getApplications: async (companyId?: number, depositoId?: number, beneficiarioId?: number, estatus?: string): Promise<CustomerPaymentApplicationDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (depositoId) q.set('depositoId', String(depositoId));
      if (beneficiarioId) q.set('beneficiarioId', String(beneficiarioId));
      if (estatus) q.set('estatus', estatus);
      const queryStr = q.toString() ? `?${q.toString()}` : '';
      return request<CustomerPaymentApplicationDto[]>(`/customer-payment-applications/applications${queryStr}`);
    },

    getApplicationById: async (id: number): Promise<CustomerPaymentApplicationDto> => {
      return request<CustomerPaymentApplicationDto>(`/customer-payment-applications/applications/${id}`);
    },

    createApplication: async (payload: CreateCustomerPaymentApplicationRequest, companyId: number, user?: string): Promise<CustomerPaymentApplicationDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<CustomerPaymentApplicationDto>(`/customer-payment-applications/applications?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    cancelApplication: async (aplicacionId: number, motivo: string, companyId: number, user?: string): Promise<{ success: boolean }> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<{ success: boolean }>(`/customer-payment-applications/applications/cancel?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify({ aplicacionId, motivoCancelacion: motivo }),
      });
    },

    getPendingInvoices: async (beneficiarioId: number, companyId: number): Promise<PendingInvoiceForPaymentDto[]> => {
      return request<PendingInvoiceForPaymentDto[]>(`/customer-payment-applications/pending-invoices?beneficiarioId=${beneficiarioId}&companyId=${companyId}`);
    },

    getComplements: async (companyId?: number, estatus?: string, search?: string): Promise<CfdiPaymentComplementRepDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', String(companyId));
      if (estatus) q.set('estatus', estatus);
      if (search) q.set('search', search);
      const queryStr = q.toString() ? `?${q.toString()}` : '';
      return request<CfdiPaymentComplementRepDto[]>(`/customer-payment-applications/complements${queryStr}`);
    },

    getComplementById: async (id: number): Promise<CfdiPaymentComplementRepDto> => {
      return request<CfdiPaymentComplementRepDto>(`/customer-payment-applications/complements/${id}`);
    },

    generateComplement: async (payload: GeneratePaymentComplementRepRequest, companyId: number, user?: string): Promise<CfdiPaymentComplementRepDto> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<CfdiPaymentComplementRepDto>(`/customer-payment-applications/complements/generate?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    cancelComplement: async (payload: CancelPaymentComplementRepRequest, companyId: number, user?: string): Promise<{ success: boolean }> => {
      const q = new URLSearchParams({ companyId: String(companyId) });
      if (user) q.set('user', user);
      return request<{ success: boolean }>(`/customer-payment-applications/complements/cancel?${q.toString()}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDepositDocuments: async (depositoId: number, companyId: number): Promise<DepositDocumentAttachmentDto[]> => {
      return request<DepositDocumentAttachmentDto[]>(`/customer-payment-applications/deposits/${depositoId}/documents?companyId=${companyId}`);
    },
  },

trailerInterchange: {
    getSummary: async (companyId: number): Promise<TrailerInterchangeSummaryDto> => {
      return request<TrailerInterchangeSummaryDto>(`/trailer-interchange/summary?companyId=${companyId}`);
    },

    getInterchanges: async (companyId: number, page: number = 1, pageSize: number = 50, search?: string, type?: string): Promise<PagedResult<TrailerInterchangeRecordDto>> => {
      const q = new URLSearchParams({ companyId: String(companyId), page: String(page), pageSize: String(pageSize) });
      if (search) q.set('search', search);
      if (type) q.set('type', type);
      return request<PagedResult<TrailerInterchangeRecordDto>>(`/trailer-interchange/interchanges?${q.toString()}`);
    },

    getInterchangeById: async (id: number, companyId: number): Promise<TrailerInterchangeRecordDto> => {
      return request<TrailerInterchangeRecordDto>(`/trailer-interchange/interchanges/${id}?companyId=${companyId}`);
    },

    createInterchange: async (payload: CreateTrailerInterchangeDto): Promise<TrailerInterchangeRecordDto> => {
      return request<TrailerInterchangeRecordDto>('/trailer-interchange/interchanges', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    closeInterchange: async (id: number, payload: CloseTrailerInterchangeDto): Promise<TrailerInterchangeRecordDto> => {
      return request<TrailerInterchangeRecordDto>(`/trailer-interchange/interchanges/${id}/close`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    addDamage: async (id: number, payload: AddTrailerDamageDto): Promise<TrailerDamageRecordDto> => {
      return request<TrailerDamageRecordDto>(`/trailer-interchange/interchanges/${id}/damages`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getDamages: async (companyId: number, page: number = 1, pageSize: number = 50, interchangeId?: number): Promise<PagedResult<TrailerDamageRecordDto>> => {
      const q = new URLSearchParams({ companyId: String(companyId), page: String(page), pageSize: String(pageSize) });
      if (interchangeId) q.set('interchangeId', String(interchangeId));
      return request<PagedResult<TrailerDamageRecordDto>>(`/trailer-interchange/damages?${q.toString()}`);
    },

    getTrailerLines: async (companyId: number, page: number = 1, pageSize: number = 50): Promise<PagedResult<TrailerLineOwnerDto>> => {
      return request<PagedResult<TrailerLineOwnerDto>>(`/trailer-interchange/lines?companyId=${companyId}&page=${page}&pageSize=${pageSize}`);
    },

    createTrailerLine: async (payload: CreateTrailerLineOwnerDto): Promise<TrailerLineOwnerDto> => {
      return request<TrailerLineOwnerDto>('/trailer-interchange/lines', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getYardMovements: async (companyId: number, page: number = 1, pageSize: number = 50, trailerNumber?: string): Promise<PagedResult<ForeignTrailerYardMovementDto>> => {
      const q = new URLSearchParams({ companyId: String(companyId), page: String(page), pageSize: String(pageSize) });
      if (trailerNumber) q.set('trailerNumber', trailerNumber);
      return request<PagedResult<ForeignTrailerYardMovementDto>>(`/trailer-interchange/yard-movements?${q.toString()}`);
    },

    registerYardMovement: async (payload: RegisterYardMovementDto): Promise<ForeignTrailerYardMovementDto> => {
      return request<ForeignTrailerYardMovementDto>('/trailer-interchange/yard-movements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    calculateDemurrage: async (id: number, payload: CalculateTrailerDemurrageDto): Promise<TrailerDemurrageResultDto> => {
      return request<TrailerDemurrageResultDto>(`/trailer-interchange/yard-movements/${id}/calculate-demurrage`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAuthorizedTractors: async (companyId: number, page: number = 1, pageSize: number = 50): Promise<PagedResult<InterchangeAuthorizedTractorDto>> => {
      return request<PagedResult<InterchangeAuthorizedTractorDto>>(`/trailer-interchange/tractors?companyId=${companyId}&page=${page}&pageSize=${pageSize}`);
    },

    registerAuthorizedTractor: async (payload: RegisterAuthorizedTractorDto): Promise<InterchangeAuthorizedTractorDto> => {
      return request<InterchangeAuthorizedTractorDto>('/trailer-interchange/tractors', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getTrailerAvailability: async (companyId: number): Promise<TrailerAvailabilityDto[]> => {
      return request<TrailerAvailabilityDto[]>(`/trailer-interchange/availability?companyId=${companyId}`);
    },
  },
};
