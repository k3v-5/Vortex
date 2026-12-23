import { useCallback } from 'react';
import { api } from '../../api/client';
import type { FuelAndDieselState } from './useFuelAndDieselState';

export const useFuelAndDieselOperations = (state: FuelAndDieselState) => {
  const { activeCompanyId } = state;

  const loadData = useCallback(async () => {
    state.setLoading(true);
    try {
      const [sumRes, vouchRes, chrgRes, reconRes, layoutRes, statRes] = await Promise.all([
        api.getFuelSummary(activeCompanyId),
        api.getFuelVouchers({ companyId: activeCompanyId }),
        api.getFuelCharges({ companyId: activeCompanyId }),
        api.getFuelVoucherReconciliations(activeCompanyId),
        api.getFuelLayoutBatches(activeCompanyId),
        api.getFuelStations(activeCompanyId),
      ]);

      state.setSummary(sumRes);
      state.setVouchers(vouchRes);
      state.setCharges(chrgRes);
      state.setReconciliations(reconRes);
      state.setLayoutBatches(layoutRes);
      state.setStations(statRes);
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error desconocido';
      state.setFeedbackMessage({
        type: 'error',
        text: message || 'Error al cargar información de combustible y diésel',
      });
    } finally {
      state.setLoading(false);
    }
  }, [activeCompanyId]);

  const handleCreateVoucher = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    state.setLoading(true);
    try {
      const res = await api.createFuelVoucher(state.createVoucherForm);
      state.setFeedbackMessage({
        type: 'success',
        text: `Vale emitido con éxito. Folio: ${res.folio} | Hash: ${res.digitalSecurityHashSha256?.substring(0, 16)}...`,
      });
      state.setShowCreateVoucherModal(false);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error de validación';
      state.setFeedbackMessage({ type: 'error', text: message || 'Error al emitir vale de combustible' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleAuthorizeVoucher = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    if (!state.selectedVoucher) return;
    state.setLoading(true);
    try {
      await api.authorizeFuelVoucher(state.selectedVoucher.id, state.authVoucherForm);
      state.setFeedbackMessage({
        type: 'success',
        text: `Vale ${state.selectedVoucher.folio} autorizado exitosamente.`,
      });
      state.setShowAuthorizeVoucherModal(false);
      state.setSelectedVoucher(null);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error de autorización';
      state.setFeedbackMessage({ type: 'error', text: message || 'Error al autorizar el vale' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleCancelVoucher = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    if (!state.selectedVoucher) return;
    state.setLoading(true);
    try {
      await api.cancelFuelVoucher(state.selectedVoucher.id, state.cancelVoucherForm);
      state.setFeedbackMessage({
        type: 'success',
        text: `Vale ${state.selectedVoucher.folio} cancelado exitosamente.`,
      });
      state.setShowCancelVoucherModal(false);
      state.setSelectedVoucher(null);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error de cancelación';
      state.setFeedbackMessage({ type: 'error', text: message || 'Error al cancelar el vale' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleRegisterCharge = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    state.setLoading(true);
    try {
      const res = await api.registerFuelCharge(state.registerChargeForm);
      state.setFeedbackMessage({
        type: 'success',
        text: `Carga registrada con éxito. Folio: ${res.folio} | Ticket: ${res.ticketNumber} | Total: $${res.totalAmount.toFixed(2)}`,
      });
      state.setShowRegisterChargeModal(false);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error al registrar';
      state.setFeedbackMessage({ type: 'error', text: message || 'Error al registrar la carga de combustible' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleReconcile = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    state.setLoading(true);
    try {
      const res = await api.reconcileFuelCharge(state.reconcileForm);
      state.setFeedbackMessage({
        type: 'success',
        text: `Conciliación registrada: Folio ${res.reconciliationFolio} | Varianza: ${res.literVariance > 0 ? '+' : ''}${res.literVariance.toFixed(1)} L (${res.chargeToDriver ? 'Con cargo a operador' : 'Sin cargo a operador'})`,
      });
      state.setShowReconcileModal(false);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error en conciliación';
      state.setFeedbackMessage({ type: 'error', text: message || 'Error al conciliar la carga' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleImportLayout = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    state.setLoading(true);
    try {
      const res = await api.importFuelLayoutBatch(state.importLayoutForm);
      state.setFeedbackMessage({
        type: 'success',
        text: `Layout importado con éxito: Lote ${res.batchFolio} | ${res.totalRecords} registros procesados (${res.matchedRecords} coincidentes, ${res.unmatchedRecords} pendientes).`,
      });
      state.setShowImportLayoutModal(false);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error de importación';
      state.setFeedbackMessage({ type: 'error', text: message || 'Error al importar layout de proveedor' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleDisperse = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    if (state.selectedChargesForDispersion.length === 0) {
      state.setFeedbackMessage({
        type: 'error',
        text: 'Debe seleccionar al menos una carga para dispersar a liquidación.',
      });
      return;
    }
    state.setLoading(true);
    try {
      const res = await api.disperseFuelToSettlement({
        ...state.dispersionForm,
        fuelChargeIds: state.selectedChargesForDispersion,
      });
      state.setFeedbackMessage({
        type: 'success',
        text: `Dispersión completada exitosamente: ${res.dispersedCount} cargas vinculadas al folio de liquidación ${state.dispersionForm.settlementFolio}.`,
      });
      state.setShowDisperseModal(false);
      state.setSelectedChargesForDispersion([]);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error en dispersión';
      state.setFeedbackMessage({ type: 'error', text: message || 'Error al dispersar cargas a liquidación' });
    } finally {
      state.setLoading(false);
    }
  };

  const handleSaveStation = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    state.setLoading(true);
    try {
      const res = await api.createFuelStation(state.stationForm);
      state.setFeedbackMessage({
        type: 'success',
        text: `Estación convenio ${res.name} (${res.stationCode}) registrada exitosamente.`,
      });
      state.setShowStationModal(false);
      await loadData();
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error al guardar';
      state.setFeedbackMessage({ type: 'error', text: message || 'Error al guardar estación' });
    } finally {
      state.setLoading(false);
    }
  };

  return {
    loadData,
    handleCreateVoucher,
    handleAuthorizeVoucher,
    handleCancelVoucher,
    handleRegisterCharge,
    handleReconcile,
    handleImportLayout,
    handleDisperse,
    handleSaveStation,
  };
};

export type FuelAndDieselOperations = ReturnType<typeof useFuelAndDieselOperations>;
