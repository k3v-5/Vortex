import React from 'react';
import { api } from '../../api/client';
import { TravelExpensesState } from './useTravelExpensesState';

export function useTravelExpensesOperations(
  _companyId: number,
  state: TravelExpensesState,
  actorName: string
) {
  const loadData = async () => {
    state.setLoading(true);
    try {
      const summaryRes = await api.getTravelExpenseDashboardSummary();
      state.setDashboardSummary(summaryRes);

      const statusParam = state.filterStatus !== 'ALL' ? parseInt(state.filterStatus) : undefined;
      const advancesRes = await api.getTravelExpenseAdvances({
        page: 1,
        pageSize: 50,
        status: statusParam,
        employee: state.filterEmployee || undefined,
      });
      state.setAdvances(advancesRes?.items || []);
    } catch (err: any) {
      state.setFeedback({
        type: 'error',
        message: err?.message || 'Error al cargar datos de gastos de viaje y viáticos',
      });
    } finally {
      state.setLoading(false);
    }
  };

  const handleCreateAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createTravelExpenseAdvance(state.newAdvanceForm);
      state.setFeedback({
        type: 'success',
        message: 'Solicitud de anticipo registrada exitosamente',
      });
      state.setIsNewAdvanceModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setFeedback({
        type: 'error',
        message: err?.message || 'Error al crear solicitud de anticipo',
      });
    }
  };

  const handleAuthorizeAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedAdvance) return;
    try {
      await api.authorizeTravelExpenseAdvance(state.selectedAdvance.id, state.authForm);
      state.setFeedback({
        type: 'success',
        message: `Anticipo ${state.selectedAdvance.folio} autorizado con éxito`,
      });
      state.setIsAuthorizeModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setFeedback({
        type: 'error',
        message: err?.message || 'Error en proceso de autorización',
      });
    }
  };

  const handleDisburseAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedAdvance) return;
    try {
      await api.disburseTravelExpenseAdvance(state.selectedAdvance.id, {
        ...state.disburseForm,
        disbursedBy: actorName || state.disburseForm.disbursedBy || 'TESORERIA',
      });
      state.setFeedback({
        type: 'success',
        message: `Dispersión bancaria aplicada al anticipo ${state.selectedAdvance.folio}`,
      });
      state.setIsDisburseModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setFeedback({
        type: 'error',
        message: err?.message || 'Error al dispersar fondos',
      });
    }
  };

  const handleRegisterVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedAdvance) return;
    try {
      await api.registerTravelExpenseVoucher(state.selectedAdvance.id, state.voucherForm);
      state.setFeedback({
        type: 'success',
        message: 'Comprobante de gasto registrado correctamente',
      });
      state.setIsVoucherModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setFeedback({
        type: 'error',
        message: err?.message || 'Error al registrar comprobante',
      });
    }
  };

  const handleLiquidateAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedAdvance) return;
    try {
      await api.liquidateTravelExpenseAdvance(state.selectedAdvance.id, {
        ...state.liquidateForm,
        liquidatedBy: actorName || state.liquidateForm.liquidatedBy || 'AUDITORIA',
      });
      state.setFeedback({
        type: 'success',
        message: `Anticipo ${state.selectedAdvance.folio} liquidado y cerrado formalmente`,
      });
      state.setIsLiquidateModalOpen(false);
      await loadData();
    } catch (err: any) {
      state.setFeedback({
        type: 'error',
        message: err?.message || 'Error al liquidar anticipo',
      });
    }
  };

  const handleReviewOperational = async (voucherId: number, approved: boolean) => {
    const rejectionReason = approved ? undefined : (window.prompt('Motivo del rechazo operativo:') || undefined);
    if (!approved && !rejectionReason) return;
    try {
      await api.reviewVoucherOperational(voucherId, {
        approved,
        verifiedBy: actorName || 'OPERACIONES',
        rejectionReason,
      });
      state.setFeedback({
        type: 'success',
        message: approved ? 'Visto bueno operativo registrado' : 'Comprobante rechazado por operaciones',
      });
      await loadData();
    } catch (err: any) {
      state.setFeedback({
        type: 'error',
        message: err?.message || 'Error en revisión operativa',
      });
    }
  };

  const handleReviewAccounting = async (voucherId: number, approved: boolean, isDeductible: boolean) => {
    const nonDeductibleReason = isDeductible ? undefined : (window.prompt('Motivo de no deducibilidad fiscal:') || undefined);
    if (!isDeductible && !nonDeductibleReason) return;
    try {
      await api.reviewVoucherAccounting(voucherId, {
        approved,
        verifiedBy: actorName || 'CONTABILIDAD',
        isDeductibleSat: isDeductible,
        nonDeductibleReason,
      });
      state.setFeedback({
        type: 'success',
        message: isDeductible ? 'Comprobante validado como deducible SAT' : 'Comprobante dictaminado como no deducible',
      });
      await loadData();
    } catch (err: any) {
      state.setFeedback({
        type: 'error',
        message: err?.message || 'Error en revisión contable',
      });
    }
  };

  return {
    loadData,
    handleCreateAdvance,
    handleAuthorizeAdvance,
    handleDisburseAdvance,
    handleRegisterVoucher,
    handleLiquidateAdvance,
    handleReviewOperational,
    handleReviewAccounting,
  };
}

export type TravelExpensesOperations = ReturnType<typeof useTravelExpensesOperations>;
