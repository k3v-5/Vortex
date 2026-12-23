import React from 'react';
import { api } from '../../api/client';
import { TripAdvanceState } from './useTripAdvanceState';
import { TripAdvanceRequestDto } from '../../types/modular-engine';

export function useTripAdvanceOperations(
  companyId: number,
  state: TripAdvanceState,
  user?: { id?: number; fullName?: string; username?: string } | null
) {
  const loadData = async () => {
    state.setLoading(true);
    state.setError(null);
    try {
      const [sumRes, reqsRes, presRes, vouchRes] = await Promise.all([
        api.getTripAdvanceSummary(companyId),
        api.getTripAdvanceRequests(companyId),
        api.getTripAdvancePresets(companyId),
        api.getTripExpenseVouchers(companyId),
      ]);

      state.setSummary(sumRes);
      state.setRequests(reqsRes?.items || []);
      state.setPresets(presRes?.items || []);
      state.setVouchers(vouchRes?.items || []);
    } catch (err: any) {
      state.setError(err?.message || 'Error al sincronizar datos de anticipos.');
    } finally {
      state.setLoading(false);
    }
  };

  const handleCreateRequest = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createTripAdvanceRequest(state.newRequest, companyId);
      state.setSuccessMessage('Solicitud de anticipo registrada exitosamente.');
      state.setShowCreateRequestModal(false);
      state.resetNewRequest();
      await loadData();
    } catch (err: any) {
      state.setError(err?.message || 'Error al registrar solicitud de anticipo.');
    }
  };

  const handleAuthorize = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedAdvance) return;
    try {
      await api.authorizeTripAdvanceRequest(state.selectedAdvance.id, state.authForm, companyId);
      state.setSuccessMessage(`Anticipo ${state.selectedAdvance.advanceFolio} procesado con éxito.`);
      state.setShowAuthModal(false);
      await loadData();
    } catch (err: any) {
      state.setError(err?.message || 'Error al autorizar anticipo.');
    }
  };

  const handleDisburse = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.disburseTripAdvance(state.disburseForm, companyId);
      state.setSuccessMessage('Dispersión bancaria aplicada y reflejada correctamente.');
      state.setShowDisburseModal(false);
      await loadData();
    } catch (err: any) {
      state.setError(err?.message || 'Error al dispersar anticipo.');
    }
  };

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.registerTripExpenseVoucher(state.voucherForm, companyId);
      state.setSuccessMessage('Comprobante registrado y canalizado a auditoría.');
      state.setShowCreateVoucherModal(false);
      await loadData();
    } catch (err: any) {
      state.setError(err?.message || 'Error al registrar comprobante fiscal.');
    }
  };

  const handleReviewVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedVoucherForReview) return;
    try {
      await api.reviewTripExpenseVoucher(state.selectedVoucherForReview.id, state.reviewForm, companyId);
      state.setSuccessMessage('Dictamen de auditoría aplicado correctamente.');
      state.setShowReviewVoucherModal(false);
      await loadData();
    } catch (err: any) {
      state.setError(err?.message || 'Error al dictaminar comprobante.');
    }
  };

  const handleCreatePreset = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createTripAdvancePreset(state.presetForm, companyId);
      state.setSuccessMessage('Tarifa sugerida guardada exitosamente.');
      state.setShowCreatePresetModal(false);
      await loadData();
    } catch (err: any) {
      state.setError(err?.message || 'Error al registrar tarifa prestablecida.');
    }
  };

  const handleLiquidate = async (advance: TripAdvanceRequestDto) => {
    try {
      const res = await api.liquidateTripAdvance(
        advance.id,
        companyId,
        user?.fullName || user?.username || 'AUDITOR',
        state.settlementAction,
        state.settlementNotes
      );
      state.setLiquidationBalance(res);
      state.setSuccessMessage(`Liquidación del anticipo ${advance.advanceFolio} completada.`);
      await loadData();
    } catch (err: any) {
      state.setError(err?.message || 'Error al liquidar anticipo.');
    }
  };

  const handleSelectAdvanceForLiquidation = async (advance: TripAdvanceRequestDto) => {
    state.setSelectedAdvance(advance);
    state.setActiveTab('liquidation');
    try {
      const balance = await api.getTripAdvanceLiquidation(advance.id, companyId);
      state.setLiquidationBalance(balance);
    } catch {
      state.setLiquidationBalance(null);
    }
  };

  return {
    loadData,
    handleCreateRequest,
    handleAuthorize,
    handleDisburse,
    handleCreateVoucher,
    handleReviewVoucher,
    handleCreatePreset,
    handleLiquidate,
    handleSelectAdvanceForLiquidation,
  };
}
