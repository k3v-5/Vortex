// Vortex ERP - API domainsPart52
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart52 = {
fleetTeams: {
    getSummary: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetTeamSummaryDto>(`/fleet-teams/summary${q}`);
    },
    getTeams: async (companyId?: number, status?: string) => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      if (status && status !== 'ALL') q.set('status', status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').FleetTeamCrewDto[]>(`/fleet-teams/teams${query}`);
    },
    getTeamById: async (id: number) => {
      return request<import('../../types/modular-engine').FleetTeamCrewDto>(`/fleet-teams/teams/${id}`);
    },
    saveTeam: async (payload: import('../../types/modular-engine').CreateOrUpdateFleetTeamCrewRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetTeamCrewDto>(`/fleet-teams/teams${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    deactivateTeam: async (id: number, reason?: string) => {
      const q = reason ? `?reason=${encodeURIComponent(reason)}` : '';
      return request<{ success: boolean }>(`/fleet-teams/teams/${id}/deactivate${q}`, {
        method: 'POST',
      });
    },
    getStatuses: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetUnitOperationalStatusDto[]>(`/fleet-teams/statuses${q}`);
    },
    saveStatus: async (payload: import('../../types/modular-engine').CreateOrUpdateUnitStatusRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetUnitOperationalStatusDto>(`/fleet-teams/statuses${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTransitions: async (unitId?: number, companyId?: number) => {
      const q = new URLSearchParams();
      if (unitId) q.set('unitId', unitId.toString());
      if (companyId) q.set('companyId', companyId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').FleetUnitStatusTransitionDto[]>(`/fleet-teams/statuses/transitions${query}`);
    },
    recordTransition: async (payload: import('../../types/modular-engine').RecordUnitStatusTransitionRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetUnitStatusTransitionDto>(`/fleet-teams/statuses/transitions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getGroups: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetUnitGroupDto[]>(`/fleet-teams/groups${q}`);
    },
    saveGroup: async (payload: import('../../types/modular-engine').CreateOrUpdateUnitGroupRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetUnitGroupDto>(`/fleet-teams/groups${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCategories: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetUnitCategoryDto[]>(`/fleet-teams/categories${q}`);
    },
    saveCategory: async (payload: import('../../types/modular-engine').CreateOrUpdateUnitCategoryRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetUnitCategoryDto>(`/fleet-teams/categories${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getForeignUnits: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetForeignUnitTransferDto[]>(`/fleet-teams/foreign-units${q}`);
    },
    saveForeignUnit: async (payload: import('../../types/modular-engine').CreateOrUpdateForeignUnitRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetForeignUnitTransferDto>(`/fleet-teams/foreign-units${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getShifts: async (teamId?: number, companyId?: number) => {
      const q = new URLSearchParams();
      if (teamId) q.set('teamId', teamId.toString());
      if (companyId) q.set('companyId', companyId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').FleetTeamShiftLogDto[]>(`/fleet-teams/shifts${query}`);
    },
    registerShift: async (payload: import('../../types/modular-engine').RegisterShiftLogRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetTeamShiftLogDto>(`/fleet-teams/shifts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    reassignUnitOrOperator: async (payload: import('../../types/modular-engine').ModifyAssignedUnitOrOperatorRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ success: boolean }>(`/fleet-teams/reassign${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
