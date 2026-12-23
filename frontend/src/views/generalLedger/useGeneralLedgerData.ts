import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  JournalEntrySummaryDto,
  AccountingAccountDto,
  AccountingPeriodDto,
  TrialBalanceAccountDto,
  DiotRecordDto,
  GeneralLedgerStatsDto,
} from '../../types/modular-engine';
import type { GeneralLedgerTabId } from './types';

export const useGeneralLedgerData = (initialCompanyId?: number) => {
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId() || 1
  );

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [
      { value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` },
    ];
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<GeneralLedgerTabId>('entries');
  const [entries, setEntries] = useState<JournalEntrySummaryDto[]>([]);
  const [accounts, setAccounts] = useState<AccountingAccountDto[]>([]);
  const [periods, setPeriods] = useState<AccountingPeriodDto[]>([]);
  const [trialBalance, setTrialBalance] = useState<TrialBalanceAccountDto[]>([]);
  const [diotRecords, setDiotRecords] = useState<DiotRecordDto[]>([]);
  const [stats, setStats] = useState<GeneralLedgerStatsDto | null>(null);

  const [fiscalYear, setFiscalYear] = useState<number>(2026);
  const [fiscalMonth, setFiscalMonth] = useState<number>(new Date().getMonth() + 1);
  const [entryTypeFilter, setEntryTypeFilter] = useState<string>('TODOS');
  const [searchTerm, setSearchTerm] = useState<string>('');
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [entriesData, accountsData, periodsData, statsData] = await Promise.all([
        api.getGeneralLedgerEntries({ companyId: selectedCompanyId, fiscalYear }),
        api.getGeneralLedgerAccounts(selectedCompanyId),
        api.getAccountingPeriods(selectedCompanyId, fiscalYear),
        api.getGeneralLedgerStats(selectedCompanyId),
      ]);

      setEntries(entriesData || []);
      setAccounts(accountsData || []);
      setPeriods(periodsData || []);
      setStats(statsData || null);

      if (activeTab === 'trial-balance') {
        const tbData = await api.getGeneralLedgerTrialBalance(selectedCompanyId, fiscalYear, fiscalMonth);
        setTrialBalance(tbData || []);
      } else if (activeTab === 'diot') {
        const diotData = await api.getGeneralLedgerDiotRecords(selectedCompanyId, fiscalYear, fiscalMonth);
        setDiotRecords(diotData || []);
      }
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error cargando módulo contable');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, fiscalYear, fiscalMonth, activeTab]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const filteredEntries = useMemo(() => {
    return entries.filter((e) => {
      const matchesSearch =
        e.folio.toLowerCase().includes(searchTerm.toLowerCase()) ||
        e.concept.toLowerCase().includes(searchTerm.toLowerCase()) ||
        (e.beneficiaryName && e.beneficiaryName.toLowerCase().includes(searchTerm.toLowerCase()));

      const matchesType =
        entryTypeFilter === 'TODOS' ||
        (entryTypeFilter === 'INGRESO' && e.entryType === 1) ||
        (entryTypeFilter === 'EGRESO' && e.entryType === 2) ||
        (entryTypeFilter === 'DIARIO' && e.entryType === 3);

      return matchesSearch && matchesType;
    });
  }, [entries, searchTerm, entryTypeFilter]);

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    handleCompanyChange,
    isPlatformOwner,
    companyOptions,
    activeTab,
    setActiveTab,
    entries,
    accounts,
    periods,
    trialBalance,
    diotRecords,
    stats,
    fiscalYear,
    setFiscalYear,
    fiscalMonth,
    setFiscalMonth,
    entryTypeFilter,
    setEntryTypeFilter,
    searchTerm,
    setSearchTerm,
    loading,
    error,
    setError,
    filteredEntries,
    loadData,
  };
};
