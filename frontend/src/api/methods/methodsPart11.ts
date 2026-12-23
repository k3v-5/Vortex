// Vortex ERP - API methodsPart11
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AccidentSiniestroRecordDto, CargoDamageClaimRecordDto, CarrierAssignedEquipmentDto, CarrierBankAccountDto, CarrierFreightSettlementDto, CreateAccidentSiniestroRecordDto, CreateCargoDamageClaimRecordDto, CreateCarrierAssignedEquipmentDto, CreateCarrierBankAccountDto, CreateCrossBorderBridgeTollRecordDto, CreateCustomsPedimentoRegistrationDto, CreateDrayageTransferTripDto, CreateInterchangeContractTirDto, CreateSubcontractedTripAssignmentDto, CreateThirdPartyCarrierDto, CrossBorderBridgeTollRecordDto, CustomsPedimentoRegistrationDto, DrayageTransferTripDto, GenerateInternationalInvoiceDto, InsuranceIndemnificationRecoveryDto, InterchangeContractTirDto, InternationalDrayageDashboardDto, InternationalFreightInvoiceDto, PagedResult, RegisterAdjusterAssessmentDto, RegisterIndemnificationRecoveryDto, SiniestroAdjusterAssessmentDto, SubcontractedTripAssignmentDto, ThirdPartyCarrierDashboardSummaryDto, ThirdPartyCarrierDto, UpdateDrayageTransferTripStatusDto } from '../../types/modular-engine';

