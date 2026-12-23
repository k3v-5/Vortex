import { useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import type { useSpecializedDispatchState } from './useSpecializedDispatchState';

export function useSpecializedDispatchOperations(state: ReturnType<typeof useSpecializedDispatchState>) {
  const {
    companyId,
    setLoadingSummary,
    setSummary,
    setActionLoading,
    setActionFeedback,
    setShowDispatchModal,
    setShowReturnModal,
    setShowAuthorizeReturnModal,
    setShowSpecialRouteModal,
    setShowTelemetryModal,
    setShowReallocationModal,
    setShowRetentionHoldModal,
    setShowReleaseHoldModal,
    dispatchForm,
    returnForm,
    authReturnId,
    authReturnForm,
    routeForm,
    telemetryForm,
    reallocationForm,
    retentionForm,
    releaseHoldId,
    releaseHoldForm,
  } = state;

  const loadSummary = useCallback(async () => {
    try {
      setLoadingSummary(true);
      const res = await api.specializedDispatch.getSummary(companyId);
      setSummary(res);
    } catch {
      // Handled silently for initial background load
    } finally {
      setLoadingSummary(false);
    }
  }, [companyId, setLoadingSummary, setSummary]);

  useEffect(() => {
    loadSummary();
  }, [loadSummary]);

  const handleCreateDispatch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.specializedDispatch.createDispatch(dispatchForm, companyId);
      setActionFeedback({ message: 'Orden de despacho especializada programada exitosamente.', type: 'success' });
      setShowDispatchModal(false);
      loadSummary();
    } catch (err: unknown) {
      setActionFeedback({ message: err instanceof Error ? err.message : 'Error al programar despacho.', type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateReturn = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.specializedDispatch.createReturnTrip(returnForm, companyId);
      setActionFeedback({ message: 'Orden de retorno y logística inversa creada exitosamente.', type: 'success' });
      setShowReturnModal(false);
      loadSummary();
    } catch (err: unknown) {
      setActionFeedback({ message: err instanceof Error ? err.message : 'Error al crear retorno.', type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleAuthorizeReturn = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.specializedDispatch.authorizeReturnTrip(authReturnId, authReturnForm, companyId);
      setActionFeedback({ message: 'Orden de retorno autorizada con código de supervisor.', type: 'success' });
      setShowAuthorizeReturnModal(false);
      loadSummary();
    } catch (err: unknown) {
      setActionFeedback({ message: err instanceof Error ? err.message : 'Error al autorizar retorno.', type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateSpecialRoute = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.specializedDispatch.createSpecialRoute(routeForm, companyId);
      setActionFeedback({ message: 'Ruta especial registrada con compensación de diesel calculada.', type: 'success' });
      setShowSpecialRouteModal(false);
      loadSummary();
    } catch (err: unknown) {
      setActionFeedback({ message: err instanceof Error ? err.message : 'Error al registrar ruta especial.', type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleSyncTelemetry = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.specializedDispatch.syncMyScaniaTelemetry(telemetryForm, companyId);
      setActionFeedback({ message: 'Telemetría MyScania sincronizada correctamente.', type: 'success' });
      setShowTelemetryModal(false);
      loadSummary();
    } catch (err: unknown) {
      setActionFeedback({ message: err instanceof Error ? err.message : 'Error al sincronizar telemetría.', type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleReallocateBase = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.specializedDispatch.reallocateUnitBase(reallocationForm, companyId);
      setActionFeedback({ message: 'Unidad reasignada de base operativa con éxito.', type: 'success' });
      setShowReallocationModal(false);
      loadSummary();
    } catch (err: unknown) {
      setActionFeedback({ message: err instanceof Error ? err.message : 'Error al reasignar base.', type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleRegisterRetention = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.specializedDispatch.registerRetentionHold(retentionForm, companyId);
      setActionFeedback({ message: 'Retención de unidad en cliente registrada con cálculo de estadía.', type: 'success' });
      setShowRetentionHoldModal(false);
      loadSummary();
    } catch (err: unknown) {
      setActionFeedback({ message: err instanceof Error ? err.message : 'Error al registrar retención.', type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleReleaseHold = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.specializedDispatch.releaseRetentionHold(releaseHoldId, releaseHoldForm, companyId);
      setActionFeedback({ message: 'Unidad liberada de patio de cliente exitosamente.', type: 'success' });
      setShowReleaseHoldModal(false);
      loadSummary();
    } catch (err: unknown) {
      setActionFeedback({ message: err instanceof Error ? err.message : 'Error al liberar unidad.', type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  return {
    loadSummary,
    handleCreateDispatch,
    handleCreateReturn,
    handleAuthorizeReturn,
    handleCreateSpecialRoute,
    handleSyncTelemetry,
    handleReallocateBase,
    handleRegisterRetention,
    handleReleaseHold,
  };
}
