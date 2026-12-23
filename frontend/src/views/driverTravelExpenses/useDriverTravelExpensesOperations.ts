import React from 'react';
import { api } from '../../api/client';
import { useDriverTravelExpensesState } from './useDriverTravelExpensesState';

type StateReturn = ReturnType<typeof useDriverTravelExpensesState>;

export function useDriverTravelExpensesOperations(companyId: number, state: StateReturn) {
  const {
    statusFilter,
    setLoading,
    setSummary,
    setAdvances,
    setPendingProofs,
    setErrorMessage,
    setSuccessMessage,
    setLoadingDetail,
    setTargetAdvanceId,
    setIsDetailModalOpen,
    setSelectedDetail,
    createForm,
    setIsCreateModalOpen,
    targetAdvanceId,
    authForm,
    setIsAuthorizeModalOpen,
    disburseForm,
    setIsDisburseModalOpen,
    proofForm,
    setIsAddProofModalOpen,
    isDetailModalOpen,
    targetProofId,
    auditForm,
    setIsAuditProofModalOpen,
    liquidateForm,
    setIsLiquidateModalOpen,
    consolidateForm,
    setIsConsolidateModalOpen,
    deductionForm,
  } = state;

  const loadData = async () => {
    try {
      setLoading(true);
      const [sumRes, advRes, prfRes] = await Promise.all([
        api.driverTravelExpenses.getSummary(companyId),
        api.driverTravelExpenses.getAdvances(
          statusFilter !== 'TODOS' ? { status: statusFilter } : undefined,
          companyId
        ),
        api.driverTravelExpenses.getPendingExpenseProofs(companyId)
      ]);
      setSummary(sumRes);
      setAdvances(advRes);
      setPendingProofs(prfRes);
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al cargar información de viáticos');
    } finally {
      setLoading(false);
    }
  };

  const viewAdvanceDetail = async (id: number) => {
    try {
      setLoadingDetail(true);
      setTargetAdvanceId(id);
      setIsDetailModalOpen(true);
      const detail = await api.driverTravelExpenses.getAdvanceById(id, companyId);
      setSelectedDetail(detail);
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al obtener detalle del anticipo');
    } finally {
      setLoadingDetail(false);
    }
  };

  const handleCreateAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.driverTravelExpenses.createAdvance(createForm, companyId);
      setSuccessMessage('Solicitud de viáticos registrada exitosamente');
      setIsCreateModalOpen(false);
      loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al registrar solicitud de viáticos');
    }
  };

  const handleAuthorizeAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetAdvanceId) return;
    try {
      await api.driverTravelExpenses.authorizeAdvance(targetAdvanceId, authForm, companyId);
      setSuccessMessage('Anticipo de viáticos autorizado');
      setIsAuthorizeModalOpen(false);
      loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al autorizar viático');
    }
  };

  const handleDisburseAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetAdvanceId) return;
    try {
      await api.driverTravelExpenses.disburseAdvance(targetAdvanceId, disburseForm, companyId);
      setSuccessMessage('Dispersión bancaria registrada con éxito');
      setIsDisburseModalOpen(false);
      loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al dispersar viático');
    }
  };

  const handleRegisterProof = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetAdvanceId) return;
    try {
      await api.driverTravelExpenses.registerExpenseProof(targetAdvanceId, proofForm, companyId);
      setSuccessMessage('Comprobante de gasto registrado exitosamente');
      setIsAddProofModalOpen(false);
      loadData();
      if (isDetailModalOpen && targetAdvanceId) {
        viewAdvanceDetail(targetAdvanceId);
      }
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al registrar comprobante');
    }
  };

  const handleAuditProof = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetProofId) return;
    try {
      await api.driverTravelExpenses.auditExpenseProof(targetProofId, auditForm, companyId);
      setSuccessMessage('Auditoría contable y operativa aplicada al comprobante');
      setIsAuditProofModalOpen(false);
      loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al auditar comprobante');
    }
  };

  const handleLiquidateAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetAdvanceId) return;
    try {
      await api.driverTravelExpenses.liquidateAdvance(targetAdvanceId, liquidateForm, companyId);
      setSuccessMessage('Viático liquidado y conciliado contablemente');
      setIsLiquidateModalOpen(false);
      loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al liquidar viático');
    }
  };

  const handleConsolidateAdvances = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.driverTravelExpenses.consolidateAdvances(consolidateForm, companyId);
      setSuccessMessage('Anticipos consolidados satisfactoriamente');
      setIsConsolidateModalOpen(false);
      loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al consolidar anticipos');
    }
  };

  const handleCreateDeduction = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!targetAdvanceId) return;
    try {
      await api.driverTravelExpenses.createPartnerDeduction(targetAdvanceId, deductionForm, companyId);
      setSuccessMessage('Deducción aplicada a la liquidación del socio permisionario');
      loadData();
    } catch (err: any) {
      setErrorMessage(err.message || 'Error al aplicar deducción a socio');
    }
  };

  return {
    loadData,
    viewAdvanceDetail,
    handleCreateAdvance,
    handleAuthorizeAdvance,
    handleDisburseAdvance,
    handleRegisterProof,
    handleAuditProof,
    handleLiquidateAdvance,
    handleConsolidateAdvances,
    handleCreateDeduction,
  };
}
