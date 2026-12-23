// Vortex ERP - API domainsPart40
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart40 = {
commercialCrm: {
    getKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CommercialCrmDashboardKpis>(
        `/commercial-crm/dashboard-kpis${q}`
      );
    },
    getAccounts: async (params?: { companyId?: number; search?: string; status?: string; page?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.search) q.set('search', params.search);
      if (params?.status) q.set('status', params.status);
      if (params?.page) q.set('page', params.page.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').CrmCompanyAccountDto>>(
        `/commercial-crm/accounts${query}`
      );
    },
    getAccountById: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrmCompanyAccountDto>(
        `/commercial-crm/accounts/${id}${q}`
      );
    },
    createAccount: async (payload: import('../../types/modular-engine').CreateCrmCompanyAccountRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrmCompanyAccountDto>(
        `/commercial-crm/accounts${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    updateAccount: async (id: number, payload: import('../../types/modular-engine').UpdateCrmCompanyAccountRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrmCompanyAccountDto>(
        `/commercial-crm/accounts${q}`,
        {
          method: 'PUT',
          body: JSON.stringify({ ...payload, id }),
        }
      );
    },
    getAccountContacts: async (accountId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrmContactPersonDto[]>(
        `/commercial-crm/accounts/${accountId}/contacts${q}`
      );
    },
    registerContact: async (accountId: number, payload: import('../../types/modular-engine').RegisterCrmContactRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrmContactPersonDto>(
        `/commercial-crm/contacts${q}`,
        {
          method: 'POST',
          body: JSON.stringify({ ...payload, crmCompanyAccountId: payload.crmCompanyAccountId || accountId }),
        }
      );
    },
    getExecutives: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrmExecutiveAccountDto[]>(
        `/commercial-crm/executives${q}`
      );
    },
    registerExecutive: async (payload: import('../../types/modular-engine').RegisterCrmExecutiveRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrmExecutiveAccountDto>(
        `/commercial-crm/executives${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getQuotations: async (params?: { companyId?: number; search?: string; status?: string; page?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.search) q.set('search', params.search);
      if (params?.status) q.set('status', params.status);
      if (params?.page) q.set('page', params.page.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').CommercialFreightQuotationDto>>(
        `/commercial-crm/quotations${query}`
      );
    },
    getQuotationById: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CommercialFreightQuotationDto>(
        `/commercial-crm/quotations/${id}${q}`
      );
    },
    createQuotation: async (payload: import('../../types/modular-engine').CreateFreightQuotationRequest, companyId?: number, user: string = 'EjecutivoComercial') => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      q.set('user', user);
      return request<import('../../types/modular-engine').CommercialFreightQuotationDto>(
        `/commercial-crm/quotations?${q.toString()}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    authorizeQuotation: async (payload: import('../../types/modular-engine').AuthorizeQuotationRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CommercialFreightQuotationDto>(
        `/commercial-crm/quotations/authorize${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    simulatePricing: async (payload: import('../../types/modular-engine').SimulateFreightPricingRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SimulatedPricingResult>(
        `/commercial-crm/pricing/simulate${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getAgreements: async (params?: { companyId?: number; search?: string; status?: string; page?: number; pageSize?: number }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.search) q.set('search', params.search);
      if (params?.status) q.set('status', params.status);
      if (params?.page) q.set('page', params.page.toString());
      if (params?.pageSize) q.set('pageSize', params.pageSize.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').PagedResult<import('../../types/modular-engine').CommercialSalesAgreementDto>>(
        `/commercial-crm/sales-agreements${query}`
      );
    },
    getAgreementById: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CommercialSalesAgreementDto>(
        `/commercial-crm/sales-agreements/${id}${q}`
      );
    },
    createAgreement: async (payload: import('../../types/modular-engine').CreateSalesAgreementRequest, companyId?: number, user: string = 'DirectorComercial') => {
      const q = new URLSearchParams();
      if (companyId) q.set('companyId', companyId.toString());
      q.set('user', user);
      return request<import('../../types/modular-engine').CommercialSalesAgreementDto>(
        `/commercial-crm/sales-agreements?${q.toString()}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    authorizeAgreement: async (payload: import('../../types/modular-engine').AuthorizeSalesAgreementRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CommercialSalesAgreementDto>(
        `/commercial-crm/sales-agreements/authorize${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getActivities: async (params?: { companyId?: number; search?: string; status?: string; date?: string }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', params.companyId.toString());
      if (params?.search) q.set('search', params.search);
      if (params?.status) q.set('status', params.status);
      if (params?.date) q.set('date', params.date);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CrmActivityScheduleDto[]>(
        `/commercial-crm/activities${query}`
      );
    },
    scheduleActivity: async (payload: import('../../types/modular-engine').ScheduleCrmActivityRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrmActivityScheduleDto>(
        `/commercial-crm/activities${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    completeActivity: async (payload: import('../../types/modular-engine').CompleteCrmActivityRequest, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CrmActivityScheduleDto>(
        `/commercial-crm/activities/complete${q}`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
  },
};
