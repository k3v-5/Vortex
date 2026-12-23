import { useState } from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import {
  BankAccountSummary,
  BankAccountDetails,
  CreateBankAccountPayload,
  BankMovementSummary,
  BankMovementDetails,
  CreateBankMovementPayload,
  ReconcileBankMovementPayload,
  PaymentComplementSummary,
  PaymentComplementDetails,
  CreatePaymentComplementPayload,
  TreasuryHealthResult,
  TreasuryTab,
} from './types';

export function useTreasuryOperations() {
  const [loading, setLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [accounts, setAccounts] = useState<BankAccountSummary[]>([]);
  const [selectedAccount, setSelectedAccount] = useState<BankAccountDetails | null>(null);
  const [accountHealthMap, setAccountHealthMap] = useState<Record<number, TreasuryHealthResult>>({});

  const [movements, setMovements] = useState<BankMovementSummary[]>([]);
  const [selectedMovement, setSelectedMovement] = useState<BankMovementDetails | null>(null);

  const [complements, setComplements] = useState<PaymentComplementSummary[]>([]);
  const [selectedComplement, setSelectedComplement] = useState<PaymentComplementDetails | null>(null);

  const loadData = async (activeCompanyId: number, activeTab: TreasuryTab) => {
    setLoading(true);
    setErrorMsg(null);
    try {
      if (activeTab === 'accounts') {
        const accs = await api.getBankAccounts(activeCompanyId || undefined);
        setAccounts(accs);

        const healthMap: Record<number, TreasuryHealthResult> = {};
        for (const acc of accs) {
          try {
            const h = await api.getAccountHealth(acc.id);
            healthMap[acc.id] = h;
          } catch {
            // Non-blocking health probe
          }
        }
        setAccountHealthMap(healthMap);
      } else if (activeTab === 'movements') {
        const movs = await api.getBankMovements({ companyId: activeCompanyId || undefined });
        setMovements(movs);
        if (accounts.length === 0) {
          const accs = await api.getBankAccounts(activeCompanyId || undefined);
          setAccounts(accs);
        }
      } else if (activeTab === 'complements') {
        const reps = await api.getPaymentComplements({ companyId: activeCompanyId || undefined });
        setComplements(reps);
      }
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error synchronizing treasury data.';
      setErrorMsg(message);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateAccount = async (
    payload: CreateBankAccountPayload,
    activeCompanyId: number,
    onSuccess: () => void
  ) => {
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.createBankAccount({ ...payload, companyId: activeCompanyId });
      setSuccessMsg('Bank account registered successfully.');
      onSuccess();
      await loadData(activeCompanyId, 'accounts');
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error registering bank account.';
      setErrorMsg(message);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateMovement = async (
    payload: CreateBankMovementPayload,
    activeCompanyId: number,
    onSuccess: () => void
  ) => {
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.createBankMovement({ ...payload, companyId: activeCompanyId });
      setSuccessMsg('Bank movement recorded and ledger updated.');
      onSuccess();
      await loadData(activeCompanyId, 'movements');
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error recording bank movement.';
      setErrorMsg(message);
    } finally {
      setLoading(false);
    }
  };

  const handleReconcileSubmit = async (
    movement: BankMovementSummary | null,
    payload: ReconcileBankMovementPayload,
    activeCompanyId: number,
    onSuccess: () => void
  ) => {
    if (!movement) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.reconcileBankMovement(movement.id, payload);
      setSuccessMsg(`Movement ${movement.movementFolio} reconciled successfully.`);
      onSuccess();
      await loadData(activeCompanyId, 'movements');
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error reconciling bank movement.';
      setErrorMsg(message);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateComplement = async (
    payload: CreatePaymentComplementPayload,
    activeCompanyId: number,
    onSuccess: () => void
  ) => {
    setLoading(true);
    setErrorMsg(null);
    try {
      await api.createPaymentComplement({ ...payload, companyId: activeCompanyId });
      setSuccessMsg('SAT Payment Complement (REP 2.0) draft issued.');
      onSuccess();
      await loadData(activeCompanyId, 'complements');
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error issuing payment receipt complement.';
      setErrorMsg(message);
    } finally {
      setLoading(false);
    }
  };

  const handleStampComplement = async (id: number, activeCompanyId: number) => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const result = await api.stampPaymentComplement(id);
      setSuccessMsg(`Complement stamped successfully with PAC. Fiscal UUID: ${result.stamp?.satUuid}`);
      await loadData(activeCompanyId, 'complements');
      if (selectedComplement?.id === id) {
        setSelectedComplement(result);
      }
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error stamping payment complement.';
      setErrorMsg(message);
    } finally {
      setLoading(false);
    }
  };

  const handleCancelComplement = async (id: number, activeCompanyId: number) => {
    if (!(await vortexConfirm('¿Está seguro de solicitar la cancelación fiscal de este comprobante?', { tone: 'danger' }))) return;
    setLoading(true);
    setErrorMsg(null);
    try {
      const result = await api.cancelPaymentComplement(id, '02');
      setSuccessMsg(`Fiscal voucher ${result.folio} cancelled successfully.`);
      await loadData(activeCompanyId, 'complements');
      if (selectedComplement?.id === id) {
        setSelectedComplement(result);
      }
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error cancelling tax voucher.';
      setErrorMsg(message);
    } finally {
      setLoading(false);
    }
  };

  const openAccountDetails = async (id: number) => {
    setLoading(true);
    try {
      const details = await api.getBankAccountById(id);
      setSelectedAccount(details);
      return true;
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error retrieving bank account details.';
      setErrorMsg(message);
      return false;
    } finally {
      setLoading(false);
    }
  };

  const openMovementDetails = async (id: number) => {
    setLoading(true);
    try {
      const details = await api.getBankMovementById(id);
      setSelectedMovement(details);
      return true;
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error retrieving movement details.';
      setErrorMsg(message);
      return false;
    } finally {
      setLoading(false);
    }
  };

  const openComplementDetails = async (id: number) => {
    setLoading(true);
    try {
      const details = await api.getPaymentComplementById(id);
      setSelectedComplement(details);
      return true;
    } catch (err: unknown) {
      const message = err instanceof Error ? err.message : 'Error retrieving complement details.';
      setErrorMsg(message);
      return false;
    } finally {
      setLoading(false);
    }
  };

  return {
    loading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    accounts,
    selectedAccount,
    setSelectedAccount,
    accountHealthMap,
    movements,
    selectedMovement,
    setSelectedMovement,
    complements,
    selectedComplement,
    setSelectedComplement,
    loadData,
    handleCreateAccount,
    handleCreateMovement,
    handleReconcileSubmit,
    handleCreateComplement,
    handleStampComplement,
    handleCancelComplement,
    openAccountDetails,
    openMovementDetails,
    openComplementDetails,
  };
}
