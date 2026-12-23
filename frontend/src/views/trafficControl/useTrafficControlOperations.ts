import { useState } from 'react';
import { api } from '../../api/client';
import {
  TripOperationalAlertDto,
  TriggerTripAlertRequest,
  ResolveTrafficAlertRequest,
  FleetEquipmentPlacementDto,
  CreateFleetEquipmentPlacementRequest,
  TripProofOfDeliveryDocumentDto,
  SubmitTripProofOfDeliveryRequest,
  AuditProofOfDeliveryRequest,
} from '../../types/modular-engine';
import {
  createInitialAlertForm,
  createInitialResolveForm,
  createInitialPlacementForm,
  createInitialPodForm,
  createInitialAuditForm,
} from './trafficControlHelpers';

export const useTrafficControlOperations = (
  companyId: number,
  actorName: string,
  loadData: () => Promise<void>,
  setError?: (err: string | null) => void,
) => {
  // 4. Alertas
  const [alerts, setAlerts] = useState<TripOperationalAlertDto[]>([]);
  const [showAlertModal, setShowAlertModal] = useState<boolean>(false);
  const [alertForm, setAlertForm] = useState<TriggerTripAlertRequest>(createInitialAlertForm(companyId));
  const [showResolveModal, setShowResolveModal] = useState<boolean>(false);
  const [selectedAlert, setSelectedAlert] = useState<TripOperationalAlertDto | null>(null);
  const [resolveForm, setResolveForm] = useState<ResolveTrafficAlertRequest>(createInitialResolveForm(companyId, actorName));

  // 5. Colocación
  const [equipmentPlacements, setEquipmentPlacements] = useState<FleetEquipmentPlacementDto[]>([]);
  const [showPlacementModal, setShowPlacementModal] = useState<boolean>(false);
  const [placementForm, setPlacementForm] = useState<CreateFleetEquipmentPlacementRequest>(createInitialPlacementForm(companyId));

  // 6. POD
  const [podDocuments, setPodDocuments] = useState<TripProofOfDeliveryDocumentDto[]>([]);
  const [showPodModal, setShowPodModal] = useState<boolean>(false);
  const [podForm, setPodForm] = useState<SubmitTripProofOfDeliveryRequest>(createInitialPodForm(companyId));
  const [showAuditModal, setShowAuditModal] = useState<boolean>(false);
  const [selectedPod, setSelectedPod] = useState<TripProofOfDeliveryDocumentDto | null>(null);
  const [auditForm, setAuditForm] = useState<AuditProofOfDeliveryRequest>(createInitialAuditForm(companyId, actorName));

  const handleTriggerAlert = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.trafficControl.triggerAlert(alertForm, companyId);
      setShowAlertModal(false);
      setAlertForm(createInitialAlertForm(companyId));
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al generar alerta operativa');
    }
  };

  const handleAcknowledgeAlert = async (alertId: number) => {
    setError?.(null);
    try {
      await api.trafficControl.acknowledgeAlert(
        alertId,
        { id: alertId, companyId, acknowledgedBy: actorName },
        companyId
      );
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al atender alerta');
    }
  };

  const handleOpenResolveModal = (alertItem: TripOperationalAlertDto) => {
    setSelectedAlert(alertItem);
    setResolveForm({
      id: alertItem.id,
      companyId: alertItem.companyId,
      resolvedBy: actorName,
      resolutionNotes: '',
    });
    setShowResolveModal(true);
  };

  const handleResolveAlert = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAlert) return;
    setError?.(null);
    try {
      await api.trafficControl.resolveAlert(selectedAlert.id, resolveForm, companyId);
      setShowResolveModal(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al resolver alerta');
    }
  };

  const handleCreatePlacement = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.trafficControl.createEquipmentPlacement(placementForm, companyId);
      setShowPlacementModal(false);
      setPlacementForm(createInitialPlacementForm(companyId));
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar colocación de equipo');
    }
  };

  const handleUpdatePlacementStatus = async (placementId: number, newStatus: string) => {
    setError?.(null);
    try {
      await api.trafficControl.updateEquipmentPlacementStatus(
        placementId,
        {
          id: placementId,
          companyId,
          status: newStatus,
          observations: `Transición a ${newStatus} desde panel operativo`,
        },
        companyId
      );
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al actualizar colocación');
    }
  };

  const handleSubmitPod = async (e: React.FormEvent) => {
    e.preventDefault();
    setError?.(null);
    try {
      await api.trafficControl.submitProofOfDelivery(podForm, companyId);
      setShowPodModal(false);
      setPodForm(createInitialPodForm(companyId));
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al subir comprobante POD');
    }
  };

  const handleOpenAuditModal = (pod: TripProofOfDeliveryDocumentDto) => {
    setSelectedPod(pod);
    setAuditForm({
      id: pod.id,
      companyId: pod.companyId,
      validationStatus: 'APROBADO',
      auditedBy: actorName,
      auditNotes: '',
    });
    setShowAuditModal(true);
  };

  const handleAuditPod = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedPod) return;
    setError?.(null);
    try {
      await api.trafficControl.auditProofOfDelivery(selectedPod.id, auditForm, companyId);
      setShowAuditModal(false);
      loadData();
    } catch (err: unknown) {
      setError?.(err instanceof Error ? err.message : 'Error al auditar documento POD');
    }
  };

  return {
    alerts,
    setAlerts,
    showAlertModal,
    setShowAlertModal,
    alertForm,
    setAlertForm,
    handleTriggerAlert,
    handleAcknowledgeAlert,
    showResolveModal,
    setShowResolveModal,
    selectedAlert,
    resolveForm,
    setResolveForm,
    handleOpenResolveModal,
    handleResolveAlert,

    equipmentPlacements,
    setEquipmentPlacements,
    showPlacementModal,
    setShowPlacementModal,
    placementForm,
    setPlacementForm,
    handleCreatePlacement,
    handleUpdatePlacementStatus,

    podDocuments,
    setPodDocuments,
    showPodModal,
    setShowPodModal,
    podForm,
    setPodForm,
    handleSubmitPod,
    showAuditModal,
    setShowAuditModal,
    selectedPod,
    auditForm,
    setAuditForm,
    handleOpenAuditModal,
    handleAuditPod,
  };
};
