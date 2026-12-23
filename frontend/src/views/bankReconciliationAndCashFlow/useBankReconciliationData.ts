import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId as setGlobalActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  BankStatementItem,
  BankReconciliationRecordItem,
  CashFlowForecastProjection,
  BankReconciliationDashboardSummary,
} from '../../types/modular-engine';

export function useBankReconciliationData(propCompanyId?: number) {
  const { user } = useAuth();
  const [activeCompanyId, setActiveCompanyId] = useState<number>(
    propCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );

  useEffect(() => {
    if (propCompanyId && propCompanyId !== activeCompanyId) {
      setActiveCompanyId(propCompanyId);
      setGlobalActiveCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  const handleCompanyChange = (id: number) => {
    setActiveCompanyId(id);
    setGlobalActiveCompanyId(id);
  };

  const [loading, setLoading] = useState(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [dashboard, setDashboard] = useState<BankReconciliationDashboardSummary | null>(null);
  const [records, setRecords] = useState<BankReconciliationRecordItem[]>([]);
  const [statementItems, setStatementItems] = useState<BankStatementItem[]>([]);
  const [cashFlowProjection, setCashFlowProjection] = useState<CashFlowForecastProjection | null>(null);

  const [statementStatusFilter, setStatementStatusFilter] = useState<string>('');
  const [searchStatement, setSearchStatement] = useState<string>('');

  const loadData = useCallback(async () => {
    setLoading(true);
    setErrorMsg(null);
    try {
      const [dash, recs, stmts, flow] = await Promise.all([
        api.getBankReconciliationDashboardSummary(activeCompanyId),
        api.getBankReconciliationRecords(activeCompanyId),
        api.getBankStatementItems(activeCompanyId),
        api.getCashFlowProjection(activeCompanyId),
      ]);
      setDashboard(dash);
      setRecords(recs);
      setStatementItems(stmts);
      setCashFlowProjection(flow);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error synchronizing bank reconciliation and cash flow data.');
    } finally {
      setLoading(false);
    }
  }, [activeCompanyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const filteredStatements = useMemo(() => {
    return statementItems.filter((item) => {
      const matchesStatus =
        statementStatusFilter === '' ||
        statementStatusFilter === 'TODOS' ||
        item.status === statementStatusFilter;
      const matchesSearch =
        searchStatement === '' ||
        item.bankReference.toLowerCase().includes(searchStatement.toLowerCase()) ||
        item.concept.toLowerCase().includes(searchStatement.toLowerCase()) ||
        item.speiTrackingKey.toLowerCase().includes(searchStatement.toLowerCase()) ||
        item.counterpartyName.toLowerCase().includes(searchStatement.toLowerCase());
      return matchesStatus && matchesSearch;
    });
  }, [statementItems, statementStatusFilter, searchStatement]);

  return {
    activeCompanyId,
    handleCompanyChange,
    loading,
    setLoading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    dashboard,
    records,
    setRecords,
    statementItems,
    cashFlowProjection,
    filteredStatements,
    statementStatusFilter,
    setStatementStatusFilter,
    searchStatement,
    setSearchStatement,
    loadData,
  };
}
