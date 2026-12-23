import { useState, useEffect, useCallback } from 'react';
import { api, setActiveCompanyId } from '../../api/client';
import {
  EmployeeSeveranceSettlementDto,
  SeveranceSeparationCauseCatalogDto,
  SeveranceDashboardSummaryDto,
} from '../../types/modular-engine';

export function useEmployeeSeveranceData(selectedCompanyId: number) {
  const [loading, setLoading] = useState<boolean>(true);
  const [notification, setNotification] = useState<{ message: string; type: 'success' | 'error' } | null>(null);
  const [summary, setSummary] = useState<SeveranceDashboardSummaryDto | null>(null);
  const [settlements, setSettlements] = useState<EmployeeSeveranceSettlementDto[]>([]);
  const [separationCauses, setSeparationCauses] = useState<SeveranceSeparationCauseCatalogDto[]>([]);

  const showNotification = useCallback((message: string, type: 'success' | 'error') => {
    setNotification({ message, type });
    setTimeout(() => setNotification(null), 5000);
  }, []);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      const [sumRes, settRes, causeRes] = await Promise.all([
        api.getSeveranceSummary(selectedCompanyId),
        api.getSeveranceSettlements({ companyId: selectedCompanyId, pageSize: 50 }),
        api.getSeveranceSeparationCauses(selectedCompanyId),
      ]);

      setSummary(sumRes);
      setSettlements(settRes.items || []);
      setSeparationCauses(causeRes || []);
    } catch (err: any) {
      showNotification(err?.message || 'Error al cargar datos de finiquitos y liquidaciones.', 'error');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId, showNotification]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId, loadData]);

  return {
    loading,
    setLoading,
    notification,
    summary,
    settlements,
    separationCauses,
    loadData,
    showNotification,
  };
}
