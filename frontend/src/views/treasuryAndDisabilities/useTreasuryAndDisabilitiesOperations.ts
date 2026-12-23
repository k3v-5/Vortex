import React, { useEffect } from 'react';
import { api } from '../../api/client';
import { useTreasuryAndDisabilitiesState } from './useTreasuryAndDisabilitiesState';

type StateType = ReturnType<typeof useTreasuryAndDisabilitiesState>;

export function useTreasuryAndDisabilitiesOperations(state: StateType) {
  const {
    setLoading,
    setKpis,
    setAccounts,
    selectedAccountId,
    setSelectedAccountId,
    setMovements,
    setLoadingMovements,
    setReconciliationBatches,
    setCashFlowBudgets,
    setLayouts,
    setDisabilities,
    setShowCreateAccountModal,
    setShowTransferModal,
    setShowNewMovementModal,
    setShowCreateBatchModal,
    setShowApproveBatchModal,
    selectedBatchId,
    setShowCashFlowModal,
    setShowGenerateLayoutModal,
    setShowDisperseLayoutModal,
    selectedLayoutId,
    setShowRegisterDisabilityModal,
    setShowSuaModal,
    selectedDisabilityId,
    createAccountForm,
    transferForm,
    movementForm,
    batchForm,
    approveBatchForm,
    cashFlowForm,
    layoutForm,
    disperseLayoutForm,
    disabilityForm,
    suaForm,
    setActionMessage,
  } = state;

  const loadInitialData = async () => {
    try {
      setLoading(true);
      const [kpiRes, accRes, batchRes, cfRes, layRes, disRes] = await Promise.all([
        api.treasuryReconciliation.getKpis(),
        api.treasuryReconciliation.getAccounts(),
        api.treasuryReconciliation.getReconciliationBatches(),
        api.treasuryReconciliation.getCashFlow(),
        api.treasuryReconciliation.getLayouts(),
        api.treasuryReconciliation.getDisabilities(),
      ]);

      setKpis(kpiRes);
      setAccounts(accRes);
      setReconciliationBatches(batchRes);
      setCashFlowBudgets(cfRes);
      setLayouts(layRes);
      setDisabilities(disRes);

      if (accRes.length > 0 && selectedAccountId === null) {
        setSelectedAccountId(accRes[0].id);
        loadMovements(accRes[0].id);
      }
    } catch (err: any) {
      setActionMessage({ text: err?.message || 'Error al conectar con los servicios de tesorería.', isError: true });
    } finally {
      setLoading(false);
    }
  };

  const loadMovements = async (accountId: number) => {
    try {
      setLoadingMovements(true);
      const movs = await api.treasuryReconciliation.getMovements(accountId);
      setMovements(movs);
    } catch (err: any) {
      setActionMessage({ text: err?.message || 'Error al cargar movimientos bancarios.', isError: true });
    } finally {
      setLoadingMovements(false);
    }
  };

  useEffect(() => {
    loadInitialData();
  }, []);

  const handleAccountSelect = (id: number) => {
    setSelectedAccountId(id);
    loadMovements(id);
  };

  const handleCreateAccount = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.treasuryReconciliation.createAccount(createAccountForm);
      setShowCreateAccountModal(false);
      setActionMessage({ text: 'Cuenta bancaria registrada exitosamente.', isError: false });
      loadInitialData();
    } catch (err: any) {
      setActionMessage({ text: err.message || 'Error al crear la cuenta bancaria.', isError: true });
    }
  };

  const handleTransfer = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.treasuryReconciliation.transferBetweenAccounts(transferForm);
      setShowTransferModal(false);
      setActionMessage({ text: 'Traspaso procesado y balances actualizados.', isError: false });
      loadInitialData();
    } catch (err: any) {
      setActionMessage({ text: err.message || 'Error al procesar el traspaso.', isError: true });
    }
  };

  const handleNewMovement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.treasuryReconciliation.registerMovement(movementForm);
      setShowNewMovementModal(false);
      setActionMessage({ text: 'Movimiento bancario registrado exitosamente.', isError: false });
      if (selectedAccountId) {
        loadMovements(selectedAccountId);
      }
      loadInitialData();
    } catch (err: any) {
      setActionMessage({ text: err.message || 'Error al registrar movimiento.', isError: true });
    }
  };

  const handleCreateBatch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.treasuryReconciliation.createReconciliationBatch(batchForm);
      setShowCreateBatchModal(false);
      setActionMessage({ text: 'Lote de conciliación generado satisfactoriamente.', isError: false });
      const batches = await api.treasuryReconciliation.getReconciliationBatches();
      setReconciliationBatches(batches);
    } catch (err: any) {
      setActionMessage({ text: err.message || 'Error al generar lote de conciliación.', isError: true });
    }
  };

  const handleApproveBatch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.treasuryReconciliation.approveReconciliationBatch(selectedBatchId, approveBatchForm);
      setShowApproveBatchModal(false);
      setActionMessage({ text: 'Lote de conciliación aprobado satisfactoriamente.', isError: false });
      const batches = await api.treasuryReconciliation.getReconciliationBatches();
      setReconciliationBatches(batches);
    } catch (err: any) {
      setActionMessage({ text: err.message || 'Error al aprobar lote de conciliación.', isError: true });
    }
  };

  const handleUpsertCashFlow = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.treasuryReconciliation.upsertCashFlow(cashFlowForm);
      setShowCashFlowModal(false);
      setActionMessage({ text: 'Rubro de flujo de efectivo actualizado exitosamente.', isError: false });
      const cf = await api.treasuryReconciliation.getCashFlow();
      setCashFlowBudgets(cf);
    } catch (err: any) {
      setActionMessage({ text: err.message || 'Error al guardar rubro de flujo.', isError: true });
    }
  };

  const handleGenerateLayout = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.treasuryReconciliation.generateLayout(layoutForm);
      setShowGenerateLayoutModal(false);
      setActionMessage({ text: 'Layout de dispersión generado con firma digital Control.', isError: false });
      const lays = await api.treasuryReconciliation.getLayouts();
      setLayouts(lays);
    } catch (err: any) {
      setActionMessage({ text: err.message || 'Error al generar layout de dispersión.', isError: true });
    }
  };

  const handleDisperseLayout = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.treasuryReconciliation.disperseLayout(selectedLayoutId, disperseLayoutForm);
      setShowDisperseLayoutModal(false);
      setActionMessage({ text: 'Dispersión bancaria confirmada ante la institución financiera.', isError: false });
      const lays = await api.treasuryReconciliation.getLayouts();
      setLayouts(lays);
    } catch (err: any) {
      setActionMessage({ text: err.message || 'Error al confirmar dispersión.', isError: true });
    }
  };

  const handleRegisterDisability = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.treasuryReconciliation.registerDisability(disabilityForm);
      setShowRegisterDisabilityModal(false);
      setActionMessage({ text: 'Incapacidad médica IMSS registrada correctamente.', isError: false });
      const dis = await api.treasuryReconciliation.getDisabilities();
      setDisabilities(dis);
    } catch (err: any) {
      setActionMessage({ text: err.message || 'Error al registrar incapacidad médica.', isError: true });
    }
  };

  const handleRegisterSua = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.treasuryReconciliation.registerSuaIncident(selectedDisabilityId, suaForm);
      setShowSuaModal(false);
      setActionMessage({ text: 'Folio de incidencia SUA vinculado a la incapacidad.', isError: false });
      const dis = await api.treasuryReconciliation.getDisabilities();
      setDisabilities(dis);
    } catch (err: any) {
      setActionMessage({ text: err.message || 'Error al registrar incidencia SUA.', isError: true });
    }
  };

  return {
    loadInitialData,
    loadMovements,
    handleAccountSelect,
    handleCreateAccount,
    handleTransfer,
    handleNewMovement,
    handleCreateBatch,
    handleApproveBatch,
    handleUpsertCashFlow,
    handleGenerateLayout,
    handleDisperseLayout,
    handleRegisterDisability,
    handleRegisterSua,
  };
}
