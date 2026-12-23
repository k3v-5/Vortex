import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import {
  EmployeePersonalLoanDto,
  LoanAgreementTypeDto,
  EmployeeSalaryAdvanceDto,
  PersonalLoanSettlementDto
} from './employeePersonalLoanTypes';

export function useEmployeePersonalLoanData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(false);
  const [message, setMessage] = useState<{ text: string; type: 'success' | 'error' } | null>(null);

  const [loans, setLoans] = useState<EmployeePersonalLoanDto[]>([]);
  const [agreements, setAgreements] = useState<LoanAgreementTypeDto[]>([]);
  const [advances, setAdvances] = useState<EmployeeSalaryAdvanceDto[]>([]);
  const [settlements, setSettlements] = useState<PersonalLoanSettlementDto[]>([]);

  const showMessage = useCallback((text: string, type: 'success' | 'error') => {
    setMessage({ text, type });
    setTimeout(() => setMessage(null), 4000);
  }, []);

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [loansData, agrsData, advsData, setsData] = await Promise.all([
        api.getPersonalLoans(selectedCompanyId),
        api.getLoanAgreementTypes(selectedCompanyId),
        api.getSalaryAdvances(selectedCompanyId),
        api.getPersonalLoanSettlements(selectedCompanyId),
      ]);

      setLoans(loansData || []);
      setAgreements(agrsData || []);
      setAdvances(advsData || []);
      setSettlements(setsData || []);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar datos de préstamos';
      showMessage(msg, 'error');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, showMessage]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, loadData]);

  const totalPrincipalActive = loans
    .filter(l => l.status === 'ActivoEnCobro' || l.status === 'Solicitado' || l.status === 'AprobadoJefe')
    .reduce((acc, curr) => acc + curr.principalAmount, 0);

  const pendingApprovalsCount = loans.filter(l => l.status === 'Solicitado' || l.status === 'AprobadoJefe').length;
  const totalRepaidAmount = loans.reduce((acc, curr) => acc + curr.totalAmountRepaid, 0);
  const totalOutstandingBalance = loans.reduce((acc, curr) => acc + curr.outstandingBalance, 0);
  const pendingAdvancesCount = advances.filter(a => a.status === 'Solicitado').length;
  const settledLoansCount = loans.filter(l => l.status === 'Liquidado').length;

  return {
    loading,
    message,
    setMessage,
    showMessage,
    loans,
    setLoans,
    agreements,
    setAgreements,
    advances,
    setAdvances,
    settlements,
    setSettlements,
    loadData,
    totalPrincipalActive,
    pendingApprovalsCount,
    totalRepaidAmount,
    totalOutstandingBalance,
    pendingAdvancesCount,
    settledLoansCount
  };
}
