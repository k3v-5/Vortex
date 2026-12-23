// Vortex ERP - API domainsPart15
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AssignFuelCardRequest, AuthorizeDieselFuelVoucherRequest, AuthorizeManeuverVoucherRequest, CreateDieselFuelVoucherRequest, CreateElectronicFuelCardRequest, CreateFuelDispensationReconciliationRequest, CreateManeuverYardVoucherRequest, DieselFuelVoucherDto, DispatchDieselFuelVoucherRequest, ElectronicFuelCardDto, FuelCardVoucherAuditLogDto, FuelCardsAndVouchersSummaryDto, FuelDispensationReconciliationDto, ManeuverYardVoucherDto, PagedResult, UpdateFuelCardStatusRequest, VoidDieselFuelVoucherRequest } from '../../types/modular-engine';

export const domainsPart15 = {
fuelCardsAndVouchers: {
    getSummary: async (): Promise<FuelCardsAndVouchersSummaryDto> => {
      return request<FuelCardsAndVouchersSummaryDto>('/fuel-cards-vouchers/summary');
    },

    getCards: async (params?: { search?: string; provider?: string; status?: string; page?: number; pageSize?: number }): Promise<PagedResult<ElectronicFuelCardDto>> => {
      const q = new URLSearchParams();
      if (params?.search) q.append('search', params.search);
      if (params?.provider) q.append('provider', params.provider);
      if (params?.status) q.append('status', params.status);
      if (params?.page) q.append('page', params.page.toString());
      if (params?.pageSize) q.append('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<ElectronicFuelCardDto>>(`/fuel-cards-vouchers/cards${query}`);
    },

    getCardById: async (id: number): Promise<ElectronicFuelCardDto> => {
      return request<ElectronicFuelCardDto>(`/fuel-cards-vouchers/cards/${id}`);
    },

    createCard: async (payload: CreateElectronicFuelCardRequest): Promise<ElectronicFuelCardDto> => {
      return request<ElectronicFuelCardDto>('/fuel-cards-vouchers/cards', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    assignCard: async (id: number, payload: AssignFuelCardRequest): Promise<ElectronicFuelCardDto> => {
      return request<ElectronicFuelCardDto>(`/fuel-cards-vouchers/cards/${id}/assign`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    updateCardStatus: async (id: number, payload: UpdateFuelCardStatusRequest): Promise<ElectronicFuelCardDto> => {
      return request<ElectronicFuelCardDto>(`/fuel-cards-vouchers/cards/${id}/status`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },

    getVouchers: async (params?: { search?: string; status?: string; voucherType?: string; page?: number; pageSize?: number }): Promise<PagedResult<DieselFuelVoucherDto>> => {
      const q = new URLSearchParams();
      if (params?.search) q.append('search', params.search);
      if (params?.status) q.append('status', params.status);
      if (params?.voucherType) q.append('voucherType', params.voucherType);
      if (params?.page) q.append('page', params.page.toString());
      if (params?.pageSize) q.append('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<DieselFuelVoucherDto>>(`/fuel-cards-vouchers/vouchers${query}`);
    },

    getVoucherById: async (id: number): Promise<DieselFuelVoucherDto> => {
      return request<DieselFuelVoucherDto>(`/fuel-cards-vouchers/vouchers/${id}`);
    },

    createVoucher: async (payload: CreateDieselFuelVoucherRequest): Promise<DieselFuelVoucherDto> => {
      return request<DieselFuelVoucherDto>('/fuel-cards-vouchers/vouchers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeVoucher: async (id: number, payload: AuthorizeDieselFuelVoucherRequest): Promise<DieselFuelVoucherDto> => {
      return request<DieselFuelVoucherDto>(`/fuel-cards-vouchers/vouchers/${id}/authorize`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    dispatchVoucher: async (id: number, payload: DispatchDieselFuelVoucherRequest): Promise<DieselFuelVoucherDto> => {
      return request<DieselFuelVoucherDto>(`/fuel-cards-vouchers/vouchers/${id}/dispatch`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    voidVoucher: async (id: number, payload: VoidDieselFuelVoucherRequest): Promise<DieselFuelVoucherDto> => {
      return request<DieselFuelVoucherDto>(`/fuel-cards-vouchers/vouchers/${id}/void`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getReconciliations: async (params?: { search?: string; status?: string; page?: number; pageSize?: number }): Promise<PagedResult<FuelDispensationReconciliationDto>> => {
      const q = new URLSearchParams();
      if (params?.search) q.append('search', params.search);
      if (params?.status) q.append('status', params.status);
      if (params?.page) q.append('page', params.page.toString());
      if (params?.pageSize) q.append('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<FuelDispensationReconciliationDto>>(`/fuel-cards-vouchers/reconciliations${query}`);
    },

    createReconciliation: async (payload: CreateFuelDispensationReconciliationRequest): Promise<FuelDispensationReconciliationDto> => {
      return request<FuelDispensationReconciliationDto>('/fuel-cards-vouchers/reconciliations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getManeuverVouchers: async (params?: { search?: string; status?: string; page?: number; pageSize?: number }): Promise<PagedResult<ManeuverYardVoucherDto>> => {
      const q = new URLSearchParams();
      if (params?.search) q.append('search', params.search);
      if (params?.status) q.append('status', params.status);
      if (params?.page) q.append('page', params.page.toString());
      if (params?.pageSize) q.append('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<ManeuverYardVoucherDto>>(`/fuel-cards-vouchers/maneuvers${query}`);
    },

    createManeuverVoucher: async (payload: CreateManeuverYardVoucherRequest): Promise<ManeuverYardVoucherDto> => {
      return request<ManeuverYardVoucherDto>('/fuel-cards-vouchers/maneuvers', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    authorizeManeuverVoucher: async (id: number, payload: AuthorizeManeuverVoucherRequest): Promise<ManeuverYardVoucherDto> => {
      return request<ManeuverYardVoucherDto>(`/fuel-cards-vouchers/maneuvers/${id}/authorize`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },

    getAuditLogs: async (params?: { entityType?: string; entityId?: number; page?: number; pageSize?: number }): Promise<PagedResult<FuelCardVoucherAuditLogDto>> => {
      const q = new URLSearchParams();
      if (params?.entityType) q.append('entityType', params.entityType);
      if (params?.entityId) q.append('entityId', params.entityId.toString());
      if (params?.page) q.append('page', params.page.toString());
      if (params?.pageSize) q.append('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<PagedResult<FuelCardVoucherAuditLogDto>>(`/fuel-cards-vouchers/audit-logs${query}`);
    },
  },
};
