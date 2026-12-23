import { useState, useEffect, useCallback } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { IndustrialFormulasWarehouseKpisDto } from '../../types/modular-engine';
import { useAuth } from '../../contexts/AuthContext';

export function useIndustrialFormulasWarehouseData(companyId?: number) {
  const { user, availableCompanies } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || getActiveCompanyId());
  const [loadingKpis, setLoadingKpis] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<IndustrialFormulasWarehouseKpisDto>({
    activeFormulasCount: 0,
    pendingProductionMixBatches: 0,
    activeAssemblyKitsCount: 0,
    criticalReorderItemsCount: 0,
    activeCgiWarrantyCardsCount: 0,
  });

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const loadKpis = useCallback(async () => {
    try {
      setLoadingKpis(true);
      setError(null);
      const res = await api.industrialFormulasWarehouse.getKpis(selectedCompanyId);
      setKpis(res);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar KPIs de fórmulas industriales.');
    } finally {
      setLoadingKpis(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadKpis();
  }, [loadKpis]);

  useEffect(() => {
    if (companyId && companyId !== selectedCompanyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId, selectedCompanyId]);

  return {
    user,
    availableCompanies,
    isPlatformOwner,
    selectedCompanyId,
    handleCompanyChange,
    loadingKpis,
    kpis,
    error,
    setError,
    loadKpis,
  };
}
