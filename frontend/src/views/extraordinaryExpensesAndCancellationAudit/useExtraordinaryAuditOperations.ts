import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  ExtraordinaryExpenseAuditKpis,
  CreateExtraordinaryExpenseReceiptRequest,
  CreateExtraordinaryExpenseReceiptDetailRequest,
  CreateOperationCancellationReasonRequest,
  CreateAutomaticReplenishmentMovementRequest,
  DisapproveReplenishmentRequest,
  CreateTripSettlementCommentRequest,
  ActionFeedback,
} from './types';

export function useExtraordinaryAuditOperations(selectedCompanyId: number) {
  const [kpis, setKpis] = useState<ExtraordinaryExpenseAuditKpis>({
    activeReceiptsCount: 0,
    pendingApprovalCount: 0,
    totalExpensesReceiptMonthMxn: 0,
    cancellationsMonthCount: 0,
    activeReplenishmentsCount: 0,
  });
  const [loadingKpis, setLoadingKpis] = useState<boolean>(true);

  const [showReceiptModal, setShowReceiptModal] = useState<boolean>(false);
  const [showCancellationReasonModal, setShowCancellationReasonModal] = useState<boolean>(false);
  const [showReplenishmentModal, setShowReplenishmentModal] = useState<boolean>(false);
  const [showDisapproveModal, setShowDisapproveModal] = useState<boolean>(false);
  const [showCommentModal, setShowCommentModal] = useState<boolean>(false);

  const [selectedReplenishmentId, setSelectedReplenishmentId] = useState<number>(0);
  const [selectedTripFolio, setSelectedTripFolio] = useState<string>('');
  const [selectedTripAssignmentId] = useState<number>(1);

  const [receiptForm, setReceiptForm] = useState<CreateExtraordinaryExpenseReceiptRequest>({
    companyId: selectedCompanyId,
    driverEmployeeId: 0,
    driverFullName: '',
    tractorUnitCode: '',
    trailerCode: '',
    tripAssignmentId: undefined,
    tripFolio: '',
    notes: '',
    details: [],
  });

  const [receiptDetailLine, setReceiptDetailLine] = useState<CreateExtraordinaryExpenseReceiptDetailRequest>({
    expenseConceptId: 0,
    conceptCode: '',
    conceptName: '',
    amountMxn: 0,
    taxAmountMxn: 0,
    ticketOrInvoiceRef: '',
    fiscalUuid: '',
    providerName: '',
    justification: '',
  });

  const [cancellationReasonForm, setCancellationReasonForm] = useState<CreateOperationCancellationReasonRequest>({
    companyId: selectedCompanyId,
    code: '',
    name: '',
    moduleCategory: 'VIAJE',
    requiresSupervisorAuthorization: true,
    description: '',
  });

  const [replenishmentForm, setReplenishmentForm] = useState<CreateAutomaticReplenishmentMovementRequest>({
    companyId: selectedCompanyId,
    cashFundId: 0,
    cashFundName: '',
    custodianEmployeeId: 0,
    custodianFullName: '',
    requestedAmountMxn: 0,
    notes: '',
  });

  const [disapproveForm, setDisapproveForm] = useState<DisapproveReplenishmentRequest>({
    replenishmentId: 0,
    disapprovedByUser: '',
    disapprovalReason: '',
  });

  const [commentForm, setCommentForm] = useState<CreateTripSettlementCommentRequest>({
    companyId: selectedCompanyId,
    tripAssignmentId: 0,
    tripFolio: '',
    authorUserName: '',
    category: 'OPERATIVA',
    commentText: '',
    requiresSupervisorResolution: false,
  });

  const [actionLoading, setActionLoading] = useState<boolean>(false);
  const [actionFeedback, setActionFeedback] = useState<ActionFeedback | null>(null);
  const [refreshTrigger, setRefreshTrigger] = useState<number>(0);

  const loadKpis = useCallback(async () => {
    try {
      setLoadingKpis(true);
      const data = await api.extraordinaryExpenseAudit.getKpis(selectedCompanyId);
      setKpis(data);
    } catch {
      setKpis({
        activeReceiptsCount: 0,
        pendingApprovalCount: 0,
        totalExpensesReceiptMonthMxn: 0,
        cancellationsMonthCount: 0,
        activeReplenishmentsCount: 0,
      });
    } finally {
      setLoadingKpis(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadKpis();
  }, [loadKpis, refreshTrigger]);

  const handleRefreshAll = () => {
    setRefreshTrigger(prev => prev + 1);
  };

  const handleAddReceiptDetail = () => {
    if (receiptDetailLine.expenseConceptId <= 0 || receiptDetailLine.amountMxn <= 0) return;
    setReceiptForm(prev => ({
      ...prev,
      details: [...prev.details, receiptDetailLine],
    }));
    setReceiptDetailLine({
      expenseConceptId: 0,
      conceptCode: '',
      conceptName: '',
      amountMxn: 0,
      taxAmountMxn: 0,
      ticketOrInvoiceRef: '',
      fiscalUuid: '',
      providerName: '',
      justification: '',
    });
  };

  const handleSaveReceipt = async (e: React.FormEvent) => {
    e.preventDefault();
    if (receiptForm.details.length === 0) {
      setActionFeedback({ message: 'Debe incluir al menos una partida de gasto en el recibo.', type: 'error' });
      return;
    }
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.extraordinaryExpenseAudit.createReceipt({ ...receiptForm, companyId: selectedCompanyId });
      setActionFeedback({ message: 'Recibo de gasto extraordinario generado y registrado.', type: 'success' });
      setShowReceiptModal(false);
      setReceiptForm({
        companyId: selectedCompanyId,
        driverEmployeeId: 0,
        driverFullName: '',
        tractorUnitCode: '',
        trailerCode: '',
        tripAssignmentId: undefined,
        tripFolio: '',
        notes: '',
        details: [],
      });
      handleRefreshAll();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al registrar recibo de gasto.';
      setActionFeedback({ message: errorMsg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleSaveCancellationReason = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.extraordinaryExpenseAudit.createCancellationReason({ ...cancellationReasonForm, companyId: selectedCompanyId });
      setActionFeedback({ message: 'Motivo de cancelación registrado en el catálogo.', type: 'success' });
      setShowCancellationReasonModal(false);
      setCancellationReasonForm({
        companyId: selectedCompanyId,
        code: '',
        name: '',
        moduleCategory: 'VIAJE',
        requiresSupervisorAuthorization: true,
        description: '',
      });
      handleRefreshAll();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al registrar motivo.';
      setActionFeedback({ message: errorMsg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleSaveReplenishment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.extraordinaryExpenseAudit.createReplenishment({ ...replenishmentForm, companyId: selectedCompanyId });
      setActionFeedback({ message: 'Solicitud de reposición automática creada exitosamente.', type: 'success' });
      setShowReplenishmentModal(false);
      setReplenishmentForm({
        companyId: selectedCompanyId,
        cashFundId: 0,
        cashFundName: '',
        custodianEmployeeId: 0,
        custodianFullName: '',
        requestedAmountMxn: 0,
        notes: '',
      });
      handleRefreshAll();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al solicitar reposición.';
      setActionFeedback({ message: errorMsg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleDisapproveReplenishment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.extraordinaryExpenseAudit.disapproveReplenishment({
        ...disapproveForm,
        replenishmentId: selectedReplenishmentId,
      });
      setActionFeedback({ message: 'Reposición desautorizada y registrada en bitácora.', type: 'success' });
      setShowDisapproveModal(false);
      handleRefreshAll();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al desautorizar reposición.';
      setActionFeedback({ message: errorMsg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  const handleSaveComment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setActionFeedback(null);
      await api.extraordinaryExpenseAudit.createSettlementComment({
        ...commentForm,
        companyId: selectedCompanyId,
        tripAssignmentId: selectedTripAssignmentId,
        tripFolio: selectedTripFolio,
      });
      setActionFeedback({ message: 'Nota / aclaración de liquidación agregada correctamente.', type: 'success' });
      setShowCommentModal(false);
      setCommentForm(prev => ({ ...prev, commentText: '' }));
      handleRefreshAll();
    } catch (err: unknown) {
      const errorMsg = err instanceof Error ? err.message : 'Error al registrar comentario.';
      setActionFeedback({ message: errorMsg, type: 'error' });
    } finally {
      setActionLoading(false);
    }
  };

  return {
    kpis,
    loadingKpis,
    showReceiptModal,
    setShowReceiptModal,
    showCancellationReasonModal,
    setShowCancellationReasonModal,
    showReplenishmentModal,
    setShowReplenishmentModal,
    showDisapproveModal,
    setShowDisapproveModal,
    showCommentModal,
    setShowCommentModal,
    selectedReplenishmentId,
    setSelectedReplenishmentId,
    selectedTripFolio,
    setSelectedTripFolio,
    receiptForm,
    setReceiptForm,
    receiptDetailLine,
    setReceiptDetailLine,
    cancellationReasonForm,
    setCancellationReasonForm,
    replenishmentForm,
    setReplenishmentForm,
    disapproveForm,
    setDisapproveForm,
    commentForm,
    setCommentForm,
    actionLoading,
    actionFeedback,
    setActionFeedback,
    handleRefreshAll,
    handleAddReceiptDetail,
    handleSaveReceipt,
    handleSaveCancellationReason,
    handleSaveReplenishment,
    handleDisapproveReplenishment,
    handleSaveComment,
  };
}
