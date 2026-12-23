// Vortex ERP - API domainsPart67
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart67 = {
corporateSecurity: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').CorporateSecurityKpiDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateSecurityKpiDto>(`/corporate-security/kpis${q}`);
    },
    changePassword: async (payload: import('../../types/modular-engine').ChangePasswordRequest, companyId?: number): Promise<import('../../types/modular-engine').UserSecurityCredentialDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UserSecurityCredentialDto>(`/corporate-security/credentials/change-password${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    adminResetPassword: async (payload: import('../../types/modular-engine').AdminResetPasswordRequest, companyId?: number): Promise<import('../../types/modular-engine').UserSecurityCredentialDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UserSecurityCredentialDto>(`/corporate-security/credentials/admin-reset-password${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    generateToken: async (payload: import('../../types/modular-engine').GenerateSingleUseTokenRequest, companyId?: number): Promise<{ token: string }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ token: string }>(`/corporate-security/credentials/generate-token${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    validateToken: async (payload: import('../../types/modular-engine').ValidateSingleUseTokenRequest, companyId?: number): Promise<import('../../types/modular-engine').TokenValidationResultDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').TokenValidationResultDto>(`/corporate-security/credentials/validate-token${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    confirmEmail: async (payload: import('../../types/modular-engine').ConfirmEmailRequest, companyId?: number): Promise<{ confirmed: boolean }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ confirmed: boolean }>(`/corporate-security/credentials/confirm-email${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    unlockAccount: async (payload: import('../../types/modular-engine').UnlockAccountRequest, companyId?: number): Promise<{ unlocked: boolean }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ unlocked: boolean }>(`/corporate-security/credentials/unlock${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getUserProfile: async (userId: number, companyId?: number): Promise<import('../../types/modular-engine').UserProfilePreferenceDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UserProfilePreferenceDto>(`/corporate-security/profile/${userId}${q}`);
    },
    updateUserProfile: async (userId: number, payload: import('../../types/modular-engine').UpdateUserProfilePreferenceRequest, companyId?: number): Promise<import('../../types/modular-engine').UserProfilePreferenceDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').UserProfilePreferenceDto>(`/corporate-security/profile/${userId}${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    sendEmail: async (payload: import('../../types/modular-engine').SendEmailNotificationRequest, companyId?: number): Promise<import('../../types/modular-engine').SystemEmailNotificationMessageDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SystemEmailNotificationMessageDto>(`/corporate-security/emails/send${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getEmails: async (params?: import('../../types/modular-engine').EmailNotificationFilterRequest): Promise<import('../../types/modular-engine').SystemEmailNotificationMessageDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.append('companyId', params.companyId.toString());
      if (params?.searchText) q.append('searchText', params.searchText);
      if (params?.deliveryStatus) q.append('deliveryStatus', params.deliveryStatus);
      if (params?.startDateUtc) q.append('startDateUtc', params.startDateUtc);
      if (params?.endDateUtc) q.append('endDateUtc', params.endDateUtc);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').SystemEmailNotificationMessageDto[]>(`/corporate-security/emails${query}`);
    },
    registerFile: async (payload: import('../../types/modular-engine').RegisterFileRepositoryItemRequest, companyId?: number): Promise<import('../../types/modular-engine').CorporateFileRepositoryItemDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateFileRepositoryItemDto>(`/corporate-security/files/register${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getFiles: async (params?: import('../../types/modular-engine').FileRepositoryFilterRequest): Promise<import('../../types/modular-engine').CorporateFileRepositoryItemDto[]> => {
      const q = new URLSearchParams();
      if (params?.companyId) q.append('companyId', params.companyId.toString());
      if (params?.searchText) q.append('searchText', params.searchText);
      if (params?.category) q.append('category', params.category);
      if (params?.destinationEntity) q.append('destinationEntity', params.destinationEntity);
      if (params?.destinationEntityId) q.append('destinationEntityId', params.destinationEntityId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CorporateFileRepositoryItemDto[]>(`/corporate-security/files${query}`);
    },
    createShareholder: async (payload: import('../../types/modular-engine').CreateShareholderRecordRequest, companyId?: number): Promise<import('../../types/modular-engine').CompanyShareholderRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CompanyShareholderRecordDto>(`/corporate-security/shareholders${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateShareholder: async (id: number, payload: import('../../types/modular-engine').UpdateShareholderRecordRequest, companyId?: number): Promise<import('../../types/modular-engine').CompanyShareholderRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CompanyShareholderRecordDto>(`/corporate-security/shareholders/${id}${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getShareholders: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').CompanyShareholderRecordDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CompanyShareholderRecordDto[]>(`/corporate-security/shareholders${query}`);
    },
    createBranch: async (payload: import('../../types/modular-engine').CreateCorporateBranchBaseLocationRequest, companyId?: number): Promise<import('../../types/modular-engine').CorporateBranchBaseLocationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateBranchBaseLocationDto>(`/corporate-security/branches${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateBranch: async (id: number, payload: import('../../types/modular-engine').UpdateCorporateBranchBaseLocationRequest, companyId?: number): Promise<import('../../types/modular-engine').CorporateBranchBaseLocationDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CorporateBranchBaseLocationDto>(`/corporate-security/branches/${id}${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getBranches: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').CorporateBranchBaseLocationDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CorporateBranchBaseLocationDto[]>(`/corporate-security/branches${query}`);
    },
    getCorporateGroup: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').CorporateGroupCompanyDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CorporateGroupCompanyDto[]>(`/corporate-security/corporate-group${query}`);
    },
    getStatusColors: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').StatusColorDefinitionDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').StatusColorDefinitionDto[]>(`/corporate-security/status-colors${query}`);
    },
  },
};