export const methodsPart11 = {
createAccidentSiniestroRecord: async (payload: CreateAccidentSiniestroRecordDto, companyId?: number): Promise<AccidentSiniestroRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<AccidentSiniestroRecordDto>(`/cargo-insurance/siniestros${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

registerAdjusterAssessment: async (payload: RegisterAdjusterAssessmentDto, companyId?: number): Promise<SiniestroAdjusterAssessmentDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<SiniestroAdjusterAssessmentDto>(`/cargo-insurance/adjuster-assessments${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCargoDamageClaims: async (params?: { companyId?: number; page?: number; pageSize?: number; status?: string }): Promise<PagedResult<CargoDamageClaimRecordDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<CargoDamageClaimRecordDto>>(`/cargo-insurance/claims${query}`);
  },

createCargoDamageClaim: async (payload: CreateCargoDamageClaimRecordDto, companyId?: number): Promise<CargoDamageClaimRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CargoDamageClaimRecordDto>(`/cargo-insurance/claims${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

resolveCargoDamageClaim: async (id: number, resolutionType: string, notes: string, companyId?: number): Promise<CargoDamageClaimRecordDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<CargoDamageClaimRecordDto>(`/cargo-insurance/claims/${id}/resolve${q}`, {
      method: 'POST',
      body: JSON.stringify({ resolutionType, notes }),
    });
  },

getInsuranceIndemnifications: async (params?: { companyId?: number; page?: number; pageSize?: number }): Promise<PagedResult<InsuranceIndemnificationRecoveryDto>> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<InsuranceIndemnificationRecoveryDto>>(`/cargo-insurance/indemnifications${query}`);
  },

registerInsuranceIndemnificationRecovery: async (payload: RegisterIndemnificationRecoveryDto, companyId?: number): Promise<InsuranceIndemnificationRecoveryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<InsuranceIndemnificationRecoveryDto>(`/cargo-insurance/indemnifications${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getInternationalDrayageDashboard: async (): Promise<InternationalDrayageDashboardDto> => {
    return request<InternationalDrayageDashboardDto>('/international-drayage/dashboard');
  },

getDrayageTransferTrips: async (params?: { filter?: string; status?: string; transferType?: string; page?: number; pageSize?: number }): Promise<PagedResult<DrayageTransferTripDto>> => {
    const q = new URLSearchParams();
    if (params?.filter) q.set('filter', params.filter);
    if (params?.status) q.set('status', params.status);
    if (params?.transferType) q.set('transferType', params.transferType);
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<DrayageTransferTripDto>>(`/international-drayage/trips${query}`);
  },

getDrayageTransferTripById: async (id: number): Promise<DrayageTransferTripDto> => {
    return request<DrayageTransferTripDto>(`/international-drayage/trips/${id}`);
  },

createDrayageTransferTrip: async (payload: CreateDrayageTransferTripDto): Promise<DrayageTransferTripDto> => {
    return request<DrayageTransferTripDto>('/international-drayage/trips', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateDrayageTransferTripStatus: async (id: number, payload: UpdateDrayageTransferTripStatusDto): Promise<DrayageTransferTripDto> => {
    return request<DrayageTransferTripDto>(`/international-drayage/trips/${id}/status`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getInterchangeContractTirs: async (params?: { filter?: string; boxOwner?: string; page?: number; pageSize?: number }): Promise<PagedResult<InterchangeContractTirDto>> => {
    const q = new URLSearchParams();
    if (params?.filter) q.set('filter', params.filter);
    if (params?.boxOwner) q.set('boxOwner', params.boxOwner);
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<InterchangeContractTirDto>>(`/international-drayage/interchanges${query}`);
  },

createInterchangeContractTir: async (payload: CreateInterchangeContractTirDto): Promise<InterchangeContractTirDto> => {
    return request<InterchangeContractTirDto>('/international-drayage/interchanges', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCustomsPedimentos: async (params?: { filter?: string; customsPort?: string; page?: number; pageSize?: number }): Promise<PagedResult<CustomsPedimentoRegistrationDto>> => {
    const q = new URLSearchParams();
    if (params?.filter) q.set('filter', params.filter);
    if (params?.customsPort) q.set('customsPort', params.customsPort);
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<CustomsPedimentoRegistrationDto>>(`/international-drayage/pedimentos${query}`);
  },

createCustomsPedimento: async (payload: CreateCustomsPedimentoRegistrationDto): Promise<CustomsPedimentoRegistrationDto> => {
    return request<CustomsPedimentoRegistrationDto>('/international-drayage/pedimentos', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCrossBorderBridgeTolls: async (params?: { filter?: string; bridgeName?: string; page?: number; pageSize?: number }): Promise<PagedResult<CrossBorderBridgeTollRecordDto>> => {
    const q = new URLSearchParams();
    if (params?.filter) q.set('filter', params.filter);
    if (params?.bridgeName) q.set('bridgeName', params.bridgeName);
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<CrossBorderBridgeTollRecordDto>>(`/international-drayage/bridge-tolls${query}`);
  },

registerCrossBorderBridgeToll: async (payload: CreateCrossBorderBridgeTollRecordDto): Promise<CrossBorderBridgeTollRecordDto> => {
    return request<CrossBorderBridgeTollRecordDto>('/international-drayage/bridge-tolls', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getInternationalFreightInvoices: async (params?: { filter?: string; paymentStatus?: string; page?: number; pageSize?: number }): Promise<PagedResult<InternationalFreightInvoiceDto>> => {
    const q = new URLSearchParams();
    if (params?.filter) q.set('filter', params.filter);
    if (params?.paymentStatus) q.set('paymentStatus', params.paymentStatus);
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<InternationalFreightInvoiceDto>>(`/international-drayage/invoices${query}`);
  },

generateInternationalFreightInvoice: async (payload: GenerateInternationalInvoiceDto): Promise<InternationalFreightInvoiceDto> => {
    return request<InternationalFreightInvoiceDto>('/international-drayage/invoices', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getThirdPartyCarrierDashboardSummary: async (): Promise<ThirdPartyCarrierDashboardSummaryDto> => {
    return request<ThirdPartyCarrierDashboardSummaryDto>('/third-party-carriers/dashboard');
  },

getThirdPartyCarriers: async (params?: { page?: number; pageSize?: number; searchTerm?: string }): Promise<PagedResult<ThirdPartyCarrierDto>> => {
    const q = new URLSearchParams();
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    if (params?.searchTerm) q.set('searchTerm', params.searchTerm);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<ThirdPartyCarrierDto>>(`/third-party-carriers${query}`);
  },

getThirdPartyCarrierById: async (id: number): Promise<ThirdPartyCarrierDto> => {
    return request<ThirdPartyCarrierDto>(`/third-party-carriers/${id}`);
  },

createThirdPartyCarrier: async (payload: CreateThirdPartyCarrierDto): Promise<ThirdPartyCarrierDto> => {
    return request<ThirdPartyCarrierDto>('/third-party-carriers', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCarrierBankAccounts: async (carrierId: number): Promise<CarrierBankAccountDto[]> => {
    return request<CarrierBankAccountDto[]>(`/third-party-carriers/${carrierId}/bank-accounts`);
  },

addCarrierBankAccount: async (carrierId: number, payload: CreateCarrierBankAccountDto): Promise<CarrierBankAccountDto> => {
    return request<CarrierBankAccountDto>(`/third-party-carriers/${carrierId}/bank-accounts`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getCarrierEquipmentList: async (carrierId: number): Promise<CarrierAssignedEquipmentDto[]> => {
    return request<CarrierAssignedEquipmentDto[]>(`/third-party-carriers/${carrierId}/equipment`);
  },

addCarrierEquipment: async (carrierId: number, payload: CreateCarrierAssignedEquipmentDto): Promise<CarrierAssignedEquipmentDto> => {
    return request<CarrierAssignedEquipmentDto>(`/third-party-carriers/${carrierId}/equipment`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getSubcontractedTripAssignments: async (params?: { page?: number; pageSize?: number; status?: string }): Promise<PagedResult<SubcontractedTripAssignmentDto>> => {
    const q = new URLSearchParams();
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<SubcontractedTripAssignmentDto>>(`/third-party-carriers/trips${query}`);
  },

assignSubcontractedTrip: async (payload: CreateSubcontractedTripAssignmentDto): Promise<SubcontractedTripAssignmentDto> => {
    return request<SubcontractedTripAssignmentDto>('/third-party-carriers/trips', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

completeSubcontractedTripDelivery: async (id: number, deliveryDate?: string): Promise<SubcontractedTripAssignmentDto> => {
    const q = deliveryDate ? `?deliveryDate=${encodeURIComponent(deliveryDate)}` : '';
    return request<SubcontractedTripAssignmentDto>(`/third-party-carriers/trips/${id}/complete-delivery${q}`, {
      method: 'POST',
    });
  },

getCarrierFreightSettlements: async (params?: { page?: number; pageSize?: number; status?: string }): Promise<PagedResult<CarrierFreightSettlementDto>> => {
    const q = new URLSearchParams();
    if (params?.page) q.set('page', String(params.page));
    if (params?.pageSize) q.set('pageSize', String(params.pageSize));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<PagedResult<CarrierFreightSettlementDto>>(`/third-party-carriers/settlements${query}`);
  },
};
