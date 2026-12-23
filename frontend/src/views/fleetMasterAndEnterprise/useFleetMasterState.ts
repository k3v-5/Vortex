import { useState } from 'react';
import {
  UnitSummary,
  UnitDetails,
  CreateUnitPayload,
  UnitTripReadiness,
  InsuranceAlert,
  CompanySummary,
  CompanyDetails,
  CreateCompanyPayload,
  CompanyCompliance,
} from '../../types/modular-engine';

export type FleetMasterTab = 'units' | 'insurance' | 'companies';

export const createDefaultUnitPayload = (companyId: number): CreateUnitPayload => ({
  companyId,
  economicNumber: '',
  vin: '',
  plate: '',
  brand: '',
  modelYear: new Date().getFullYear(),
  unitType: 'TRACTOCAMION',
  status: 'DISPONIBLE',
  engineBrand: 'CUMMINS',
  engineModel: 'ISX15',
  sctVehicleConfiguration: 'T3S2',
  grossVehicleWeightKg: 0,
  civilInsuranceCompany: 'QUALITAS',
  civilPolicyNumber: '',
  cargoInsuranceCompany: 'GNP',
  cargoPolicyNumber: '',
  environmentalInsuranceCompany: 'CHUBB',
  environmentalPolicyNumber: '',
  sctPermitNumber: '',
  gpsProvider: 'OMNITRACS',
  gpsDeviceId: '',
  currentOdometerKm: 0,
});

export const createDefaultCompanyPayload = (): CreateCompanyPayload => ({
  businessName: '',
  tradeName: '',
  rfc: '',
  companyCode: '',
  taxRegime: '',
  fiscalStreet: '',
  exteriorNumber: '',
  postalCode: '',
  municipality: '',
  state: '',
  sctGeneralPermitNumber: '',
  invoiceSeries: '',
  cartaPorteSeries: 'CP',
});

export function useFleetMasterState(initialCompanyId: number, initialTab: FleetMasterTab = 'units') {
  const [activeTab, setActiveTab] = useState<FleetMasterTab>(initialTab);
  const [loading, setLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [units, setUnits] = useState<UnitSummary[]>([]);
  const [unitStatusFilter, setUnitStatusFilter] = useState<string>('TODOS');
  const [unitSearch, setUnitSearch] = useState<string>('');
  const [selectedUnitDetails, setSelectedUnitDetails] = useState<UnitDetails | null>(null);
  const [showUnitDetailModal, setShowUnitDetailModal] = useState(false);
  const [showCreateUnitModal, setShowCreateUnitModal] = useState(false);
  const [readinessResult, setReadinessResult] = useState<UnitTripReadiness | null>(null);
  const [showReadinessModal, setShowReadinessModal] = useState(false);

  const [insuranceAlerts, setInsuranceAlerts] = useState<InsuranceAlert[]>([]);
  const [alertSeverityFilter, setAlertSeverityFilter] = useState<string>('TODAS');

  const [companies, setCompanies] = useState<CompanySummary[]>([]);
  const [selectedCompanyDetails, setSelectedCompanyDetails] = useState<CompanyDetails | null>(null);
  const [showCompanyDetailModal, setShowCompanyDetailModal] = useState(false);
  const [showCreateCompanyModal, setShowCreateCompanyModal] = useState(false);
  const [complianceResult, setComplianceResult] = useState<CompanyCompliance | null>(null);
  const [showComplianceModal, setShowComplianceModal] = useState(false);

  const [newUnit, setNewUnit] = useState<CreateUnitPayload>(createDefaultUnitPayload(initialCompanyId));
  const [newCompany, setNewCompany] = useState<CreateCompanyPayload>(createDefaultCompanyPayload());

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    units,
    setUnits,
    unitStatusFilter,
    setUnitStatusFilter,
    unitSearch,
    setUnitSearch,
    selectedUnitDetails,
    setSelectedUnitDetails,
    showUnitDetailModal,
    setShowUnitDetailModal,
    showCreateUnitModal,
    setShowCreateUnitModal,
    readinessResult,
    setReadinessResult,
    showReadinessModal,
    setShowReadinessModal,
    insuranceAlerts,
    setInsuranceAlerts,
    alertSeverityFilter,
    setAlertSeverityFilter,
    companies,
    setCompanies,
    selectedCompanyDetails,
    setSelectedCompanyDetails,
    showCompanyDetailModal,
    setShowCompanyDetailModal,
    showCreateCompanyModal,
    setShowCreateCompanyModal,
    complianceResult,
    setComplianceResult,
    showComplianceModal,
    setShowComplianceModal,
    newUnit,
    setNewUnit,
    newCompany,
    setNewCompany,
  };
}

export type FleetMasterState = ReturnType<typeof useFleetMasterState>;
