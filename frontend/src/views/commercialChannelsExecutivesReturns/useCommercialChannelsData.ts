import { useState, useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import type { CommercialChannelsKpiSummaryDto } from '../../types/modular-engine';

export const useCommercialChannelsData = (companyId: number) => {
  const [kpis, setKpis] = useState<CommercialChannelsKpiSummaryDto | null>(null);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const kpiData = await api.commercialChannels.getKpiSummary();
      setKpis(kpiData);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar KPIs de canales comerciales';
      setError(msg);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [loadData, companyId]);

  return {
    kpis,
    loading,
    error,
    setError,
    loadData,
  };
};
