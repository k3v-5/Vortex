import React, { useState, useEffect, useMemo, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  ExtraordinaryExpenseDto,
  CreateExtraordinaryExpenseDto,
  AuthorizeExtraordinaryExpenseDto,
  BatchAuthorizeExpensesDto,
  ManeuverVoucherDto,
  CreateManeuverVoucherDto,
  AuthorizeExtraordinaryManeuverVoucherDto,
  ExpenseSettlementReceiptDto,
  GenerateExpenseReceiptDto,
  ManeuverInvoiceReconciliationDto,
  CreateManeuverReconciliationDto,
  ExpenseConceptCatalogDto,
  ExtraordinaryExpensesSummaryDto,
} from './types';

interface UseExtraordinaryExpensesOperationsProps {
  selectedCompanyId: number;
  actorName: string;
  newExpenseForm: CreateExtraordinaryExpenseDto;
  setShowNewExpenseModal: (show: boolean) => void;
  expenseToAuthorize: ExtraordinaryExpenseDto | null;
  authApproved: boolean;
  authNotes: string;
  setShowAuthorizeModal: (show: boolean) => void;
  setExpenseToAuthorize: (exp: ExtraordinaryExpenseDto | null) => void;
  newVoucherForm: CreateManeuverVoucherDto;
  setShowNewVoucherModal: (show: boolean) => void;
  selectedDriverForReceipt: string;
  receiptNotes: string;
  setShowGenerateReceiptModal: (show: boolean) => void;
  newReconciliationForm: CreateManeuverReconciliationDto;
  setShowNewReconciliationModal: (show: boolean) => void;
  setNewExpenseForm: React.Dispatch<React.SetStateAction<CreateExtraordinaryExpenseDto>>;
  setNewVoucherForm: React.Dispatch<React.SetStateAction<CreateManeuverVoucherDto>>;
  setNewReconciliationForm: React.Dispatch<React.SetStateAction<CreateManeuverReconciliationDto>>;
}

