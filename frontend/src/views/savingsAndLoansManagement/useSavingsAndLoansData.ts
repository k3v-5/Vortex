import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  SavingsPeriodDto,
  SavingsWorkerAccountDto,
  SavingsAndLoansContributionDto,
  SavingsAndLoansLoanDto,
  OperatorEconomicSupportDto,
  SupplierCommercialAgreementDto,
  AgreementVehicleRateDto,
  SavingsAndLoansPaymentDto,
  SavingsAndLoansSummaryDto,
} from './savingsAndLoansTypes';

export function useSavingsAndLoansData(selectedCompanyId: number) {
  const [summary, setSummary] = useState<SavingsAndLoansSummaryDto | null>(null);
  const [periods, setPeriods] = useState<SavingsPeriodDto[]>([]);
  const [workerAccounts, setWorkerAccounts] = useState<SavingsWorkerAccountDto[]>([]);
  const [contributions, setContributions] = useState<SavingsAndLoansContributionDto[]>([]);
  const [loans, setLoans] = useState<SavingsAndLoansLoanDto[]>([]);
  const [economicSupports, setEconomicSupports] = useState<OperatorEconomicSupportDto[]>([]);
  const [agreements, setAgreements] = useState<SupplierCommercialAgreementDto[]>([]);
  const [selectedAgreementRates, setSelectedAgreementRates] = useState<AgreementVehicleRateDto[]>([]);
  const [loanPayments, setLoanPayments] = useState<SavingsAndLoansPaymentDto[]>([]);

  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [selectedPeriodId, setSelectedPeriodId] = useState<number | undefined>(undefined);
  const [selectedLoanId, setSelectedLoanId] = useState<number | null>(null);
  const [selectedAgreementId, setSelectedAgreementId] = useState<number | null>(null);

  const loadData = useCallback(async () => {
    try {
      setError(null);
      setLoading(true);
      const [sumRes, perRes, accRes, conRes, lnsRes, supRes, agrRes] = await Promise.all([
        api.savingsAndLoans.getSummary(selectedCompanyId),
        api.savingsAndLoans.getPeriods(selectedCompanyId),
        api.savingsAndLoans.getWorkerAccounts(selectedCompanyId, selectedPeriodId),
        api.savingsAndLoans.getContributions(selectedCompanyId),
        api.savingsAndLoans.getLoans(selectedCompanyId),
        api.savingsAndLoans.getEconomicSupports(selectedCompanyId),
        api.savingsAndLoans.getSupplierAgreements(selectedCompanyId),
      ]);

      setSummary(sumRes);
      setPeriods(perRes);
      setWorkerAccounts(accRes);
      setContributions(conRes);
      setLoans(lnsRes);
      setEconomicSupports(supRes);
      setAgreements(agrRes);

      if (perRes.length > 0 && !selectedPeriodId) {
        setSelectedPeriodId(perRes[0].id);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando caja de ahorro y préstamos');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, selectedPeriodId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const loadLoanPayments = useCallback(async (loanId: number) => {
    setSelectedLoanId(loanId);
    try {
      const payments = await api.savingsAndLoans.getLoanPayments(loanId, selectedCompanyId);
      setLoanPayments(payments);
      return payments;
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando amortizaciones');
      return [];
    }
  }, [selectedCompanyId]);

  const loadAgreementRates = useCallback(async (agreementId: number) => {
    setSelectedAgreementId(agreementId);
    try {
      const rates = await api.savingsAndLoans.getVehicleRates(agreementId, selectedCompanyId);
      setSelectedAgreementRates(rates);
      return rates;
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error cargando tarifas de convenio');
      return [];
    }
  }, [selectedCompanyId]);

  return {
    summary,
    periods,
    workerAccounts,
    contributions,
    loans,
    economicSupports,
    agreements,
    selectedAgreementRates,
    loanPayments,
    loading,
    error,
    setError,
    selectedPeriodId,
    setSelectedPeriodId,
    selectedLoanId,
    setSelectedLoanId,
    selectedAgreementId,
    setSelectedAgreementId,
    loadData,
    loadLoanPayments,
    loadAgreementRates,
  };
}
