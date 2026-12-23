import React from 'react';
import { api } from '../../api/client';
import {
  CreateTripInTransitModificationRequest,
  ReopenTripRequest,
  CreateTripScheduleAdjustmentRequest,
  CancelRealArrivalRequest,
  DisperseSupplyToTripRequest,
  CreateTripRequiredSupplyRequest,
  CreateTripMovementTypeRequest,
  CreateTripEmptyConceptRequest,
  ReleaseTripResourceRequest,
  TripInTransitModificationDto,
} from '../../types/modular-engine';

export interface UseTripInTransitOperationsProps {
  actorName: string;
  selectedCompanyId: number;
  modForm: CreateTripInTransitModificationRequest;
  selectedModForAuth: TripInTransitModificationDto | null;
  authReason: string;
  reopenForm: ReopenTripRequest;
  scheduleForm: CreateTripScheduleAdjustmentRequest;
  cancelArrivalForm: CancelRealArrivalRequest;
  dispersionForm: DisperseSupplyToTripRequest;
  supplyForm: CreateTripRequiredSupplyRequest;
  movementForm: CreateTripMovementTypeRequest;
  emptyConceptForm: CreateTripEmptyConceptRequest;
  releaseForm: ReleaseTripResourceRequest;

  setLoading: (loading: boolean) => void;
  setFeedback: (feedback: { type: 'success' | 'error'; message: string } | null) => void;
  setIsModModalOpen: (open: boolean) => void;
  setIsAuthModalOpen: (open: boolean) => void;
  setSelectedModForAuth: (mod: TripInTransitModificationDto | null) => void;
  setAuthReason: (reason: string) => void;
  setIsReopenModalOpen: (open: boolean) => void;
  setIsScheduleModalOpen: (open: boolean) => void;
  setIsCancelArrivalModalOpen: (open: boolean) => void;
  setIsDispersionModalOpen: (open: boolean) => void;
  setIsSupplyModalOpen: (open: boolean) => void;
  setIsMovementModalOpen: (open: boolean) => void;
  setIsEmptyConceptModalOpen: (open: boolean) => void;
  setIsReleaseModalOpen: (open: boolean) => void;

  loadData: (companyId: number) => Promise<void>;
}

export function useTripInTransitOperations(props: UseTripInTransitOperationsProps) {
  const {
    actorName,
    selectedCompanyId,
    modForm,
    selectedModForAuth,
    authReason,
    reopenForm,
    scheduleForm,
    cancelArrivalForm,
    dispersionForm,
    supplyForm,
    movementForm,
    emptyConceptForm,
    releaseForm,
    setLoading,
    setFeedback,
    setIsModModalOpen,
    setIsAuthModalOpen,
    setSelectedModForAuth,
    setAuthReason,
    setIsReopenModalOpen,
    setIsScheduleModalOpen,
    setIsCancelArrivalModalOpen,
    setIsDispersionModalOpen,
    setIsSupplyModalOpen,
    setIsMovementModalOpen,
    setIsEmptyConceptModalOpen,
    setIsReleaseModalOpen,
    loadData,
  } = props;

  const handleRequestModification = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.tripTransitAudit.requestModification({ ...modForm, companyId: selectedCompanyId }, actorName);
      setFeedback({ type: 'success', message: 'Solicitud de modificación de viaje registrada con firma Control.' });
      setIsModModalOpen(false);
      loadData(selectedCompanyId);
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al solicitar modificación de viaje.' });
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorizeModification = async (approve: boolean) => {
    if (!selectedModForAuth) return;
    setLoading(true);
    try {
      await api.tripTransitAudit.authorizeModification({
        modificationId: selectedModForAuth.id,
        approve,
        performedBy: actorName,
        rejectionReason: approve ? undefined : authReason,
      });
      setFeedback({
        type: 'success',
        message: approve ? 'Modificación de viaje autorizada y aplicada a recursos.' : 'Modificación rechazada con bitácora.',
      });
      setIsAuthModalOpen(false);
      setSelectedModForAuth(null);
      setAuthReason('');
      loadData(selectedCompanyId);
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al procesar autorización.' });
    } finally {
      setLoading(false);
    }
  };

  const handleReopenTrip = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.tripTransitAudit.reopenTrip(reopenForm, selectedCompanyId);
      setFeedback({ type: 'success', message: 'Viaje reabierto exitosamente para operaciones en tránsito.' });
      setIsReopenModalOpen(false);
      loadData(selectedCompanyId);
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al reabrir viaje finalizado.' });
    } finally {
      setLoading(false);
    }
  };

  const handleAdjustSchedule = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.tripTransitAudit.adjustSchedule({ ...scheduleForm, companyId: selectedCompanyId }, actorName);
      setFeedback({ type: 'success', message: 'Ajuste de tiempos y notificación de demora registrados.' });
      setIsScheduleModalOpen(false);
      loadData(selectedCompanyId);
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al registrar ajuste de horario.' });
    } finally {
      setLoading(false);
    }
  };

  const handleCancelArrival = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.tripTransitAudit.cancelArrival(cancelArrivalForm, selectedCompanyId);
      setFeedback({ type: 'success', message: 'Cancelación de llegada real aplicada bajo bitácora.' });
      setIsCancelArrivalModalOpen(false);
      loadData(selectedCompanyId);
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al cancelar llegada real.' });
    } finally {
      setLoading(false);
    }
  };

  const handleDisperseSupply = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.tripTransitAudit.disperseSupply({ ...dispersionForm, companyId: selectedCompanyId });
      setFeedback({ type: 'success', message: 'Insumos y sellos de seguridad dispersados al viaje.' });
      setIsDispersionModalOpen(false);
      loadData(selectedCompanyId);
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al dispersar insumos.' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSupply = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.tripTransitAudit.createSupply({ ...supplyForm, companyId: selectedCompanyId }, actorName);
      setFeedback({ type: 'success', message: 'Artículo requerido por viaje registrado en catálogo.' });
      setIsSupplyModalOpen(false);
      loadData(selectedCompanyId);
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al crear artículo requerido.' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateMovementType = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.tripTransitAudit.createMovementType({ ...movementForm, companyId: selectedCompanyId }, actorName);
      setFeedback({ type: 'success', message: 'Tipo de movimiento de viaje creado exitosamente.' });
      setIsMovementModalOpen(false);
      loadData(selectedCompanyId);
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al crear tipo de movimiento.' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateEmptyConcept = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.tripTransitAudit.createEmptyConcept({ ...emptyConceptForm, companyId: selectedCompanyId }, actorName);
      setFeedback({ type: 'success', message: 'Concepto de viaje vacío registrado en catálogo.' });
      setIsEmptyConceptModalOpen(false);
      loadData(selectedCompanyId);
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al crear concepto de viaje.' });
    } finally {
      setLoading(false);
    }
  };

  const handleReleaseResource = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.tripTransitAudit.releaseResource({ ...releaseForm, companyId: selectedCompanyId });
      setFeedback({ type: 'success', message: 'Recurso liberado de viaje activo con sello criptográfico.' });
      setIsReleaseModalOpen(false);
      loadData(selectedCompanyId);
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al liberar recurso de viaje.' });
    } finally {
      setLoading(false);
    }
  };

  return {
    handleRequestModification,
    handleAuthorizeModification,
    handleReopenTrip,
    handleAdjustSchedule,
    handleCancelArrival,
    handleDisperseSupply,
    handleCreateSupply,
    handleCreateMovementType,
    handleCreateEmptyConcept,
    handleReleaseResource,
  };
}
