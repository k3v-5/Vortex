import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  ErpAccountingKpisDto,
  SapAccountConceptDto,
  AccountingPeriodDto,
  InProcessAccountingVoucherDto,
  CorporateBudgetPlanningDto,
  InterAccountFundTransferDto,
  FinancialBillingCutoffDto,
  LogisticsAgingBalanceItemDto,
  CorporateExpenseCardDto,
} from '../../types/modular-engine';

export function useErpAccountingData(companyId: number) {
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<ErpAccountingKpisDto | null>(null);
  const [sapConcepts, setSapConcepts] = useState<SapAccountConceptDto[]>([]);
  const [periods, setPeriods] = useState<AccountingPeriodDto[]>([]);
  const [vouchers, setVouchers] = useState<InProcessAccountingVoucherDto[]>([]);
  const [budgets, setBudgets] = useState<CorporateBudgetPlanningDto[]>([]);
  const [transfers, setTransfers] = useState<InterAccountFundTransferDto[]>([]);
  const [cutoffs, setCutoffs] = useState<FinancialBillingCutoffDto[]>([]);
  const [agingBalances, setAgingBalances] = useState<LogisticsAgingBalanceItemDto[]>([]);
  const [expenseCards, setExpenseCards] = useState<CorporateExpenseCardDto[]>([]);

  const loadData = useCallback(async () => {
    setError(null);
    setLoading(true);
    try {
      const [
        kpisData,
        conceptsData,
        periodsData,
        vouchersData,
        budgetsData,
        transfersData,
        cutoffsData,
        agingData,
        cardsData,
      ] = await Promise.all([
        api.erpAccounting.getKpis(companyId),
        api.erpAccounting.getSapConcepts(companyId),
        api.erpAccounting.getAccountingPeriods(companyId),
        api.erpAccounting.getInProcessVouchers(companyId),
        api.erpAccounting.getCorporateBudgets(companyId),
        api.erpAccounting.getInterAccountTransfers(companyId),
        api.erpAccounting.getFinancialCutoffs(companyId),
        api.erpAccounting.getLogisticsAgingBalances(companyId),
        api.erpAccounting.getExpenseCards(companyId),
      ]);

      setKpis(kpisData);
      setSapConcepts(conceptsData);
      setPeriods(periodsData);
      setVouchers(vouchersData);
      setBudgets(budgetsData);
      setTransfers(transfersData);
      setCutoffs(cutoffsData);
      setAgingBalances(agingData);
      setExpenseCards(cardsData);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando integración contable ERP/SAP');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    loading,
    error,
    setError,
    kpis,
    sapConcepts,
    periods,
    vouchers,
    budgets,
    transfers,
    cutoffs,
    agingBalances,
    expenseCards,
    loadData,
  };
}
