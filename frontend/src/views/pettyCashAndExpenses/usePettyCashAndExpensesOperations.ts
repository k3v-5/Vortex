import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { usePettyCashForms } from './usePettyCashForms';
import {
  PettyCashTabType,
  PettyCashFundDto,
  PettyCashMovementDto,
  PettyCashVoucherDetailDto,
  ExtraordinaryTripExpenseDto,
  PettyCashSummaryDto,
  AuthorizeMovementOrExpensePayload
} from './types';

export function usePettyCashAndExpensesOperations(propCompanyId?: number) {
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [companyId, setCompanyId] = useState<number>(() => propCompanyId || getActiveCompanyId() || 1);

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map(c => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`
      }));
    }
    return [
      { value: '1', label: '1 - Vortex Transportes' }
    ];
  }, [availableCompanies]);

  const [activeTab, setActiveTab] = useState<PettyCashTabType>('funds');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  const [summary, setSummary] = useState<PettyCashSummaryDto | null>(null);
  const [funds, setFunds] = useState<PettyCashFundDto[]>([]);
  const [movements, setMovements] = useState<PettyCashMovementDto[]>([]);
  const [extraordinaryExpenses, setExtraordinaryExpenses] = useState<ExtraordinaryTripExpenseDto[]>([]);

  const [selectedFundId, setSelectedFundId] = useState<number | null>(null);
  const [selectedMovement, setSelectedMovement] = useState<PettyCashMovementDto | null>(null);
  const [vouchers, setVouchers] = useState<PettyCashVoucherDetailDto[]>([]);
  const [loadingVouchers, setLoadingVouchers] = useState<boolean>(false);

  const [fundsSearch, setFundsSearch] = useState<string>('');
  const [movementsSearch, setMovementsSearch] = useState<string>('');
  const [expenseFilterStatus, setExpenseFilterStatus] = useState<string>('TODOS');
  const [browserSelection, setBrowserSelection] = useState<string>('brw-edo-cta-caja-chica');

  const forms = usePettyCashForms(funds, (msg) => setError(msg));

  const fetchData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const [sumRes, fundsRes, movRes, expRes] = await Promise.all([
        api.pettyCash.getSummary(),
        api.pettyCash.getFunds(),
        api.pettyCash.getMovements(),
        api.pettyCash.getExtraordinaryExpenses()
      ]);
      setSummary(sumRes);
      setFunds(fundsRes);
      setMovements(movRes);
      setExtraordinaryExpenses(expRes);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al sincronizar datos de caja chica y fondos operativos';
      setError(msg);
    } finally {
      setLoading(false);
    }
  }, []);

  const handleCompanyChange = async (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
    fetchData();
  };

  useEffect(() => {
    fetchData();
  }, [fetchData]);

  const loadMovementVouchers = async (movement: PettyCashMovementDto) => {
    try {
      setSelectedMovement(movement);
      setLoadingVouchers(true);
      const res = await api.pettyCash.getVouchers(movement.id);
      setVouchers(res);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar comprobantes');
    } finally {
      setLoadingVouchers(false);
    }
  };

  const filteredFunds = useMemo(() => {
    return funds.filter(f =>
      f.fundCode.toLowerCase().includes(fundsSearch.toLowerCase()) ||
      f.fundName.toLowerCase().includes(fundsSearch.toLowerCase()) ||
      f.terminalOrHub.toLowerCase().includes(fundsSearch.toLowerCase()) ||
      f.custodianEmployeeName.toLowerCase().includes(fundsSearch.toLowerCase())
    );
  }, [funds, fundsSearch]);

  const filteredMovements = useMemo(() => {
    return movements.filter(m => {
      const matchesFund = selectedFundId ? m.fundId === selectedFundId : true;
      const matchesSearch =
        m.movementFolio.toLowerCase().includes(movementsSearch.toLowerCase()) ||
        m.conceptReason.toLowerCase().includes(movementsSearch.toLowerCase()) ||
        m.beneficiaryOrPayee.toLowerCase().includes(movementsSearch.toLowerCase()) ||
        m.requestingEmployeeName.toLowerCase().includes(movementsSearch.toLowerCase());
      return matchesFund && matchesSearch;
    });
  }, [movements, selectedFundId, movementsSearch]);

  const filteredExtraordinaryExpenses = useMemo(() => {
    return extraordinaryExpenses.filter(e => {
      if (expenseFilterStatus === 'TODOS') return true;
      return e.status === expenseFilterStatus;
    });
  }, [extraordinaryExpenses, expenseFilterStatus]);

  const handleSaveFund = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      if (forms.editingFund) {
        await api.pettyCash.updateFund(forms.editingFund.id, forms.fundForm);
      } else {
        await api.pettyCash.createFund(forms.fundForm);
      }
      forms.setShowFundModal(false);
      forms.setEditingFund(null);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'No se pudo guardar el fondo fijo';
      setError(`Error: ${msg}`);
    }
  };

  const handleSaveMovement = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.pettyCash.createMovement(forms.movementForm);
      forms.setShowMovementModal(false);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'No se pudo registrar el movimiento';
      setError(`Error: ${msg}`);
    }
  };

  const handleSaveVoucher = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedMovement) return;
    try {
      setError(null);
      await api.pettyCash.addVoucher(selectedMovement.id, {
        ...forms.voucherForm,
        movementId: selectedMovement.id
      });
      forms.setShowVoucherModal(false);
      await loadMovementVouchers(selectedMovement);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'No se pudo registrar el comprobante';
      setError(`Error: ${msg}`);
    }
  };

  const handleSaveExpense = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.pettyCash.registerExtraordinaryExpense(forms.expenseForm);
      forms.setShowExpenseModal(false);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'No se pudo registrar el gasto extraordinario';
      setError(`Error: ${msg}`);
    }
  };

  const handleSaveTransfer = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.pettyCash.transferFunds(forms.transferForm);
      forms.setShowTransferModal(false);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'No se pudo ejecutar la transferencia';
      setError(`Error: ${msg}`);
    }
  };

  const handleExecuteAuthorization = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.authTarget) return;
    try {
      setError(null);
      const payload: AuthorizeMovementOrExpensePayload = {
        targetId: forms.authTarget.id,
        targetType: forms.authTarget.type,
        isApproved: forms.authApproved,
        reasonOrNotes: forms.authNotes
      };
      await api.pettyCash.authorizeTransaction(payload);
      forms.setShowAuthModal(false);
      forms.setAuthTarget(null);
      await fetchData();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'No se pudo procesar la autorización';
      setError(`Error: ${msg}`);
    }
  };

  return {
    isPlatformOwner,
    companyId,
    companyOptions,
    handleCompanyChange,
    activeTab,
    setActiveTab,
    loading,
    error,
    fetchData,
    summary,
    funds,
    filteredFunds,
    movements,
    filteredMovements,
    extraordinaryExpenses,
    filteredExtraordinaryExpenses,
    selectedFundId,
    setSelectedFundId,
    selectedMovement,
    vouchers,
    loadingVouchers,
    loadMovementVouchers,
    fundsSearch,
    setFundsSearch,
    movementsSearch,
    setMovementsSearch,
    expenseFilterStatus,
    setExpenseFilterStatus,
    browserSelection,
    setBrowserSelection,
    showFundModal: forms.showFundModal,
    setShowFundModal: forms.setShowFundModal,
    editingFund: forms.editingFund,
    fundForm: forms.fundForm,
    setFundForm: forms.setFundForm,
    handleSaveFund,
    openFundCreate: forms.openFundCreate,
    openFundEdit: forms.openFundEdit,
    showMovementModal: forms.showMovementModal,
    setShowMovementModal: forms.setShowMovementModal,
    movementForm: forms.movementForm,
    setMovementForm: forms.setMovementForm,
    handleSaveMovement,
    openMovementCreate: forms.openMovementCreate,
    showVoucherModal: forms.showVoucherModal,
    setShowVoucherModal: forms.setShowVoucherModal,
    voucherForm: forms.voucherForm,
    setVoucherForm: forms.setVoucherForm,
    handleSaveVoucher,
    showExpenseModal: forms.showExpenseModal,
    setShowExpenseModal: forms.setShowExpenseModal,
    expenseForm: forms.expenseForm,
    setExpenseForm: forms.setExpenseForm,
    handleSaveExpense,
    openExpenseCreate: forms.openExpenseCreate,
    showTransferModal: forms.showTransferModal,
    setShowTransferModal: forms.setShowTransferModal,
    transferForm: forms.transferForm,
    setTransferForm: forms.setTransferForm,
    handleSaveTransfer,
    openTransferModal: forms.openTransferModal,
    showAuthModal: forms.showAuthModal,
    setShowAuthModal: forms.setShowAuthModal,
    authTarget: forms.authTarget,
    authApproved: forms.authApproved,
    authNotes: forms.authNotes,
    setAuthNotes: forms.setAuthNotes,
    handleExecuteAuthorization,
    openAuthModal: forms.openAuthModal
  };
}
