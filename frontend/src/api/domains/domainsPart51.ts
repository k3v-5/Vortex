// Vortex ERP - API domainsPart51
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart51 = {
pricingAgreements: {
    getSummary: async () => {
      return request<import('../../types/modular-engine').CommercialPricingSummaryDto>('/pricing-agreements/summary');
    },
    getParameters: async (search?: string) => {
      const q = search ? `?search=${encodeURIComponent(search)}` : '';
      return request<import('../../types/modular-engine').CommercialPricingParameterDto[]>(`/pricing-agreements/parameters${q}`);
    },
    getParameterById: async (id: number) => {
      return request<import('../../types/modular-engine').CommercialPricingParameterDto>(`/pricing-agreements/parameters/${id}`);
    },
    saveParameter: async (payload: import('../../types/modular-engine').CreateOrUpdateCommercialPricingParameterPayload) => {
      return request<import('../../types/modular-engine').CommercialPricingParameterDto>('/pricing-agreements/parameters', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRateMatrices: async (travelType?: string, cargoType?: string) => {
      const q = new URLSearchParams();
      if (travelType && travelType !== 'ALL') q.set('travelType', travelType);
      if (cargoType && cargoType !== 'ALL') q.set('cargoType', cargoType);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CommercialPricingRateMatrixDto[]>(`/pricing-agreements/rate-matrices${query}`);
    },
    saveRateMatrix: async (payload: import('../../types/modular-engine').CreateOrUpdateCommercialPricingRateMatrixPayload) => {
      return request<import('../../types/modular-engine').CommercialPricingRateMatrixDto>('/pricing-agreements/rate-matrices', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAgreements: async (status?: string, search?: string) => {
      const q = new URLSearchParams();
      if (status && status !== 'ALL') q.set('status', status);
      if (search) q.set('search', search);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CommercialCustomerAgreementDto[]>(`/pricing-agreements/agreements${query}`);
    },
    getAgreementById: async (id: number) => {
      return request<import('../../types/modular-engine').CommercialCustomerAgreementDto>(`/pricing-agreements/agreements/${id}`);
    },
    saveAgreement: async (payload: import('../../types/modular-engine').CreateOrUpdateCommercialCustomerAgreementPayload) => {
      return request<import('../../types/modular-engine').CommercialCustomerAgreementDto>('/pricing-agreements/agreements', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    addVehicleRate: async (payload: import('../../types/modular-engine').AddVehicleCategoryRatePayload) => {
      return request<import('../../types/modular-engine').CommercialAgreementVehicleCategoryRateDto>('/pricing-agreements/agreements/vehicle-rates', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getIncidents: async (status?: string, search?: string) => {
      const q = new URLSearchParams();
      if (status && status !== 'ALL') q.set('status', status);
      if (search) q.set('search', search);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CommercialCustomerIncidentDto[]>(`/pricing-agreements/incidents${query}`);
    },
    registerIncident: async (payload: import('../../types/modular-engine').RegisterCommercialCustomerIncidentPayload) => {
      return request<import('../../types/modular-engine').CommercialCustomerIncidentDto>('/pricing-agreements/incidents', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    resolveIncident: async (payload: import('../../types/modular-engine').ResolveCommercialCustomerIncidentPayload) => {
      return request<import('../../types/modular-engine').CommercialCustomerIncidentDto>('/pricing-agreements/incidents/resolve', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAuthorizations: async () => {
      return request<import('../../types/modular-engine').CommercialPricingAuthorizationDto[]>('/pricing-agreements/authorizations');
    },
    configureAuthorization: async (payload: import('../../types/modular-engine').ConfigureCommercialPricingAuthorizationPayload) => {
      return request<import('../../types/modular-engine').CommercialPricingAuthorizationDto>('/pricing-agreements/authorizations', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    calculateQuote: async (payload: import('../../types/modular-engine').QuoteCalculationRequestPayload) => {
      return request<import('../../types/modular-engine').QuoteCalculationResultDto>('/pricing-agreements/calculate-quote', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

telecom: {
    getSummary: async () => {
      return request<import('../../types/modular-engine').TelecomSummaryDto>('/telecom/summary');
    },
    getAccounts: async () => {
      return request<import('../../types/modular-engine').TelecomAccountDto[]>('/telecom/accounts');
    },
    saveAccount: async (payload: import('../../types/modular-engine').CreateOrUpdateTelecomAccountPayload) => {
      return request<import('../../types/modular-engine').TelecomAccountDto>('/telecom/accounts', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getPlans: async (accountId?: number) => {
      const q = accountId ? `?accountId=${accountId}` : '';
      return request<import('../../types/modular-engine').TelecomDataPlanDto[]>(`/telecom/plans${q}`);
    },
    savePlan: async (payload: import('../../types/modular-engine').CreateOrUpdateTelecomDataPlanPayload) => {
      return request<import('../../types/modular-engine').TelecomDataPlanDto>('/telecom/plans', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDevices: async (status?: string, search?: string) => {
      const q = new URLSearchParams();
      if (status && status !== 'ALL') q.set('status', status);
      if (search) q.set('search', search);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').TelecomMobileDeviceDto[]>(`/telecom/devices${query}`);
    },
    getDeviceById: async (id: number) => {
      return request<import('../../types/modular-engine').TelecomMobileDeviceDto>(`/telecom/devices/${id}`);
    },
    saveDevice: async (payload: import('../../types/modular-engine').CreateOrUpdateTelecomMobileDevicePayload) => {
      return request<import('../../types/modular-engine').TelecomMobileDeviceDto>('/telecom/devices', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSims: async (status?: string, search?: string) => {
      const q = new URLSearchParams();
      if (status && status !== 'ALL') q.set('status', status);
      if (search) q.set('search', search);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').TelecomSimCardDto[]>(`/telecom/sims${query}`);
    },
    saveSim: async (payload: import('../../types/modular-engine').CreateOrUpdateTelecomSimCardPayload) => {
      return request<import('../../types/modular-engine').TelecomSimCardDto>('/telecom/sims', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAccessories: async () => {
      return request<import('../../types/modular-engine').TelecomAccessoryDto[]>('/telecom/accessories');
    },
    saveAccessory: async (payload: import('../../types/modular-engine').CreateOrUpdateTelecomAccessoryPayload) => {
      return request<import('../../types/modular-engine').TelecomAccessoryDto>('/telecom/accessories', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAssignments: async (status?: string, search?: string) => {
      const q = new URLSearchParams();
      if (status && status !== 'ALL') q.set('status', status);
      if (search) q.set('search', search);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').TelecomAssignmentDto[]>(`/telecom/assignments${query}`);
    },
    assignTerminal: async (payload: import('../../types/modular-engine').AssignTelecomTerminalPayload) => {
      return request<import('../../types/modular-engine').TelecomAssignmentDto>('/telecom/assignments/assign', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    returnTerminal: async (payload: import('../../types/modular-engine').ReturnTelecomTerminalPayload) => {
      return request<import('../../types/modular-engine').TelecomAssignmentDto>('/telecom/assignments/return', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getBusinessLines: async () => {
      return request<import('../../types/modular-engine').TelecomBusinessLineDto[]>('/telecom/business-lines');
    },
    saveBusinessLine: async (payload: import('../../types/modular-engine').CreateOrUpdateTelecomBusinessLinePayload) => {
      return request<import('../../types/modular-engine').TelecomBusinessLineDto>('/telecom/business-lines', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAppAccess: async () => {
      return request<import('../../types/modular-engine').TelecomMobileAppAccessDto[]>('/telecom/app-access');
    },
    configureAppAccess: async (payload: import('../../types/modular-engine').ConfigureTelecomMobileAppAccessPayload) => {
      return request<import('../../types/modular-engine').TelecomMobileAppAccessDto>('/telecom/app-access', {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    validateAppLogin: async (username: string, incomingImei: string) => {
      const q = `?username=${encodeURIComponent(username)}&incomingImei=${encodeURIComponent(incomingImei)}`;
      return request<{ valid: boolean }>(`/telecom/app-access/validate-login${q}`, {
        method: 'POST',
      });
    },
  },
};
