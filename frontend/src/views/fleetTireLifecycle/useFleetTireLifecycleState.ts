import { useState } from 'react';
import {
  FleetTireMasterDto,
  FleetTireAssignmentDto,
  FleetTireInspectionLogDto,
  FleetTireRetreadOrderDto,
  FleetTireScrapRecordDto,
  FleetTireSummaryDto,
  CreateOrUpdateTirePayload,
  AssignTirePayload,
  DismountTirePayload,
  RegisterInspectionPayload,
  CreateRetreadOrderPayload,
  ReceiveRetreadRequest,
  RegisterScrapPayload,
  LookupItem,
} from '../../types/modular-engine';

export type FleetTireLifecycleTab =
  | 'inventory'
  | 'mounted'
  | 'inspections'
  | 'retreads'
  | 'scrap'
  | 'browsers';

export function useFleetTireLifecycleState() {
  const [activeTab, setActiveTab] = useState<FleetTireLifecycleTab>('inventory');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const [summary, setSummary] = useState<FleetTireSummaryDto | null>(null);
  const [tires, setTires] = useState<FleetTireMasterDto[]>([]);
  const [assignments, setAssignments] = useState<FleetTireAssignmentDto[]>([]);
  const [inspections, setInspections] = useState<FleetTireInspectionLogDto[]>([]);
  const [retreads, setRetreads] = useState<FleetTireRetreadOrderDto[]>([]);
  const [scraps, setScraps] = useState<FleetTireScrapRecordDto[]>([]);

  const [tireSearch, setTireSearch] = useState<string>('');
  const [tireStatusFilter, setTireStatusFilter] = useState<string>('ALL');
  const [semaphoreFilter, setSemaphoreFilter] = useState<string>('ALL');
  const [retreadStatusFilter, setRetreadStatusFilter] = useState<string>('ALL');

  const [browserSelection, setBrowserSelection] = useState<string>('brw-almacen-llantas');
  const [selectedLookupKey, setSelectedLookupKey] = useState<string>('');
  const [, setPickedItem] = useState<LookupItem | null>(null);

  const [showTireModal, setShowTireModal] = useState<boolean>(false);
  const [showMountModal, setShowMountModal] = useState<boolean>(false);
  const [showDismountModal, setShowDismountModal] = useState<boolean>(false);
  const [showInspectionModal, setShowInspectionModal] = useState<boolean>(false);
  const [showRetreadModal, setShowRetreadModal] = useState<boolean>(false);
  const [showReceiveRetreadModal, setShowReceiveRetreadModal] = useState<boolean>(false);
  const [showScrapModal, setShowScrapModal] = useState<boolean>(false);

  const [selectedTire, setSelectedTire] = useState<FleetTireMasterDto | null>(null);
  const [selectedAssignment, setSelectedAssignment] = useState<FleetTireAssignmentDto | null>(null);
  const [selectedRetreadOrder, setSelectedRetreadOrder] = useState<FleetTireRetreadOrderDto | null>(null);

  const [tireForm, setTireForm] = useState<CreateOrUpdateTirePayload>({
    tireCode: '',
    serialNumber: '',
    dotCode: '',
    brand: '',
    model: '',
    size: '',
    tireType: '',
    recommendedAxleType: 'TRACCION',
    initialTreadDepthMm: 0,
    targetPressurePsi: 0,
    purchaseCost: 0,
    warehouseLocation: '',
    notes: '',
  });

  const [mountForm, setMountForm] = useState<AssignTirePayload>({
    tireId: 0,
    unitId: 0,
    unitEconomicNumber: '',
    unitType: 'TRACTOCAMION',
    wheelPosition: '',
    mountOdometerKm: 0,
    mountedByWorkerName: '',
  });

  const [dismountForm, setDismountForm] = useState<DismountTirePayload>({
    assignmentId: 0,
    dismountOdometerKm: 0,
    dismountTreadDepthMm: 0,
    dismountReason: '',
    newWarehouseLocation: '',
  });

  const [inspectionForm, setInspectionForm] = useState<RegisterInspectionPayload>({
    tireId: 0,
    unitId: null,
    unitEconomicNumber: '',
    wheelPosition: '',
    unitOdometerKm: 0,
    outerTreadDepthMm: 0,
    centerTreadDepthMm: 0,
    innerTreadDepthMm: 0,
    measuredPressurePsi: 0,
    hasIrregularWear: false,
    hasSidewallCutOrBulge: false,
    damageDescription: '',
    inspectorWorkerName: '',
  });

  const [retreadForm, setRetreadForm] = useState<CreateRetreadOrderPayload>({
    tireId: 0,
    vendorProviderId: 0,
    vendorProviderName: '',
    casingTrackingToken: '',
    repairType: '',
    treadPatternModel: '',
    retreadCostMxn: 0,
    warrantyMonths: 0,
    remarks: '',
  });

  const [receiveRetreadForm, setReceiveRetreadForm] = useState<ReceiveRetreadRequest>({
    newTreadDepthMm: 0,
    passedInspection: false,
    remarks: '',
  });

  const [scrapForm, setScrapForm] = useState<RegisterScrapPayload>({
    tireId: 0,
    technicalScrapReason: '',
    finalTreadDepthMm: 0,
    certifiedInspectorName: '',
    disposalMethod: '',
    notes: '',
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    summary,
    setSummary,
    tires,
    setTires,
    assignments,
    setAssignments,
    inspections,
    setInspections,
    retreads,
    setRetreads,
    scraps,
    setScraps,
    tireSearch,
    setTireSearch,
    tireStatusFilter,
    setTireStatusFilter,
    semaphoreFilter,
    setSemaphoreFilter,
    retreadStatusFilter,
    setRetreadStatusFilter,
    browserSelection,
    setBrowserSelection,
    selectedLookupKey,
    setSelectedLookupKey,
    setPickedItem,
    showTireModal,
    setShowTireModal,
    showMountModal,
    setShowMountModal,
    showDismountModal,
    setShowDismountModal,
    showInspectionModal,
    setShowInspectionModal,
    showRetreadModal,
    setShowRetreadModal,
    showReceiveRetreadModal,
    setShowReceiveRetreadModal,
    showScrapModal,
    setShowScrapModal,
    selectedTire,
    setSelectedTire,
    selectedAssignment,
    setSelectedAssignment,
    selectedRetreadOrder,
    setSelectedRetreadOrder,
    tireForm,
    setTireForm,
    mountForm,
    setMountForm,
    dismountForm,
    setDismountForm,
    inspectionForm,
    setInspectionForm,
    retreadForm,
    setRetreadForm,
    receiveRetreadForm,
    setReceiveRetreadForm,
    scrapForm,
    setScrapForm,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
  };
}
