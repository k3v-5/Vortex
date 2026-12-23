import React from 'react';
import { api } from '../../api/client';
import { useDriverSettlementPayrollState } from './useDriverSettlementPayrollState';

type StateReturn = ReturnType<typeof useDriverSettlementPayrollState>;

export function useDriverSettlementPayrollOperations(
  companyId: number,
  userFullName: string,
  state: StateReturn
) {
  const {
    setLoading,
    setFeedback,
    setSummary,
    setSettlements,
    setBankBatches,
    selectedSettlementId,
    setSelectedSettlementId,
    activeSettlement,
    settlements,
    createForm,
    setShowCreateModal,
    authForm,
    setShowAuthorizeModal,
    revokeForm,
    setShowRevokeModal,
    cancelForm,
    setShowCancelModal,
    bonusForm,
    setShowAddBonusModal,
    expenseForm,
    setShowAddExpenseModal,
    auditDocForm,
    setShowAuditDocModal,
    bankBatchForm,
    setShowBankBatchModal,
  } = state;

  const loadData = async () => {
    setLoading(true);
    setFeedback(null);
    try {
      const [sumRes, setRes, batchRes] = await Promise.all([
        api.getDriverSettlementSummary(companyId),
        api.getDriverSettlements({ companyId }),
        api.getDriverSettlementBankBatches(companyId)
      ]);
      setSummary(sumRes);
      setSettlements(setRes);
      setBankBatches(batchRes);
      if (setRes.length > 0 && !selectedSettlementId) {
        setSelectedSettlementId(setRes[0].id);
      }
    } catch (err: any) {
      setFeedback({ type: 'error', text: err.message || 'Error al cargar los datos de liquidaciones.' });
    } finally {
      setLoading(false);
    }
  };

  const handleCreateSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const created = await api.createDriverSettlement({ ...createForm, companyId });
      setFeedback({ type: 'success', text: `Liquidación ${created.settlementFolio} creada y calculada exitosamente.` });
      setShowCreateModal(false);
      await loadData();
      setSelectedSettlementId(created.id);
    } catch (err: any) {
      setFeedback({ type: 'error', text: err.message || 'Error al crear liquidación.' });
    } finally {
      setLoading(false);
    }
  };

  const handleAuthorize = async () => {
    if (!activeSettlement) return;
    setLoading(true);
    try {
      const res = await api.authorizeDriverSettlement({
        settlementId: activeSettlement.id,
        authorizedByUser: authForm.authorizedByUser,
        isSecondLevelApproval: authForm.isSecondLevelApproval,
        notes: authForm.notes
      });
      setFeedback({ type: 'success', text: `Liquidación ${res.settlementFolio} autorizada correctamente.` });
      setShowAuthorizeModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ type: 'error', text: err.message || 'Error al autorizar la liquidación.' });
    } finally {
      setLoading(false);
    }
  };

  const handleRevoke = async () => {
    if (!activeSettlement) return;
    setLoading(true);
    try {
      const res = await api.revokeDriverSettlement({
        settlementId: activeSettlement.id,
        revokedByUser: revokeForm.revokedByUser,
        revocationReason: revokeForm.revocationReason
      });
      setFeedback({ type: 'success', text: `Liquidación ${res.settlementFolio} devuelta a revisión.` });
      setShowRevokeModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ type: 'error', text: err.message || 'Error al revocar la liquidación.' });
    } finally {
      setLoading(false);
    }
  };

  const handleCancel = async () => {
    if (!activeSettlement) return;
    setLoading(true);
    try {
      await api.cancelDriverSettlement({
        settlementId: activeSettlement.id,
        user: cancelForm.user,
        cancellationReason: cancelForm.cancellationReason
      });
      setFeedback({ type: 'success', text: `Liquidación ${activeSettlement.settlementFolio} cancelada.` });
      setShowCancelModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ type: 'error', text: err.message || 'Error al cancelar liquidación.' });
    } finally {
      setLoading(false);
    }
  };

  const handleAddBonus = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!activeSettlement) return;
    setLoading(true);
    try {
      await api.addDriverSettlementBonus({
        ...bonusForm,
        companyId,
        driverPayrollSettlementId: activeSettlement.id
      });
      setFeedback({ type: 'success', text: `Bono registrado y recalculado en liquidación.` });
      setShowAddBonusModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ type: 'error', text: err.message || 'Error al agregar bono.' });
    } finally {
      setLoading(false);
    }
  };

  const handleAddExpense = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!activeSettlement) return;
    setLoading(true);
    try {
      await api.addDriverSettlementExpense({
        ...expenseForm,
        companyId,
        driverPayrollSettlementId: activeSettlement.id
      });
      setFeedback({ type: 'success', text: `Gasto comprobado registrado y recalculado.` });
      setShowAddExpenseModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ type: 'error', text: err.message || 'Error al registrar gasto.' });
    } finally {
      setLoading(false);
    }
  };

  const handleAuditDocument = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!activeSettlement) return;
    setLoading(true);
    try {
      await api.auditDriverSettlementDocument({
        ...auditDocForm,
        companyId,
        driverPayrollSettlementId: activeSettlement.id
      });
      setFeedback({ type: 'success', text: `Documento auditado exitosamente.` });
      setShowAuditDocModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ type: 'error', text: err.message || 'Error al auditar documento.' });
    } finally {
      setLoading(false);
    }
  };

  const handleGenerateBankBatch = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    try {
      const authorizedIds = settlements
        .filter(s => s.status === 'Authorized')
        .map(s => s.id);

      if (authorizedIds.length === 0) {
        throw new Error('No hay liquidaciones en estado AUTORIZADA para dispersar vía SPEI.');
      }

      const batch = await api.generateDriverSettlementBankBatch({
        companyId,
        bankCode: bankBatchForm.bankCode,
        sourceAccount: bankBatchForm.sourceAccount,
        settlementIds: authorizedIds,
        dispersedByUser: bankBatchForm.dispersedByUser
      });

      setFeedback({
        type: 'success',
        text: `Lote SPEI ${batch.batchFolio} generado con éxito (${batch.settlementsCount} liquidaciones por $${batch.totalAmountDisbursed.toLocaleString('es-MX', { minimumFractionDigits: 2 })}).`
      });
      setShowBankBatchModal(false);
      await loadData();
    } catch (err: any) {
      setFeedback({ type: 'error', text: err.message || 'Error al generar lote bancario.' });
    } finally {
      setLoading(false);
    }
  };

  const handleStampCfdi = async (settlementId: number) => {
    setLoading(true);
    try {
      const res = await api.stampDriverSettlementCfdi(settlementId, companyId, userFullName);
      setFeedback({
        type: 'success',
        text: `Recibo de nómina CFDI timbrado con UUID: ${res.cfdiFiscalUuid}`
      });
      await loadData();
    } catch (err: any) {
      setFeedback({ type: 'error', text: err.message || 'Error al timbrar recibo CFDI.' });
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleCreateSettlement,
    handleAuthorize,
    handleRevoke,
    handleCancel,
    handleAddBonus,
    handleAddExpense,
    handleAuditDocument,
    handleGenerateBankBatch,
    handleStampCfdi,
  };
}
