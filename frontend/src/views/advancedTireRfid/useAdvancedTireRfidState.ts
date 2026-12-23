import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import type {
  TireRfidPairingDto,
  CreateTireRfidPairingDto,
  RecordRfidScanDto,
  TireDismountRecordDto,
  CreateTireDismountRecordDto,
  TireAxleWearAnalysisDto,
  CreateTireAxleWearAnalysisDto,
  TireCasingRetreadEvaluationDto,
  CreateTireCasingRetreadEvaluationDto,
  TireConditionCatalogDto,
  TireSizeSpecificationCatalogDto,
  TireDamageTypeCatalogDto,
  TireBrandModelCatalogDto,
  AdvancedTireDashboardSummaryDto,
} from '../../types/modular-engine';

export function useAdvancedTireRfidState(propCompanyId: number = getActiveCompanyId()) {
  const [companyId, setCompanyId] = useState<number>(propCompanyId ?? 1);

  useEffect(() => {
    if (propCompanyId && propCompanyId !== companyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  useEffect(() => {
    setActiveCompanyId(companyId);
  }, [companyId]);

  const [activeTab, setActiveTab] = useState<'rfid' | 'dismounts' | 'axle_wear' | 'casing_eval' | 'catalogs'>('rfid');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [summary, setSummary] = useState<AdvancedTireDashboardSummaryDto | null>(null);

  const [rfidPairings, setRfidPairings] = useState<TireRfidPairingDto[]>([]);
  const [rfidFilter, setRfidFilter] = useState<string>('');
  const [showPairingModal, setShowPairingModal] = useState<boolean>(false);
  const [showScanModal, setShowScanModal] = useState<boolean>(false);
  const [selectedPairingForScan, setSelectedPairingForScan] = useState<TireRfidPairingDto | null>(null);

  const [pairingForm, setPairingForm] = useState<CreateTireRfidPairingDto>({
    tireAssetId: 0,
    tireCode: '',
    rfidTagEpcHex: '',
    rfidFrequencyBand: 'UHF_915_MHZ',
    protocolStandard: '',
    pairedByTechnician: '',
  });

  const [scanForm, setScanForm] = useState<RecordRfidScanDto>({
    pairingId: 0,
    scannedLocation: '',
    rssiSignalDbm: -55.0,
    vehicleEconomicNumber: '',
  });

  const [dismounts, setDismounts] = useState<TireDismountRecordDto[]>([]);
  const [dismountFilter, setDismountFilter] = useState<string>('');
  const [showDismountModal, setShowDismountModal] = useState<boolean>(false);
  const [dismountForm, setDismountForm] = useState<CreateTireDismountRecordDto>({
    tireAssetId: 0,
    tireCode: '',
    unitId: 0,
    unitEconomicNumber: '',
    positionCode: '',
    axleNumber: 0,
    dismountOdometerKm: 0,
    dismountTreadDepthMm: 3.0,
    dismountReason: '',
    dismountedByTechnician: '',
    dispositionDestination: '',
    scrapAuthorizationSupervisor: '',
    scrapDisposalCertificateFolio: '',
    scrapSalvageCreditAmount: 0,
    diagnosticNotes: '',
  });

  const [axleWearList, setAxleWearList] = useState<TireAxleWearAnalysisDto[]>([]);
  const [axleFilter, setAxleFilter] = useState<string>('');
  const [showAxleWearModal, setShowAxleWearModal] = useState<boolean>(false);
  const [axleWearForm, setAxleWearForm] = useState<CreateTireAxleWearAnalysisDto>({
    unitId: 0,
    unitEconomicNumber: '',
    axleNumber: 1,
    axleType: 'DIRECCIONAL',
    unitOdometerKm: 0,
    evaluatedBySpecialist: '',
    leftTireCode: '',
    leftOuterMm: 7.2,
    leftCenterMm: 7.1,
    leftInnerMm: 7.0,
    rightTireCode: '',
    rightOuterMm: 7.0,
    rightCenterMm: 7.0,
    rightInnerMm: 6.9,
  });

  const [casingEvals, setCasingEvals] = useState<TireCasingRetreadEvaluationDto[]>([]);
  const [casingFilter, setCasingFilter] = useState<string>('');
  const [showCasingModal, setShowCasingModal] = useState<boolean>(false);
  const [casingForm, setCasingForm] = useState<CreateTireCasingRetreadEvaluationDto>({
    tireAssetId: 0,
    tireCode: '',
    dotSerialNumber: '',
    accumulatedRetreadCycles: 0,
    plantInspectorName: '',
    retreadPlantName: '',
    isCrownAreaIntact: true,
    isSidewallCleanNoCuts: true,
    isBeadAreaFreeOfDamage: true,
    isInnerLinerHermetic: true,
    shearographySteelCordApproved: true,
    appliedTreadModelTarget: '',
    estimatedCasingSalvageValue: 0,
    technicalComments: '',
  });

  const [conditions, setConditions] = useState<TireConditionCatalogDto[]>([]);
  const [sizes, setSizes] = useState<TireSizeSpecificationCatalogDto[]>([]);
  const [damageTypes, setDamageTypes] = useState<TireDamageTypeCatalogDto[]>([]);
  const [brands, setBrands] = useState<TireBrandModelCatalogDto[]>([]);
  const [catalogSubTab, setCatalogSubTab] = useState<'conditions' | 'sizes' | 'damages' | 'brands'>('conditions');

  return {
    companyId,
    setCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    summary,
    setSummary,
    rfidPairings,
    setRfidPairings,
    rfidFilter,
    setRfidFilter,
    showPairingModal,
    setShowPairingModal,
    showScanModal,
    setShowScanModal,
    selectedPairingForScan,
    setSelectedPairingForScan,
    pairingForm,
    setPairingForm,
    scanForm,
    setScanForm,
    dismounts,
    setDismounts,
    dismountFilter,
    setDismountFilter,
    showDismountModal,
    setShowDismountModal,
    dismountForm,
    setDismountForm,
    axleWearList,
    setAxleWearList,
    axleFilter,
    setAxleFilter,
    showAxleWearModal,
    setShowAxleWearModal,
    axleWearForm,
    setAxleWearForm,
    casingEvals,
    setCasingEvals,
    casingFilter,
    setCasingFilter,
    showCasingModal,
    setShowCasingModal,
    casingForm,
    setCasingForm,
    conditions,
    setConditions,
    sizes,
    setSizes,
    damageTypes,
    setDamageTypes,
    brands,
    setBrands,
    catalogSubTab,
    setCatalogSubTab
  };
}
