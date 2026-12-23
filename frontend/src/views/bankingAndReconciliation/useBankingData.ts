import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  BankingInstitutionDto,
  CorporateBankAccountDto,
  BeneficiaryBankAccountDto,
  TreasuryMovementDto,
  InterbankTransferDto,
  BankReconciliationPeriodDto,
  BankStatementImportItemDto,
  BankingKpiSummaryDto,
} from '../../types/modular-engine';

export const useBankingData = (initialCompanyId?: number) => {
  const { user } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [kpis, setKpis] = useState<BankingKpiSummaryDto | null>(null);
  const [institutions, setInstitutions] = useState<BankingInstitutionDto[]>([]);
  const [accounts, setAccounts] = useState<CorporateBankAccountDto[]>([]);
  const [movements, setMovements] = useState<TreasuryMovementDto[]>([]);
  const [transfers, setTransfers] = useState<InterbankTransferDto[]>([]);
  const [periods, setPeriods] = useState<BankReconciliationPeriodDto[]>([]);
  const [beneficiaries, setBeneficiaries] = useState<BeneficiaryBankAccountDto[]>([]);
  const [selectedPeriod, setSelectedPeriod] = useState<BankReconciliationPeriodDto | null>(null);
  const [statementItems, setStatementItems] = useState<BankStatementImportItemDto[]>([]);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
      setActiveCompanyId(initialCompanyId);
    }
  }, [initialCompanyId, selectedCompanyId]);

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [kpiRes, instRes, accRes, movRes, trfRes, perRes, benRes] = await Promise.all([
        api.bankingAndReconciliation.getKpiSummary(selectedCompanyId),
        api.bankingAndReconciliation.getInstitutions(selectedCompanyId),
        api.bankingAndReconciliation.getCompanyAccounts(selectedCompanyId),
        api.bankingAndReconciliation.getTreasuryMovements(selectedCompanyId),
        api.bankingAndReconciliation.getTransfers(selectedCompanyId),
        api.bankingAndReconciliation.getReconciliationPeriods(selectedCompanyId),
        api.bankingAndReconciliation.getBeneficiaryAccounts(selectedCompanyId),
      ]);

      setKpis(kpiRes);
      setInstitutions(instRes);
      setAccounts(accRes);
      setMovements(movRes);
      setTransfers(trfRes);
      setPeriods(perRes);
      setBeneficiaries(benRes);

      if (perRes.length > 0) {
        const periodToSelect = selectedPeriod
          ? perRes.find((p) => p.id === selectedPeriod.id) || perRes[0]
          : perRes[0];
        setSelectedPeriod(periodToSelect);
        const stmt = await api.bankingAndReconciliation.getStatementItems(periodToSelect.id, selectedCompanyId);
        setStatementItems(stmt);
      } else {
        setSelectedPeriod(null);
        setStatementItems([]);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos bancarios.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, selectedPeriod]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleSelectPeriod = async (period: BankReconciliationPeriodDto) => {
    setSelectedPeriod(period);
    try {
      const items = await api.bankingAndReconciliation.getStatementItems(period.id, selectedCompanyId);
      setStatementItems(items);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar partidas de extracto bancario.');
    }
  };

  const handleCompanyChange = (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
  };

  return {
    selectedCompanyId,
    handleCompanyChange,
    loading,
    error,
    setError,
    searchTerm,
    setSearchTerm,
    kpis,
    institutions,
    accounts,
    movements,
    transfers,
    periods,
    beneficiaries,
    selectedPeriod,
    setSelectedPeriod,
    statementItems,
    setStatementItems,
    handleSelectPeriod,
    loadData,
  };
};
