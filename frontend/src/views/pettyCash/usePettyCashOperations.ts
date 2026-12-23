import React from 'react';
import { api } from '../../api/client';
import { PettyCashTransactionResponseDto } from '../../types/modular-engine';
import { usePettyCashState } from './usePettyCashState';

type PettyCashState = ReturnType<typeof usePettyCashState>;

export function usePettyCashOperations(
  companyId: number,
  state: PettyCashState,
  userFullName: string
) {
  const fetchData = async () => {
    try {
      state.setLoading(true);
      const [sumRes, fundsRes, txRes, repRes, audRes, catRes] = await Promise.all([
        api.getPettyCashSummary(companyId),
        api.getPettyCashFunds(companyId, 1, 50),
        api.getPettyCashTransactions({ companyId, page: 1, pageSize: 50 }),
        api.getPettyCashReplenishments(companyId, 1, 50),
        api.getPettyCashAudits(companyId, 1, 50),
        api.getPettyCashExpenseCategories(companyId)
      ]);

      state.setSummary(sumRes);
      state.setFunds(fundsRes.items || []);
      state.setTransactions(txRes.items || []);
      state.setReplenishments(repRes.items || []);
      state.setAudits(audRes.items || []);
      state.setCategories(catRes || []);

      if (fundsRes.items && fundsRes.items.length > 0) {
        state.setTxForm(prev => ({ ...prev, pettyCashFundId: fundsRes.items[0].id }));
        state.setReplenishForm(prev => ({ ...prev, pettyCashFundId: fundsRes.items[0].id }));
        state.setAuditForm(prev => ({ ...prev, pettyCashFundId: fundsRes.items[0].id }));
      }
    } catch (err: any) {
      state.setError(err?.message || 'Error al cargar datos de caja chica');
    } finally {
      state.setLoading(false);
    }
  };

  const handleCreateFund = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createPettyCashFund({ ...state.fundForm, companyId });
      state.setShowFundModal(false);
      state.setFundForm({
        companyId,
        fundCode: '',
        fundName: '',
        custodianEmployeeId: 0,
        custodianFullName: '',
        assignedLimitAmount: 15000,
        generalLedgerAccount: '1105-01-001',
        bankAccountId: 0,
        operatingYardCode: 'PATIO-CENTRAL',
        notes: ''
      });
      fetchData();
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al crear fondo fijo de caja chica');
    }
  };

  const handleRegisterTransaction = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.registerPettyCashTransaction({ ...state.txForm, companyId });
      state.setShowTransactionModal(false);
      fetchData();
    } catch (err: any) {
      state.setActionError(`Error al registrar movimiento: ${err?.message || 'Verifique políticas de importe y comprobante CFDI'}`);
    }
  };

  const handleAuthorizeTransaction = async (txId: number, action: 'AUTORIZAR' | 'RECHAZAR') => {
    try {
      await api.authorizePettyCashTransaction(txId, {
        transactionId: txId,
        authorizedBy: userFullName,
        action,
        notes: ''
      }, companyId);
      fetchData();
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al cambiar estatus del comprobante');
    }
  };

  const handleRequestReplenishment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      if (state.replenishForm.selectedTxIds.length === 0) {
        state.setActionError('Debe seleccionar al menos un comprobante para solicitar la reposición');
        return;
      }
      await api.requestPettyCashReplenishment({
        companyId,
        pettyCashFundId: state.replenishForm.pettyCashFundId,
        requestedBy: state.replenishForm.requestedBy,
        transactionIdsToInclude: state.replenishForm.selectedTxIds,
        notes: state.replenishForm.notes
      });
      state.setShowReplenishModal(false);
      state.setReplenishForm(prev => ({ ...prev, selectedTxIds: [] }));
      fetchData();
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al solicitar reposición');
    }
  };

  const handleDisburseReplenishment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.disbursePettyCashReplenishment(state.disburseForm.replenishmentId, {
        replenishmentId: state.disburseForm.replenishmentId,
        authorizedBy: state.disburseForm.authorizedBy,
        bankDisbursementReference: state.disburseForm.bankDisbursementReference,
        accountingVoucherNumber: state.disburseForm.accountingVoucherNumber,
        notes: state.disburseForm.notes
      }, companyId);
      state.setShowDisburseModal(false);
      fetchData();
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al dispersar reposición bancaria');
    }
  };

  const handleExecuteAudit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.executePettyCashAudit({ ...state.auditForm, companyId });
      state.setShowAuditModal(false);
      fetchData();
    } catch (err: any) {
      state.setActionError(`Error al registrar arqueo: ${err?.message || 'Verifique descuadre vs tolerancia'}`);
    }
  };

  const handleCreateCategory = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.createPettyCashExpenseCategory({ ...state.categoryForm, companyId });
      state.setShowCategoryModal(false);
      fetchData();
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al crear categoría de gasto');
    }
  };

  const handleOpenStatement = async (fundId: number) => {
    try {
      const res = await api.getPettyCashAccountStatement(fundId, companyId);
      state.setStatementData(res);
      state.setShowStatementModal(true);
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al consultar estado de cuenta del fondo');
    }
  };

  const handleOpenVerifyProof = (tx: PettyCashTransactionResponseDto) => {
    state.setVerifyingTx(tx);
    state.setVerifyForm({
      transactionId: tx.id,
      companyId,
      verifiedBy: 'Auditor Fiscal',
      cfdiUuid: tx.cfdiUuid || '',
      supplierRfc: tx.supplierRfc || '',
      supplierName: tx.supplierName || '',
      subtotal: tx.subtotal,
      vatAmount: tx.taxAmount,
      retainedVatAmount: 0,
      retainedIsrAmount: 0,
      totalAmount: tx.totalAmount,
      returnedCashAmount: 0,
      additionalCashGivenAmount: 0,
      notes: ''
    });
    state.setShowVerifyProofModal(true);
  };

  const handleVerifyExpenseProof = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.verifyingTx) return;
    try {
      await api.verifyExpenseProof(state.verifyingTx.id, { ...state.verifyForm, companyId });
      state.setShowVerifyProofModal(false);
      fetchData();
    } catch (err: any) {
      state.setActionError(`Error al verificar comprobante fiscal: ${err?.message || 'Error'}`);
    }
  };

  const handleOpenReview = (tx: PettyCashTransactionResponseDto) => {
    state.setReviewingTx(tx);
    state.setReviewForm({
      transactionId: tx.id,
      companyId,
      reviewer: 'Contralor General',
      decision: 'ACEPTAR',
      rejectionReason: '',
      notes: ''
    });
    state.setShowReviewModal(true);
  };

  const handleReviewComprobacion = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.reviewingTx) return;
    try {
      await api.reviewComprobacion(state.reviewingTx.id, { ...state.reviewForm, companyId });
      state.setShowReviewModal(false);
      fetchData();
    } catch (err: any) {
      state.setActionError(`Error en dictamen de contraloría: ${err?.message || 'Error'}`);
    }
  };

  const handleOpenLayout = (repId: number) => {
    state.setLayoutReplenishmentId(repId);
    state.setLayoutResult(null);
    state.setShowLayoutModal(true);
  };

  const handleGenerateBankLayout = async () => {
    if (!state.layoutReplenishmentId) return;
    try {
      const res = await api.generatePettyCashBankLayout(state.layoutReplenishmentId, {
        replenishmentId: state.layoutReplenishmentId,
        companyId,
        bankCode: state.layoutBank,
        generatedBy: userFullName
      });
      state.setLayoutResult(res);
      fetchData();
    } catch (err: any) {
      state.setActionError(`Error al generar layout bancario: ${err?.message || 'Error'}`);
    }
  };

  const handleOpenEvidences = async (txId: number) => {
    state.setEvidenceTxId(txId);
    state.setUploadEvidenceForm({
      pettyCashTransactionId: txId,
      companyId,
      fileName: '',
      fileType: 'PDF',
      filePath: '',
      fileSizeBytes: 1048576,
      documentFolio: '',
      userComments: ''
    });
    try {
      const list = await api.getPettyCashEvidences(txId, companyId);
      state.setEvidencesList(list);
      state.setShowEvidencesModal(true);
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al cargar evidencias del movimiento');
    }
  };

  const handleUploadEvidence = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!state.evidenceTxId) return;
    try {
      await api.uploadPettyCashEvidence(state.evidenceTxId, { ...state.uploadEvidenceForm, companyId });
      const list = await api.getPettyCashEvidences(state.evidenceTxId, companyId);
      state.setEvidencesList(list);
      state.setUploadEvidenceForm(prev => ({ ...prev, fileName: '', filePath: '', documentFolio: '' }));
      state.setFeedbackMessage('Evidencia adjuntada exitosamente con firma de Autorización');
    } catch (err: any) {
      state.setActionError(err?.message || 'Error al adjuntar evidencia');
    }
  };

  return {
    fetchData,
    handleCreateFund,
    handleRegisterTransaction,
    handleAuthorizeTransaction,
    handleRequestReplenishment,
    handleDisburseReplenishment,
    handleExecuteAudit,
    handleCreateCategory,
    handleOpenStatement,
    handleOpenVerifyProof,
    handleVerifyExpenseProof,
    handleOpenReview,
    handleReviewComprobacion,
    handleOpenLayout,
    handleGenerateBankLayout,
    handleOpenEvidences,
    handleUploadEvidence,
  };
}
