import { useState } from 'react';
import {
  FleetEquipmentTaxonomyKpis,
  EquipmentManufacturerDto,
  CreateManufacturerRequest,
  EquipmentBrandDto,
  CreateBrandRequest,
  VehicleModelDto,
  CreateVehicleModelRequest,
  ProductFamilyDto,
  CreateProductFamilyRequest,
  EquipmentSeriesDto,
  CreateEquipmentSeriesRequest,
  EquipmentSerialNumberDto,
  RegisterSerialNumberRequest,
  CargoTypeCategoryDto,
  CreateCargoTypeRequest,
  VehicleConfigurationTypeDto,
  ModelYearFuelTargetDto,
  CreateModelYearFuelTargetRequest,
} from '../../types/modular-engine';

export type TaxonomyTab =
  | 'fabricantes'
  | 'marcas'
  | 'modelos'
  | 'familias'
  | 'series_chasis'
  | 'cargas_rendimiento';

export const createDefaultManufacturerForm = (companyId: number): CreateManufacturerRequest => ({
  companyId,
  code: '',
  name: '',
  countryOfOrigin: 'MEX',
  category: 'OEM_TRUCKS',
  taxId: '',
  contactEmail: '',
  supportPhone: '',
  websiteUrl: '',
  requiresCertifiedTechnicians: true,
  hasDirectWarrantyChannel: true,
  notes: '',
});

export const createDefaultBrandForm = (companyId: number, manufacturerId = 0): CreateBrandRequest => ({
  companyId,
  manufacturerId,
  code: '',
  name: '',
  segment: 'CLASS_8_HEAVY',
  description: '',
  isOemApproved: true,
});

export const createDefaultModelForm = (companyId: number, brandId = 0): CreateVehicleModelRequest => ({
  companyId,
  brandId,
  modelCode: '',
  commercialName: '',
  vehicleCategory: 'TRACTOCAMION',
  defaultEngine: 'PACCAR MX-13 455HP',
  axleConfiguration: '6X4',
  grossVehicleWeightRatingKg: 36287,
  fuelType: 'DIESEL',
  expectedLifespanKm: 1600000,
  defaultPreventiveMaintenanceKm: 40000,
});

export const createDefaultFamilyForm = (companyId: number): CreateProductFamilyRequest => ({
  companyId,
  code: '',
  name: '',
  classificationGroup: 'MOTOR',
  satExpenseClassification: '501',
  accountingAccountCode: '5.1.03.01',
  defaultCostCenter: 'CC-TALLER-MEC',
  requiresBatchOrSerialNumber: true,
});

export const createDefaultSeriesForm = (companyId: number, vehicleModelId = 0): CreateEquipmentSeriesRequest => ({
  companyId,
  vehicleModelId,
  seriesCode: '',
  productionYear: new Date().getFullYear(),
  chassisPrefix: '3AK',
  powertrainConfiguration: 'PACCAR MX-13 455HP + Transmisión Automatizada 12 Vel',
  listPriceMxn: 3850000,
  baseWarrantyMonths: 36,
  baseWarrantyKm: 400000,
  emissionStandard: 'EURO_VI',
  status: 'ACTIVA',
});

export const createDefaultSerialForm = (
  companyId: number,
  seriesId = 0,
  productFamilyId = 0
): RegisterSerialNumberRequest => ({
  companyId,
  seriesId,
  productFamilyId,
  serialNumber: '',
  componentType: 'CHASIS',
  status: 'DISPONIBLE_STOCK',
  currentVehicleUnitNumber: '',
  currentVehicleVin: '',
  manufactureDateUtc: new Date().toISOString().substring(0, 10),
});

export const createDefaultCargoForm = (companyId: number): CreateCargoTypeRequest => ({
  companyId,
  code: '',
  name: '',
  satClaveProdServDefault: '78101802',
  requiresHazmatEndorsement: false,
  requiresTemperatureControl: false,
  targetTemperatureMinCelsius: undefined,
  targetTemperatureMaxCelsius: undefined,
  requiresSanitaryWashingCertificate: false,
  insuranceRiskFactor: 1.0,
});

export const createDefaultFuelForm = (companyId: number, vehicleModelId = 0): CreateModelYearFuelTargetRequest => ({
  companyId,
  vehicleModelId,
  modelYear: new Date().getFullYear(),
  engineFamily: 'PACCAR MX-13 455HP Euro VI',
  loadedKmLiterTarget: 2.65,
  emptyKmLiterTarget: 3.45,
  combinedBaselineKmLiter: 2.95,
  fuelBonusThresholdKmLiter: 3.1,
  tariffPerKmChargeMxn: 18.5,
  maxToleratedDeviationPercent: 5.0,
});