export const useExtraordinaryExpensesOperations = ({
  selectedCompanyId,
  actorName,
  newExpenseForm,
  setShowNewExpenseModal,
  expenseToAuthorize,
  authApproved,
  authNotes,
  setShowAuthorizeModal,
  setExpenseToAuthorize,
  newVoucherForm,
  setShowNewVoucherModal,
  selectedDriverForReceipt,
  receiptNotes,
  setShowGenerateReceiptModal,
  newReconciliationForm,
  setShowNewReconciliationModal,
  setNewExpenseForm,
  setNewVoucherForm,
  setNewReconciliationForm,
}: UseExtraordinaryExpensesOperationsProps) => {
  const [activeTab, setActiveTab] = useState<'expenses' | 'authorization' | 'vouchers' | 'receipts' | 'reconciliations' | 'report'>('expenses');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMessage, setFeedbackMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [summary, setSummary] = useState<ExtraordinaryExpensesSummaryDto | null>(null);
  const [expenses, setExpenses] = useState<ExtraordinaryExpenseDto[]>([]);
  const [vouchers, setVouchers] = useState<ManeuverVoucherDto[]>([]);
  const [receipts, setReceipts] = useState<ExpenseSettlementReceiptDto[]>([]);
  const [reconciliations, setReconciliations] = useState<ManeuverInvoiceReconciliationDto[]>([]);
  const [concepts, setConcepts] = useState<ExpenseConceptCatalogDto[]>([]);

  const [selectedExpenseIds, setSelectedExpenseIds] = useState<number[]>([]);
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('ALL');

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [sumRes, expRes, vmnRes, recRes, conRes, catRes] = await Promise.all([
        api.getExtraordinaryExpensesSummary(selectedCompanyId),
        api.getExtraordinaryExpenses(selectedCompanyId),
        api.getExtraordinaryManeuverVouchers(selectedCompanyId),
        api.getExpenseReceipts(selectedCompanyId),
        api.getManeuverReconciliations(selectedCompanyId),
        api.getExpenseConcepts(selectedCompanyId),
      ]);

      setSummary(sumRes);
      setExpenses(expRes || []);
      setVouchers(vmnRes || []);
      setReceipts(recRes || []);
      setReconciliations(conRes || []);
      setConcepts(catRes || []);
      setSelectedExpenseIds([]);
    } catch (err: unknown) {
      setFeedbackMessage({
        type: 'error',
        text: err instanceof Error ? err.message : 'Error al cargar datos del módulo de gastos y maniobras.',
      });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadData();
    setNewExpenseForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setNewVoucherForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setNewReconciliationForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId, loadData, setNewExpenseForm, setNewVoucherForm, setNewReconciliationForm]);

  const handleCreateExpense = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateExtraordinaryExpenseDto = {
        ...newExpenseForm,
        companyId: selectedCompanyId,
        amount: Number(newExpenseForm.amount),
      };
      await api.createExtraordinaryExpense(payload);
      setFeedbackMessage({ type: 'success', text: 'Gasto extraordinario registrado exitosamente.' });
      setShowNewExpenseModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar el gasto.';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleAuthorizeSingleExpense = async () => {
    if (!expenseToAuthorize) return;
    try {
      const payload: AuthorizeExtraordinaryExpenseDto = {
        expenseId: expenseToAuthorize.id,
        authorizerUser: actorName,
        notes: authNotes,
        approved: authApproved,
      };
      await api.authorizeExtraordinaryExpense(payload);
      setFeedbackMessage({
        type: 'success',
        text: `Gasto ${expenseToAuthorize.folio} ${authApproved ? 'autorizado' : 'rechazado'} con éxito.`,
      });
      setShowAuthorizeModal(false);
      setExpenseToAuthorize(null);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al procesar la autorización.';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleBatchAuthorize = async () => {
    if (selectedExpenseIds.length === 0) return;
    try {
      const payload: BatchAuthorizeExpensesDto = {
        expenseIds: selectedExpenseIds,
        authorizerUser: actorName,
        notes: '',
      };
      const res = await api.batchAuthorizeExtraordinaryExpenses(payload);
      setFeedbackMessage({ type: 'success', text: `Se autorizaron ${res.authorizedCount} gastos exitosamente.` });
      setSelectedExpenseIds([]);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error en la autorización masiva.';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleCreateVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateManeuverVoucherDto = {
        ...newVoucherForm,
        companyId: selectedCompanyId,
        amount: Number(newVoucherForm.amount),
      };
      await api.createExtraordinaryManeuverVoucher(payload);
      setFeedbackMessage({ type: 'success', text: 'Vale de maniobra emitido con firma digital Control.' });
      setShowNewVoucherModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al emitir vale de maniobra.';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleAuthorizeVoucher = async (voucherId: number, approved: boolean) => {
    try {
      const payload: AuthorizeExtraordinaryManeuverVoucherDto = {
        voucherId,
        authorizerUser: actorName,
        approved,
        comments: '',
      };
      await api.authorizeExtraordinaryManeuverVoucher(payload);
      setFeedbackMessage({ type: 'success', text: `Vale de maniobra ${approved ? 'autorizado' : 'cancelado'}.` });
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al procesar vale de maniobra.';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleGenerateReceipt = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const availableExpenses = expenses.filter(
        (exp) => exp.driverFullName === selectedDriverForReceipt && exp.status === 2 && !exp.receiptGenerated
      );

      if (availableExpenses.length === 0) {
        setFeedbackMessage({ type: 'error', text: 'No hay gastos autorizados pendientes de comprobación para este operador.' });
        return;
      }

      const payload: GenerateExpenseReceiptDto = {
        companyId: selectedCompanyId,
        driverEmployeeId: availableExpenses[0].driverEmployeeId,
        driverFullName: selectedDriverForReceipt,
        expenseIds: availableExpenses.map((x) => x.id),
        generatedByUser: actorName,
        comments: receiptNotes,
      };

      const res = await api.generateExpenseReceipt(payload);
      setFeedbackMessage({
        type: 'success',
        text: `Recibo de liquidación ${res.receiptFolio} generado por $${res.netSettlementAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}.`,
      });
      setShowGenerateReceiptModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al generar recibo.';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const handleCreateReconciliation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateManeuverReconciliationDto = {
        ...newReconciliationForm,
        companyId: selectedCompanyId,
        invoiceTotalAmount: Number(newReconciliationForm.invoiceTotalAmount),
        voucherAmount: Number(newReconciliationForm.voucherAmount),
        reconciledAmount: Number(newReconciliationForm.reconciledAmount),
      };
      await api.createManeuverReconciliation(payload);
      setFeedbackMessage({ type: 'success', text: 'Conciliación registrada exitosamente con folio de control.' });
      setShowNewReconciliationModal(false);
      loadData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error en conciliación.';
      setFeedbackMessage({ type: 'error', text: msg });
    }
  };

  const filteredExpenses = useMemo(() => {
    return expenses.filter((exp) => {
      const matchesSearch =
        exp.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        exp.driverFullName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        exp.conceptName.toLowerCase().includes(searchTerm.toLowerCase()) ||
        (exp.tripFolio && exp.tripFolio.toLowerCase().includes(searchTerm.toLowerCase()));

      const matchesStatus =
        statusFilter === 'ALL' ||
        (statusFilter === 'PENDING' && exp.status === 1) ||
        (statusFilter === 'AUTHORIZED' && exp.status === 2) ||
        (statusFilter === 'REJECTED' && exp.status === 3) ||
        (statusFilter === 'IN_RECEIPT' && exp.status === 4);

      return matchesSearch && matchesStatus;
    });
  }, [expenses, searchTerm, statusFilter]);

  const pendingExpenses = useMemo(() => {
    return expenses.filter((exp) => exp.status === 1);
  }, [expenses]);

  return {
    activeTab,
    setActiveTab,
    loading,
    feedbackMessage,
    setFeedbackMessage,
    summary,
    expenses,
    vouchers,
    receipts,
    reconciliations,
    concepts,
    selectedExpenseIds,
    setSelectedExpenseIds,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    filteredExpenses,
    pendingExpenses,
    loadData,
    handleCreateExpense,
    handleAuthorizeSingleExpense,
    handleBatchAuthorize,
    handleCreateVoucher,
    handleAuthorizeVoucher,
    handleGenerateReceipt,
    handleCreateReconciliation,
  };
};
