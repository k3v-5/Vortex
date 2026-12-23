import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  WeighingScaleTicketDto,
  MaterialCollectionOrderDto,
  IndustrialMachineryUnitDto,
  FerryCrossingTransitRecordDto,
  SanitaryLandfillHaulageUnitDto,
  IndustrialMachineryKpiSummaryDto,
} from '../../types/modular-engine';

export function useIndustrialMachineryWeighingData(initialCompanyId = getActiveCompanyId()) {
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<IndustrialMachineryKpiSummaryDto | null>(null);

  const [recentTickets, setRecentTickets] = useState<WeighingScaleTicketDto[]>([]);
  const [pendingCollections, setPendingCollections] = useState<MaterialCollectionOrderDto[]>([]);
  const [machineryUnits, setMachineryUnits] = useState<IndustrialMachineryUnitDto[]>([]);
  const [ferryCrossings, setFerryCrossings] = useState<FerryCrossingTransitRecordDto[]>([]);
  const [landfillUnits, setLandfillUnits] = useState<SanitaryLandfillHaulageUnitDto[]>([]);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c: { id: number; name: string }) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = useCallback((newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  }, []);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const [kpiRes, ticketsRes, collectionsRes, unitsRes, ferryRes, landfillRes] = await Promise.all([
        api.industrialMachineryWeighing.getKpiSummary(),
        api.industrialMachineryWeighing.getWeighingTickets(15),
        api.industrialMachineryWeighing.getPendingCollections(),
        api.industrialMachineryWeighing.getMachineryUnits(),
        api.industrialMachineryWeighing.getFerryCrossings(),
        api.industrialMachineryWeighing.getLandfillUnits(),
      ]);

      setKpis(kpiRes);
      setRecentTickets(ticketsRes);
      setPendingCollections(collectionsRes);
      setMachineryUnits(unitsRes);
      setFerryCrossings(ferryRes);
      setLandfillUnits(landfillRes);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error cargando datos de maquinaria y báscula.');
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadData();
  }, [loadData, selectedCompanyId]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    isPlatformOwner,
    loading,
    error,
    setError,
    kpis,
    recentTickets,
    pendingCollections,
    machineryUnits,
    ferryCrossings,
    landfillUnits,
    loadData,
  };
}
