// Vortex ERP - API domainsPart70
// Clean Code & SOLID modularity (< 400 lines)

import { request } from '../baseClient';

export const domainsPart70 = {
geoTerritory: {
    getKpis: async (companyId?: number): Promise<import('../../types/modular-engine').GeographicKpisDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GeographicKpisDto>(`/geographic-territory/kpis${q}`);
    },
    getCountries: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').CountryDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').CountryDto[]>(`/geographic-territory/countries${query}`);
    },
    createCountry: async (payload: import('../../types/modular-engine').CreateCountryRequest, companyId?: number): Promise<import('../../types/modular-engine').CountryDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').CountryDto>(`/geographic-territory/countries${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getStates: async (companyId?: number, countryId?: number, filter?: string): Promise<import('../../types/modular-engine').StateProvinceDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (countryId) q.append('countryId', countryId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').StateProvinceDto[]>(`/geographic-territory/states${query}`);
    },
    createState: async (payload: import('../../types/modular-engine').CreateStateProvinceRequest, companyId?: number): Promise<import('../../types/modular-engine').StateProvinceDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').StateProvinceDto>(`/geographic-territory/states${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getMunicipalities: async (companyId?: number, stateId?: number, filter?: string): Promise<import('../../types/modular-engine').MunicipalityDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (stateId) q.append('stateId', stateId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').MunicipalityDto[]>(`/geographic-territory/municipalities${query}`);
    },
    createMunicipality: async (payload: import('../../types/modular-engine').CreateMunicipalityRequest, companyId?: number): Promise<import('../../types/modular-engine').MunicipalityDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').MunicipalityDto>(`/geographic-territory/municipalities${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSettlements: async (companyId?: number, postalCode?: string, filter?: string): Promise<import('../../types/modular-engine').PostalCodeSettlementDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (postalCode) q.append('postalCode', postalCode);
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').PostalCodeSettlementDto[]>(`/geographic-territory/settlements${query}`);
    },
    createSettlement: async (payload: import('../../types/modular-engine').CreatePostalCodeSettlementRequest, companyId?: number): Promise<import('../../types/modular-engine').PostalCodeSettlementDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PostalCodeSettlementDto>(`/geographic-territory/settlements${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    lookupPostalCode: async (postalCode: string, companyId?: number): Promise<import('../../types/modular-engine').PostalCodeLookupResultDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').PostalCodeLookupResultDto>(`/geographic-territory/postal-codes/${encodeURIComponent(postalCode)}${q}`);
    },
    getCoordinates: async (companyId?: number, entityType?: string, filter?: string): Promise<import('../../types/modular-engine').GeographicCoordinatesDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (entityType) q.append('entityType', entityType);
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').GeographicCoordinatesDto[]>(`/geographic-territory/coordinates${query}`);
    },
    registerCoordinates: async (payload: import('../../types/modular-engine').RegisterCoordinatesRequest, companyId?: number): Promise<import('../../types/modular-engine').GeographicCoordinatesDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GeographicCoordinatesDto>(`/geographic-territory/coordinates${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getCorridors: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').LogisticsCorridorDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').LogisticsCorridorDto[]>(`/geographic-territory/corridors${query}`);
    },
    createCorridor: async (payload: import('../../types/modular-engine').CreateLogisticsCorridorRequest, companyId?: number): Promise<import('../../types/modular-engine').LogisticsCorridorDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LogisticsCorridorDto>(`/geographic-territory/corridors${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    switchCorridor: async (id: number, payload: import('../../types/modular-engine').SwitchCorridorRequest, companyId?: number): Promise<import('../../types/modular-engine').LogisticsCorridorDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').LogisticsCorridorDto>(`/geographic-territory/corridors/${id}/switch${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getSoilTypes: async (companyId?: number, filter?: string): Promise<import('../../types/modular-engine').SoilTerrainTypeDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').SoilTerrainTypeDto[]>(`/geographic-territory/soil-types${query}`);
    },
    createSoilType: async (payload: import('../../types/modular-engine').CreateSoilTerrainTypeRequest, companyId?: number): Promise<import('../../types/modular-engine').SoilTerrainTypeDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').SoilTerrainTypeDto>(`/geographic-territory/soil-types${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
    getAddresses: async (companyId?: number, targetEntity?: string, filter?: string): Promise<import('../../types/modular-engine').GeographicAddressDto[]> => {
      const q = new URLSearchParams();
      if (companyId) q.append('companyId', companyId.toString());
      if (targetEntity) q.append('targetEntity', targetEntity);
      if (filter) q.append('filter', filter);
      const query = q.toString() ? `?${q.toString()}` : '';
      return request<import('../../types/modular-engine').GeographicAddressDto[]>(`/geographic-territory/addresses${query}`);
    },
    createAddress: async (payload: import('../../types/modular-engine').CreateGeographicAddressRequest, companyId?: number): Promise<import('../../types/modular-engine').GeographicAddressDto> => {
      const q = companyId ? `?companyId=${companyId}` : '';
      return request<import('../../types/modular-engine').GeographicAddressDto>(`/geographic-territory/addresses${q}`, {
        method: 'POST',
        body: JSON.stringify(payload),
      });
    },
  },
};
