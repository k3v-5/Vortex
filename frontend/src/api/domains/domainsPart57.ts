// Vortex ERP - API domainsPart57
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart57 = {
terminalYard: {
    getKpis: async (facilityId?: number) => {
      const q = facilityId ? `?facilityId=${facilityId}` : '';
      return request<import('../../types/modular-engine').TerminalYardSummaryKpisDto>(`/yard-management/kpis${q}`);
    },
    getFacilities: async () => {
      return request<import('../../types/modular-engine').TerminalYardFacilityDto[]>('/yard-management/facilities');
    },
    createFacility: async (payload: import('../../types/modular-engine').CreateTerminalYardFacilityRequest) => {
      return request<import('../../types/modular-engine').TerminalYardFacilityDto>('/yard-management/facilities', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSpots: async (facilityId: number) => {
      return request<import('../../types/modular-engine').TerminalYardParkingSpotDto[]>(`/yard-management/facilities/${facilityId}/spots`);
    },
    createSpot: async (payload: import('../../types/modular-engine').CreateTerminalYardParkingSpotRequest) => {
      return request<import('../../types/modular-engine').TerminalYardParkingSpotDto>('/yard-management/parking-spots', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateSpotStatus: async (payload: import('../../types/modular-engine').UpdateTerminalParkingSpotStatusRequest) => {
      return request<import('../../types/modular-engine').TerminalYardParkingSpotDto>('/yard-management/parking-spots/status', {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getGateEvents: async (facilityId?: number, eventType?: string) => {
      const params = new URLSearchParams();
      if (facilityId) params.append('facilityId', facilityId.toString());
      if (eventType) params.append('eventType', eventType);
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').TerminalYardGateEventDto[]>(`/yard-management/gate-events${query}`);
    },
    registerGateAccess: async (payload: import('../../types/modular-engine').RegisterTerminalGateAccessRequest) => {
      return request<import('../../types/modular-engine').TerminalYardGateEventDto>('/yard-management/gate-events', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSpottingMovements: async (facilityId?: number, status?: string) => {
      const params = new URLSearchParams();
      if (facilityId) params.append('facilityId', facilityId.toString());
      if (status) params.append('status', status);
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').TerminalYardSpottingMovementDto[]>(`/yard-management/spotting-movements${query}`);
    },
    createSpottingMovement: async (payload: import('../../types/modular-engine').CreateTerminalSpottingMovementRequest) => {
      return request<import('../../types/modular-engine').TerminalYardSpottingMovementDto>('/yard-management/spotting-movements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    startSpottingMovement: async (movementId: number, startOdometer?: number) => {
      const q = startOdometer ? `?startOdometer=${startOdometer}` : '';
      return request<import('../../types/modular-engine').TerminalYardSpottingMovementDto>(`/yard-management/spotting-movements/${movementId}/start${q}`, {
        method: 'PUT',
      });
    },
    completeSpottingMovement: async (payload: import('../../types/modular-engine').CompleteTerminalSpottingMovementRequest) => {
      return request<import('../../types/modular-engine').TerminalYardSpottingMovementDto>(`/yard-management/spotting-movements/${payload.movementId}/complete`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getExpenses: async (movementId: number) => {
      return request<import('../../types/modular-engine').TerminalYardOperationExpenseDto[]>(`/yard-management/spotting-movements/${movementId}/expenses`);
    },
    registerExpense: async (payload: import('../../types/modular-engine').RegisterTerminalOperationExpenseRequest) => {
      return request<import('../../types/modular-engine').TerminalYardOperationExpenseDto>('/yard-management/operation-expenses', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getLookups: async (category: string) => {
      return request<{ key: string; label: string }[]>(`/yard-management/lookups/${category}`);
    },
  },

commercialPortal: {
    getKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CommercialPortalSummaryKpisDto>(`/commercial-portal/kpis${q}`);
    },
    getAccounts: async (accountType?: string, search?: string, companyId?: number) => {
      const params = new URLSearchParams();
      if (accountType) params.append('accountType', accountType);
      if (search) params.append('search', search);
      if (companyId) params.append('companyId', companyId.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').CommercialAccountDto[]>(`/commercial-portal/accounts${query}`);
    },
    getAccountById: async (id: number) => {
      return request<import('../../types/modular-engine').CommercialAccountDto>(`/commercial-portal/accounts/${id}`);
    },
    createAccount: async (payload: import('../../types/modular-engine').CreateCommercialAccountRequest) => {
      return request<import('../../types/modular-engine').CommercialAccountDto>('/commercial-portal/accounts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateAccountCredit: async (payload: import('../../types/modular-engine').UpdateCommercialAccountCreditRequest) => {
      return request<import('../../types/modular-engine').CommercialAccountDto>('/commercial-portal/accounts/credit', {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getPortalUsers: async (accountId?: number, companyId?: number) => {
      const params = new URLSearchParams();
      if (accountId) params.append('accountId', accountId.toString());
      if (companyId) params.append('companyId', companyId.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').PortalUserAccessDto[]>(`/commercial-portal/users${query}`);
    },
    registerPortalUser: async (payload: import('../../types/modular-engine').RegisterPortalUserAccessRequest) => {
      return request<import('../../types/modular-engine').PortalUserAccessDto>('/commercial-portal/users', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getEvidences: async (accountId?: number, shippingOrderFolio?: string, companyId?: number) => {
      const params = new URLSearchParams();
      if (accountId) params.append('accountId', accountId.toString());
      if (shippingOrderFolio) params.append('shippingOrderFolio', shippingOrderFolio);
      if (companyId) params.append('companyId', companyId.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').DeliveryEvidenceDto[]>(`/commercial-portal/evidences${query}`);
    },
    uploadEvidence: async (payload: import('../../types/modular-engine').UploadDeliveryEvidenceRequest) => {
      return request<import('../../types/modular-engine').DeliveryEvidenceDto>('/commercial-portal/evidences', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getIncidents: async (accountId?: number, status?: string, companyId?: number) => {
      const params = new URLSearchParams();
      if (accountId) params.append('accountId', accountId.toString());
      if (status) params.append('status', status);
      if (companyId) params.append('companyId', companyId.toString());
      const query = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').CommercialIncidentDto[]>(`/commercial-portal/incidents${query}`);
    },
    reportIncident: async (payload: import('../../types/modular-engine').ReportCommercialIncidentRequest) => {
      return request<import('../../types/modular-engine').CommercialIncidentDto>('/commercial-portal/incidents', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    resolveIncident: async (payload: import('../../types/modular-engine').ResolveCommercialIncidentRequest) => {
      return request<import('../../types/modular-engine').CommercialIncidentDto>('/commercial-portal/incidents/resolve', {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getBillingRequirement: async (accountId: number) => {
      return request<import('../../types/modular-engine').ClientBillingRequirementDto>(`/commercial-portal/accounts/${accountId}/billing-requirements`);
    },
    setBillingRequirement: async (payload: import('../../types/modular-engine').SetClientBillingRequirementRequest) => {
      return request<import('../../types/modular-engine').ClientBillingRequirementDto>('/commercial-portal/accounts/billing-requirements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getStatements: async (accountId: number) => {
      return request<import('../../types/modular-engine').CommercialStatementItemDto[]>(`/commercial-portal/accounts/${accountId}/statements`);
    },
    getLookups: async (category: string) => {
      return request<{ lookupCode: string; displayName: string }[]>(`/commercial-portal/lookups/${category}`);
    },
  },
};
