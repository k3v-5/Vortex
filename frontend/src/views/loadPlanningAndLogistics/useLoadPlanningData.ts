import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  LogisticsLoadPlanDto,
  TransportOrderRequestDto,
  CarHaulerMadrinaYardItemDto,
  VehicleVinTrackingItemDto,
  CargoRiggingEquipmentAssignmentDto,
  CargoTypeClassificationDto,
  LoadPlanningAndLogisticsKpiDto,
} from '../../types/modular-engine';

export function useLoadPlanningData(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const [companyId, setCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name || `Empresa ${c.id}`}`,
      }));
    }
    return [{ value: String(companyId), label: `Empresa ${companyId}` }];
  }, [availableCompanies, companyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== companyId) {
      setCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<LoadPlanningAndLogisticsKpiDto | null>(null);
  const [loadPlans, setLoadPlans] = useState<LogisticsLoadPlanDto[]>([]);
  const [orders, setOrders] = useState<TransportOrderRequestDto[]>([]);
  const [carHaulers, setCarHaulers] = useState<CarHaulerMadrinaYardItemDto[]>([]);
  const [trackedVins, setTrackedVins] = useState<VehicleVinTrackingItemDto[]>([]);
  const [searchVin, setSearchVin] = useState<string>('');
  const [riggingEquipments, setRiggingEquipments] = useState<CargoRiggingEquipmentAssignmentDto[]>([]);
  const [cargoClassifications, setCargoClassifications] = useState<CargoTypeClassificationDto[]>([]);

  const loadData = useCallback(async () => {
    try {
      setError(null);
      setLoading(true);
      const [kpiRes, plansRes, ordersRes, haulersRes, vinsRes, riggingRes, classRes] = await Promise.all([
        api.loadPlanning.getKpis(companyId),
        api.loadPlanning.getLoadPlans(companyId),
        api.loadPlanning.getTransportOrders(companyId),
        api.loadPlanning.getCarHaulers(companyId),
        api.loadPlanning.getTrackedVins(companyId),
        api.loadPlanning.getRiggingEquipments(companyId),
        api.loadPlanning.getCargoClassifications(companyId),
      ]);

      if (kpiRes) setKpis(kpiRes);
      if (plansRes && plansRes.items) setLoadPlans(plansRes.items);
      if (ordersRes && ordersRes.items) setOrders(ordersRes.items);
      if (haulersRes && haulersRes.items) setCarHaulers(haulersRes.items);
      if (vinsRes && vinsRes.items) setTrackedVins(vinsRes.items);
      if (riggingRes && riggingRes.items) setRiggingEquipments(riggingRes.items);
      if (classRes && classRes.items) setCargoClassifications(classRes.items);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de logística y planes de carga');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const filteredVins = useMemo(() => {
    if (!searchVin.trim()) return trackedVins;
    const term = searchVin.toLowerCase();
    return trackedVins.filter(
      (v) => v.vinNumber.toLowerCase().includes(term) || v.brand.toLowerCase().includes(term)
    );
  }, [searchVin, trackedVins]);

  return {
    companyId,
    companyOptions,
    isPlatformOwner,
    handleCompanyChange,
    loading,
    error,
    setError,
    kpis,
    loadPlans,
    setLoadPlans,
    orders,
    setOrders,
    carHaulers,
    setCarHaulers,
    trackedVins,
    setTrackedVins,
    searchVin,
    setSearchVin,
    filteredVins,
    riggingEquipments,
    setRiggingEquipments,
    cargoClassifications,
    setCargoClassifications,
    loadData,
  };
}
