// Vortex ERP - API methodsPart17
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';
import type { AssignSlotOccupantDto, CompleteYardMovementOrderDto, CreateElectronicTollTagDto, CreateHighwayTollBoothDto, CreateTollRouteConfigDto, CreateYardBaySlotDto, CreateYardBayTerminalDto, CreateYardGateAccessDto, CreateYardManeuverRateDto, CreateYardMovementOrderDto, ElectronicTollTagDto, HighwayTollBoothDto, StartYardMovementOrderDto, TollAndTagDashboardSummaryDto, TollRouteConfigDto, UpdateElectronicTollTagDto, UpdateHighwayTollBoothDto, UpdateYardBaySlotDto, UpdateYardBayTerminalDto, YardBaySlotDto, YardBayTerminalDto, YardGateAccessDto, YardManeuverRateDto, YardMovementOrderDto } from '../../types/modular-engine';

export const methodsPart17 = {
getYardBayTerminalById: async (id: number, companyId?: number): Promise<YardBayTerminalDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardBayTerminalDto>(`/yard-operations/terminals/${id}${q}`);
  },

createYardBayTerminal: async (payload: CreateYardBayTerminalDto, companyId?: number): Promise<YardBayTerminalDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardBayTerminalDto>(`/yard-operations/terminals${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateYardBayTerminal: async (id: number, payload: UpdateYardBayTerminalDto, companyId?: number): Promise<YardBayTerminalDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardBayTerminalDto>(`/yard-operations/terminals/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getYardBaySlots: async (params: { yardLocationId: number; companyId?: number; slotType?: string; occupancyStatus?: string }): Promise<YardBaySlotDto[]> => {
    const q = new URLSearchParams();
    q.set('yardLocationId', String(params.yardLocationId));
    if (params.companyId) q.set('companyId', String(params.companyId));
    if (params.slotType) q.set('slotType', params.slotType);
    if (params.occupancyStatus) q.set('occupancyStatus', params.occupancyStatus);
    return request<YardBaySlotDto[]>(`/yard-operations/slots?${q.toString()}`);
  },

getYardBaySlotById: async (id: number, companyId?: number): Promise<YardBaySlotDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardBaySlotDto>(`/yard-operations/slots/${id}${q}`);
  },

