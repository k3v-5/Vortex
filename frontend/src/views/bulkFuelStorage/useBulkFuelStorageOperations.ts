import { useCallback } from 'react';
import { api } from '../../api/client';
import { BulkFuelStorageState } from './useBulkFuelStorageState';

export function useBulkFuelStorageOperations(state: BulkFuelStorageState) {
  const {
    setLoading, setError, setSuccessMsg,
    setKpis, setTanks, setReceptions, setPumps, setDispensations, setTransfers, setReconciliations,
    tankForm, setShowCreateTankModal,
    probeForm, selectedTank, setShowSyncProbeModal,
    receptionForm, setReceptionForm, setShowCreateReceptionModal,
    pumpForm, setPumpForm, setShowCreatePumpModal,
    calibrationForm, selectedPump, setShowCalibratePumpModal,
    dispensationForm, setDispensationForm, setShowCreateDispensationModal,
    transferForm, setTransferForm, setShowCreateTransferModal,
    confirmTransferForm, setShowConfirmTransferModal,
    reconciliationForm, setReconciliationForm, setShowExecuteReconciliationModal,
  } = state;

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);

      const [kpisRes, tanksRes, receptionsRes, pumpsRes, dispensationsRes, transfersRes, reconciliationsRes] = await Promise.all([
        api.bulkFuelStorage.getKpis(),
        api.bulkFuelStorage.getTanksPaged({ pageIndex: 1, pageSize: 50 }),
        api.bulkFuelStorage.getReceptionsPaged({ pageIndex: 1, pageSize: 50 }),
        api.bulkFuelStorage.getPumpsPaged({ pageIndex: 1, pageSize: 50 }),
        api.bulkFuelStorage.getDispensationsPaged({ pageIndex: 1, pageSize: 50 }),
        api.bulkFuelStorage.getTransfersPaged({ pageIndex: 1, pageSize: 50 }),
        api.bulkFuelStorage.getReconciliationsPaged({ pageIndex: 1, pageSize: 50 }),
      ]);

      setKpis(kpisRes);
      setTanks(tanksRes.items || []);
      setReceptions(receptionsRes.items || []);
      setPumps(pumpsRes.items || []);
      setDispensations(dispensationsRes.items || []);
      setTransfers(transfersRes.items || []);
      setReconciliations(reconciliationsRes.items || []);

      if (tanksRes.items && tanksRes.items.length > 0) {
        const firstTankId = tanksRes.items[0].id;
        setReceptionForm(prev => ({ ...prev, storageTankId: firstTankId }));
        setPumpForm(prev => ({ ...prev, storageTankId: firstTankId }));
        setDispensationForm(prev => ({ ...prev, storageTankId: firstTankId }));
        setTransferForm(prev => ({
          ...prev,
          sourceTankId: firstTankId,
          targetTankId: tanksRes.items.length > 1 ? tanksRes.items[1].id : firstTankId,
        }));
        setReconciliationForm(prev => ({ ...prev, storageTankId: firstTankId }));
      }
      if (pumpsRes.items && pumpsRes.items.length > 0) {
        setDispensationForm(prev => ({ ...prev, dispensaryPumpId: pumpsRes.items[0].id }));
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error desconocido al cargar datos de combustible a granel.';
      setError(msg);
    } finally {
      setLoading(false);
    }
  }, [setLoading, setError, setKpis, setTanks, setReceptions, setPumps, setDispensations, setTransfers, setReconciliations, setReceptionForm, setPumpForm, setDispensationForm, setTransferForm, setReconciliationForm]);

  const handleCreateTank = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      await api.bulkFuelStorage.createTank(tankForm);
      setSuccessMsg(`Tanque ${tankForm.tankCode} registrado exitosamente.`);
      setShowCreateTankModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar tanque.');
    } finally {
      setLoading(false);
    }
  };

  const handleSyncProbe = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedTank) return;
    try {
      setLoading(true);
      await api.bulkFuelStorage.syncVeederRoot(selectedTank.id, probeForm);
      setSuccessMsg(`Lectura telemática Veeder-Root sincronizada para tanque ${selectedTank.tankCode}.`);
      setShowSyncProbeModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al sincronizar sonda.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateReception = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      const res = await api.bulkFuelStorage.createReception(receptionForm);
      setSuccessMsg(`Descarga de pipa registrada con folio ${res.receptionFolio}. Folio de Control generado.`);
      setShowCreateReceptionModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar descarga de pipa.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreatePump = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      await api.bulkFuelStorage.createPump(pumpForm);
      setSuccessMsg(`Dispensario ${pumpForm.dispensaryCode} registrado exitosamente.`);
      setShowCreatePumpModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar dispensario.');
    } finally {
      setLoading(false);
    }
  };

  const handleCalibratePump = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    if (!selectedPump) return;
    try {
      setLoading(true);
      await api.bulkFuelStorage.calibratePump(selectedPump.id, calibrationForm);
      setSuccessMsg(`Calibración NOM-005 aplicada al dispensario ${selectedPump.dispensaryCode}. Precinto registrado.`);
      setShowCalibratePumpModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al calibrar dispensario.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateDispensation = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      const res = await api.bulkFuelStorage.createDispensation(dispensationForm);
      setSuccessMsg(`Despacho registrado con folio ${res.dispensationFolio}. Totalizador avanzado.`);
      setShowCreateDispensationModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al registrar despacho.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateTransfer = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      const res = await api.bulkFuelStorage.createTransfer(transferForm);
      setSuccessMsg(`Traspaso solicitado con folio ${res.transferFolio}. Volumen apartado en origen.`);
      setShowCreateTransferModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al solicitar traspaso.');
    } finally {
      setLoading(false);
    }
  };

  const handleConfirmTransfer = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      const res = await api.bulkFuelStorage.confirmTransfer(confirmTransferForm.transferId, confirmTransferForm);
      setSuccessMsg(`Traspaso ${res.transferFolio} confirmado. Acreditados ${res.transferredLitersReceived} L.`);
      setShowConfirmTransferModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al confirmar traspaso.');
    } finally {
      setLoading(false);
    }
  };

  const handleExecuteReconciliation = async (e?: React.FormEvent) => {
    e?.preventDefault?.();
    try {
      setLoading(true);
      const res = await api.bulkFuelStorage.executeAnnex30Reconciliation(reconciliationForm);
      setSuccessMsg(`Conciliación SAT Anexo 30 ejecutada con folio ${res.reconciliationFolio}.`);
      setShowExecuteReconciliationModal(false);
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al ejecutar conciliación SAT.');
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleCreateTank,
    handleSyncProbe,
    handleCreateReception,
    handleCreatePump,
    handleCalibratePump,
    handleCreateDispensation,
    handleCreateTransfer,
    handleConfirmTransfer,
    handleExecuteReconciliation,
  };
}
