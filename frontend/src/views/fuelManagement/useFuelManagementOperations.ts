import { useEffect } from 'react';
import { api } from '../../api/client';
import { useFuelManagementState } from './useFuelManagementState';

export function useFuelManagementOperations(state: ReturnType<typeof useFuelManagementState>, activeCompanyId?: number) {
  const {
    setLoading,
    setSummary,
    setTanks,
    setRefills,
    setTransactions,
    setVouchers,
    setReconciliations,
    setShowTankModal,
    setShowTelemetryModal,
    setSelectedTank,
    setShowRefillModal,
    setShowDispenseModal,
    setShowVoucherModal,
    setShowConfirmVoucherModal,
    setSelectedVoucher,
    setShowReconciliationModal,
    tankForm,
    telemetryForm,
    selectedTank,
    refillForm,
    dispenseForm,
    voucherForm,
    selectedVoucher,
    confirmVoucherForm,
    reconciliationForm,
    setError,
    setActionError,
  } = state;

  const loadData = async () => {
    try {
      setLoading(true);
      setError(null);
      const [sumRes, tanksRes, refRes, txRes, vchRes, recRes] = await Promise.all([
        api.getFuelManagementSummary(),
        api.getFuelStorageTanks(),
        api.getYardTankRefills(),
        api.getFuelDispenserTransactions(),
        api.getRouteFuelVouchers(),
        api.getFuelReconciliations(),
      ]);

      setSummary(sumRes);
      setTanks(tanksRes);
      setRefills(refRes);
      setTransactions(txRes);
      setVouchers(vchRes);
      setReconciliations(recRes);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de gestión de combustible');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [activeCompanyId]);

  const handleCreateTank = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.createFuelStorageTank(tankForm);
      setShowTankModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error al registrar tanque: ${msg}`);
    }
  };

  const handleUpdateTelemetry = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTank) return;
    setActionError(null);
    try {
      await api.updateTankTelemetry(selectedTank.id, telemetryForm);
      setShowTelemetryModal(false);
      setSelectedTank(null);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error al sincronizar sonda: ${msg}`);
    }
  };

  const handleCreateRefill = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.createYardTankRefill(refillForm);
      setShowRefillModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error al registrar descarga de pipa: ${msg}`);
    }
  };

  const handleDispense = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.dispenseFuelTransaction(dispenseForm);
      setShowDispenseModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error al dispensar combustible: ${msg}`);
    }
  };

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.createRouteFuelVoucher(voucherForm);
      setShowVoucherModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error al emitir vale: ${msg}`);
    }
  };

  const handleConfirmVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedVoucher) return;
    setActionError(null);
    try {
      await api.confirmRouteFuelVoucher(selectedVoucher.id, confirmVoucherForm);
      setShowConfirmVoucherModal(false);
      setSelectedVoucher(null);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error al confirmar vale: ${msg}`);
    }
  };

  const handleRunReconciliation = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    try {
      await api.runFuelReconciliation(reconciliationForm);
      setShowReconciliationModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error desconocido';
      setActionError(`Error en conciliación: ${msg}`);
    }
  };

  return {
    loadData,
    handleCreateTank,
    handleUpdateTelemetry,
    handleCreateRefill,
    handleDispense,
    handleCreateVoucher,
    handleConfirmVoucher,
    handleRunReconciliation,
  };
}
