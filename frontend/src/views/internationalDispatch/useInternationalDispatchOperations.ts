import { useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import type { useInternationalDispatchState } from './useInternationalDispatchState';
import type {
  TransferCustomsCrossingDto,
  CustomsManeuverVoucherDto,
} from '../../types/modular-engine';

export function useInternationalDispatchOperations(
  state: ReturnType<typeof useInternationalDispatchState>,
  actorName: string,
) {
  const {
    activeCompanyId,
    filterText,
    statusFilter,
    setLoading,
    setMessage,
    setSummary,
    setCrossings,
    selectedCrossing,
    setSelectedCrossing,
    setCheckpoints,
    setVouchers,
    setTariffs,
    setReconciliations,
    crossingForm,
    statusForm,
    checkpointForm,
    voucherForm,
    tariffForm,
    reconcileForm,
    setShowCreateCrossingModal,
    setShowUpdateStatusModal,
    setShowAddCheckpointModal,
    setShowCreateVoucherModal,
    setShowCreateTariffModal,
    setShowReconcileModal,
    setStatusForm,
    setCheckpointForm,
    setReconcileForm,
  } = state;

  const loadCheckpoints = useCallback(async (crossingId: number) => {
    try {
      const cps = await api.getTransferCheckpoints(crossingId);
      setCheckpoints(cps);
    } catch (err: unknown) {
      setMessage({ text: 'Error al cargar checkpoints: ' + (err instanceof Error ? err.message : String(err)), type: 'error' });
    }
  }, [setCheckpoints, setMessage]);

  const loadAllData = useCallback(async () => {
    setLoading(true);
    try {
      const [sumRes, crossRes, vouchRes, tarRes, recRes] = await Promise.all([
        api.getInternationalDispatchSummary(activeCompanyId),
        api.getTransferCrossings(activeCompanyId, filterText, statusFilter),
        api.getCustomsManeuverVouchers(activeCompanyId),
        api.getBridgeTariffs(activeCompanyId),
        api.getManeuverVoucherReconciliations(activeCompanyId),
      ]);

      setSummary(sumRes);
      setCrossings(crossRes);
      setVouchers(vouchRes);
      setTariffs(tarRes);
      setReconciliations(recRes);

      if (crossRes.length > 0 && !selectedCrossing) {
        setSelectedCrossing(crossRes[0]);
        loadCheckpoints(crossRes[0].id);
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ text: msg || 'Error al cargar datos de despacho internacional', type: 'error' });
    } finally {
      setLoading(false);
    }
  }, [activeCompanyId, filterText, statusFilter, selectedCrossing, loadCheckpoints, setLoading, setMessage, setSummary, setCrossings, setVouchers, setTariffs, setReconciliations, setSelectedCrossing]);

  useEffect(() => {
    loadAllData();
  }, [loadAllData]);

  const handleCreateCrossing = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await api.createTransferCrossing({
        ...crossingForm,
        companyId: activeCompanyId,
      });
      setMessage({ text: `Cruce Transfer ${res.folio} programado exitosamente.`, type: 'success' });
      setShowCreateCrossingModal(false);
      loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ text: msg || 'Error al programar cruce transfer', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleUpdateStatus = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await api.updateTransferCrossingStatus(statusForm.id, statusForm);
      setMessage({ text: `Cruce ${res.folio} actualizado a ${res.statusName}.`, type: 'success' });
      setShowUpdateStatusModal(false);
      loadAllData();
      if (selectedCrossing && selectedCrossing.id === statusForm.id) {
        setSelectedCrossing(res);
        loadCheckpoints(res.id);
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ text: msg || 'Error al actualizar estatus de cruce', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAddCheckpoint = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      await api.addTransferCheckpoint(checkpointForm);
      setMessage({ text: 'Punto de control registrado exitosamente.', type: 'success' });
      setShowAddCheckpointModal(false);
      if (selectedCrossing) {
        loadCheckpoints(selectedCrossing.id);
      }
      loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ text: msg || 'Error al registrar checkpoint', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await api.createCustomsManeuverVoucher({
        ...voucherForm,
        companyId: activeCompanyId,
      });
      setMessage({ text: `Vale de maniobra ${res.folio} emitido con QR exitosamente.`, type: 'success' });
      setShowCreateVoucherModal(false);
      loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ text: msg || 'Error al emitir vale de maniobra', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorizeVoucher = async (voucherId: number) => {
    setLoading(true);
    try {
      const res = await api.authorizeCustomsManeuverVoucher(voucherId, {
        voucherId,
        authorizedBy: actorName,
      });
      setMessage({ text: `Vale ${res.folio} autorizado para conciliación.`, type: 'success' });
      loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ text: msg || 'Error al autorizar vale', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateTariff = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await api.createBridgeTariff({
        ...tariffForm,
        companyId: activeCompanyId,
      });
      setMessage({ text: `Tarifa para ${res.serviceTypeName} en ${res.customsBridgeName} guardada.`, type: 'success' });
      setShowCreateTariffModal(false);
      loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ text: msg || 'Error al guardar tarifa', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleReconcile = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const res = await api.createManeuverVoucherReconciliation({
        ...reconcileForm,
        companyId: activeCompanyId,
      });
      setMessage({ text: `Conciliación ${res.folio} registrada exitosamente (${res.statusName}).`, type: 'success' });
      setShowReconcileModal(false);
      loadAllData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : String(err);
      setMessage({ text: msg || 'Error al conciliar vale vs factura', type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const openStatusModal = (crossing: TransferCustomsCrossingDto) => {
    setStatusForm({
      id: crossing.id,
      newStatus: crossing.status,
      satResult: crossing.satInspectionResult,
      cbpStatus: crossing.cbpInspectionStatus,
      isDryRun: crossing.isDryRunMovement,
      dryRunReason: crossing.dryRunReason || '',
      checkpointStage: 'GaritaMexicana',
      locationName: crossing.customsBridgeName,
      bridgeWaitTimeMinutes: 0,
      observations: '',
      reportedByUser: actorName,
    });
    setShowUpdateStatusModal(true);
  };

  const openCheckpointModal = (crossing: TransferCustomsCrossingDto) => {
    setCheckpointForm({
      transferCrossingId: crossing.id,
      checkpointStage: 'PuenteInternacional',
      locationName: crossing.customsBridgeName,
      latitude: undefined,
      longitude: undefined,
      bridgeWaitTimeMinutes: 30,
      satResult: crossing.satInspectionResult,
      cbpResult: crossing.cbpInspectionStatus,
      observations: '',
      reportedByUser: actorName,
    });
    setShowAddCheckpointModal(true);
  };

  const openReconcileModal = (voucher: CustomsManeuverVoucherDto) => {
    setReconcileForm({
      companyId: activeCompanyId,
      providerId: voucher.providerId || 0,
      providerName: voucher.providerName || '',
      providerRfc: '',
      invoiceUuid: '',
      invoiceFolio: '',
      invoiceDateUtc: new Date().toISOString(),
      invoiceTotalAmount: voucher.totalAmount,
      maneuverVoucherId: voucher.id,
      reconciledBy: actorName,
      cxpPaymentReference: '',
      notes: '',
    });
    setShowReconcileModal(true);
  };

  return {
    loadAllData,
    loadCheckpoints,
    handleCreateCrossing,
    handleUpdateStatus,
    handleAddCheckpoint,
    handleCreateVoucher,
    handleAuthorizeVoucher,
    handleCreateTariff,
    handleReconcile,
    openStatusModal,
    openCheckpointModal,
    openReconcileModal,
  };
}
