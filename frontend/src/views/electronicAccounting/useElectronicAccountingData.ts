import { useState, useEffect, useMemo, useCallback } from 'react';
import { api } from '../../api/client';
import {
  ElectronicAccountDto,
  ElectronicJournalVoucherDto,
  ElectronicAccountingPeriodDto,
  ElectronicTrialBalanceReportDto,
  ElectronicSatXmlBatchDto,
  ElectronicAccountingSummaryDto,
} from './types';

export const useElectronicAccountingData = (
  companyId: number,
  fiscalYear: number,
  periodNumber: number
) => {
  const [loading, setLoading] = useState<boolean>(true);
  const [accounts, setAccounts] = useState<ElectronicAccountDto[]>([]);
  const [vouchers, setVouchers] = useState<ElectronicJournalVoucherDto[]>([]);
  const [periods, setPeriods] = useState<ElectronicAccountingPeriodDto[]>([]);
  const [trialBalance, setTrialBalance] = useState<ElectronicTrialBalanceReportDto | null>(null);
  const [xmlBatches, setXmlBatches] = useState<ElectronicSatXmlBatchDto[]>([]);
  const [summary, setSummary] = useState<ElectronicAccountingSummaryDto | null>(null);
  const [error, setError] = useState<string | null>(null);

  const [searchFilter, setSearchFilter] = useState('');
  const [voucherTypeFilter, setVoucherTypeFilter] = useState('ALL');

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [accRes, voucRes, perRes, triRes, xmlRes, sumRes] = await Promise.all([
        api.electronicAccounting.getAccounts(companyId),
        api.electronicAccounting.getJournalVouchers({ fiscalYear }, companyId),
        api.electronicAccounting.getPeriods(fiscalYear, companyId),
        api.electronicAccounting.getTrialBalance(fiscalYear, periodNumber, companyId),
        api.electronicAccounting.getSatXmlBatches(fiscalYear, companyId),
        api.electronicAccounting.getSummary(fiscalYear, companyId),
      ]);

      setAccounts(accRes || []);
      setVouchers(voucRes || []);
      setPeriods(perRes || []);
      setTrialBalance(triRes || null);
      setXmlBatches(xmlRes || []);
      setSummary(sumRes || null);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de contabilidad electrónica.');
    } finally {
      setLoading(false);
    }
  }, [companyId, fiscalYear, periodNumber]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const filteredAccounts = useMemo(() => {
    return accounts.filter((a) => {
      const q = searchFilter.toLowerCase();
      return (
        a.accountNumber.toLowerCase().includes(q) ||
        a.accountName.toLowerCase().includes(q) ||
        a.satGroupingCode.toLowerCase().includes(q) ||
        a.accountType.toLowerCase().includes(q)
      );
    });
  }, [accounts, searchFilter]);

  const filteredVouchers = useMemo(() => {
    return vouchers.filter((v) => {
      if (voucherTypeFilter !== 'ALL' && v.voucherType !== voucherTypeFilter) return false;
      const q = searchFilter.toLowerCase();
      return (
        String(v.folio).includes(q) ||
        v.concept.toLowerCase().includes(q) ||
        (v.beneficiary && v.beneficiary.toLowerCase().includes(q))
      );
    });
  }, [vouchers, voucherTypeFilter, searchFilter]);

  return {
    loading,
    error,
    setError,
    accounts,
    vouchers,
    periods,
    trialBalance,
    xmlBatches,
    summary,
    searchFilter,
    setSearchFilter,
    voucherTypeFilter,
    setVoucherTypeFilter,
    filteredAccounts,
    filteredVouchers,
    loadData,
  };
};
