import React from 'react';
import { api } from '../../api/client';
import { TripCashAdvanceState } from './useTripCashAdvanceState';

export function useTripCashAdvanceOperations(
  companyId: number,
  state: TripCashAdvanceState,
  actorName: string
) {
  const loadData = async () => {
    state.setLoading(true);
    state.setFeedback(null);
    try {
      const [
        kpisRes,
        advancesRes,
        batchesRes,
        vendorsRes,
        teamRes,
        policiesRes,
        auditRes,
      ] = await Promise.all([
        api.tripAdvances.getKpis(companyId),
        api.tripAdvances.getPending(companyId),
        api.tripAdvances.getBatches(companyId),
        api.tripAdvances.getVendors({ companyId }),
        api.tripAdvances.getTeamSettlements(companyId),
        api.tripAdvances.getFixedPolicies(companyId),
        api.tripAdvances.getAuditLogs({ companyId }),
      ]);

      state.setKpis(kpisRes);
      state.setAdvances(advancesRes);
      state.setBatches(batchesRes);
      state.setVendors(vendorsRes);
      state.setTeamSettlements(teamRes);
      state.setFixedPolicies(policiesRes);
      state.setAuditLogs(auditRes);
    } catch (err: any) {
      state.setFeedback({
        type: 'error',
        message: err?.message || 'Error al cargar información de anticipos operativos',
      });
    } finally {
      state.setLoading(false);
    }
  };

  const handleRequestAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.tripAdvances.requestAdvance({ ...state.advanceForm, companyId });
      state.setFeedback({ type: 'success', message: 'Anticipo solicitado exitosamente' });
      state.setIsNewAdvanceModalOpen(false);
      state.resetAdvanceForm();
      await loadData();
    } catch (err: any) {
      state.setFeedback({ type: 'error', message: err?.message || 'Error al registrar anticipo' });
    }
  };

  const handleAuthorizeAdvance = async (approve: boolean) => {
    if (!state.selectedAdvanceForAuth) return;
    try {
      await api.tripAdvances.authorizeAdvance({
        advanceId: state.selectedAdvanceForAuth.id,
        approve,
        rejectionReason: approve ? undefined : (state.authReason || undefined),
        authorizedBy: actorName || 'OPERACIONES',
      });
      state.setFeedback({
        type: 'success',
        message: approve ? 'Anticipo aprobado con éxito' : 'Anticipo rechazado formalmente',
      });
      state.setIsAuthorizeAdvanceModalOpen(false);
      state.setSelectedAdvanceForAuth(null);
      state.setAuthReason('');
      await loadData();
    } catch (err: any) {
      state.setFeedback({ type: 'error', message: err?.message || 'Error al procesar autorización' });
    }
  };

  const handleViewVoucher = async (advanceId: number) => {
    try {
      const res = await api.tripAdvances.getVoucher(advanceId);
      state.setVoucherText(res?.voucher || '');
      state.setIsVoucherModalOpen(true);
    } catch (err: any) {
      state.setFeedback({ type: 'error', message: err?.message || 'Error al obtener vale digital' });
    }
  };

  const handleGenerateBatch = async (e: React.FormEvent) => {
    e.preventDefault();
    if (state.selectedAdvanceIdsForBatch.length === 0) {
      state.setFeedback({ type: 'error', message: 'Seleccione al menos un anticipo autorizado' });
      return;
    }
    try {
      await api.tripAdvances.generateBatch({
        companyId,
        bankCode: state.batchBankCode,
        originAccountNumber: state.batchOriginAccount,
        advanceIds: state.selectedAdvanceIdsForBatch,
        generatedBy: actorName || 'TESORERIA',
        notes: `Lote de dispersión ${state.batchBankCode} emitido desde consola`,
      });
      state.setFeedback({ type: 'success', message: 'Lote de dispersión generado exitosamente' });
      state.setIsNewBatchModalOpen(false);
      state.setSelectedAdvanceIdsForBatch([]);
      await loadData();
    } catch (err: any) {
      state.setFeedback({ type: 'error', message: err?.message || 'Error al generar lote de dispersión' });
    }
  };

  const handleConfirmBankDisbursement = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.selectedBatchForConfirm) return;
    try {
      await api.tripAdvances.confirmBankDisbursement({
        batchId: state.selectedBatchForConfirm.id,
        bankResponseFolio: state.bankResponseFolio,
        processedAtUtc: new Date().toISOString(),
        updatedBy: actorName || 'CONCILIACION_BANCARIA',
        notes: 'Confirmación registrada manualmente desde mesa de control',
      });
      state.setFeedback({ type: 'success', message: 'Dispersión confirmada y conciliada en sistema' });
      state.setIsConfirmBankModalOpen(false);
      state.setSelectedBatchForConfirm(null);
      state.setBankResponseFolio('');
      await loadData();
    } catch (err: any) {
      state.setFeedback({ type: 'error', message: err?.message || 'Error al confirmar dispersión bancaria' });
    }
  };

  const handleRequestVendorAdvance = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.tripAdvances.requestVendorAdvance({ ...state.vendorForm, companyId });
      state.setFeedback({ type: 'success', message: 'Anticipo a permisionario registrado correctamente' });
      state.setIsNewVendorAdvanceModalOpen(false);
      state.resetVendorForm();
      await loadData();
    } catch (err: any) {
      state.setFeedback({ type: 'error', message: err?.message || 'Error al solicitar anticipo a permisionario' });
    }
  };

  const handleAuthorizeVendorAdvance = async (id: number, approve: boolean) => {
    try {
      await api.tripAdvances.authorizeVendorAdvance({
        advanceId: id,
        approve,
        authorizedBy: actorName || 'TESORERIA_FLETES',
        rejectionReason: approve ? undefined : 'Rechazado por control de tesorería',
      });
      state.setFeedback({
        type: 'success',
        message: approve ? 'Anticipo a permisionario autorizado' : 'Anticipo rechazado',
      });
      await loadData();
    } catch (err: any) {
      state.setFeedback({ type: 'error', message: err?.message || 'Error al dictaminar anticipo' });
    }
  };

  const handleCreateTeamSettlement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.tripAdvances.createTeamSettlement({ ...state.teamForm, companyId });
      state.setFeedback({ type: 'success', message: 'Deducción de viaje en equipo registrada exitosamente' });
      state.setIsNewTeamSettlementModalOpen(false);
      state.resetTeamForm();
      await loadData();
    } catch (err: any) {
      state.setFeedback({ type: 'error', message: err?.message || 'Error al registrar liquidación team driver' });
    }
  };

  const handleApplyTeamSettlement = async (id: number) => {
    try {
      await api.tripAdvances.applyTeamSettlement(id, actorName || 'AUDITOR_NOMINA');
      state.setFeedback({ type: 'success', message: 'Deducción aplicada a nómina y liquidación' });
      await loadData();
    } catch (err: any) {
      state.setFeedback({ type: 'error', message: err?.message || 'Error al aplicar deducción team driver' });
    }
  };

  const handleUpsertFixedPolicy = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.tripAdvances.upsertFixedPolicy({ ...state.policyForm, companyId });
      state.setFeedback({ type: 'success', message: 'Tabulador de anticipos fijos guardado con éxito' });
      state.setIsNewPolicyModalOpen(false);
      state.resetPolicyForm();
      await loadData();
    } catch (err: any) {
      state.setFeedback({ type: 'error', message: err?.message || 'Error al guardar política de ruta' });
    }
  };

  return {
    loadData,
    handleRequestAdvance,
    handleAuthorizeAdvance,
    handleViewVoucher,
    handleGenerateBatch,
    handleConfirmBankDisbursement,
    handleRequestVendorAdvance,
    handleAuthorizeVendorAdvance,
    handleCreateTeamSettlement,
    handleApplyTeamSettlement,
    handleUpsertFixedPolicy,
  };
}
