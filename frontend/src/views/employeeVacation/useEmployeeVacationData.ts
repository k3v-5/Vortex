import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import {
  VacationIncidentSummaryKpisDto,
  VacationLeaveRequestDto,
  VacationLeaveBalanceDto,
  VacationNonTakenSettlementDto,
  EmployeeWorkIncidentDto,
  WorkIncidentTypeDto,
  OfficialHolidayCalendarDto,
} from './types';

export const useEmployeeVacationData = (selectedCompanyId: number) => {
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const [kpis, setKpis] = useState<VacationIncidentSummaryKpisDto | null>(null);
  const [requests, setRequests] = useState<VacationLeaveRequestDto[]>([]);
  const [balances, setBalances] = useState<VacationLeaveBalanceDto[]>([]);
  const [settlements, setSettlements] = useState<VacationNonTakenSettlementDto[]>([]);
  const [incidents, setIncidents] = useState<EmployeeWorkIncidentDto[]>([]);
  const [incidentTypes, setIncidentTypes] = useState<WorkIncidentTypeDto[]>([]);
  const [holidays, setHolidays] = useState<OfficialHolidayCalendarDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [kpiRes, reqRes, balRes, setRes, incRes, incTypesRes, holRes] = await Promise.all([
        api.getVacationIncidentSummaryKpis(selectedCompanyId),
        api.getVacationLeaveRequests(selectedCompanyId),
        api.getVacationLeaveBalances(selectedCompanyId, searchTerm),
        api.getVacationSettlements(selectedCompanyId),
        api.getEmployeeWorkIncidents(selectedCompanyId),
        api.getWorkIncidentTypes(selectedCompanyId),
        api.getOfficialHolidays(selectedCompanyId, 2026),
      ]);

      setKpis(kpiRes);
      setRequests(reqRes.items || []);
      setBalances(balRes.items || []);
      setSettlements(setRes.items || []);
      setIncidents(incRes.items || []);
      setIncidentTypes(incTypesRes || []);
      setHolidays(holRes || []);
    } catch (err: any) {
      setError(err?.message || 'Error al sincronizar datos del módulo de Vacaciones e Incidencias');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, searchTerm]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    loading,
    setLoading,
    error,
    setError,
    successMessage,
    setSuccessMessage,
    kpis,
    requests,
    balances,
    settlements,
    incidents,
    incidentTypes,
    holidays,
    searchTerm,
    setSearchTerm,
    loadData,
  };
};
