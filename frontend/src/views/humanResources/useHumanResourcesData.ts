import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  HumanResourcesDashboardSummaryDto,
  EmployeeVacationBalanceResponseDto,
  EmployeeVacationRequestResponseDto,
  EmployeeLaborIncidentResponseDto,
  EmployeeMedicalDisabilityResponseDto,
  AnnualBonusResponseDto,
  ProfitSharingDistributionResponseDto
} from './humanResourcesTypes';

export function useHumanResourcesData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [summary, setSummary] = useState<HumanResourcesDashboardSummaryDto | null>(null);

  const [vacationBalances, setVacationBalances] = useState<EmployeeVacationBalanceResponseDto[]>([]);
  const [vacationRequests, setVacationRequests] = useState<EmployeeVacationRequestResponseDto[]>([]);
  const [incidents, setIncidents] = useState<EmployeeLaborIncidentResponseDto[]>([]);
  const [disabilities, setDisabilities] = useState<EmployeeMedicalDisabilityResponseDto[]>([]);
  const [bonuses, setBonuses] = useState<AnnualBonusResponseDto[]>([]);
  const [ptus, setPtus] = useState<ProfitSharingDistributionResponseDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');
  const [fiscalYear, setFiscalYear] = useState<number>(new Date().getFullYear());
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const [sumRes, balRes, reqRes, incRes, disRes, bonRes, ptuRes] = await Promise.all([
        api.getHumanResourcesSummary(selectedCompanyId),
        api.getVacationBalances(selectedCompanyId, 1, 100),
        api.getVacationRequests({ companyId: selectedCompanyId, page: 1, pageSize: 100 }),
        api.getLaborIncidents({ companyId: selectedCompanyId, page: 1, pageSize: 100 }),
        api.getMedicalDisabilities(selectedCompanyId, 1, 100),
        api.getAnnualBonuses(selectedCompanyId, fiscalYear),
        api.getProfitSharingDistributions(selectedCompanyId, fiscalYear)
      ]);

      setSummary(sumRes);
      setVacationBalances(balRes.items || []);
      setVacationRequests(reqRes.items || []);
      setIncidents(incRes.items || []);
      setDisabilities(disRes.items || []);
      setBonuses(bonRes || []);
      setPtus(ptuRes || []);
    } catch (err: any) {
      setError(err instanceof Error ? err.message : 'Error cargando datos de Recursos Humanos');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, fiscalYear]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    loading,
    summary,
    vacationBalances,
    vacationRequests,
    incidents,
    disabilities,
    bonuses,
    ptus,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    fiscalYear,
    setFiscalYear,
    error,
    loadData
  };
}
