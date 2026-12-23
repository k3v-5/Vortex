import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import type {
  TireLifecycleMetricsDto,
  CreateTireMasterRequest,
  TireLifecycleMountRequest,
  UnmountTireRequest,
  RecordTireLifecycleInspectionRequest,
  CreateRetreadOrderRequest,
  ReceiveRetreadOrderRequest,
  ScrapTireRequest,
  DualPairingCheckRequest,
  DualPairingCheckResult
} from '../../types/modular-engine';

export function useTireLifecycleAndRetreadState(initialCompanyId: number = getActiveCompanyId()) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<string>('almacen');
  const [metrics, setMetrics] = useState<TireLifecycleMetricsDto | null>(null);
  const [loadingMetrics, setLoadingMetrics] = useState<boolean>(true);
  const [errorMetrics, setErrorMetrics] = useState<string | null>(null);
  const [refreshKey, setRefreshKey] = useState<number>(0);

  const [showCreateModal, setShowCreateModal] = useState<boolean>(false);
  const [showMountModal, setShowMountModal] = useState<boolean>(false);
  const [showUnmountModal, setShowUnmountModal] = useState<boolean>(false);
  const [showInspectionModal, setShowInspectionModal] = useState<boolean>(false);
  const [showRetreadModal, setShowRetreadModal] = useState<boolean>(false);
  const [showReceiveRetreadModal, setShowReceiveRetreadModal] = useState<boolean>(false);
  const [showDualCheckModal, setShowDualCheckModal] = useState<boolean>(false);
  const [showScrapModal, setShowScrapModal] = useState<boolean>(false);

  const [savingAction, setSavingAction] = useState<boolean>(false);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const [createForm, setCreateForm] = useState<CreateTireMasterRequest>({
    economicNumber: '',
    serialNumber: '',
    dotCode: '',
    brandId: 0,
    brandName: '',
    modelId: 0,
    modelName: '',
    sizeId: 0,
    sizeName: '',
    tireType: '',
    treadPatternType: 'TRACCION',
    originalTreadDepthMm: 18.0,
    currentPressurePsi: 0,
    warehouseId: 0,
    warehouseName: '',
    totalCost: 0
  });

  const [mountForm, setMountForm] = useState<TireLifecycleMountRequest>({
    tireId: 0,
    unitId: 0,
    unitEconomicNumber: '',
    positionCode: '',
    axleNumber: 1,
    isDualPosition: false,
    dualMateTireId: null,
    dualMateEconomicNumber: '',
    mountOdometerKm: 0,
    mountTreadDepthMm: 18.0
  });

  const [unmountForm, setUnmountForm] = useState<UnmountTireRequest>({
    mountId: 0,
    unmountOdometerKm: 0,
    unmountTreadDepthMm: 0,
    unmountReason: '',
    targetWarehouseId: 0,
    targetWarehouseName: ''
  });

  const [inspectionForm, setInspectionForm] = useState<RecordTireLifecycleInspectionRequest>({
    tireId: 0,
    unitId: undefined,
    unitEconomicNumber: '',
    positionCode: '',
    pressurePsi: 0,
    depthInternalMm: 12.0,
    depthCenterMm: 12.0,
    depthExternalMm: 12.0,
    hasDamage: false,
    damageTypeId: null,
    damageNotes: '',
    inspectorName: ''
  });

  const [retreadForm, setRetreadForm] = useState<CreateRetreadOrderRequest>({
    tireId: 0,
    cascoQualityRating: 'EXCELENTE',
    retreadProviderId: 0,
    retreadProviderName: '',
    retreadTreadPattern: '',
    estimatedCost: 0,
    warrantyMonths: 12,
    notes: ''
  });

  const [receiveRetreadForm, setReceiveRetreadForm] = useState<ReceiveRetreadOrderRequest>({
    orderId: 0,
    actualCost: 0,
    appliedDepthMm: 16.0,
    notes: ''
  });

  const [dualCheckForm, setDualCheckForm] = useState<DualPairingCheckRequest>({
    tire1Id: 0,
    tire2Id: 0
  });
  const [dualCheckResult, setDualCheckResult] = useState<DualPairingCheckResult | null>(null);

  const [scrapForm, setScrapForm] = useState<ScrapTireRequest>({
    tireId: 0,
    finalKilometers: 0,
    finalDepthMm: 0,
    disposalReason: '',
    damageTypeId: null,
    damageDescription: '',
    authorizedBy: '',
    scrapValueRecovered: 0,
    environmentalCertificateFolio: ''
  });

  return {
    selectedCompanyId,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    metrics,
    setMetrics,
    loadingMetrics,
    setLoadingMetrics,
    errorMetrics,
    setErrorMetrics,
    refreshKey,
    setRefreshKey,
    showCreateModal,
    setShowCreateModal,
    showMountModal,
    setShowMountModal,
    showUnmountModal,
    setShowUnmountModal,
    showInspectionModal,
    setShowInspectionModal,
    showRetreadModal,
    setShowRetreadModal,
    showReceiveRetreadModal,
    setShowReceiveRetreadModal,
    showDualCheckModal,
    setShowDualCheckModal,
    showScrapModal,
    setShowScrapModal,
    savingAction,
    setSavingAction,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    createForm,
    setCreateForm,
    mountForm,
    setMountForm,
    unmountForm,
    setUnmountForm,
    inspectionForm,
    setInspectionForm,
    retreadForm,
    setRetreadForm,
    receiveRetreadForm,
    setReceiveRetreadForm,
    dualCheckForm,
    setDualCheckForm,
    dualCheckResult,
    setDualCheckResult,
    scrapForm,
    setScrapForm
  };
}
