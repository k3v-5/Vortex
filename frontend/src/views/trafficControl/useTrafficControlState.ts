import { useState, useEffect, useCallback } from 'react';
import { Radio, Navigation, Shuffle, AlertTriangle, Truck, FileCheck } from 'lucide-react';
import { api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  TrafficControlKpiDto,
  TripTrackingLogEntryDto,
  RecordTripTrackingLogRequest,
  MasterTrafficMonitoringItemDto,
  UpdateTrafficMonitoringStatusRequest,
  TripReShipmentConfigurationDto,
  CreateTripReShipmentRequest,
  CompleteTripReShipmentRequest,
} from '../../types/modular-engine';
import {
  createInitialStatusForm,
  createInitialLogForm,
  createInitialReShipmentForm,
  createInitialCompleteForm,
} from './trafficControlHelpers';
import { useTrafficControlOperations } from './useTrafficControlOperations';

export type TrafficControlTab =
  | 'torre_control'
  | 'bitacora_ruta'
  | 'reembarques'
  | 'panel_alertas'
  | 'colocacion_equipo'
  | 'confirmacion_pod';

export const useTrafficControlState = (companyId: number) => {
  const { user } = useAuth();
  const actorName = user?.fullName || user?.username || '';

  const [activeTab, setActiveTab] = useState<TrafficControlTab>('torre_control');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<TrafficControlKpiDto | null>(null);

  // 1. Monitoreo
  const [monitoringItems, setMonitoringItems] = useState<MasterTrafficMonitoringItemDto[]>([]);
  const [showStatusModal, setShowStatusModal] = useState<boolean>(false);
  const [selectedMonitoringItem, setSelectedMonitoringItem] = useState<MasterTrafficMonitoringItemDto | null>(null);
  const [statusForm, setStatusForm] = useState<UpdateTrafficMonitoringStatusRequest>(createInitialStatusForm(companyId));

  // 2. Bitácora
  const [trackingLogs, setTrackingLogs] = useState<TripTrackingLogEntryDto[]>([]);
  const [showLogModal, setShowLogModal] = useState<boolean>(false);
  const [logForm, setLogForm] = useState<RecordTripTrackingLogRequest>(createInitialLogForm(companyId));

  // 3. Reembarques
  const [reShipments, setReShipments] = useState<TripReShipmentConfigurationDto[]>([]);
  const [showReShipmentModal, setShowReShipmentModal] = useState<boolean>(false);
  const [reShipmentForm, setReShipmentForm] = useState<CreateTripReShipmentRequest>(createInitialReShipmentForm(companyId, actorName));
  const [showCompleteModal, setShowCompleteModal] = useState<boolean>(false);
  const [selectedReShipment, setSelectedReShipment] = useState<TripReShipmentConfigurationDto | null>(null);
  const [completeForm, setCompleteForm] = useState<CompleteTripReShipmentRequest>(createInitialCompleteForm(companyId));

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [kpiRes, monRes, logsRes, reRes, alertRes, equipRes, podRes] = await Promise.allSettled([
        api.trafficControl.getKpis(companyId),
        api.trafficControl.getMonitoringItems({ companyId }),
        api.trafficControl.getTrackingLogs({ companyId }),
        api.trafficControl.getReShipments(companyId),
        api.trafficControl.getAlerts({ companyId }),
        api.trafficControl.getEquipmentPlacements(companyId),
        api.trafficControl.getProofOfDelivery(companyId),
      ]);

      if (kpiRes.status === 'fulfilled') setKpis(kpiRes.value);
      if (monRes.status === 'fulfilled') setMonitoringItems(monRes.value);
      if (logsRes.status === 'fulfilled') setTrackingLogs(logsRes.value);
      if (reRes.status === 'fulfilled') setReShipments(reRes.value);
      if (alertRes.status === 'fulfilled') ops.setAlerts(alertRes.value);
      if (equipRes.status === 'fulfilled') ops.setEquipmentPlacements(equipRes.value);
      if (podRes.status === 'fulfilled') ops.setPodDocuments(podRes.value);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos operativos de tráfico');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  const ops = useTrafficControlOperations(companyId, actorName, loadData, setError);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleOpenStatusModal = (item: MasterTrafficMonitoringItemDto) => {
    setSelectedMonitoringItem(item);
    setStatusForm({
      id: item.id,
      companyId: item.companyId,
      currentStatus: item.currentStatus,
      delayMinutes: item.delayMinutes,
      lastReportLocation: item.lastReportLocation,
      progressPercent: item.progressPercent,
      isPanicTriggered: item.isPanicTriggered,
    });
    setShowStatusModal(true);
  };

  const handleUpdateStatus = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedMonitoringItem) return;
    setError(null);
    try {
      await api.trafficControl.updateMonitoringStatus(selectedMonitoringItem.id, statusForm, companyId);
      setShowStatusModal(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al actualizar estatus de viaje');
    }
  };

  const handleCreateLog = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    try {
      await api.trafficControl.recordTrackingLog(logForm, companyId);
      setShowLogModal(false);
      setLogForm(createInitialLogForm(companyId));
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar evento de bitácora');
    }
  };

  const handleCreateReShipment = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    try {
      await api.trafficControl.createReShipment(reShipmentForm, companyId);
      setShowReShipmentModal(false);
      setReShipmentForm(createInitialReShipmentForm(companyId, actorName));
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al crear reembarque');
    }
  };

  const handleOpenCompleteModal = (item: TripReShipmentConfigurationDto) => {
    setSelectedReShipment(item);
    setCompleteForm({
      id: item.id,
      companyId: item.companyId,
      newAssignmentOrderId: undefined,
      newTripFolio: `${item.originalTripFolio}-RE`,
      completedByNotes: '',
    });
    setShowCompleteModal(true);
  };

  const handleCompleteReShipment = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedReShipment) return;
    setError(null);
    try {
      await api.trafficControl.completeReShipment(selectedReShipment.id, completeForm, companyId);
      setShowCompleteModal(false);
      loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al completar reembarque');
    }
  };

  const tabsConfig = [
    {
      id: 'torre_control' as const,
      label: 'Torre de Control Master',
      icon: Radio,
      badge: monitoringItems.length > 0 ? String(monitoringItems.length) : undefined,
    },
    {
      id: 'bitacora_ruta' as const,
      label: 'Bitácora y Telemetría',
      icon: Navigation,
      badge: trackingLogs.length > 0 ? String(trackingLogs.length) : undefined,
    },
    {
      id: 'reembarques' as const,
      label: 'Reembarques y Transbordos',
      icon: Shuffle,
      badge: reShipments.length > 0 ? String(reShipments.length) : undefined,
    },
    {
      id: 'panel_alertas' as const,
      label: 'Panel de Alertas Operativas',
      icon: AlertTriangle,
      badge: ops.alerts.filter((a) => !a.isResolved).length > 0 ? String(ops.alerts.filter((a) => !a.isResolved).length) : undefined,
    },
    {
      id: 'colocacion_equipo' as const,
      label: 'Colocación en Patios',
      icon: Truck,
      badge: ops.equipmentPlacements.length > 0 ? String(ops.equipmentPlacements.length) : undefined,
    },
    {
      id: 'confirmacion_pod' as const,
      label: 'Evidencias y POD',
      icon: FileCheck,
      badge: ops.podDocuments.length > 0 ? String(ops.podDocuments.length) : undefined,
    },
  ];

  return {
    activeTab,
    setActiveTab,
    loading,
    error,
    setError,
    kpis,
    loadData,
    tabsConfig,

    // Monitoreo
    monitoringItems,
    showStatusModal,
    setShowStatusModal,
    selectedMonitoringItem,
    statusForm,
    setStatusForm,
    handleOpenStatusModal,
    handleUpdateStatus,

    // Bitácora
    trackingLogs,
    showLogModal,
    setShowLogModal,
    logForm,
    setLogForm,
    handleCreateLog,

    // Reembarques
    reShipments,
    showReShipmentModal,
    setShowReShipmentModal,
    reShipmentForm,
    setReShipmentForm,
    handleCreateReShipment,
    showCompleteModal,
    setShowCompleteModal,
    selectedReShipment,
    completeForm,
    setCompleteForm,
    handleOpenCompleteModal,
    handleCompleteReShipment,

    // Alertas, Colocación y POD provistos por ops
    ...ops,
  };
};