createYardBaySlot: async (payload: CreateYardBaySlotDto, companyId?: number): Promise<YardBaySlotDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardBaySlotDto>(`/yard-operations/slots${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateYardBaySlot: async (id: number, payload: UpdateYardBaySlotDto, companyId?: number): Promise<YardBaySlotDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardBaySlotDto>(`/yard-operations/slots/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

assignSlotOccupant: async (id: number, payload: AssignSlotOccupantDto, companyId?: number): Promise<YardBaySlotDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardBaySlotDto>(`/yard-operations/slots/${id}/assign${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

releaseYardBaySlot: async (id: number, companyId?: number): Promise<YardBaySlotDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardBaySlotDto>(`/yard-operations/slots/${id}/release${q}`, {
      method: 'POST',
    });
  },

getYardGateAccesses: async (params?: { yardLocationId?: number; companyId?: number; accessType?: string }): Promise<YardGateAccessDto[]> => {
    const q = new URLSearchParams();
    if (params?.yardLocationId) q.set('yardLocationId', String(params.yardLocationId));
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.accessType) q.set('accessType', params.accessType);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardGateAccessDto[]>(`/yard-operations/gate-accesses${query}`);
  },

getYardGateAccessById: async (id: number, companyId?: number): Promise<YardGateAccessDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardGateAccessDto>(`/yard-operations/gate-accesses/${id}${q}`);
  },

createYardGateAccess: async (payload: CreateYardGateAccessDto, companyId?: number): Promise<YardGateAccessDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardGateAccessDto>(`/yard-operations/gate-accesses${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getYardMovementOrders: async (params?: { yardLocationId?: number; companyId?: number; status?: string }): Promise<YardMovementOrderDto[]> => {
    const q = new URLSearchParams();
    if (params?.yardLocationId) q.set('yardLocationId', String(params.yardLocationId));
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardMovementOrderDto[]>(`/yard-operations/movements${query}`);
  },

getYardMovementOrderById: async (id: number, companyId?: number): Promise<YardMovementOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardMovementOrderDto>(`/yard-operations/movements/${id}${q}`);
  },

createYardMovementOrder: async (payload: CreateYardMovementOrderDto, companyId?: number): Promise<YardMovementOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardMovementOrderDto>(`/yard-operations/movements${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

startYardMovementOrder: async (id: number, payload: StartYardMovementOrderDto, companyId?: number): Promise<YardMovementOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardMovementOrderDto>(`/yard-operations/movements/${id}/start${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

completeYardMovementOrder: async (id: number, payload: CompleteYardMovementOrderDto, companyId?: number): Promise<YardMovementOrderDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardMovementOrderDto>(`/yard-operations/movements/${id}/complete${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

cancelYardMovementOrder: async (id: number, reason?: string, companyId?: number): Promise<YardMovementOrderDto> => {
    const q = new URLSearchParams();
    if (companyId) q.set('companyId', String(companyId));
    if (reason) q.set('reason', reason);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardMovementOrderDto>(`/yard-operations/movements/${id}/cancel${query}`, {
      method: 'POST',
    });
  },

getYardManeuverRates: async (params?: { companyId?: number; status?: string }): Promise<YardManeuverRateDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<YardManeuverRateDto[]>(`/yard-operations/rates${query}`);
  },

createYardManeuverRate: async (payload: CreateYardManeuverRateDto, companyId?: number): Promise<YardManeuverRateDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<YardManeuverRateDto>(`/yard-operations/rates${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

getTollDashboardSummary: async (companyId?: number): Promise<TollAndTagDashboardSummaryDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollAndTagDashboardSummaryDto>(`/tolls-and-tags/dashboard-summary${q}`);
  },

getHighwayTollBooths: async (params?: { companyId?: number; status?: string }): Promise<HighwayTollBoothDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<HighwayTollBoothDto[]>(`/tolls-and-tags/booths${query}`);
  },

getHighwayTollBoothById: async (id: number, companyId?: number): Promise<HighwayTollBoothDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<HighwayTollBoothDto>(`/tolls-and-tags/booths/${id}${q}`);
  },

createHighwayTollBooth: async (payload: CreateHighwayTollBoothDto, companyId?: number): Promise<HighwayTollBoothDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<HighwayTollBoothDto>(`/tolls-and-tags/booths${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateHighwayTollBooth: async (id: number, payload: UpdateHighwayTollBoothDto, companyId?: number): Promise<HighwayTollBoothDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<HighwayTollBoothDto>(`/tolls-and-tags/booths/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getElectronicTollTags: async (params?: { companyId?: number; status?: string }): Promise<ElectronicTollTagDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<ElectronicTollTagDto[]>(`/tolls-and-tags/tags${query}`);
  },

getElectronicTollTagById: async (id: number, companyId?: number): Promise<ElectronicTollTagDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ElectronicTollTagDto>(`/tolls-and-tags/tags/${id}${q}`);
  },

createElectronicTollTag: async (payload: CreateElectronicTollTagDto, companyId?: number): Promise<ElectronicTollTagDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ElectronicTollTagDto>(`/tolls-and-tags/tags${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },

updateElectronicTollTag: async (id: number, payload: UpdateElectronicTollTagDto, companyId?: number): Promise<ElectronicTollTagDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<ElectronicTollTagDto>(`/tolls-and-tags/tags/${id}${q}`, {
      method: 'PUT',
      body: JSON.stringify(payload),
    });
  },

getTollRouteConfigs: async (params?: { companyId?: number; status?: string }): Promise<TollRouteConfigDto[]> => {
    const q = new URLSearchParams();
    if (params?.companyId) q.set('companyId', String(params.companyId));
    if (params?.status) q.set('status', params.status);
    const query = q.toString() ? `?${q.toString()}` : '';
    return request<TollRouteConfigDto[]>(`/tolls-and-tags/routes${query}`);
  },

getTollRouteConfigById: async (id: number, companyId?: number): Promise<TollRouteConfigDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollRouteConfigDto>(`/tolls-and-tags/routes/${id}${q}`);
  },

createTollRouteConfig: async (payload: CreateTollRouteConfigDto, companyId?: number): Promise<TollRouteConfigDto> => {
    const q = companyId ? `?companyId=${companyId}` : '';
    return request<TollRouteConfigDto>(`/tolls-and-tags/routes${q}`, {
      method: 'POST',
      body: JSON.stringify(payload),
    });
  },
};
