import { useState, useEffect, useMemo, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  SavingsContributionRecordDto,
  SavingsPeriodCycleDto,
  SavingsLoanApplicationDto,
  FinancialRunProjectionDto,
  CafeteriaMenuItemDto,
  CafeteriaMealTicketDto,
  OperatorAnnualSocialSecurityDeductionDto,
  SavingsMetrics,
} from './employeeSavingsAndCafeteriaTypes';

export function useEmployeeSavingsAndCafeteriaData(initialCompanyId?: number) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(() => initialCompanyId || getActiveCompanyId());
  const [selectedCycleId, setSelectedCycleId] = useState<number>(1);
  const [loading, setLoading] = useState<boolean>(true);
  const [feedback, setFeedback] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [contributions, setContributions] = useState<SavingsContributionRecordDto[]>([]);
  const [cycles, setCycles] = useState<SavingsPeriodCycleDto[]>([]);
  const [loans, setLoans] = useState<SavingsLoanApplicationDto[]>([]);
  const [runs, setRuns] = useState<FinancialRunProjectionDto[]>([]);
  const [menuItems, setMenuItems] = useState<CafeteriaMenuItemDto[]>([]);
  const [mealTickets, setMealTickets] = useState<CafeteriaMealTicketDto[]>([]);
  const [annualDeductions, setAnnualDeductions] = useState<OperatorAnnualSocialSecurityDeductionDto[]>([]);

  const handleCompanyChange = useCallback((newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  }, []);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [contList, cycleList, loanList, runList, mList, tList, dList] = await Promise.all([
        api.savingsAndCafeteria.getContributions(selectedCompanyId),
        api.savingsAndCafeteria.getCycles(selectedCompanyId),
        api.savingsAndCafeteria.getLoans(selectedCompanyId),
        api.savingsAndCafeteria.getFinancialRuns(selectedCycleId, selectedCompanyId),
        api.savingsAndCafeteria.getMenuItems(selectedCompanyId),
        api.savingsAndCafeteria.getMealTickets(selectedCompanyId),
        api.savingsAndCafeteria.getOperatorAnnualDeductions(2026, selectedCompanyId),
      ]);

      setContributions(contList);
      setCycles(cycleList);
      setLoans(loanList);
      setRuns(runList);
      setMenuItems(mList);
      setMealTickets(tList);
      setAnnualDeductions(dList);
    } catch {
      setFeedback({ message: 'Error cargando datos de caja de ahorro y comedor.', type: 'error' });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, selectedCycleId]);

  useEffect(() => {
    if (initialCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, selectedCycleId, loadData]);

  const metrics: SavingsMetrics = useMemo(() => {
    const totalSavingsFund = cycles.reduce((acc, c) => acc + (c.totalAccumulatedFund || 0), 0);
    const totalLoansOutstanding = loans.reduce((acc, l) => acc + (l.outstandingBalance || 0), 0);
    const totalMealTicketsUsed = mealTickets.filter(t => t.status === 'CONFIRMADO_CONSUMIDO').length;
    const totalCafeteriaSubsidies = mealTickets.reduce((acc, t) => acc + (t.companySubsidyAmount || 0), 0);

    return {
      totalSavingsFund,
      totalLoansOutstanding,
      totalMealTicketsUsed,
      totalCafeteriaSubsidies,
      activeLoansCount: loans.filter(l => l.status === 'AUTORIZADO_COMITE' || l.status === 'EN_AMORTIZACION').length,
    };
  }, [cycles, loans, mealTickets]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    selectedCycleId,
    setSelectedCycleId,
    loading,
    feedback,
    setFeedback,
    contributions,
    cycles,
    loans,
    runs,
    menuItems,
    mealTickets,
    annualDeductions,
    metrics,
    loadData,
  };
}
