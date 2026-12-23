// Vortex ERP - API methodsPart34
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AuthorizePartnerSettlementRequest, AuthorizeTripSettlementRequest, CreatePartnerSettlementRequest, CreateTripSettlementMasterRequest, PartnerSettlementMasterDto, RequestSettlementReopeningRequest, TravelExpenseConceptPolicyDto, TravelExpenseDashboardSummaryDto, TripSettlementDashboardSummaryDto, TripSettlementMasterDto } from '../../types/modular-engine';

export const methodsPart34 = {
getTravelExpenseConcepts: async (): Promise<TravelExpenseConceptPolicyDto[]> => {
    return request<TravelExpenseConceptPolicyDto[]>('/travel-expenses/concepts');
  },

getTravelExpenseDashboardSummary: async (): Promise<TravelExpenseDashboardSummaryDto> => {
    return request<TravelExpenseDashboardSummaryDto>('/travel-expenses/dashboard-summary');
  },

getAdvancedTripSettlements: async (params?: { employeeId?: number; status?: string }): Promise<TripSettlementMasterDto[]> => {
    const q = new URLSearchParams();
    if (params?.employeeId) q.set('employeeId', String(params.employeeId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<TripSettlementMasterDto[]>(`/trip-settlements/drivers${query}`);
  },

getAdvancedTripSettlementById: async (id: number): Promise<TripSettlementMasterDto> => {
    return request<TripSettlementMasterDto>(`/trip-settlements/drivers/${id}`);
  },

createAdvancedTripSettlement: async (payload: CreateTripSettlementMasterRequest): Promise<TripSettlementMasterDto> => {
    return request<TripSettlementMasterDto>('/trip-settlements/drivers', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizeAdvancedTripSettlement: async (id: number, payload: AuthorizeTripSettlementRequest): Promise<TripSettlementMasterDto> => {
    return request<TripSettlementMasterDto>(`/trip-settlements/drivers/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

reopenAdvancedTripSettlement: async (id: number, payload: RequestSettlementReopeningRequest): Promise<TripSettlementMasterDto> => {
    return request<TripSettlementMasterDto>(`/trip-settlements/drivers/${id}/reopen`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getPartnerSettlements: async (partnerVendorId?: number): Promise<PartnerSettlementMasterDto[]> => {
    const q = partnerVendorId ? `?partnerVendorId=${partnerVendorId}` : '';
    return request<PartnerSettlementMasterDto[]>(`/trip-settlements/partners${q}`);
  },

getPartnerSettlementById: async (id: number): Promise<PartnerSettlementMasterDto> => {
    return request<PartnerSettlementMasterDto>(`/trip-settlements/partners/${id}`);
  },

createPartnerSettlement: async (payload: CreatePartnerSettlementRequest): Promise<PartnerSettlementMasterDto> => {
    return request<PartnerSettlementMasterDto>('/trip-settlements/partners', {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

authorizePartnerSettlement: async (id: number, payload: AuthorizePartnerSettlementRequest): Promise<PartnerSettlementMasterDto> => {
    return request<PartnerSettlementMasterDto>(`/trip-settlements/partners/${id}/authorize`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTripSettlementDashboardSummary: async (): Promise<TripSettlementDashboardSummaryDto> => {
    return request<TripSettlementDashboardSummaryDto>('/trip-settlements/dashboard-summary');
  },
};
