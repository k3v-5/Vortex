import React from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { TollAndManeuverState } from './useTollAndManeuverState';

export const useTollAndManeuverOperations = (state: TollAndManeuverState) => {
  const {
    setLoading,
    setError,
    setSummary,
    setBooths,
    setTags,
    setCrossings,
    setManeuvers,
    setReconciliations,
    setShowBoothModal,
    setShowTagModal,
    setShowCrossingModal,
    setShowManeuverModal,
    setShowReconciliationModal,
    boothForm,
    tagForm,
    crossingForm,
    maneuverForm,
    reconciliationForm,
  } = state;

  const fetchData = async () => {
    try {
      setLoading(true);
      setError(null);
      const [sumRes, boothsRes, tagsRes, crossingsRes, maneuversRes, recsRes] = await Promise.all([
        api.getTollsSummary(),
        api.getTollBooths(),
        api.getVehicleTollTags(),
        api.getTollCrossings(),
        api.getManeuverVouchers(),
        api.getTollReconciliations(),
      ]);

      if (sumRes) setSummary(sumRes);
      setBooths(boothsRes || []);
      setTags(tagsRes || []);
      setCrossings(crossingsRes || []);
      setManeuvers(maneuversRes || []);
      setReconciliations(recsRes || []);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar datos de peajes y maniobras.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateBooth = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createTollBooth(boothForm);
      setShowBoothModal(false);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar caseta.';
      setError(msg);
    }
  };

  const handleRegisterTag = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.registerVehicleTollTag(tagForm);
      setShowTagModal(false);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar tag.';
      setError(msg);
    }
  };

  const handleRecordCrossing = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.recordTollCrossing(crossingForm);
      setShowCrossingModal(false);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar cruce.';
      setError(msg);
    }
  };

  const handleCreateManeuver = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createManeuverVoucher(maneuverForm);
      setShowManeuverModal(false);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar vale de maniobra.';
      setError(msg);
    }
  };

  const handleAuthorizeManeuver = async (id: number) => {
    if (!(await vortexConfirm('¿Confirma la autorización de este vale de maniobra / cruce intermodal?'))) return;
    try {
      await api.authorizeManeuverVoucher(id);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al autorizar maniobra.';
      setError(msg);
    }
  };

  const handleRunReconciliation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.runTollInvoiceReconciliation(reconciliationForm);
      setShowReconciliationModal(false);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al ejecutar conciliación.';
      setError(msg);
    }
  };

  return {
    fetchData,
    handleCreateBooth,
    handleRegisterTag,
    handleRecordCrossing,
    handleCreateManeuver,
    handleAuthorizeManeuver,
    handleRunReconciliation,
  };
};