export function useFleetEquipmentTaxonomyState(initialCompanyId = 1) {
  const [activeTab, setActiveTab] = useState<TaxonomyTab>('fabricantes');
  const [loading, setLoading] = useState<boolean>(true);
  const [kpis, setKpis] = useState<FleetEquipmentTaxonomyKpis | null>(null);

  const [manufacturers, setManufacturers] = useState<EquipmentManufacturerDto[]>([]);
  const [mFilter, setMFilter] = useState<string>('');
  const [showMModal, setShowMModal] = useState<boolean>(false);
  const [mForm, setMForm] = useState<CreateManufacturerRequest>(createDefaultManufacturerForm(initialCompanyId));

  const [brands, setBrands] = useState<EquipmentBrandDto[]>([]);
  const [bFilter, setBFilter] = useState<string>('');
  const [showBModal, setShowBModal] = useState<boolean>(false);
  const [bForm, setBForm] = useState<CreateBrandRequest>(createDefaultBrandForm(initialCompanyId));

  const [models, setModels] = useState<VehicleModelDto[]>([]);
  const [modFilter, setModFilter] = useState<string>('');
  const [showModModal, setShowModModal] = useState<boolean>(false);
  const [modForm, setModForm] = useState<CreateVehicleModelRequest>(createDefaultModelForm(initialCompanyId));

  const [families, setFamilies] = useState<ProductFamilyDto[]>([]);
  const [fFilter, setFFilter] = useState<string>('');
  const [showFModal, setShowFModal] = useState<boolean>(false);
  const [fForm, setFForm] = useState<CreateProductFamilyRequest>(createDefaultFamilyForm(initialCompanyId));

  const [series, setSeries] = useState<EquipmentSeriesDto[]>([]);
  const [serialNumbers, setSerialNumbers] = useState<EquipmentSerialNumberDto[]>([]);
  const [sFilter, setSFilter] = useState<string>('');
  const [showSModal, setShowSModal] = useState<boolean>(false);
  const [sForm, setSForm] = useState<CreateEquipmentSeriesRequest>(createDefaultSeriesForm(initialCompanyId));

  const [showSnModal, setShowSnModal] = useState<boolean>(false);
  const [snForm, setSnForm] = useState<RegisterSerialNumberRequest>(createDefaultSerialForm(initialCompanyId));

  const [cargoTypes, setCargoTypes] = useState<CargoTypeCategoryDto[]>([]);
  const [vehicleConfigs, setVehicleConfigs] = useState<VehicleConfigurationTypeDto[]>([]);
  const [fuelTargets, setFuelTargets] = useState<ModelYearFuelTargetDto[]>([]);
  const [cFilter, setCFilter] = useState<string>('');
  const [showCargoModal, setShowCargoModal] = useState<boolean>(false);
  const [cargoForm, setCargoForm] = useState<CreateCargoTypeRequest>(createDefaultCargoForm(initialCompanyId));

  const [showFuelModal, setShowFuelModal] = useState<boolean>(false);
  const [fuelForm, setFuelForm] = useState<CreateModelYearFuelTargetRequest>(createDefaultFuelForm(initialCompanyId));

  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    kpis,
    setKpis,
    manufacturers,
    setManufacturers,
    mFilter,
    setMFilter,
    showMModal,
    setShowMModal,
    mForm,
    setMForm,
    brands,
    setBrands,
    bFilter,
    setBFilter,
    showBModal,
    setShowBModal,
    bForm,
    setBForm,
    models,
    setModels,
    modFilter,
    setModFilter,
    showModModal,
    setShowModModal,
    modForm,
    setModForm,
    families,
    setFamilies,
    fFilter,
    setFFilter,
    showFModal,
    setShowFModal,
    fForm,
    setFForm,
    series,
    setSeries,
    serialNumbers,
    setSerialNumbers,
    sFilter,
    setSFilter,
    showSModal,
    setShowSModal,
    sForm,
    setSForm,
    showSnModal,
    setShowSnModal,
    snForm,
    setSnForm,
    cargoTypes,
    setCargoTypes,
    vehicleConfigs,
    setVehicleConfigs,
    fuelTargets,
    setFuelTargets,
    cFilter,
    setCFilter,
    showCargoModal,
    setShowCargoModal,
    cargoForm,
    setCargoForm,
    showFuelModal,
    setShowFuelModal,
    fuelForm,
    setFuelForm,
    error,
    setError,
    successMessage,
    setSuccessMessage,
  };
}

export type FleetEquipmentTaxonomyState = ReturnType<typeof useFleetEquipmentTaxonomyState>;
