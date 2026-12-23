import React from 'react';
import { api } from '../../api/client';
import type {
  TripOperationalIncidentDto,
  CreateTripOperationalIncidentDto,
  UpdateTripOperationalIncidentStatusDto,
  ResolveTripOperationalIncidentDto,
  CreateCustomerIncidentNotificationDto,
  AcknowledgeCustomerNotificationDto,
  CreateCustomerSlaIncidentDto,
  CreateTripIncidentTypeCatalogDto,
} from '../../types/modular-engine';

export interface UseTripIncidentsOperationsProps {
  selectedCompanyId: number;
  incidentForm: CreateTripOperationalIncidentDto;
  statusForm: UpdateTripOperationalIncidentStatusDto;
  resolveForm: ResolveTripOperationalIncidentDto;
  notifForm: CreateCustomerIncidentNotificationDto;
  ackForm: AcknowledgeCustomerNotificationDto;
  slaForm: CreateCustomerSlaIncidentDto;
  typeForm: CreateTripIncidentTypeCatalogDto;
  selectedIncident: TripOperationalIncidentDto | null;

  setLoading: (loading: boolean) => void;
  setError: (err: string | null) => void;
  setSuccessMessage: (msg: string | null) => void;
  setShowCreateIncidentModal: (open: boolean) => void;
  setShowStatusModal: (open: boolean) => void;
  setShowResolveModal: (open: boolean) => void;
  setShowNotifModal: (open: boolean) => void;
  setShowAckModal: (open: boolean) => void;
  setShowSlaModal: (open: boolean) => void;
  setShowTypeModal: (open: boolean) => void;
  setSelectedIncident: (item: TripOperationalIncidentDto | null) => void;

  loadData: () => Promise<void>;
}

export function useTripIncidentsOperations(props: UseTripIncidentsOperationsProps) {
  const {
    selectedCompanyId,
    incidentForm,
    statusForm,
    resolveForm,
    notifForm,
    ackForm,
    slaForm,
    typeForm,
    selectedIncident,
    setLoading,
    setError,
    setSuccessMessage,
    setShowCreateIncidentModal,
    setShowStatusModal,
    setShowResolveModal,
    setShowNotifModal,
    setShowAckModal,
    setShowSlaModal,
    setShowTypeModal,
    setSelectedIncident,
    loadData,
  } = props;

  const handleCreateIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      await api.createTripOperationalIncident(incidentForm, selectedCompanyId);
      setSuccessMessage('Incidencia operativa registrada y evaluada contra matriz de severidad.');
      setShowCreateIncidentModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar incidencia operativa.');
    } finally {
      setLoading(false);
    }
  };

  const handleUpdateStatus = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedIncident) return;
    setLoading(true);
    setError(null);
    try {
      await api.updateTripIncidentStatus(
        { ...statusForm, incidentId: selectedIncident.id },
        selectedCompanyId
      );
      setSuccessMessage(`Estatus de incidencia ${selectedIncident.incidentFolio} actualizado.`);
      setShowStatusModal(false);
      setSelectedIncident(null);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al actualizar estatus de incidencia.');
    } finally {
      setLoading(false);
    }
  };

  const handleResolveIncident = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedIncident) return;
    setLoading(true);
    setError(null);
    try {
      await api.resolveTripOperationalIncident(
        { ...resolveForm, incidentId: selectedIncident.id },
        selectedCompanyId
      );
      setSuccessMessage(`Incidencia ${selectedIncident.incidentFolio} resuelta y cerrada formalmente.`);
      setShowResolveModal(false);
      setSelectedIncident(null);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al resolver incidencia operativa.');
    } finally {
      setLoading(false);
    }
  };

  const handleSendNotification = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      await api.createCustomerIncidentNotification(notifForm, selectedCompanyId);
      setSuccessMessage(`Minuta de notificación formal enviada a cliente ${notifForm.customerName}.`);
      setShowNotifModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al emitir notificación formal a cliente.');
    } finally {
      setLoading(false);
    }
  };

  const handleAcknowledgeNotification = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      await api.acknowledgeCustomerIncidentNotification(ackForm, selectedCompanyId);
      setSuccessMessage('Acuse formal de notificación registrado exitosamente.');
      setShowAckModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar acuse de cliente.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSla = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      await api.createCustomerIncidentSla(slaForm, selectedCompanyId);
      setSuccessMessage(`Acuerdo de nivel de servicio (SLA) registrado para ${slaForm.customerName}.`);
      setShowSlaModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar acuerdo SLA.');
    } finally {
      setLoading(false);
    }
  };

  const handleCalculatePenalty = async (incident: TripOperationalIncidentDto) => {
    setLoading(true);
    setError(null);
    try {
      const penalty = await api.calculateTripIncidentPenalty(incident.id, selectedCompanyId);
      setSuccessMessage(
        `Penalización calculada para ${incident.incidentFolio}: $${penalty.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN`
      );
    } catch (err: any) {
      setError(err?.message || 'Error al calcular penalización por demora SLA.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateType = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      await api.createTripIncidentTypeCatalog(typeForm, selectedCompanyId);
      setSuccessMessage(`Tipo de incidencia ${typeForm.typeCode} agregado al catálogo.`);
      setShowTypeModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar tipo de incidencia.');
    } finally {
      setLoading(false);
    }
  };

  return {
    handleCreateIncident,
    handleUpdateStatus,
    handleResolveIncident,
    handleSendNotification,
    handleAcknowledgeNotification,
    handleCreateSla,
    handleCalculatePenalty,
    handleCreateType,
  };
}
