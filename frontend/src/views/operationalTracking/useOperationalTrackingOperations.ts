import React, { useState, useEffect, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  TripLogDto,
  TripLogDetailDto,
  OperationalTrackingSummaryDto,
  CreateTripLogPayload,
  AddTripCheckpointPayload,
  AddTripObservationPayload,
  RecordRouteDeviationPayload,
  TruncateRoutePayload,
  FinishRoutePayload,
} from '../../types/modular-engine';
import { OperationalTrackingTab } from './types';

export function useOperationalTrackingOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const [companyId, setCompanyId] = useState<number>(propCompanyId || getActiveCompanyId() || 1);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(
    () =>
      availableCompanies.map((c) => ({
        value: String(c.id),
        label: c.name,
      })),
    [availableCompanies]
  );

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    void switchCompany(newCompanyId);
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== companyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  useEffect(() => {
    setActiveCompanyId(companyId);
  }, [companyId]);

  const [activeTab, setActiveTab] = useState<OperationalTrackingTab>('active-trips');
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');
  const [refrigeratedOnly, setRefrigeratedOnly] = useState<boolean>(false);

  const [loading, setLoading] = useState<boolean>(true);
  const [trips, setTrips] = useState<TripLogDto[]>([]);
  const [summary, setSummary] = useState<OperationalTrackingSummaryDto | null>(null);
  const [selectedTripDetail, setSelectedTripDetail] = useState<TripLogDetailDto | null>(null);
  const [loadingDetail, setLoadingDetail] = useState<boolean>(false);

  const [selectedBrowserKey, setSelectedBrowserKey] = useState<string>('detalle-seguimiento');
  const [selectedLookupKey, setSelectedLookupKey] = useState<string>('');
  const [lookupResult, setLookupResult] = useState<string>('');

  const [isCreateTripModalOpen, setIsCreateTripModalOpen] = useState(false);
  const [isCheckpointModalOpen, setIsCheckpointModalOpen] = useState(false);
  const [isObservationModalOpen, setIsObservationModalOpen] = useState(false);
  const [isDeviationModalOpen, setIsDeviationModalOpen] = useState(false);
  const [isFinishModalOpen, setIsFinishModalOpen] = useState(false);
  const [isTruncateModalOpen, setIsTruncateModalOpen] = useState(false);
  const [isDetailModalOpen, setIsDetailModalOpen] = useState(false);

  const [targetTripId, setTargetTripId] = useState<number | null>(null);
  const [actionSuccessMessage, setActionSuccessMessage] = useState<string | null>(null);
  const [actionErrorMessage, setActionErrorMessage] = useState<string | null>(null);

  const [createTripForm, setCreateTripForm] = useState<CreateTripLogPayload>({
    assignmentOrderId: 0,
    unitId: 0,
    unitEconomicNumber: '',
    trailer1Plate: '',
    trailer2Plate: '',
    dollyPlate: '',
    operatorEmployeeId: 0,
    operatorName: '',
    routeId: 0,
    routeName: '',
    originName: '',
    destinationName: '',
    plannedStartUtc: new Date().toISOString().substring(0, 16),
    plannedEndUtc: new Date(Date.now() + 86400000).toISOString().substring(0, 16),
    isRefrigerated: false,
    reeferSetpointCelsius: undefined,
    initialOdometerKm: 0,
    comments: '',
  });

  const [checkpointForm, setCheckpointForm] = useState<AddTripCheckpointPayload>({
    checkpointSequence: 1,
    locationName: '',
    checkpointType: 'CASETA',
    plannedArrivalUtc: new Date().toISOString().substring(0, 16),
    actualArrivalUtc: new Date().toISOString().substring(0, 16),
    odometerAtCheckpointKm: 0,
    temperatureAtCheckpointCelsius: undefined,
    status: 'CONFIRMADO',
    notes: '',
    user: '',
  });

  const [observationForm, setObservationForm] = useState<AddTripObservationPayload>({
    observationType: 'TRAFICO',
    observationText: '',
    recordedBy: '',
    urgencyLevel: 'MEDIA',
    latitude: 20.3542,
    longitude: -99.9821,
  });

  const [deviationForm, setDeviationForm] = useState<RecordRouteDeviationPayload>({
    reason: '',
    latitude: 20.4125,
    longitude: -100.1245,
    deviationKm: 0,
    isAuthorized: true,
    authorizedBy: '',
  });

  const [finishForm, setFinishForm] = useState<FinishRoutePayload>({
    finalOdometerKm: 0,
    user: '',
  });

  const [truncateForm, setTruncateForm] = useState<TruncateRoutePayload>({
    reason: '',
    user: '',
  });

  const loadData = async () => {
    try {
      setLoading(true);
      setActionErrorMessage(null);
      const queryStatus = statusFilter === 'TODOS' ? undefined : statusFilter;
      const [tripsData, summaryData] = await Promise.all([
        api.operationalTracking.getTrips(queryStatus, refrigeratedOnly ? true : undefined, companyId),
        api.operationalTracking.getSummary(companyId),
      ]);
      setTrips(Array.isArray(tripsData) ? tripsData : []);
      setSummary(summaryData ?? null);
    } catch (err: any) {
      setActionErrorMessage(err.message || 'Error al conectar con la torre de control de seguimiento');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [statusFilter, refrigeratedOnly, companyId]);

  const handleViewDetail = async (tripId: number) => {
    try {
      setLoadingDetail(true);
      const detail = await api.operationalTracking.getTripDetail(tripId, companyId);
      setSelectedTripDetail(detail);
      setIsDetailModalOpen(true);
    } catch (err: any) {
      setActionErrorMessage(err.message || 'Error al cargar el detalle de la bitácora de viaje');
    } finally {
      setLoadingDetail(false);
    }
  };

  const handleCreateTrip = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.operationalTracking.createTrip(createTripForm, companyId);
      setIsCreateTripModalOpen(false);
      setActionSuccessMessage('Bitácora de viaje registrada exitosamente');
      loadData();
    } catch (err: any) {
      setActionErrorMessage(err.message || 'Error al crear la bitácora de viaje');
    }
  };

  const handleAddCheckpoint = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetTripId) return;
    try {
      await api.operationalTracking.addCheckpoint(targetTripId, checkpointForm, companyId);
      setIsCheckpointModalOpen(false);
      setActionSuccessMessage('Escala / Checkpoint registrado exitosamente');
      loadData();
      if (selectedTripDetail && selectedTripDetail.trip.id === targetTripId) {
        handleViewDetail(targetTripId);
      }
    } catch (err: any) {
      setActionErrorMessage(err.message || 'Error al registrar la escala de viaje');
    }
  };

  const handleAddObservation = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetTripId) return;
    try {
      await api.operationalTracking.addObservation(targetTripId, observationForm, companyId);
      setIsObservationModalOpen(false);
      setActionSuccessMessage('Observación de seguimiento registrada');
      loadData();
    } catch (err: any) {
      setActionErrorMessage(err.message || 'Error al agregar la observación');
    }
  };

  const handleRecordDeviation = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetTripId) return;
    try {
      await api.operationalTracking.recordDeviation(targetTripId, deviationForm, companyId);
      setIsDeviationModalOpen(false);
      setActionSuccessMessage('Desvío de ruta asentado en bitácora');
      loadData();
    } catch (err: any) {
      setActionErrorMessage(err.message || 'Error al registrar el desvío');
    }
  };

  const handleConfirmLoad = async (tripId: number) => {
    try {
      await api.operationalTracking.confirmLoading(tripId, 'supervisor_logistica', companyId);
      setActionSuccessMessage(`Estatus actualizado a CARGANDO para el viaje #${tripId}`);
      loadData();
    } catch (err: any) {
      setActionErrorMessage(err.message || 'Error al confirmar inicio de carga');
    }
  };

  const handleConfirmUnload = async (tripId: number) => {
    try {
      await api.operationalTracking.confirmUnloading(tripId, 'supervisor_logistica', companyId);
      setActionSuccessMessage(`Estatus actualizado a DESCARGANDO para el viaje #${tripId}`);
      loadData();
    } catch (err: any) {
      setActionErrorMessage(err.message || 'Error al confirmar inicio de descarga');
    }
  };

  const handleFinishRoute = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetTripId) return;
    try {
      await api.operationalTracking.finishRoute(targetTripId, finishForm, companyId);
      setIsFinishModalOpen(false);
      setActionSuccessMessage(`Viaje #${targetTripId} concluido exitosamente`);
      loadData();
    } catch (err: any) {
      setActionErrorMessage(err.message || 'Error al concluir el viaje');
    }
  };

  const handleTruncateRoute = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetTripId) return;
    try {
      await api.operationalTracking.truncateRoute(targetTripId, truncateForm, companyId);
      setIsTruncateModalOpen(false);
      setActionSuccessMessage(`Viaje #${targetTripId} marcado como TRUNCADO`);
      loadData();
    } catch (err: any) {
      setActionErrorMessage(err.message || 'Error al truncar el viaje');
    }
  };

  return {
    companyId,
    isPlatformOwner,
    companyOptions,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    statusFilter,
    setStatusFilter,
    refrigeratedOnly,
    setRefrigeratedOnly,
    loading,
    trips,
    summary,
    selectedTripDetail,
    loadingDetail,
    selectedBrowserKey,
    setSelectedBrowserKey,
    selectedLookupKey,
    setSelectedLookupKey,
    lookupResult,
    setLookupResult,
    isCreateTripModalOpen,
    setIsCreateTripModalOpen,
    isCheckpointModalOpen,
    setIsCheckpointModalOpen,
    isObservationModalOpen,
    setIsObservationModalOpen,
    isDeviationModalOpen,
    setIsDeviationModalOpen,
    isFinishModalOpen,
    setIsFinishModalOpen,
    isTruncateModalOpen,
    setIsTruncateModalOpen,
    isDetailModalOpen,
    setIsDetailModalOpen,
    targetTripId,
    setTargetTripId,
    actionSuccessMessage,
    setActionSuccessMessage,
    actionErrorMessage,
    setActionErrorMessage,
    createTripForm,
    setCreateTripForm,
    checkpointForm,
    setCheckpointForm,
    observationForm,
    setObservationForm,
    deviationForm,
    setDeviationForm,
    finishForm,
    setFinishForm,
    truncateForm,
    setTruncateForm,
    loadData,
    handleViewDetail,
    handleCreateTrip,
    handleAddCheckpoint,
    handleAddObservation,
    handleRecordDeviation,
    handleConfirmLoad,
    handleConfirmUnload,
    handleFinishRoute,
    handleTruncateRoute,
  };
}
