import {
  CountryDto,
  CreateCountryRequest,
  StateProvinceDto,
  CreateStateProvinceRequest,
  MunicipalityDto,
  CreatePostalCodeSettlementRequest,
  PostalCodeLookupResultDto,
  GeographicCoordinatesDto,
  RegisterCoordinatesRequest,
  LogisticsCorridorDto,
  CreateLogisticsCorridorRequest,
  SoilTerrainTypeDto,
  CreateSoilTerrainTypeRequest,
  GeographicAddressDto,
  CreateGeographicAddressRequest,
  GeographicKpisDto,
} from '../../types/modular-engine';

export type GeographicTerritoryTab =
  | 'paises_estados'
  | 'municipios_cp'
  | 'geocodificacion_gps'
  | 'corredores_rutas'
  | 'suelos_pavimento'
  | 'direcciones_patios';

export interface GeographicTerritoryViewProps {
  companyId?: number;
}

export type {
  CountryDto,
  CreateCountryRequest,
  StateProvinceDto,
  CreateStateProvinceRequest,
  MunicipalityDto,
  CreatePostalCodeSettlementRequest,
  PostalCodeLookupResultDto,
  GeographicCoordinatesDto,
  RegisterCoordinatesRequest,
  LogisticsCorridorDto,
  CreateLogisticsCorridorRequest,
  SoilTerrainTypeDto,
  CreateSoilTerrainTypeRequest,
  GeographicAddressDto,
  CreateGeographicAddressRequest,
  GeographicKpisDto,
};
