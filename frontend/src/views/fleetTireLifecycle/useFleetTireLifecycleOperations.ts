import { useCallback } from 'react';
import { api } from '../../api/client';
import { useFleetTireLifecycleState } from './useFleetTireLifecycleState';

type StateType = ReturnType<typeof useFleetTireLifecycleState>;

export function useFleetTireLifecycleOperations(state: StateType) {
  const {
    tireStatusFilter,
    tireSearch,
    semaphoreFilter,
    retreadStatusFilter,
    setSummary,
    setTires,
    setAssignments,
    setInspections,
    setRetreads,
    setScraps,
    setLoading,
    setError,
    setActionError,
    setActionSuccess,
    selectedTire,
    setSelectedTire,
    tireForm,
    setShowTireModal,
    mountForm,
    setShowMountModal,
    dismountForm,
    setShowDismountModal,
    setSelectedAssignment,
    inspectionForm,
    setShowInspectionModal,
    retreadForm,
    setShowRetreadModal,
    selectedRetreadOrder,
    setSelectedRetreadOrder,
    receiveRetreadForm,
    setShowReceiveRetreadModal,
    scrapForm,
    setShowScrapModal,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    setActionError(null);
    try {
      const [sumRes, tiresRes, assignRes, inspRes, retreadRes, scrapRes] = await Promise.all([
        api.fleetTires.getSummary(),
        api.fleetTires.getTires(tireStatusFilter, tireSearch),
        api.fleetTires.getAssignments(undefined, undefined, true),
        api.fleetTires.getInspections(undefined, undefined, semaphoreFilter),
        api.fleetTires.getRetreads(retreadStatusFilter),
        api.fleetTires.getScraps(),
      ]);

      setSummary(sumRes);
      setTires(tiresRes);
      setAssignments(assignRes);
      setInspections(inspRes);
      setRetreads(retreadRes);
      setScraps(scrapRes);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar información de neumáticos';
      setError(msg);
    } finally {
      setLoading(false);
    }
  }, [
    tireStatusFilter,
    tireSearch,
    semaphoreFilter,
    retreadStatusFilter,
    setSummary,
    setTires,
    setAssignments,
    setInspections,
    setRetreads,
    setScraps,
    setLoading,
    setError,
    setActionError,
  ]);

  const handleSaveTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (selectedTire) {
        await api.fleetTires.updateTire(selectedTire.id, tireForm);
      } else {
        await api.fleetTires.createTire(tireForm);
      }
      setActionSuccess('Neumático guardado exitosamente.');
      setShowTireModal(false);
      setSelectedTire(null);
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al guardar neumático');
    }
  };

  const handleMountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTires.mountTire(mountForm);
      setActionSuccess('Neumático montado en unidad exitosamente.');
      setShowMountModal(false);
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al montar neumático');
    }
  };

  const handleDismountTire = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTires.dismountTire(dismountForm);
      setActionSuccess('Neumático desmontado de unidad exitosamente.');
      setShowDismountModal(false);
      setSelectedAssignment(null);
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al desmontar neumático');
    }
  };

  const handleRegisterInspection = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTires.registerInspection(inspectionForm);
      setActionSuccess('Inspección de neumático registrada exitosamente.');
      setShowInspectionModal(false);
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al registrar inspección');
    }
  };

  const handleCreateRetreadOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTires.createRetreadOrder(retreadForm);
      setActionSuccess('Orden de renovado creada exitosamente.');
      setShowRetreadModal(false);
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al crear orden de renovado');
    }
  };

  const handleReceiveRetreadOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedRetreadOrder) return;
    try {
      await api.fleetTires.receiveRetreadOrder(selectedRetreadOrder.id, receiveRetreadForm);
      setActionSuccess('Neumático renovado recibido exitosamente.');
      setShowReceiveRetreadModal(false);
      setSelectedRetreadOrder(null);
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al recibir renovado');
    }
  };

  const handleRegisterScrap = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.fleetTires.registerScrap(scrapForm);
      setActionSuccess('Dictamen de desecho registrado exitosamente.');
      setShowScrapModal(false);
      await loadData();
    } catch (err: unknown) {
      setActionError(err instanceof Error ? err.message : 'Error al dictaminar desecho');
    }
  };

  return {
    loadData,
    handleSaveTire,
    handleMountTire,
    handleDismountTire,
    handleRegisterInspection,
    handleCreateRetreadOrder,
    handleReceiveRetreadOrder,
    handleRegisterScrap,
  };
}
