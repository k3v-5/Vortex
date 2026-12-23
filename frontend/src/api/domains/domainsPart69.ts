// Vortex ERP - API domainsPart69
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart69 = {
fleetWarranties: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').FleetWarrantiesAndDealersKpiDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetWarrantiesAndDealersKpiDto>(`/fleet-warranties/kpis${q}`);
    },
    getPolicies: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').FleetOemWarrantyPolicyDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').FleetOemWarrantyPolicyDto[]>(`/fleet-warranties/policies${query}`);
    },
    createPolicy: async (payload: import('../../types/modular-engine').CreateWarrantyPolicyRequest, companyId?: number): Promise<import('../../types/modular-engine').FleetOemWarrantyPolicyDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetOemWarrantyPolicyDto>(`/fleet-warranties/policies${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getClaims: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').FleetWarrantyClaimDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').FleetWarrantyClaimDto[]>(`/fleet-warranties/claims${query}`);
    },
    createClaim: async (payload: import('../../types/modular-engine').CreateWarrantyClaimRequest, companyId?: number): Promise<import('../../types/modular-engine').FleetWarrantyClaimDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetWarrantyClaimDto>(`/fleet-warranties/claims${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    settleClaim: async (payload: import('../../types/modular-engine').SettleWarrantyClaimRequest, companyId?: number): Promise<import('../../types/modular-engine').FleetWarrantyClaimDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetWarrantyClaimDto>(`/fleet-warranties/claims/settle${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getDealers: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').AuthorizedDealerAgencyDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').AuthorizedDealerAgencyDto[]>(`/fleet-warranties/dealers${query}`);
    },
    createDealer: async (payload: import('../../types/modular-engine').CreateDealerAgencyRequest, companyId?: number): Promise<import('../../types/modular-engine').AuthorizedDealerAgencyDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').AuthorizedDealerAgencyDto>(`/fleet-warranties/dealers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAgreements: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').DealerServiceAgreementDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').DealerServiceAgreementDto[]>(`/fleet-warranties/agreements${query}`);
    },
    createAgreement: async (payload: import('../../types/modular-engine').CreateServiceAgreementRequest, companyId?: number): Promise<import('../../types/modular-engine').DealerServiceAgreementDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').DealerServiceAgreementDto>(`/fleet-warranties/agreements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getRecoveredParts: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').RecoveredWorkshopPartDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').RecoveredWorkshopPartDto[]>(`/fleet-warranties/recovered-parts${query}`);
    },
    createRecoveredPart: async (payload: import('../../types/modular-engine').CreateRecoveredPartRequest, companyId?: number): Promise<import('../../types/modular-engine').RecoveredWorkshopPartDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').RecoveredWorkshopPartDto>(`/fleet-warranties/recovered-parts${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    inspectRecoveredPart: async (payload: import('../../types/modular-engine').InspectRecoveredPartRequest, companyId?: number): Promise<import('../../types/modular-engine').RecoveredWorkshopPartDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').RecoveredWorkshopPartDto>(`/fleet-warranties/recovered-parts/inspect${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getVinAssignments: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').VehicleVinWarrantyAssignmentDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').VehicleVinWarrantyAssignmentDto[]>(`/fleet-warranties/vin-assignments${query}`);
    },
    createVinAssignment: async (payload: import('../../types/modular-engine').CreateVinAssignmentRequest, companyId?: number): Promise<import('../../types/modular-engine').VehicleVinWarrantyAssignmentDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').VehicleVinWarrantyAssignmentDto>(`/fleet-warranties/vin-assignments${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },

fleetTaxonomy: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').FleetEquipmentTaxonomyKpis> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').FleetEquipmentTaxonomyKpis>(`/fleet-taxonomy/kpis${q}`);
    },
    getManufacturers: async (companyId?: number): Promise<import('../../types/modular-engine').EquipmentManufacturerDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentManufacturerDto[]>(`/fleet-taxonomy/manufacturers${q}`);
    },
    createManufacturer: async (payload: import('../../types/modular-engine').CreateManufacturerRequest, companyId?: number): Promise<import('../../types/modular-engine').EquipmentManufacturerDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentManufacturerDto>(`/fleet-taxonomy/manufacturers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getBrands: async (companyId?: number): Promise<import('../../types/modular-engine').EquipmentBrandDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentBrandDto[]>(`/fleet-taxonomy/brands${q}`);
    },
    createBrand: async (payload: import('../../types/modular-engine').CreateBrandRequest, companyId?: number): Promise<import('../../types/modular-engine').EquipmentBrandDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentBrandDto>(`/fleet-taxonomy/brands${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getVehicleModels: async (companyId?: number): Promise<import('../../types/modular-engine').VehicleModelDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').VehicleModelDto[]>(`/fleet-taxonomy/models${q}`);
    },
    createVehicleModel: async (payload: import('../../types/modular-engine').CreateVehicleModelRequest, companyId?: number): Promise<import('../../types/modular-engine').VehicleModelDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').VehicleModelDto>(`/fleet-taxonomy/models${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getProductFamilies: async (companyId?: number): Promise<import('../../types/modular-engine').ProductFamilyDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ProductFamilyDto[]>(`/fleet-taxonomy/families${q}`);
    },
    createProductFamily: async (payload: import('../../types/modular-engine').CreateProductFamilyRequest, companyId?: number): Promise<import('../../types/modular-engine').ProductFamilyDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ProductFamilyDto>(`/fleet-taxonomy/families${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getEquipmentSeries: async (companyId?: number): Promise<import('../../types/modular-engine').EquipmentSeriesDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentSeriesDto[]>(`/fleet-taxonomy/series${q}`);
    },
    createEquipmentSeries: async (payload: import('../../types/modular-engine').CreateEquipmentSeriesRequest, companyId?: number): Promise<import('../../types/modular-engine').EquipmentSeriesDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentSeriesDto>(`/fleet-taxonomy/series${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSerialNumbers: async (companyId?: number, seriesId?: number): Promise<import('../../types/modular-engine').EquipmentSerialNumberDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (seriesId) q.append('seriesId', seriesId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').EquipmentSerialNumberDto[]>(`/fleet-taxonomy/serial-numbers${query}`);
    },
    registerSerialNumber: async (payload: import('../../types/modular-engine').RegisterSerialNumberRequest, companyId?: number): Promise<import('../../types/modular-engine').EquipmentSerialNumberDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').EquipmentSerialNumberDto>(`/fleet-taxonomy/serial-numbers${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCargoTypes: async (companyId?: number): Promise<import('../../types/modular-engine').CargoTypeCategoryDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CargoTypeCategoryDto[]>(`/fleet-taxonomy/cargo-types${q}`);
    },
    createCargoType: async (payload: import('../../types/modular-engine').CreateCargoTypeRequest, companyId?: number): Promise<import('../../types/modular-engine').CargoTypeCategoryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CargoTypeCategoryDto>(`/fleet-taxonomy/cargo-types${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getVehicleConfigs: async (companyId?: number): Promise<import('../../types/modular-engine').VehicleConfigurationTypeDto[]> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').VehicleConfigurationTypeDto[]>(`/fleet-taxonomy/vehicle-configs${q}`);
    },
    createVehicleConfig: async (payload: import('../../types/modular-engine').CreateVehicleConfigRequest, companyId?: number): Promise<import('../../types/modular-engine').VehicleConfigurationTypeDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').VehicleConfigurationTypeDto>(`/fleet-taxonomy/vehicle-configs${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getFuelTargets: async (companyId?: number, vehicleModelId?: number): Promise<import('../../types/modular-engine').ModelYearFuelTargetDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (vehicleModelId) q.append('vehicleModelId', vehicleModelId.toString());
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').ModelYearFuelTargetDto[]>(`/fleet-taxonomy/fuel-targets${query}`);
    },
    createFuelTarget: async (payload: import('../../types/modular-engine').CreateModelYearFuelTargetRequest, companyId?: number): Promise<import('../../types/modular-engine').ModelYearFuelTargetDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').ModelYearFuelTargetDto>(`/fleet-taxonomy/fuel-targets${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
