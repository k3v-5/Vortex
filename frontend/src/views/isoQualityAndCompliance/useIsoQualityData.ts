import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import type {
  IsoQualityKpiSummaryDto,
  IsoArchiveLocationDto,
  IsoUncontrolledCopyLogDto,
  IsoDocumentPermissionDto,
  QualityDeliveryEstimateDto,
  VolumetricParameterDto,
  DeliveryLocationQualityDto,
} from '../../types/modular-engine';
import type { IsoQualityTabId } from './types';

export function useIsoQualityData(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId()
  );

  const companyOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: `Empresa #${selectedCompanyId}` }];
    }
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name}`,
    }));
  }, [availableCompanies, selectedCompanyId]);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const handleCompanyChange = useCallback((newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  }, []);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  const [activeTab, setActiveTab] = useState<IsoQualityTabId>('boveda');
  const [loading, setLoading] = useState<boolean>(true);
  const [searchQuery, setSearchQuery] = useState<string>('');
  const [kpis, setKpis] = useState<IsoQualityKpiSummaryDto | null>(null);

  const [archiveLocations, setArchiveLocations] = useState<IsoArchiveLocationDto[]>([]);
  const [uncontrolledCopies, setUncontrolledCopies] = useState<IsoUncontrolledCopyLogDto[]>([]);
  const [permissions, setPermissions] = useState<IsoDocumentPermissionDto[]>([]);
  const [deliveryEstimates, setDeliveryEstimates] = useState<QualityDeliveryEstimateDto[]>([]);
  const [volumetricParams, setVolumetricParams] = useState<VolumetricParameterDto[]>([]);
  const [deliveryLocations, setDeliveryLocations] = useState<DeliveryLocationQualityDto[]>([]);

  const [error, setError] = useState<string | null>(null);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);
      const [kpiRes, vaultRes, copiesRes, permRes, slaRes, volRes, locRes] = await Promise.all([
        api.isoQualityCompliance.getDashboardSummary(selectedCompanyId),
        api.isoQualityCompliance.getArchiveLocations({ companyId: selectedCompanyId }),
        api.isoQualityCompliance.getUncontrolledCopies({ companyId: selectedCompanyId }),
        api.isoQualityCompliance.getPermissions({ companyId: selectedCompanyId }),
        api.isoQualityCompliance.getDeliveryEstimates({ companyId: selectedCompanyId }),
        api.isoQualityCompliance.getVolumetricParameters({ companyId: selectedCompanyId }),
        api.isoQualityCompliance.getDeliveryLocations({ companyId: selectedCompanyId }),
      ]);

      setKpis(kpiRes || null);
      setArchiveLocations(vaultRes?.items || []);
      setUncontrolledCopies(copiesRes?.items || []);
      setPermissions(permRes?.items || []);
      setDeliveryEstimates(slaRes?.items || []);
      setVolumetricParams(volRes?.items || []);
      setDeliveryLocations(locRes?.items || []);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de calidad ISO y cumplimiento');
    } finally {
      setLoading(false);
    }
  }, [selectedCompanyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  return {
    selectedCompanyId,
    handleCompanyChange,
    companyOptions,
    isPlatformOwner,
    activeTab,
    setActiveTab,
    loading,
    searchQuery,
    setSearchQuery,
    kpis,
    archiveLocations,
    uncontrolledCopies,
    permissions,
    deliveryEstimates,
    volumetricParams,
    deliveryLocations,
    loadData,
    error,
    setError,
  };
}
