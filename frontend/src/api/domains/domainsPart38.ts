// Vortex ERP - API domainsPart38
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart38 = {
workforce: {
    getKpis: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WorkforceDashboardKpis>(
        `/workforce/kpis${q}`
      );
    },
    getEmployees: async (params?: {
      companyId?: number;
      workerType?: string;
      status?: string;
      searchTerm?: string;
    }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.workerType) q.set('workerType', params.workerType);
      if (params?.status) q.set('status', params.status);
      if (params?.searchTerm) q.set('searchTerm', params.searchTerm);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').EmployeeMasterDto[]>(
        `/workforce/employees${query}`
      );
    },
    getEmployeeById: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EmployeeMasterDto>(
        `/workforce/employees/${id}${q}`
      );
    },
    createEmployee: async (
      payload: import('../../types/modular-engine').CreateEmployeeMasterPayload
    ) => {
      return request<import('../../types/modular-engine').EmployeeMasterDto>(
        '/workforce/employees',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    terminateEmployee: async (
      id: number,
      payload: import('../../types/modular-engine').TerminateEmployeePayload
    ) => {
      return request<{ success: boolean }>(
        `/workforce/employees/${id}/terminate`,
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    updateAddress: async (
      payload: import('../../types/modular-engine').UpdateEmployeeAddressPayload
    ) => {
      return request<import('../../types/modular-engine').EmployeeAddressDto>(
        '/workforce/address',
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    updateEmploymentRecord: async (
      payload: import('../../types/modular-engine').UpdateEmployeeEmploymentRecordPayload
    ) => {
      return request<import('../../types/modular-engine').EmployeeEmploymentRecordDto>(
        '/workforce/employment-record',
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    updateSocialSecurity: async (
      payload: import('../../types/modular-engine').UpdateEmployeeSocialSecurityPayload
    ) => {
      return request<import('../../types/modular-engine').EmployeeSocialSecurityDto>(
        '/workforce/social-security',
        {
          method: 'PUT',
          body: JSON.stringify(payload),
        }
      );
    },
    registerDriverLicense: async (
      payload: import('../../types/modular-engine').RegisterDriverLicensePayload
    ) => {
      return request<import('../../types/modular-engine').EmployeeDriverLicenseDto>(
        '/workforce/driver-licenses',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    registerBankAccount: async (
      payload: import('../../types/modular-engine').RegisterEmployeeBankAccountPayload
    ) => {
      return request<import('../../types/modular-engine').EmployeeBankAccountDto>(
        '/workforce/bank-accounts',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    getKardex: async (employeeId: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EmployeeKardexMovementDto[]>(
        `/workforce/kardex/${employeeId}${q}`
      );
    },
    getImssConfronta: async (companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ImssConfrontaReportItemDto[]>(
        `/workforce/confronta-imss${q}`
      );
    },
    getRequisitions: async (params?: { companyId?: number; status?: string }) => {
      const q = new URLSearchParams();
      if (params?.companyId) q.set('companyId', String(params.companyId));
      if (params?.status) q.set('status', params.status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').StaffRequisitionDto[]>(
        `/workforce/requisitions${query}`
      );
    },
    getRequisitionById: async (id: number, companyId?: number) => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').StaffRequisitionDto>(
        `/workforce/requisitions/${id}${q}`
      );
    },
    createRequisition: async (
      payload: import('../../types/modular-engine').CreateStaffRequisitionPayload
    ) => {
      return request<import('../../types/modular-engine').StaffRequisitionDto>(
        '/workforce/requisitions',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    approveRequisition: async (
      payload: import('../../types/modular-engine').ApproveStaffRequisitionPayload
    ) => {
      return request<import('../../types/modular-engine').StaffRequisitionDto>(
        '/workforce/requisitions/approve',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    registerCandidate: async (
      payload: import('../../types/modular-engine').RegisterCandidatePayload
    ) => {
      return request<import('../../types/modular-engine').StaffRequisitionCandidateDto>(
        '/workforce/requisitions/candidates',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
    hireCandidate: async (
      payload: import('../../types/modular-engine').HireCandidatePayload
    ) => {
      return request<import('../../types/modular-engine').EmployeeMasterDto>(
        '/workforce/requisitions/hire',
        {
          method: 'POST',
          body: JSON.stringify(payload),
        }
      );
    },
  },
};
