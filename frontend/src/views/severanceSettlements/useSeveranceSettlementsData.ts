import { useState, useEffect, useMemo, useCallback } from 'react';
import { api } from '../../api/client';
import {
  EmployeeTerminationCauseDto,
  EmployeeTerminationRequestDto,
  PayrollEmployeeSeveranceDto,
  SeveranceTreasuryDisbursementDto,
  SeveranceDepartmentSummaryDto,
  SeverancePayrollListReportDto,
  SeveranceKpiSummaryDto,
} from '../../types/modular-engine';

export function useSeveranceSettlementsData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [feedback, setFeedback] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [kpis, setKpis] = useState<SeveranceKpiSummaryDto | null>(null);
  const [settlements, setSettlements] = useState<PayrollEmployeeSeveranceDto[]>([]);
  const [requests, setRequests] = useState<EmployeeTerminationRequestDto[]>([]);
  const [causes, setCauses] = useState<EmployeeTerminationCauseDto[]>([]);
  const [disbursements, setDisbursements] = useState<SeveranceTreasuryDisbursementDto[]>([]);
  const [deptSummaries, setDeptSummaries] = useState<SeveranceDepartmentSummaryDto[]>([]);
  const [payrollList, setPayrollList] = useState<SeverancePayrollListReportDto[]>([]);

  const [filterSearch, setFilterSearch] = useState<string>('');
  const [filterStatus, setFilterStatus] = useState<string>('ALL');

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [kpiRes, settlementsRes, requestsRes, causesRes, disbRes, deptRes, listRes] = await Promise.all([
        api.severanceSettlements.getKpiSummary(selectedCompanyId),
        api.severanceSettlements.getSettlements(selectedCompanyId),
        api.severanceSettlements.getTerminationRequests(selectedCompanyId),
        api.severanceSettlements.getTerminationCauses(selectedCompanyId),
        api.severanceSettlements.getTreasuryDisbursements(selectedCompanyId),
        api.severanceSettlements.getDepartmentSummaries(selectedCompanyId),
        api.severanceSettlements.getPayrollList(selectedCompanyId),
      ]);

      setKpis(kpiRes);
      setSettlements(settlementsRes);
      setRequests(requestsRes);
      setCauses(causesRes);
      setDisbursements(disbRes);
      setDeptSummaries(deptRes);
      setPayrollList(listRes);
    } catch (err: any) {
      setFeedback({ message: err?.message || 'Error al cargar datos de finiquitos', type: 'error' });
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const filteredSettlements = useMemo(() => {
    return settlements.filter((s) => {
      const matchSearch =
        filterSearch === '' ||
        s.folio.toLowerCase().includes(filterSearch.toLowerCase()) ||
        s.employeeFullName.toLowerCase().includes(filterSearch.toLowerCase()) ||
        s.employeeCode.toLowerCase().includes(filterSearch.toLowerCase()) ||
        s.departmentName.toLowerCase().includes(filterSearch.toLowerCase());

      const matchStatus = filterStatus === 'ALL' || s.settlementStatus === filterStatus;
      return matchSearch && matchStatus;
    });
  }, [settlements, filterSearch, filterStatus]);

  return {
    loading,
    feedback,
    setFeedback,
    kpis,
    settlements,
    requests,
    causes,
    disbursements,
    deptSummaries,
    payrollList,
    filterSearch,
    setFilterSearch,
    filterStatus,
    setFilterStatus,
    filteredSettlements,
    loadData,
  };
}
