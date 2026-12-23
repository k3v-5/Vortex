// Vortex ERP - API domainsPart80
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart80 = {
industrialFormulasWarehouse: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').IndustrialFormulasWarehouseKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').IndustrialFormulasWarehouseKpisDto>(`/industrial-formulas-warehouse/kpis${q}`);
    },
    getFormulas: async (companyId?: number, search?: string, status?: string): Promise<import('../../types/modular-engine').IndustrialFormulaDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (search) params.append('search', search);
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').IndustrialFormulaDto[]>(`/industrial-formulas-warehouse/formulas${q}`);
    },
    getFormulaById: async (id: number): Promise<import('../../types/modular-engine').IndustrialFormulaDto> => {
      return request<import('../../types/modular-engine').IndustrialFormulaDto>(`/industrial-formulas-warehouse/formulas/${id}`);
    },
    createFormula: async (payload: import('../../types/modular-engine').CreateIndustrialFormulaRequest, companyId?: number): Promise<import('../../types/modular-engine').IndustrialFormulaDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').IndustrialFormulaDto>(`/industrial-formulas-warehouse/formulas${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    deleteFormula: async (id: number): Promise<void> => {
      return request<void>(`/industrial-formulas-warehouse/formulas/${id}`, {
        method: 'DELETE',
      });
    },
    getBatchMixes: async (companyId?: number, warehouseId?: number, status?: string): Promise<import('../../types/modular-engine').ProductionBatchMixDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (warehouseId) params.append('warehouseId', warehouseId.toString());
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').ProductionBatchMixDto[]>(`/industrial-formulas-warehouse/batch-mixes${q}`);
    },
    createBatchMix: async (payload: import('../../types/modular-engine').CreateProductionBatchMixRequest, companyId?: number): Promise<import('../../types/modular-engine').ProductionBatchMixDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ProductionBatchMixDto>(`/industrial-formulas-warehouse/batch-mixes${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    confirmBatchMix: async (id: number, payload: import('../../types/modular-engine').ConfirmMixPreparationRequest): Promise<import('../../types/modular-engine').ProductionBatchMixDto> => {
      return request<import('../../types/modular-engine').ProductionBatchMixDto>(`/industrial-formulas-warehouse/batch-mixes/${id}/confirm`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getKits: async (companyId?: number, search?: string): Promise<import('../../types/modular-engine').ProductKitMasterDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (search) params.append('search', search);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').ProductKitMasterDto[]>(`/industrial-formulas-warehouse/kits${q}`);
    },
    createKit: async (payload: import('../../types/modular-engine').CreateProductKitMasterRequest, companyId?: number): Promise<import('../../types/modular-engine').ProductKitMasterDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ProductKitMasterDto>(`/industrial-formulas-warehouse/kits${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCgiCards: async (companyId?: number, search?: string, status?: string): Promise<import('../../types/modular-engine').WarrantyCardCgiDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (search) params.append('search', search);
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').WarrantyCardCgiDto[]>(`/industrial-formulas-warehouse/cgi-cards${q}`);
    },
    createCgiCard: async (payload: import('../../types/modular-engine').CreateWarrantyCardCgiRequest, companyId?: number): Promise<import('../../types/modular-engine').WarrantyCardCgiDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').WarrantyCardCgiDto>(`/industrial-formulas-warehouse/cgi-cards${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    updateCgiCardStatus: async (id: number, status: string, comments?: string): Promise<import('../../types/modular-engine').WarrantyCardCgiDto> => {
      return request<import('../../types/modular-engine').WarrantyCardCgiDto>(`/industrial-formulas-warehouse/cgi-cards/${id}/status`, {
        method: 'PATCH',
        body: JSON.stringify({ status, comments }),
      });
    },
    getLabelTemplates: async (companyId?: number, search?: string): Promise<import('../../types/modular-engine').LabelThermalTemplateDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (search) params.append('search', search);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').LabelThermalTemplateDto[]>(`/industrial-formulas-warehouse/label-templates${q}`);
    },
    createLabelTemplate: async (payload: import('../../types/modular-engine').CreateLabelThermalTemplateRequest, companyId?: number): Promise<import('../../types/modular-engine').LabelThermalTemplateDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LabelThermalTemplateDto>(`/industrial-formulas-warehouse/label-templates${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getReorders: async (companyId?: number, warehouseId?: number, status?: string): Promise<import('../../types/modular-engine').WarehouseReorderReplenishmentDto[]> => {
      const params = new URLSearchParams();
      if (companyId) params.append('companyId', companyId.toString());
      if (warehouseId) params.append('warehouseId', warehouseId.toString());
      if (status) params.append('status', status);
      const q = params.toString() ? `?${params.toString()}` : '';
      return request<import('../../types/modular-engine').WarehouseReorderReplenishmentDto[]>(`/industrial-formulas-warehouse/reorders${q}`);
    },
    updateReorderParameters: async (id: number, payload: import('../../types/modular-engine').UpdateReorderParametersRequest): Promise<import('../../types/modular-engine').WarehouseReorderReplenishmentDto> => {
      return request<import('../../types/modular-engine').WarehouseReorderReplenishmentDto>(`/industrial-formulas-warehouse/reorders/${id}/parameters`, {
        method: 'PUT',
        body: JSON.stringify(payload),
      });
    },
    generateReorderRequisitions: async (payload: import('../../types/modular-engine').GenerateReorderRequisitionsRequest, companyId?: number): Promise<import('../../types/modular-engine').GenerateReorderRequisitionsResultDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GenerateReorderRequisitionsResultDto>(`/industrial-formulas-warehouse/reorders/generate-requisitions${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
