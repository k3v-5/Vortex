import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import {
  ChartOfAccountDto,
  TrialBalanceDto,
  AccountingVoucherDto,
  AccountingFiscalPeriodDto,
} from '../../types/modular-engine';
import { AccountingActiveTab, AccountingNotification } from './types';

export function useAccountingData(
  companyId: number,
  activeTab: AccountingActiveTab,
  selectedYear: number,
  selectedMonth: number,
  balanceYear: number,
  balanceMonth: number
) {
  const [loading, setLoading] = useState<boolean>(true);
  const [notification, setNotification] = useState<AccountingNotification | null>(null);
  const [vouchers, setVouchers] = useState<AccountingVoucherDto[]>([]);
  const [trialBalance, setTrialBalance] = useState<TrialBalanceDto | null>(null);
  const [accounts, setAccounts] = useState<ChartOfAccountDto[]>([]);
  const [periods, setPeriods] = useState<AccountingFiscalPeriodDto[]>([]);

  const showMsg = useCallback((type: 'success' | 'error' | 'info', message: string) => {
    setNotification({ type, message });
    setTimeout(() => setNotification(null), 7000);
  }, []);

  const clearNotification = useCallback(() => {
    setNotification(null);
  }, []);

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      if (activeTab === 'vouchers') {
        const res = await api.getVouchersByPeriod(selectedYear, selectedMonth);
        setVouchers(res || []);
      } else if (activeTab === 'trialBalance') {
        try {
          const res = await api.getTrialBalanceById(1);
          setTrialBalance(res);
        } catch {
          setTrialBalance(null);
        }
      } else if (activeTab === 'accounts') {
        const res = await api.getAccountingAccounts();
        setAccounts(res || []);
      } else if (activeTab === 'periods') {
        const res = await api.getFiscalPeriods(selectedYear);
        setPeriods(res || []);
      }
    } catch (err: unknown) {
      const e = err as Error;
      showMsg('error', `Error al cargar datos contables: ${e.message}`);
    } finally {
      setLoading(false);
    }
  }, [activeTab, selectedYear, selectedMonth, showMsg]);

  useEffect(() => {
    setActiveCompanyId(companyId);
    loadData();
  }, [companyId, activeTab, selectedYear, selectedMonth, balanceYear, balanceMonth, loadData]);

  return {
    loading,
    setLoading,
    notification,
    clearNotification,
    showMsg,
    vouchers,
    trialBalance,
    setTrialBalance,
    accounts,
    periods,
    loadData,
  };
}
