import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { ExecutiveBiSummaryDto } from '../../types/modular-engine';

export function useExecutiveBiData(propCompanyId?: number) {
  const { switchCompany, activeCompanyId } = useAuth();
  const [companyId, setCompanyId] = useState<number>(
    propCompanyId || activeCompanyId || getActiveCompanyId()
  );
  const [loading, setLoading] = useState<boolean>(true);
  const [summary, setSummary] = useState<ExecutiveBiSummaryDto | null>(null);
  const [error, setError] = useState<string | null>(null);

  const handleCompanyChange = useCallback(
    (newCompanyId: number) => {
      setCompanyId(newCompanyId);
      setActiveCompanyId(newCompanyId);
      if (switchCompany && newCompanyId !== activeCompanyId) {
        switchCompany(newCompanyId);
      }
    },
    [switchCompany, activeCompanyId]
  );

  useEffect(() => {
    if (propCompanyId && propCompanyId !== companyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId, companyId]);

  useEffect(() => {
    if (activeCompanyId && activeCompanyId !== companyId && !propCompanyId) {
      setCompanyId(activeCompanyId);
    }
  }, [activeCompanyId, companyId, propCompanyId]);

  useEffect(() => {
    setActiveCompanyId(companyId);
  }, [companyId]);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const data = await api.getExecutiveBiSummary(companyId);
      setSummary(data);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar datos ejecutivos';
      setError(msg);
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleRecalculateSnapshots = useCallback(async () => {
    try {
      setLoading(true);
      await api.calculatePeriodSnapshots({ companyId });
      await loadData();
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al recalcular snapshots');
    } finally {
      setLoading(false);
    }
  }, [companyId, loadData]);

  return {
    companyId,
    handleCompanyChange,
    loading,
    summary,
    error,
    setError,
    loadData,
    handleRecalculateSnapshots,
  };
}
