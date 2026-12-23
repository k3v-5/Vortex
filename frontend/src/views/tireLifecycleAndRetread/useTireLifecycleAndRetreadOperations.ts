import { useCallback } from 'react';
import { api } from '../../api/client';
import type { useTireLifecycleAndRetreadState } from './useTireLifecycleAndRetreadState';

export function useTireLifecycleAndRetreadOperations(
  state: ReturnType<typeof useTireLifecycleAndRetreadState>
) {
  const {
    setLoadingMetrics,
    setErrorMetrics,
    setMetrics,
    setSavingAction,
    setActionError,
    setActionSuccess,
    createForm,
    setShowCreateModal,
    setRefreshKey,
    mountForm,
    setShowMountModal,
    unmountForm,
    setShowUnmountModal,
    inspectionForm,
    setShowInspectionModal,
    retreadForm,
    setShowRetreadModal,
    receiveRetreadForm,
    setShowReceiveRetreadModal,
    dualCheckForm,
    setDualCheckResult,
    scrapForm,
    setShowScrapModal
  } = state;

  const loadMetrics = useCallback(async () => {
    try {
      setLoadingMetrics(true);
      setErrorMetrics(null);
      const data = await api.tireLifecycle.getMetrics();
      setMetrics(data);
    } catch (err: any) {
      setErrorMetrics(err?.message || 'Error al cargar métricas de neumáticos.');
    } finally {
      setLoadingMetrics(false);
    }
  }, [setLoadingMetrics, setErrorMetrics, setMetrics]);

  const handleCreateTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setSavingAction(true);
      setActionError(null);
      await api.tireLifecycle.createTire(createForm);
      setActionSuccess('Neumático registrado exitosamente en almacén.');
      setShowCreateModal(false);
      setRefreshKey(prev => prev + 1);
    } catch (err: any) {
      setActionError(err?.message || 'Error al registrar neumático.');
    } finally {
      setSavingAction(false);
    }
  };

  const handleMountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setSavingAction(true);
      setActionError(null);
      await api.tireLifecycle.mountTire(mountForm);
      setActionSuccess('Neumático montado exitosamente en la unidad.');
      setShowMountModal(false);
      setRefreshKey(prev => prev + 1);
    } catch (err: any) {
      setActionError(err?.message || 'Error al montar neumático.');
    } finally {
      setSavingAction(false);
    }
  };

  const handleUnmountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setSavingAction(true);
      setActionError(null);
      await api.tireLifecycle.unmountTire(unmountForm);
      setActionSuccess('Neumático desmontado y reingresado a almacén.');
      setShowUnmountModal(false);
      setRefreshKey(prev => prev + 1);
    } catch (err: any) {
      setActionError(err?.message || 'Error al desmontar neumático.');
    } finally {
      setSavingAction(false);
    }
  };

  const handleRecordInspection = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setSavingAction(true);
      setActionError(null);
      await api.tireLifecycle.recordInspection(inspectionForm);
      setActionSuccess('Inspección técnica registrada y semáforo actualizado.');
      setShowInspectionModal(false);
      setRefreshKey(prev => prev + 1);
    } catch (err: any) {
      setActionError(err?.message || 'Error al registrar inspección técnica.');
    } finally {
      setSavingAction(false);
    }
  };

  const handleCreateRetread = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setSavingAction(true);
      setActionError(null);
      await api.tireLifecycle.createRetreadOrder(retreadForm);
      setActionSuccess('Orden de renovado generada y casco enviado a planta.');
      setShowRetreadModal(false);
      setRefreshKey(prev => prev + 1);
    } catch (err: any) {
      setActionError(err?.message || 'Error al generar orden de renovado.');
    } finally {
      setSavingAction(false);
    }
  };

  const handleReceiveRetread = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setSavingAction(true);
      setActionError(null);
      await api.tireLifecycle.receiveRetreadOrder(receiveRetreadForm);
      setActionSuccess('Neumático renovado recibido e integrado al almacén con dibujo restaurado.');
      setShowReceiveRetreadModal(false);
      setRefreshKey(prev => prev + 1);
    } catch (err: any) {
      setActionError(err?.message || 'Error al recibir orden de renovado.');
    } finally {
      setSavingAction(false);
    }
  };

  const handleCheckDualPairing = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setSavingAction(true);
      setActionError(null);
      const res = await api.tireLifecycle.checkDualPairing(dualCheckForm);
      setDualCheckResult(res);
    } catch (err: any) {
      setActionError(err?.message || 'Error al verificar pareo dual.');
    } finally {
      setSavingAction(false);
    }
  };

  const handleScrapTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setSavingAction(true);
      setActionError(null);
      await api.tireLifecycle.scrapTire(scrapForm);
      setActionSuccess('Neumático desincorporado y enviado formalmente a desecho.');
      setShowScrapModal(false);
      setRefreshKey(prev => prev + 1);
    } catch (err: any) {
      setActionError(err?.message || 'Error al enviar neumático a desecho.');
    } finally {
      setSavingAction(false);
    }
  };

  return {
    loadMetrics,
    handleCreateTire,
    handleMountTire,
    handleUnmountTire,
    handleRecordInspection,
    handleCreateRetread,
    handleReceiveRetread,
    handleCheckDualPairing,
    handleScrapTire
  };
}
