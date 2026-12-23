// Vortex ERP - API domainsPart71
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart71 = {
itAssets: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').ItAssetsKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ItAssetsKpisDto>(`/it-assets/kpis${q}`);
    },
    getComputers: async (companyId?: number, filter?: string, status?: string): Promise<import('../../types/modular-engine').ComputerAssetDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      if (status) q.append('status', status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ComputerAssetDto[]>(`/it-assets/computers${query}`);
    },
    getComputerById: async (id: number, companyId?: number): Promise<import('../../types/modular-engine').ComputerAssetDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ComputerAssetDto>(`/it-assets/computers/${id}${q}`);
    },
    createComputer: async (payload: import('../../types/modular-engine').CreateComputerAssetRequest, companyId?: number): Promise<import('../../types/modular-engine').ComputerAssetDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ComputerAssetDto>(`/it-assets/computers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateComputer: async (id: number, payload: import('../../types/modular-engine').UpdateComputerAssetRequest, companyId?: number): Promise<import('../../types/modular-engine').ComputerAssetDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ComputerAssetDto>(`/it-assets/computers/${id}${q}`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    getAccessories: async (companyId?: number, accessoryType?: string, status?: string): Promise<import('../../types/modular-engine').ComputerAccessoryDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (accessoryType) q.append('accessoryType', accessoryType);
      if (status) q.append('status', status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ComputerAccessoryDto[]>(`/it-assets/accessories${query}`);
    },
    createAccessory: async (payload: import('../../types/modular-engine').CreateComputerAccessoryRequest, companyId?: number): Promise<import('../../types/modular-engine').ComputerAccessoryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ComputerAccessoryDto>(`/it-assets/accessories${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAssignments: async (companyId?: number, workerId?: number, status?: string): Promise<import('../../types/modular-engine').ComputerAssignmentDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (workerId) q.append('workerId', workerId.toString());
      if (status) q.append('status', status);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ComputerAssignmentDto[]>(`/it-assets/assignments${query}`);
    },
    assignComputer: async (payload: import('../../types/modular-engine').AssignComputerAssetRequest, companyId?: number): Promise<import('../../types/modular-engine').ComputerAssignmentDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ComputerAssignmentDto>(`/it-assets/assignments${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    returnComputer: async (id: number, payload: import('../../types/modular-engine').ReturnComputerAssetRequest, companyId?: number): Promise<import('../../types/modular-engine').ComputerAssignmentDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ComputerAssignmentDto>(`/it-assets/assignments/${id}/return${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getTypes: async (companyId?: number): Promise<import('../../types/modular-engine').ComputerTypeDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ComputerTypeDto[]>(`/it-assets/types${q}`);
    },
    createType: async (payload: import('../../types/modular-engine').CreateComputerTypeRequest, companyId?: number): Promise<import('../../types/modular-engine').ComputerTypeDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ComputerTypeDto>(`/it-assets/types${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getVehicleTech: async (companyId?: number, unitId?: number): Promise<import('../../types/modular-engine').VehicleTechAccessoryDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (unitId) q.append('unitId', unitId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').VehicleTechAccessoryDto[]>(`/it-assets/vehicle-tech${query}`);
    },
    installVehicleTech: async (payload: import('../../types/modular-engine').InstallVehicleTechAccessoryRequest, companyId?: number): Promise<import('../../types/modular-engine').VehicleTechAccessoryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').VehicleTechAccessoryDto>(`/it-assets/vehicle-tech${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getInvoices: async (companyId?: number): Promise<import('../../types/modular-engine').AssetInvoiceRecordDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AssetInvoiceRecordDto[]>(`/it-assets/invoices${q}`);
    },
    createInvoice: async (payload: import('../../types/modular-engine').CreateAssetInvoiceRecordRequest, companyId?: number): Promise<import('../../types/modular-engine').AssetInvoiceRecordDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AssetInvoiceRecordDto>(`/it-assets/invoices${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getVaultFiles: async (companyId?: number, purpose?: string): Promise<import('../../types/modular-engine').DigitalFileVaultItemDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (purpose) q.append('purpose', purpose);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').DigitalFileVaultItemDto[]>(`/it-assets/vault-files${query}`);
    },
    registerVaultFile: async (payload: import('../../types/modular-engine').RegisterVaultFileRequest, companyId?: number): Promise<import('../../types/modular-engine').DigitalFileVaultItemDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DigitalFileVaultItemDto>(`/it-assets/vault-files${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    generateToken: async (payload: import('../../types/modular-engine').GenerateSecurityTokenRequest, companyId?: number): Promise<import('../../types/modular-engine').SystemSecurityTokenDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SystemSecurityTokenDto>(`/it-assets/tokens/generate${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    validateToken: async (payload: import('../../types/modular-engine').ValidateSecurityTokenRequest, companyId?: number): Promise<{ isValid: boolean }> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<{ isValid: boolean }>(`/it-assets/tokens/validate${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
