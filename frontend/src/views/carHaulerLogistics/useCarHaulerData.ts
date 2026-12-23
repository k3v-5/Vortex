import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  CarHaulerCarrierDto,
  VehicleVinMasterDto,
  CarHaulerLoadingAssignmentDto,
  AutomotiveAiagDamageClaimDto,
  VinDeliveryPreManifestDto,
  FinishedVehicleKpisDto
} from '../../types/modular-engine';

export const useCarHaulerData = (propCompanyId?: number) => {
  const { user, availableCompanies } = useAuth();
  const initialCompanyId = propCompanyId || getActiveCompanyId() || user?.activeCompanyId || 1;
  const [companyId, setCompanyId] = useState<number>(initialCompanyId);

  const [kpis, setKpis] = useState<FinishedVehicleKpisDto>({
    activeCarHaulersCount: 0,
    vinsInTransitCount: 0,
    vinsPendingInvoiceCount: 0,
    openAiagDamageClaimsCount: 0,
    damageFreeDeliveryIndexPercentage: 0,
    averageCarrierCapacityUtilizationPercentage: 0,
    totalPendingBillingAmountMxn: 0,
    averageStowageHeightMeters: 0
  });

  const [carriers, setCarriers] = useState<CarHaulerCarrierDto[]>([]);
  const [vins, setVins] = useState<VehicleVinMasterDto[]>([]);
  const [assignments, setAssignments] = useState<CarHaulerLoadingAssignmentDto[]>([]);
  const [selectedAssignment, setSelectedAssignment] = useState<CarHaulerLoadingAssignmentDto | null>(null);
  const [claims, setClaims] = useState<AutomotiveAiagDamageClaimDto[]>([]);
  const [manifests, setManifests] = useState<VinDeliveryPreManifestDto[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);

  const [vinSearch, setVinSearch] = useState<string>('');
  const [vinStatusFilter, setVinStatusFilter] = useState<string>('');
  const [activeBrowserKey, setActiveBrowserKey] = useState<string>('browser-ligar-vines-madrina');

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`
      }));
    }
    return [
      { value: '1', label: '1 - Empresa Principal' }
    ];
  }, [availableCompanies]);

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (propCompanyId && propCompanyId !== companyId) {
      setCompanyId(propCompanyId);
    }
  }, [propCompanyId]);

  const loadData = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      setActiveCompanyId(companyId);
      const [kpiRes, carriersRes, vinsRes, assignsRes, claimsRes, manifestsRes] = await Promise.all([
        api.carHauler.getKpisSummary(companyId),
        api.carHauler.getCarriersPaged({ pageSize: 20 }),
        api.carHauler.getVinsPaged({ pageSize: 50 }),
        api.carHauler.getLoadingAssignmentsPaged({ pageSize: 20 }),
        api.carHauler.getDamageClaimsPaged({ pageSize: 30 }),
        api.carHauler.getDeliveryPreManifestsPaged({ pageSize: 20 })
      ]);

      if (kpiRes) setKpis(kpiRes);
      if (carriersRes) setCarriers(carriersRes.items || []);
      if (vinsRes) setVins(vinsRes.items || []);
      if (assignsRes) {
        const items = assignsRes.items || [];
        setAssignments(items);
        setSelectedAssignment((prev) => {
          if (!prev && items.length > 0) return items[0];
          if (prev) {
            const updated = items.find((a) => a.id === prev.id);
            return updated || items[0] || null;
          }
          return null;
        });
      }
      if (claimsRes) setClaims(claimsRes.items || []);
      if (manifestsRes && manifestsRes.items) setManifests(manifestsRes.items);
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de logística de madrinas');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const filteredVins = useMemo(() => {
    return vins.filter((v) => {
      const matchSearch =
        !vinSearch ||
        v.vin.toLowerCase().includes(vinSearch.toLowerCase()) ||
        v.vehicleModel.toLowerCase().includes(vinSearch.toLowerCase()) ||
        v.oemManufacturer.toLowerCase().includes(vinSearch.toLowerCase());
      const matchStatus = !vinStatusFilter || v.currentStatus === vinStatusFilter;
      return matchSearch && matchStatus;
    });
  }, [vins, vinSearch, vinStatusFilter]);

  return {
    companyId,
    setCompanyId,
    handleCompanyChange,
    companyOptions,
    kpis,
    carriers,
    vins,
    filteredVins,
    assignments,
    selectedAssignment,
    setSelectedAssignment,
    claims,
    manifests,
    loading,
    loadData,
    vinSearch,
    setVinSearch,
    vinStatusFilter,
    setVinStatusFilter,
    activeBrowserKey,
    setActiveBrowserKey,
    error,
    setError,
  };
};
