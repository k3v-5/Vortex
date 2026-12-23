import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  ImssIdseTab,
  ImssIdseSummaryKpiDto,
  ImssAfiliatoryMovementDto,
  ImssIdseBatchResultDto,
  AppUserDto,
  UserAutomaticReportScheduleDto,
  UserOperationalKpiMetricDto,
  MonthlyCollectionCutoffDto,
  GenericReportExecutionDto,
} from './imssIdseAndUserSecurityTypes';

export function useImssIdseAndUserSecurityData(selectedCompanyId: number, activeTab: ImssIdseTab) {
  const [loading, setLoading] = useState<boolean>(true);
  const [kpis, setKpis] = useState<ImssIdseSummaryKpiDto | null>(null);
  const [movements, setMovements] = useState<ImssAfiliatoryMovementDto[]>([]);
  const [batches, setBatches] = useState<ImssIdseBatchResultDto[]>([]);
  const [usersList, setUsersList] = useState<AppUserDto[]>([]);
  const [userSearch, setUserSearch] = useState<string>('');
  const [userRoleFilter, setUserRoleFilter] = useState<string>('');
  const [reportSchedules, setReportSchedules] = useState<UserAutomaticReportScheduleDto[]>([]);
  const [operationalKpis, setOperationalKpis] = useState<UserOperationalKpiMetricDto[]>([]);
  const [collectionCutoff, setCollectionCutoff] = useState<MonthlyCollectionCutoffDto[]>([]);
  const [reportLogs, setReportLogs] = useState<GenericReportExecutionDto[]>([]);
  const [notification, setNotification] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  const showToast = useCallback((message: string, type: 'success' | 'error' = 'success') => {
    setNotification({ type, message });
    setTimeout(() => setNotification(null), 4000);
  }, []);

  const loadAllData = useCallback(async () => {
    setLoading(true);
    try {
      const currentType = activeTab === 'altas' ? '08' : activeTab === 'bajas' ? '02' : activeTab === 'modificaciones' ? '07' : undefined;

      const [kpiRes, movRes, batchRes, userRes, schedRes, opKpiRes, cutoffRes, logsRes] = await Promise.all([
        api.imssIdse.getSummaryKpis(selectedCompanyId),
        api.imssIdse.getMovementsPaged({ companyId: selectedCompanyId, movementType: currentType, pageSize: 50 }),
        api.imssIdse.getBatchesPaged({ companyId: selectedCompanyId, pageSize: 20 }),
        api.imssIdse.getUsersPaged({ companyId: selectedCompanyId, role: userRoleFilter || undefined, search: userSearch || undefined, pageSize: 50 }),
        api.imssIdse.getReportSchedulesPaged({ companyId: selectedCompanyId, pageSize: 20 }),
        api.imssIdse.getOperationalKpis(selectedCompanyId, '2026-Q1'),
        api.imssIdse.getMonthlyCollectionCutoff(selectedCompanyId, '2026-03'),
        api.imssIdse.getGenericReportLogs({ companyId: selectedCompanyId, pageSize: 20 }),
      ]);

      if (kpiRes) setKpis(kpiRes);
      setMovements(movRes?.items || []);
      setBatches(batchRes?.items || []);
      setUsersList(userRes?.items || []);
      setReportSchedules(schedRes?.items || []);
      setOperationalKpis(opKpiRes || []);
      setCollectionCutoff(cutoffRes || []);
      setReportLogs(logsRes?.items || []);
    } catch {
      showToast('Error al conectar con los servicios de IMSS y Seguridad.', 'error');
    } finally {
      setLoading(false);
    }
  }, [activeTab, selectedCompanyId, userRoleFilter, userSearch, showToast]);

  useEffect(() => {
    loadAllData();
  }, [loadAllData]);

  return {
    loading,
    kpis,
    movements,
    setMovements,
    batches,
    usersList,
    userSearch,
    setUserSearch,
    userRoleFilter,
    setUserRoleFilter,
    reportSchedules,
    operationalKpis,
    collectionCutoff,
    reportLogs,
    notification,
    showToast,
    loadAllData,
  };
}
