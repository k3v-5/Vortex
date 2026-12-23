import { useState, useEffect, useCallback, useMemo } from 'react';
import { api } from '../../api/client';
import {
  BankingTreasuryDashboardSummary,
  CompanyBankAccount,
  BankMovementSummary,
  BankInternalTransfer,
  BankBeneficiaryAccount,
  BankConciliationAuditRecord,
} from '../../types/modular-engine';

export function useBankingTreasuryData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMessage, setFeedbackMessage] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [dashboard, setDashboard] = useState<BankingTreasuryDashboardSummary | null>(null);
  const [accounts, setAccounts] = useState<CompanyBankAccount[]>([]);
  const [movements, setMovements] = useState<BankMovementSummary[]>([]);
  const [transfers, setTransfers] = useState<BankInternalTransfer[]>([]);
  const [beneficiaries, setBeneficiaries] = useState<BankBeneficiaryAccount[]>([]);
  const [conciliations, setConciliations] = useState<BankConciliationAuditRecord[]>([]);

  const [selectedAccountId, setSelectedAccountId] = useState<number | undefined>(undefined);
  const [movementStatusFilter, setMovementStatusFilter] = useState<string>('');
  const [transferStatusFilter, setTransferStatusFilter] = useState<string>('');
  const [beneficiaryTypeFilter, setBeneficiaryTypeFilter] = useState<string>('');
  const [searchTerm, setSearchTerm] = useState<string>('');

  const loadData = useCallback(async () => {
    setLoading(true);
    setFeedbackMessage(null);
    try {
      const [dashRes, accRes, movRes, transfRes, benRes, concRes] = await Promise.all([
        api.bankingTreasury.getDashboardSummary(),
        api.bankingTreasury.getAccounts(selectedCompanyId),
        api.bankingTreasury.getMovements({ accountId: selectedAccountId, status: movementStatusFilter || undefined }),
        api.bankingTreasury.getTransfers({ status: transferStatusFilter || undefined }),
        api.bankingTreasury.getBeneficiaries(beneficiaryTypeFilter || undefined),
        api.bankingTreasury.getConciliationAuditRecords(),
      ]);

      setDashboard(dashRes);
      setAccounts(accRes);
      setMovements(movRes);
      setTransfers(transfRes);
      setBeneficiaries(benRes);
      setConciliations(concRes);

      if (accRes.length > 0 && !selectedAccountId) {
        setSelectedAccountId(accRes[0].id);
      }
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al consultar datos de bancos y tesorería';
      setFeedbackMessage({ type: 'error', text: msg });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, selectedAccountId, movementStatusFilter, transferStatusFilter, beneficiaryTypeFilter]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const filteredAccounts = useMemo(() => {
    const term = searchTerm.toLowerCase();
    return accounts.filter(
      (a) =>
        a.alias.toLowerCase().includes(term) ||
        a.bankName.toLowerCase().includes(term) ||
        a.accountNumber.includes(searchTerm) ||
        a.clabe.includes(searchTerm)
    );
  }, [accounts, searchTerm]);

  const filteredMovements = useMemo(() => {
    const term = searchTerm.toLowerCase();
    return movements.filter(
      (m) =>
        m.movementFolio.toLowerCase().includes(term) ||
        m.concept.toLowerCase().includes(term) ||
        m.referenceNumber.toLowerCase().includes(term) ||
        (m.beneficiaryOrClientName && m.beneficiaryOrClientName.toLowerCase().includes(term))
    );
  }, [movements, searchTerm]);

  const filteredTransfers = useMemo(() => {
    const term = searchTerm.toLowerCase();
    return transfers.filter(
      (t) =>
        t.transferFolio.toLowerCase().includes(term) ||
        t.concept.toLowerCase().includes(term) ||
        t.speiTrackingKey.toLowerCase().includes(term) ||
        t.sourceBankName.toLowerCase().includes(term) ||
        t.destinationBankName.toLowerCase().includes(term)
    );
  }, [transfers, searchTerm]);

  const filteredBeneficiaries = useMemo(() => {
    const term = searchTerm.toLowerCase();
    return beneficiaries.filter(
      (b) =>
        b.beneficiaryName.toLowerCase().includes(term) ||
        b.beneficiaryRfc.toLowerCase().includes(term) ||
        b.clabe18Digits.includes(searchTerm) ||
        b.institutionName.toLowerCase().includes(term)
    );
  }, [beneficiaries, searchTerm]);

  return {
    loading,
    setLoading,
    feedbackMessage,
    setFeedbackMessage,
    dashboard,
    accounts,
    movements,
    transfers,
    beneficiaries,
    conciliations,
    selectedAccountId,
    setSelectedAccountId,
    movementStatusFilter,
    setMovementStatusFilter,
    transferStatusFilter,
    setTransferStatusFilter,
    beneficiaryTypeFilter,
    setBeneficiaryTypeFilter,
    searchTerm,
    setSearchTerm,
    filteredAccounts,
    filteredMovements,
    filteredTransfers,
    filteredBeneficiaries,
    loadData,
  };
}
