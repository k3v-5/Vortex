import { useState } from 'react';
import {
  FixedAssetDto,
  CreateFixedAssetRequest,
  GenerateDepreciationRequest,
  TireAssetDto,
  CreateTireAssetRequest,
  InspectTireRequest,
  MountTireRequest,
  RetreadTireRequest,
  VehicleInsurancePolicyDto,
  CreateVehicleInsurancePolicyRequest,
  FixedAssetAndTireDashboardSummaryDto,
} from '../../types/modular-engine';

export type FixedAssetAndTireTab = 'assets' | 'tires' | 'insurance';

export function useFixedAssetAndTireState(companyId: number) {
  const [activeTab, setActiveTab] = useState<FixedAssetAndTireTab>('assets');
  const [loading, setLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [summary, setSummary] = useState<FixedAssetAndTireDashboardSummaryDto | null>(null);

  const [assets, setAssets] = useState<FixedAssetDto[]>([]);
  const [assetTypeFilter, setAssetTypeFilter] = useState<string>('TODOS');
  const [isCreateAssetModalOpen, setIsCreateAssetModalOpen] = useState(false);
  const [newAsset, setNewAsset] = useState<CreateFixedAssetRequest>({
    companyId,
    assetCode: '',
    description: '',
    assetType: 'TRACTOCAMION',
    acquisitionDateUtc: new Date().toISOString().split('T')[0],
    originalAcquisitionCost: 0,
    residualValue: 0,
    serialOrVin: '',
    associatedUnitNumber: '',
    costCenter: 'FLOTA_FORANEA',
    physicalLocation: '',
    notes: '',
  });

  const [isDepreciateModalOpen, setIsDepreciateModalOpen] = useState(false);
  const [selectedAssetForDepreciation, setSelectedAssetForDepreciation] = useState<FixedAssetDto | null>(null);
  const [depreciationData, setDepreciationData] = useState<GenerateDepreciationRequest>({
    fixedAssetId: 0,
    fiscalYear: new Date().getFullYear(),
    fiscalPeriodMonth: new Date().getMonth() + 1,
    notes: '',
  });

  const [tires, setTires] = useState<TireAssetDto[]>([]);
  const [conditionFilter, setConditionFilter] = useState<string>('TODOS');
  const [isCreateTireModalOpen, setIsCreateTireModalOpen] = useState(false);
  const [newTire, setNewTire] = useState<CreateTireAssetRequest>({
    companyId,
    tireCode: '',
    serialNumber: '',
    brand: 'MICHELIN',
    model: '',
    size: '',
    tireType: '',
    purchaseDateUtc: new Date().toISOString().split('T')[0],
    purchaseCost: 0,
    originalTreadDepthMm: 18.0,
    notes: '',
  });

  const [isInspectModalOpen, setIsInspectModalOpen] = useState(false);
  const [selectedTireForInspection, setSelectedTireForInspection] = useState<TireAssetDto | null>(null);
  const [inspectionData, setInspectionData] = useState<InspectTireRequest>({
    tireAssetId: 0,
    inspectionDateUtc: new Date().toISOString().split('T')[0],
    inspectorName: '',
    measuredTreadDepthMm: 8.0,
    measuredPressurePsi: 0,
    wearPattern: 'UNIFORME',
    hasDamage: false,
    damageDescription: '',
    actionRecommended: '',
    technicalDiagnosis: '',
  });

  const [isMountModalOpen, setIsMountModalOpen] = useState(false);
  const [selectedTireForMount, setSelectedTireForMount] = useState<TireAssetDto | null>(null);
  const [mountData, setMountData] = useState<MountTireRequest>({
    tireAssetId: 0,
    unitId: 0,
    unitNumber: '',
    axlePosition: '',
    isSteerAxle: false,
    installationOdometerKm: 0,
  });

  const [isRetreadModalOpen, setIsRetreadModalOpen] = useState(false);
  const [selectedTireForRetread, setSelectedTireForRetread] = useState<TireAssetDto | null>(null);
  const [retreadData, setRetreadData] = useState<RetreadTireRequest>({
    tireAssetId: 0,
    retreadDateUtc: new Date().toISOString().split('T')[0],
    retreadProviderId: 0,
    retreadProviderName: '',
    treadBandModel: '',
    initialTreadDepthMm: 0,
    retreadCost: 0,
    cascoInspectionPassed: true,
    warrantyMonths: 12,
    notes: '',
  });

  const [insurancePolicies, setInsurancePolicies] = useState<VehicleInsurancePolicyDto[]>([]);
  const [isCreatePolicyModalOpen, setIsCreatePolicyModalOpen] = useState(false);
  const [newPolicy, setNewPolicy] = useState<CreateVehicleInsurancePolicyRequest>({
    companyId,
    insuranceCompanyName: '',
    policyNumber: '',
    endorsementNumber: '',
    unitId: 0,
    unitNumber: '',
    coverageType: 'AMPLIA',
    effectiveStartDateUtc: new Date().toISOString().split('T')[0],
    effectiveEndDateUtc: new Date(Date.now() + 365 * 24 * 60 * 60 * 1000).toISOString().split('T')[0],
    insuredAmount: 0,
    netPremium: 0,
    materialDamageDeductiblePercentage: 0,
    totalTheftDeductiblePercentage: 0,
    includesTowingAndRoadsideAssistance: true,
    brokerContact: '',
    emergencyPhone: '',
    notes: '',
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    summary,
    setSummary,
    assets,
    setAssets,
    assetTypeFilter,
    setAssetTypeFilter,
    isCreateAssetModalOpen,
    setIsCreateAssetModalOpen,
    newAsset,
    setNewAsset,
    isDepreciateModalOpen,
    setIsDepreciateModalOpen,
    selectedAssetForDepreciation,
    setSelectedAssetForDepreciation,
    depreciationData,
    setDepreciationData,
    tires,
    setTires,
    conditionFilter,
    setConditionFilter,
    isCreateTireModalOpen,
    setIsCreateTireModalOpen,
    newTire,
    setNewTire,
    isInspectModalOpen,
    setIsInspectModalOpen,
    selectedTireForInspection,
    setSelectedTireForInspection,
    inspectionData,
    setInspectionData,
    isMountModalOpen,
    setIsMountModalOpen,
    selectedTireForMount,
    setSelectedTireForMount,
    mountData,
    setMountData,
    isRetreadModalOpen,
    setIsRetreadModalOpen,
    selectedTireForRetread,
    setSelectedTireForRetread,
    retreadData,
    setRetreadData,
    insurancePolicies,
    setInsurancePolicies,
    isCreatePolicyModalOpen,
    setIsCreatePolicyModalOpen,
    newPolicy,
    setNewPolicy,
  };
}
