import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import {
  SavingsFundCycleDto,
  EmployeeSavingsAccountDto,
  SavingsLoanDto,
  SavingsContributionDto,
  SavingsBeneficiaryDto,
  SavingsLoanPaymentDto,
  EmployeeSavingsDashboardSummaryDto,
} from './employeeSavingsFundTypes';

export function useEmployeeSavingsFundData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);
  const [filterText, setFilterText] = useState<string>('');

  const [summary, setSummary] = useState<EmployeeSavingsDashboardSummaryDto | null>(null);
  const [cycles, setCycles] = useState<SavingsFundCycleDto[]>([]);
  const [accounts, setAccounts] = useState<EmployeeSavingsAccountDto[]>([]);
  const [loans, setLoans] = useState<SavingsLoanDto[]>([]);
  const [contributions, setContributions] = useState<SavingsContributionDto[]>([]);
  const [beneficiaries, setBeneficiaries] = useState<SavingsBeneficiaryDto[]>([]);
  const [selectedAccountForBeneficiaries, setSelectedAccountForBeneficiaries] = useState<EmployeeSavingsAccountDto | null>(null);
  const [selectedLoanForPayments, setSelectedLoanForPayments] = useState<SavingsLoanDto | null>(null);
  const [loanPayments, setLoanPayments] = useState<SavingsLoanPaymentDto[]>([]);
  const [selectedLoan, setSelectedLoan] = useState<SavingsLoanDto | null>(null);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setErrorMsg(null);

      const [sumRes, cycRes, accRes, loanRes, contRes] = await Promise.all([
        api.getSavingsDashboardSummary(selectedCompanyId),
        api.getSavingsCycles(selectedCompanyId),
        api.getSavingsAccounts({ companyId: selectedCompanyId }),
        api.getSavingsLoans({ companyId: selectedCompanyId }),
        api.getSavingsContributions({ companyId: selectedCompanyId }),
      ]);

      setSummary(sumRes);
      setCycles(cycRes);
      setAccounts(accRes);
      setLoans(loanRes);
      setContributions(contRes);
    } catch (err: any) {
      setErrorMsg(err.message || 'Error al cargar datos de Caja y Fondo de Ahorro.');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, loadData]);

  return {
    loading,
    setLoading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    filterText,
    setFilterText,
    summary,
    cycles,
    accounts,
    loans,
    contributions,
    beneficiaries,
    setBeneficiaries,
    selectedAccountForBeneficiaries,
    setSelectedAccountForBeneficiaries,
    selectedLoanForPayments,
    setSelectedLoanForPayments,
    loanPayments,
    setLoanPayments,
    selectedLoan,
    setSelectedLoan,
    loadData,
  };
}
