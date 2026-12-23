// Vortex ERP - Modular Engine Types Part 174
// Auto-partitioned for strict Clean Code & SOLID modularity (< 400 lines)

export interface VehicleModelDto {
  id: number;
  companyId: number;
  brandId: number;
  brandName: string;
  modelCode: string;
  commercialName: string;
  vehicleCategory: string;
  defaultEngine: string;
  axleConfiguration: string;
  grossVehicleWeightRatingKg: number;
  fuelType: string;
  expectedLifespanKm: number;
  defaultPreventiveMaintenanceKm: number;
  isActive: boolean;
}

export interface CreateVehicleModelRequest {
  companyId: number;
  brandId: number;
  modelCode: string;
  commercialName: string;
  vehicleCategory: string;
  defaultEngine: string;
  axleConfiguration: string;
  grossVehicleWeightRatingKg: number;
  fuelType: string;
  expectedLifespanKm: number;
  defaultPreventiveMaintenanceKm: number;
}

export interface ProductFamilyDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  classificationGroup: string;
  satExpenseClassification: string;
  accountingAccountCode: string;
  defaultCostCenter: string;
  requiresBatchOrSerialNumber: boolean;
  isActive: boolean;
}

export interface CreateProductFamilyRequest {
  companyId: number;
  code: string;
  name: string;
  classificationGroup: string;
  satExpenseClassification: string;
  accountingAccountCode: string;
  defaultCostCenter: string;
  requiresBatchOrSerialNumber: boolean;
}

export interface EquipmentSeriesDto {
  id: number;
  companyId: number;
  vehicleModelId: number;
  modelCommercialName: string;
  seriesCode: string;
  productionYear: number;
  chassisPrefix: string;
  powertrainConfiguration: string;
  listPriceMxn: number;
  baseWarrantyMonths: number;
  baseWarrantyKm: number;
  emissionStandard: string;
  status: string;
  isActive: boolean;
}

export interface CreateEquipmentSeriesRequest {
  companyId: number;
  vehicleModelId: number;
  seriesCode: string;
  productionYear: number;
  chassisPrefix: string;
  powertrainConfiguration: string;
  listPriceMxn: number;
  baseWarrantyMonths: number;
  baseWarrantyKm: number;
  emissionStandard: string;
  status: string;
}

export interface EquipmentSerialNumberDto {
  id: number;
  companyId: number;
  seriesId: number;
  seriesCode: string;
  productFamilyId?: number;
  productFamilyName?: string;
  serialNumber: string;
  componentType: string;
  status: string;
  currentVehicleUnitNumber?: string;
  currentVehicleVin?: string;
  manufactureDateUtc: string;
  installationDateUtc?: string;
  isActive: boolean;
}

export interface RegisterSerialNumberRequest {
  companyId: number;
  seriesId: number;
  productFamilyId?: number;
  serialNumber: string;
  componentType: string;
  status: string;
  currentVehicleUnitNumber?: string;
  currentVehicleVin?: string;
  manufactureDateUtc: string;
}

export interface CargoTypeCategoryDto {
  id: number;
  companyId: number;
  code: string;
  name: string;
  satClaveProdServDefault: string;
  requiresHazmatEndorsement: boolean;
  requiresTemperatureControl: boolean;
  targetTemperatureMinCelsius?: number;
  targetTemperatureMaxCelsius?: number;
  requiresSanitaryWashingCertificate: boolean;
  insuranceRiskFactor: number;
  isActive: boolean;
}

export interface CreateCargoTypeRequest {
  companyId: number;
  code: string;
  name: string;
  satClaveProdServDefault: string;
  requiresHazmatEndorsement: boolean;
  requiresTemperatureControl: boolean;
  targetTemperatureMinCelsius?: number;
  targetTemperatureMaxCelsius?: number;
  requiresSanitaryWashingCertificate: boolean;
  insuranceRiskFactor: number;
}

export interface VehicleConfigurationTypeDto {
  id: number;
  companyId: number;
  code: string;
  description: string;
  sctNom012Classification: string;
  maxGrossWeightTon: number;
  totalAxles: number;
  totalTires: number;
  allowsDoubleArticulatedFull: boolean;
  requiresSctSpecialPermit: boolean;
  isActive: boolean;
}

export interface CreateVehicleConfigRequest {
  companyId: number;
  code: string;
  description: string;
  sctNom012Classification: string;
  maxGrossWeightTon: number;
  totalAxles: number;
  totalTires: number;
  allowsDoubleArticulatedFull: boolean;
  requiresSctSpecialPermit: boolean;
}

export interface ModelYearFuelTargetDto {
  id: number;
  companyId: number;
  vehicleModelId: number;
  modelCommercialName: string;
  modelYear: number;
  engineFamily: string;
  loadedKmLiterTarget: number;
  emptyKmLiterTarget: number;
  combinedBaselineKmLiter: number;
  fuelBonusThresholdKmLiter: number;
  tariffPerKmChargeMxn: number;
  maxToleratedDeviationPercent: number;
  isActive: boolean;
}

export interface CreateModelYearFuelTargetRequest {
  companyId: number;
  vehicleModelId: number;
  modelYear: number;
  engineFamily: string;
  loadedKmLiterTarget: number;
  emptyKmLiterTarget: number;
  combinedBaselineKmLiter: number;
  fuelBonusThresholdKmLiter: number;
  tariffPerKmChargeMxn: number;
  maxToleratedDeviationPercent: number;
}

export interface CountryDto {
  id: number;
  companyId: number;
  code: string;
  iso2Code: string;
  name: string;
  continent: string;
  phonePrefix: string;
  currencyCode: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateCountryRequest {
  code: string;
  iso2Code: string;
  name: string;
  continent: string;
  phonePrefix: string;
  currencyCode: string;
}

export interface StateProvinceDto {
  id: number;
  companyId: number;
  countryId: number;
  countryCode: string;
  satStateCode: string;
  name: string;
  nissanCode?: string | null;
  capitalCity: string;
  isActive: boolean;
  createdAtUtc: string;
}

export interface CreateStateProvinceRequest {
  countryId: number;
  countryCode: string;
  satStateCode: string;
  name: string;
  nissanCode?: string;
  capitalCity: string;
}
