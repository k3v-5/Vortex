// Vortex ERP - Modular Engine Types Part 175
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface MunicipalityDto {
  id: number;
  companyId: number;
  stateProvinceId: number;
  stateProvinceCode: string;
  satMunicipalityCode: string;
  inegiCode?: string | null;
  name: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateMunicipalityRequest {
  stateProvinceId: number;
  stateProvinceCode: string;
  satMunicipalityCode: string;
  inegiCode?: string;
  name: string;
}

export interface PostalCodeSettlementDto {
  id: number;
  companyId: number;
  municipalityId: number;
  stateProvinceCode: string;
  postalCode: string;
  settlementName: string;
  settlementType: string;
  zoneType: string;
  satColoniaCode: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreatePostalCodeSettlementRequest {
  municipalityId: number;
  stateProvinceCode: string;
  postalCode: string;
  settlementName: string;
  settlementType: string;
  zoneType: string;
  satColoniaCode: string;
}

export interface PostalCodeLookupResultDto {
  postalCode: string;
  stateProvinceCode: string;
  stateProvinceName: string;
  municipalityName: string;
  settlements: string[];
}

export interface GeographicCoordinatesDto {
  id: number;
  companyId: number;
  entityType: string;
  entityReference: string;
  latitude: number;
  longitude: number;
  altitudeMeters?: number | null;
  geocodingSource: string;
  reverseGeocodeAddress?: string | null;
  accuracyRadiusMeters: number;
  isVerified: boolean;
  verifiedAtUtc?: string | null;
  verifiedBy?: string | null;
  isActive: boolean;
  createdAtUtc: string;
}

export interface RegisterCoordinatesRequest {
  entityType: string;
  entityReference: string;
  latitude: number;
  longitude: number;
  altitudeMeters?: number;
  geocodingSource: string;
  reverseGeocodeAddress?: string;
  accuracyRadiusMeters: number;
}

export interface LogisticsCorridorDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  originHub: string;
  destinationHub: string;
  highwayClassification: string;
  distanceKm: number;
  estimatedTollCostMxn: number;
  maxSpeedKmh: number;
  isHazmatPermitted: boolean;
  allowsDoubleArticulatedFull: boolean;
  requiresExecutiveSwitchApproval: boolean;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateLogisticsCorridorRequest {
  code: string;
  name: string;
  originHub: string;
  destinationHub: string;
  highwayClassification: string;
  distanceKm: number;
  estimatedTollCostMxn: number;
  maxSpeedKmh: number;
  isHazmatPermitted: boolean;
  allowsDoubleArticulatedFull: boolean;
  requiresExecutiveSwitchApproval: boolean;
}

export interface SwitchCorridorRequest {
  corridorId: number;
  reason: string;
  supervisorAuthorizationNotes: string;
}

export interface SoilTerrainTypeDto {
  id: number;
  companyId: number;
  code: string;
  description: string;
  terrainCategory: string;
  rollingResistanceFactor: number;
  tireWearImpactFactor: number;
  requiresAllTerrainTractor: boolean;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateSoilTerrainTypeRequest {
  code: string;
  description: string;
  terrainCategory: string;
  rollingResistanceFactor: number;
  tireWearImpactFactor: number;
  requiresAllTerrainTractor: boolean;
}

export interface GeographicAddressDto {
  id: number;
  companyId: number;
  targetEntity: string;
  targetEntityId: number;
  street: string;
  exteriorNumber: string;
  interiorNumber?: string | null;
  postalCode: string;
  settlementName: string;
  municipalityName: string;
  stateProvinceName: string;
  countryCode: string;
  latitude: number;
  longitude: number;
  addressType: string;
  deliveryAccessNotes?: string | null;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateGeographicAddressRequest {
  targetEntity: string;
  targetEntityId: number;
  street: string;
  exteriorNumber: string;
  interiorNumber?: string;
  postalCode: string;
  settlementName: string;
  municipalityName: string;
  stateProvinceName: string;
  countryCode: string;
  latitude: number;
  longitude: number;
  addressType: string;
  deliveryAccessNotes?: string;
}

export interface GeographicKpisDto {
  totalCountries: number;
  totalStates: number;
  totalMunicipalities: number;
  totalPostalCodes: number;
  totalActiveCorridors: number;
  totalGeocodedAddresses: number;
}

export interface ItAssetsKpisDto {
  totalComputerAssets: number;
  totalActiveAssignments: number;
  totalAccessoriesInStock: number;
  totalVehicleTechInstalled: number;
  totalAssetsCommercialValueMxn: number;
  totalActiveSecurityTokens: number;
}

export interface ComputerAssetDto {
  id: number;
  companyId: number;
  serialNumber: string;
  brand: string;
  model: string;
  processor: string;
  ramGb: number;
  commercialValue: number;
  vendor: string;
  purchaseDate?: string | null;
  status: string;
  hostname: string;
  operatingSystem: string;
  warrantyExpirationDate?: string | null;
  computerTypeId: number;
  computerTypeDescription: string;
  createdAtUtc: string;
}

export interface CreateComputerAssetRequest {
  serialNumber: string;
  brand: string;
  model: string;
  processor: string;
  ramGb: number;
  commercialValue: number;
  vendor: string;
  purchaseDate?: string | null;
  hostname: string;
  operatingSystem: string;
  warrantyExpirationDate?: string | null;
  computerTypeId: number;
}

export interface UpdateComputerAssetRequest {
  brand: string;
  model: string;
  processor: string;
  ramGb: number;
  commercialValue: number;
  vendor: string;
  hostname: string;
  operatingSystem: string;
  warrantyExpirationDate?: string | null;
  computerTypeId: number;
  status: string;
}
