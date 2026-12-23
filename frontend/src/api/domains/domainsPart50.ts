// Vortex ERP - API domainsPart50
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart50 = {
intermodal: {
    getContainers: async (status?: string) => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<import('../../types/modular-engine').IntermodalContainerDto[]>(`/intermodal/containers${q}`);
    },
    getContainerById: async (id: number) => {
      return request<import('../../types/modular-engine').IntermodalContainerDto>(`/intermodal/containers/${id}`);
    },
    createContainer: async (payload: import('../../types/modular-engine').CreateOrUpdateContainerPayload) => {
      return request<import('../../types/modular-engine').IntermodalContainerDto>('/intermodal/containers', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    updateContainer: async (id: number, payload: import('../../types/modular-engine').CreateOrUpdateContainerPayload) => {
      return request<import('../../types/modular-engine').IntermodalContainerDto>(`/intermodal/containers/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    getForeignUnits: async (status?: string) => {
      const q = status ? `?status=${encodeURIComponent(status)}` : '';
      return request<import('../../types/modular-engine').ForeignUnitInterchangeDto[]>(`/intermodal/foreign-units${q}`);
    },
    getForeignUnitById: async (id: number) => {
      return request<import('../../types/modular-engine').ForeignUnitInterchangeDto>(`/intermodal/foreign-units/${id}`);
    },
    createForeignUnit: async (payload: import('../../types/modular-engine').CreateOrUpdateForeignUnitPayload) => {
      return request<import('../../types/modular-engine').ForeignUnitInterchangeDto>('/intermodal/foreign-units', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    updateForeignUnit: async (id: number, payload: import('../../types/modular-engine').CreateOrUpdateForeignUnitPayload) => {
      return request<import('../../types/modular-engine').ForeignUnitInterchangeDto>(`/intermodal/foreign-units/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    getMovements: async (movementType?: string) => {
      const q = movementType ? `?movementType=${encodeURIComponent(movementType)}` : '';
      return request<import('../../types/modular-engine').ForeignBoxMovementDto[]>(`/intermodal/movements${q}`);
    },
    registerMovement: async (payload: import('../../types/modular-engine').RegisterForeignBoxMovementPayload) => {
      return request<import('../../types/modular-engine').ForeignBoxMovementDto>('/intermodal/movements', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getTeamCrews: async (isActive?: boolean) => {
      const q = isActive !== undefined ? `?isActive=${isActive}` : '';
      return request<import('../../types/modular-engine').TeamDriverCrewDto[]>(`/intermodal/team-crews${q}`);
    },
    getTeamCrewById: async (id: number) => {
      return request<import('../../types/modular-engine').TeamDriverCrewDto>(`/intermodal/team-crews/${id}`);
    },
    createTeamCrew: async (payload: import('../../types/modular-engine').CreateOrUpdateTeamCrewPayload) => {
      return request<import('../../types/modular-engine').TeamDriverCrewDto>('/intermodal/team-crews', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    updateTeamCrew: async (id: number, payload: import('../../types/modular-engine').CreateOrUpdateTeamCrewPayload) => {
      return request<import('../../types/modular-engine').TeamDriverCrewDto>(`/intermodal/team-crews/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    getDollyLinks: async (isActive?: boolean) => {
      const q = isActive !== undefined ? `?isActive=${isActive}` : '';
      return request<import('../../types/modular-engine').DollyTrailerLinkDto[]>(`/intermodal/dolly-links${q}`);
    },
    createDollyLink: async (payload: import('../../types/modular-engine').CreateOrUpdateDollyLinkPayload) => {
      return request<import('../../types/modular-engine').DollyTrailerLinkDto>('/intermodal/dolly-links', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getSummary: async () => {
      return request<import('../../types/modular-engine').IntermodalDashboardSummaryDto>('/intermodal/summary');
    },
  },

fleetTires: {
    getTires: async (status?: string, search?: string) => {
      const q = new URLSearchParams();
      if (status && status !== 'ALL') q.set('status', status);
      if (search) q.set('search', search);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').FleetTireMasterDto[]>(`/fleet-tires/tires${query}`);
    },
    getTireById: async (id: number) => {
      return request<import('../../types/modular-engine').FleetTireMasterDto>(`/fleet-tires/tires/${id}`);
    },
    createTire: async (payload: import('../../types/modular-engine').CreateOrUpdateTirePayload) => {
      return request<import('../../types/modular-engine').FleetTireMasterDto>('/fleet-tires/tires', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    updateTire: async (id: number, payload: import('../../types/modular-engine').CreateOrUpdateTirePayload) => {
      return request<import('../../types/modular-engine').FleetTireMasterDto>(`/fleet-tires/tires/${id}`, {
        method: 'PUT',
        body: JSON.stringify(payload)
      });
    },
    getAssignments: async (tireId?: number, unitId?: number, activeOnly?: boolean) => {
      const q = new URLSearchParams();
      if (tireId) q.set('tireId', tireId.toString());
      if (unitId) q.set('unitId', unitId.toString());
      if (activeOnly !== undefined) q.set('activeOnly', String(activeOnly));
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').FleetTireAssignmentDto[]>(`/fleet-tires/assignments${query}`);
    },
    mountTire: async (payload: import('../../types/modular-engine').AssignTirePayload) => {
      return request<import('../../types/modular-engine').FleetTireAssignmentDto>('/fleet-tires/assignments/mount', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    dismountTire: async (payload: import('../../types/modular-engine').DismountTirePayload) => {
      return request<import('../../types/modular-engine').FleetTireAssignmentDto>('/fleet-tires/assignments/dismount', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getInspections: async (tireId?: number, unitId?: number, semaphoreStatus?: string) => {
      const q = new URLSearchParams();
      if (tireId) q.set('tireId', tireId.toString());
      if (unitId) q.set('unitId', unitId.toString());
      if (semaphoreStatus && semaphoreStatus !== 'ALL') q.set('semaphoreStatus', semaphoreStatus);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').FleetTireInspectionLogDto[]>(`/fleet-tires/inspections${query}`);
    },
    registerInspection: async (payload: import('../../types/modular-engine').RegisterInspectionPayload) => {
      return request<import('../../types/modular-engine').FleetTireInspectionLogDto>('/fleet-tires/inspections', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getRetreads: async (status?: string) => {
      const q = status && status !== 'ALL' ? `?status=${status}` : '';
      return request<import('../../types/modular-engine').FleetTireRetreadOrderDto[]>(`/fleet-tires/retreads${q}`);
    },
    createRetreadOrder: async (payload: import('../../types/modular-engine').CreateRetreadOrderPayload) => {
      return request<import('../../types/modular-engine').FleetTireRetreadOrderDto>('/fleet-tires/retreads', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    receiveRetreadOrder: async (id: number, payload: import('../../types/modular-engine').ReceiveRetreadRequest) => {
      return request<import('../../types/modular-engine').FleetTireRetreadOrderDto>(`/fleet-tires/retreads/${id}/receive`, {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getScraps: async () => {
      return request<import('../../types/modular-engine').FleetTireScrapRecordDto[]>('/fleet-tires/scraps');
    },
    registerScrap: async (payload: import('../../types/modular-engine').RegisterScrapPayload) => {
      return request<import('../../types/modular-engine').FleetTireScrapRecordDto>('/fleet-tires/scraps', {
        method: 'POST',
        body: JSON.stringify(payload)
      });
    },
    getSummary: async () => {
      return request<import('../../types/modular-engine').FleetTireSummaryDto>('/fleet-tires/summary');
    },
  },
};
