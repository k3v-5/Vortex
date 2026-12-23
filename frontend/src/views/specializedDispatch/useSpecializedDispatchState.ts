import { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import type {
  SpecializedDispatchSummaryDto,
  CreateSpecializedDispatchRequest,
  CreateReturnTripRequest,
  AuthorizeReturnTripRequest,
  CreateSpecialRouteRequest,
  SyncMyScaniaTelemetryRequest,
  ReallocateUnitBaseRequest,
  RegisterUnitRetentionHoldRequest,
  ReleaseUnitHoldRequest,
} from '../../types/modular-engine';

export function useSpecializedDispatchState(initialCompanyId?: number) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());
  const companyId = selectedCompanyId;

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

  const [activeTab, setActiveTab] = useState<string>('despacho_especializado');
  const [loadingSummary, setLoadingSummary] = useState<boolean>(true);
  const [actionLoading, setActionLoading] = useState<boolean>(false);
  const [actionFeedback, setActionFeedback] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [summary, setSummary] = useState<SpecializedDispatchSummaryDto>({
    totalActiveDispatches: 0,
    pendingReverseLogistics: 0,
    unitsHeldAtClients: 0,
    myScaniaSyncedUnits: 0,
    specialRoutesCount: 0,
    totalDemurrageEstimated: 0,
  });

  const [showDispatchModal, setShowDispatchModal] = useState<boolean>(false);
  const [showReturnModal, setShowReturnModal] = useState<boolean>(false);
  const [showAuthorizeReturnModal, setShowAuthorizeReturnModal] = useState<boolean>(false);
  const [showSpecialRouteModal, setShowSpecialRouteModal] = useState<boolean>(false);
  const [showTelemetryModal, setShowTelemetryModal] = useState<boolean>(false);
  const [showReallocationModal, setShowReallocationModal] = useState<boolean>(false);
  const [showRetentionHoldModal, setShowRetentionHoldModal] = useState<boolean>(false);
  const [showReleaseHoldModal, setShowReleaseHoldModal] = useState<boolean>(false);

  const [dispatchForm, setDispatchForm] = useState<CreateSpecializedDispatchRequest>({
    serviceOrderId: 0,
    tripReference: '',
    customerId: 0,
    customerName: '',
    originLocation: '',
    destinationLocation: '',
    dispatchType: 'AGRUPACION',
    vehicleCount: 0,
    unitEconomicNumber: '',
    operatorName: '',
    departureDateUtc: new Date().toISOString().substring(0, 16),
    agreementCode: '',
    notes: '',
  });

  const [returnForm, setReturnForm] = useState<CreateReturnTripRequest>({
    originalServiceOrderId: 0,
    originalTripReference: '',
    customerId: 0,
    customerName: '',
    returnType: 'MERCANCIA',
    originLocation: '',
    destinationLocation: '',
    invertedSegmentsCount: 0,
    totalDistanceKm: 0,
    agreementNumber: '',
    notes: '',
  });

  const [authReturnId, setAuthReturnId] = useState<number>(1);
  const [authReturnForm, setAuthReturnForm] = useState<AuthorizeReturnTripRequest>({
    authorizationCode: '',
    notes: '',
  });

  const [routeForm, setRouteForm] = useState<CreateSpecialRouteRequest>({
    routeCode: '',
    routeName: '',
    baseOriginId: 0,
    baseOriginName: '',
    destinationCity: '',
    totalKilometers: 0,
    estimatedTollCost: 0,
    defaultFuelEfficiencyBenchmark: 2.8,
    roadDifficultyFactor: 1.10,
    notes: '',
    segments: [],
    fuelBenchmarks: [],
  });

  const [telemetryForm, setTelemetryForm] = useState<SyncMyScaniaTelemetryRequest>({
    unitEconomicNumber: '',
    vin: '',
    odometerKm: 0,
    fuelLevelPercentage: 0,
    engineHours: 0,
    totalFuelConsumedLiters: 0,
    activeDtcFaultsCount: 0,
    lastKnownCoordinates: '',
  });

  const [reallocationForm, setReallocationForm] = useState<ReallocateUnitBaseRequest>({
    unitId: 0,
    unitEconomicNumber: '',
    previousBaseId: 0,
    previousBaseName: '',
    targetBaseId: 0,
    targetBaseName: '',
    reason: '',
  });

  const [retentionForm, setRetentionForm] = useState<RegisterUnitRetentionHoldRequest>({
    unitId: 0,
    unitEconomicNumber: '',
    customerId: 0,
    customerName: '',
    destinationFacility: '',
    arrivalAtFacilityUtc: new Date().toISOString().substring(0, 16),
    hoursOnSite: 0,
  });

  const [releaseHoldId, setReleaseHoldId] = useState<number>(1);
  const [releaseHoldForm, setReleaseHoldForm] = useState<ReleaseUnitHoldRequest>({
    releaseNotes: '',
  });

  return {
    selectedCompanyId,
    companyId,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loadingSummary,
    setLoadingSummary,
    actionLoading,
    setActionLoading,
    actionFeedback,
    setActionFeedback,
    summary,
    setSummary,
    showDispatchModal,
    setShowDispatchModal,
    showReturnModal,
    setShowReturnModal,
    showAuthorizeReturnModal,
    setShowAuthorizeReturnModal,
    showSpecialRouteModal,
    setShowSpecialRouteModal,
    showTelemetryModal,
    setShowTelemetryModal,
    showReallocationModal,
    setShowReallocationModal,
    showRetentionHoldModal,
    setShowRetentionHoldModal,
    showReleaseHoldModal,
    setShowReleaseHoldModal,
    dispatchForm,
    setDispatchForm,
    returnForm,
    setReturnForm,
    authReturnId,
    setAuthReturnId,
    authReturnForm,
    setAuthReturnForm,
    routeForm,
    setRouteForm,
    telemetryForm,
    setTelemetryForm,
    reallocationForm,
    setReallocationForm,
    retentionForm,
    setRetentionForm,
    releaseHoldId,
    setReleaseHoldId,
    releaseHoldForm,
    setReleaseHoldForm,
  };
}
