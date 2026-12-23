import { useState, useEffect, useCallback, useMemo } from 'react';
import { Radio, FileText, MapPin, AlertTriangle } from 'lucide-react';
import { api } from '../../api/client';
import {
  TripTrackingControlMasterDto,
  TripTrackingIncidentLogDto,
  TripTrackingDashboardSummaryDto,
  CreateTripTrackingMasterRequest,
  ReportTrackingIncidentRequest,
  ResolveTrackingIncidentRequest,
  IngestGpsPingRequest,
  CloseTripTrackingRequest,
} from '../../types/modular-engine';
import {
  createInitialTrackingForm,
  createInitialIncidentForm,
  createInitialResolveForm,
  createInitialPingForm,
  createInitialCloseForm,
} from './tripTrackingHelpers';

export type TripTrackingTab = 'tower' | 'trips' | 'checkpoints' | 'incidents';

export const useTripTrackingState = (companyId: number) => {
  const [activeTab, setActiveTab] = useState<TripTrackingTab>('tower');
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [summary, setSummary] = useState<TripTrackingDashboardSummaryDto>({
    totalActiveTrips: 0,
    inTransitTrips: 0,
    delayedTrips: 0,
    highRiskOrPanicTrips: 0,
    routeDeviationTrips: 0,
    completedTodayTrips: 0,
    averageFleetSpeedKph: 0,
    onTimeDeliveryPercentage: 0,
  });

  const [trips, setTrips] = useState<TripTrackingControlMasterDto[]>([]);
  const [selectedTrip, setSelectedTrip] = useState<TripTrackingControlMasterDto | null>(null);
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('TODOS');
  const [hasPanicOrCritical, setHasPanicOrCritical] = useState<boolean>(false);
  const [routeDeviationOnly, setRouteDeviationOnly] = useState<boolean>(false);

  // Modals state
  const [showCreateModal, setShowCreateModal] = useState<boolean>(false);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);
  const [showIncidentModal, setShowIncidentModal] = useState<boolean>(false);
  const [showResolveModal, setShowResolveModal] = useState<boolean>(false);
  const [showPingModal, setShowPingModal] = useState<boolean>(false);
  const [showCloseModal, setShowCloseModal] = useState<boolean>(false);
  const [selectedIncident, setSelectedIncident] = useState<TripTrackingIncidentLogDto | null>(null);

  // Forms
  const [createForm, setCreateForm] = useState<CreateTripTrackingMasterRequest>(
    createInitialTrackingForm(companyId)
  );
  const [incidentForm, setIncidentForm] = useState<ReportTrackingIncidentRequest>(
    createInitialIncidentForm()
  );
  const [resolveForm, setResolveForm] = useState<ResolveTrackingIncidentRequest>(
    createInitialResolveForm()
  );
  const [pingForm, setPingForm] = useState<IngestGpsPingRequest>(createInitialPingForm());
  const [closeForm, setCloseForm] = useState<CloseTripTrackingRequest>(createInitialCloseForm());

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const summaryRes = await api.tripTracking.getDashboardSummary();
      setSummary(summaryRes);

      const tripsRes = await api.tripTracking.getActiveTrips(
        1,
        100,
        statusFilter === 'TODOS' ? undefined : statusFilter,
        {
          search: searchTerm || undefined,
          hasPanicOrCritical,
          routeDeviationOnly,
        }
      );
      setTrips(tripsRes.items || []);

      if (selectedTrip) {
        const fresh = tripsRes.items.find((t) => t.id === selectedTrip.id);
        if (fresh) setSelectedTrip(fresh);
      }
    } catch (err: any) {
      setError(err?.message || 'Error al conectar con la Torre de Control.');
    } finally {
      setLoading(false);
    }
  }, [statusFilter, searchTerm, hasPanicOrCritical, routeDeviationOnly, selectedTrip]);

  useEffect(() => {
    loadData();
    setCreateForm((prev) => ({ ...prev, companyId }));
  }, [companyId, statusFilter, hasPanicOrCritical, routeDeviationOnly]);

  const handleCreateTracking = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const res = await api.tripTracking.createTracking({ ...createForm, companyId });
      setSuccessMsg(`Bitácora de seguimiento creada exitosamente con folio: ${res.folio}`);
      setShowCreateModal(false);
      setCreateForm(createInitialTrackingForm(companyId));
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al crear la bitácora de seguimiento.');
    } finally {
      setLoading(false);
    }
  };

  const handleReportIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTrip) return;
    setLoading(true);
    setError(null);
    try {
      await api.tripTracking.reportIncident({
        ...incidentForm,
        masterTrackingId: selectedTrip.id,
      });
      setSuccessMsg('Incidente registrado en la bitácora correctamente.');
      setShowIncidentModal(false);
      await loadData();
      const updated = await api.tripTracking.getById(selectedTrip.id);
      setSelectedTrip(updated);
    } catch (err: any) {
      setError(err?.message || 'Error al registrar el incidente.');
    } finally {
      setLoading(false);
    }
  };

  const handleResolveIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedIncident || !selectedTrip) return;
    setLoading(true);
    setError(null);
    try {
      await api.tripTracking.resolveIncident({
        ...resolveForm,
        incidentId: selectedIncident.id,
      });
      setSuccessMsg('Incidencia resuelta y registrada en el historial de seguridad.');
      setShowResolveModal(false);
      await loadData();
      const updated = await api.tripTracking.getById(selectedTrip.id);
      setSelectedTrip(updated);
    } catch (err: any) {
      setError(err?.message || 'Error al resolver la incidencia.');
    } finally {
      setLoading(false);
    }
  };

  const handleIngestPing = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTrip) return;
    setLoading(true);
    setError(null);
    try {
      await api.tripTracking.ingestGpsPing({ ...pingForm, masterTrackingId: selectedTrip.id });
      setSuccessMsg('Ping satelital telemático procesado y registrado.');
      setShowPingModal(false);
      await loadData();
      const updated = await api.tripTracking.getById(selectedTrip.id);
      setSelectedTrip(updated);
    } catch (err: any) {
      setError(err?.message || 'Error al procesar telemetría satelital.');
    } finally {
      setLoading(false);
    }
  };

  const handleCloseTrip = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTrip) return;
    setLoading(true);
    setError(null);
    try {
      const closed = await api.tripTracking.closeTrip({
        ...closeForm,
        masterTrackingId: selectedTrip.id,
      });
      setSuccessMsg(
        `Viaje cerrado exitosamente con sello digital: ${closed.digitalSealSha256.substring(0, 16)}...`
      );
      setShowCloseModal(false);
      await loadData();
      setSelectedTrip(closed);
    } catch (err: any) {
      setError(err?.message || 'Error al concluir el viaje.');
    } finally {
      setLoading(false);
    }
  };

  const handleRecordArrival = async (checkpointId: number) => {
    if (!selectedTrip) return;
    setLoading(true);
    setError(null);
    try {
      await api.tripTracking.recordCheckpointArrival({
        checkpointId,
        actualArrivalUtc: new Date().toISOString(),
        notes: 'Arribo reportado en Torre de Control',
      });
      setSuccessMsg('Paso por punto de control registrado correctamente.');
      await loadData();
      const updated = await api.tripTracking.getById(selectedTrip.id);
      setSelectedTrip(updated);
    } catch (err: any) {
      setError(err?.message || 'Error al registrar arribo a punto de control.');
    } finally {
      setLoading(false);
    }
  };

  const handleCheckpointOperationState = async (
    trip: TripTrackingControlMasterDto,
    checkpointId: number,
    operationState: 'CARGANDO' | 'DESCARGANDO' | 'COMPLETADO'
  ) => {
    setLoading(true);
    setError(null);
    try {
      await api.tripTracking.updateCheckpointOperationState(checkpointId, operationState);
      setSuccessMsg(`Hito actualizado a estado operativo: ${operationState}.`);
      setSelectedTrip(trip);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al actualizar estado operativo del hito.');
    } finally {
      setLoading(false);
    }
  };

  const handleExportCsv = () => {
    const header = ['Folio', 'Orden', 'Operador', 'Unidad', 'Origen', 'Destino', 'Estatus', 'AvanceKm', 'TotalKm', 'RetrasoMin', 'Panico', 'Desvio'];
    const esc = (v: unknown) => `"${String(v ?? '').replace(/"/g, '""')}"`;
    const rows = trips.map((t) => [
      t.folio, t.assignmentOrderFolio, t.employeeFullName, t.vehicleEconomicNumber,
      t.originCity, t.destinationCity, t.status, t.coveredDistanceKm, t.totalDistanceKm,
      t.delayMinutes, t.panicAlertActive ? 'SI' : 'NO', t.routeDeviationDetected ? 'SI' : 'NO',
    ].map(esc).join(','));
    const csv = '\uFEFF' + [header.map(esc).join(','), ...rows].join('\r\n');
    const blob = new Blob([csv], { type: 'text/csv;charset=utf-8;' });
    const url = URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = `seguimiento_viajes_${new Date().toISOString().slice(0, 10)}.csv`;
    a.click();
    URL.revokeObjectURL(url);
  };

  const filteredTrips = useMemo(() => trips, [trips]);

  const tabItems = useMemo(
    () => [
      { id: 'tower' as const, label: 'Torre de Control (En Vivo)', icon: Radio },
      {
        id: 'trips' as const,
        label: `Bitácoras de Seguimiento (${filteredTrips.length})`,
        icon: FileText,
      },
      { id: 'checkpoints' as const, label: 'Checkpoints & Casetas', icon: MapPin },
      { id: 'incidents' as const, label: 'Alertas & Botón de Pánico', icon: AlertTriangle },
    ],
    [filteredTrips.length]
  );

  return {
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    successMsg,
    setSuccessMsg,
    summary,
    trips,
    selectedTrip,
    setSelectedTrip,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    hasPanicOrCritical,
    setHasPanicOrCritical,
    routeDeviationOnly,
    setRouteDeviationOnly,

    showCreateModal,
    setShowCreateModal,
    showDetailModal,
    setShowDetailModal,
    showIncidentModal,
    setShowIncidentModal,
    showResolveModal,
    setShowResolveModal,
    showPingModal,
    setShowPingModal,
    showCloseModal,
    setShowCloseModal,
    selectedIncident,
    setSelectedIncident,

    createForm,
    setCreateForm,
    incidentForm,
    setIncidentForm,
    resolveForm,
    setResolveForm,
    pingForm,
    setPingForm,
    closeForm,
    setCloseForm,

    loadData,
    handleCreateTracking,
    handleReportIncident,
    handleResolveIncident,
    handleIngestPing,
    handleCloseTrip,
    handleRecordArrival,
    handleCheckpointOperationState,
    handleExportCsv,

    filteredTrips,
    tabItems,
  };
};
