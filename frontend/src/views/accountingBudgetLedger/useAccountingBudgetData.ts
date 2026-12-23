import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  AccountingBudgetAndXmlLedgerSummaryDto,
  AccountingAnnualBudgetDto,
  AccountingPeriodBalanceRecordDto,
  CompanyAccountingParameterRecordDto,
  EmployerContributionAccountMappingDto,
  SatElectronicAccountingXmlSubmissionDto,
  JournalPolicyRegenerationBatchDto
} from '../../types/modular-engine';

export function useAccountingBudgetData(initialCompanyId?: number) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [summary, setSummary] = useState<AccountingBudgetAndXmlLedgerSummaryDto | null>(null);
  const [budgets, setBudgets] = useState<AccountingAnnualBudgetDto[]>([]);
  const [periods, setPeriods] = useState<AccountingPeriodBalanceRecordDto[]>([]);
  const [parameters, setParameters] = useState<CompanyAccountingParameterRecordDto[]>([]);
  const [contributionMappings, setContributionMappings] = useState<EmployerContributionAccountMappingDto[]>([]);
  const [xmlSubmissions, setXmlSubmissions] = useState<SatElectronicAccountingXmlSubmissionDto[]>([]);
  const [regenerationBatches, setRegenerationBatches] = useState<JournalPolicyRegenerationBatchDto[]>([]);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  const fetchData = useCallback(async () => {
    try {
      setError(null);
      setLoading(true);
      const [sumRes, budRes, perRes, parRes, mapRes, xmlRes, batRes] = await Promise.all([
        api.accountingBudgetAndXmlLedger.getSummary(selectedCompanyId),
        api.accountingBudgetAndXmlLedger.getAnnualBudgets(selectedCompanyId, 1, 50, undefined, searchTerm),
        api.accountingBudgetAndXmlLedger.getPeriodBalances(selectedCompanyId, 1, 50),
        api.accountingBudgetAndXmlLedger.getAccountingParameters(selectedCompanyId, 1, 50),
        api.accountingBudgetAndXmlLedger.getContributionMappings(selectedCompanyId, 1, 50),
        api.accountingBudgetAndXmlLedger.getSatXmlSubmissions(selectedCompanyId, 1, 50),
        api.accountingBudgetAndXmlLedger.getRegenerationBatches(selectedCompanyId, 1, 50)
      ]);

      setSummary(sumRes);
      setBudgets(budRes.items || []);
      setPeriods(perRes.items || []);
      setParameters(parRes.items || []);
      setContributionMappings(mapRes.items || []);
      setXmlSubmissions(xmlRes.items || []);
      setRegenerationBatches(batRes.items || []);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando datos contables y presupuestos');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, searchTerm]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    fetchData();
  }, [selectedCompanyId, fetchData]);

  const filteredBudgets = budgets.filter(
    (b) =>
      !searchTerm ||
      b.accountCode.toLowerCase().includes(searchTerm.toLowerCase()) ||
      b.accountName.toLowerCase().includes(searchTerm.toLowerCase()) ||
      b.costCenterCode.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    loading,
    error,
    setError,
    searchTerm,
    setSearchTerm,
    summary,
    budgets,
    filteredBudgets,
    periods,
    parameters,
    contributionMappings,
    xmlSubmissions,
    regenerationBatches,
    fetchData,
  };
}
