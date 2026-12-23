import { useState, useEffect, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  IntermodalDashboardSummaryDto,
  IntermodalContainerDto,
  ForeignUnitInterchangeDto,
  ForeignBoxMovementDto,
  TeamDriverCrewDto,
  DollyTrailerLinkDto,
  LookupItem
} from './types';

export function useIntermodalAndTeamDriversData(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId() || (availableCompanies?.[0]?.id ?? 1)
  );

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
    }
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name}`,
    }));
  }, [availableCompanies, selectedCompanyId]);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  const [summary, setSummary] = useState<IntermodalDashboardSummaryDto | null>(null);
  const [containers, setContainers] = useState<IntermodalContainerDto[]>([]);
  const [foreignUnits, setForeignUnits] = useState<ForeignUnitInterchangeDto[]>([]);
  const [movements, setMovements] = useState<ForeignBoxMovementDto[]>([]);
  const [teamCrews, setTeamCrews] = useState<TeamDriverCrewDto[]>([]);
  const [dollyLinks, setDollyLinks] = useState<DollyTrailerLinkDto[]>([]);

  const [containerSearch, setContainerSearch] = useState<string>('');
  const [containerStatusFilter, setContainerStatusFilter] = useState<string>('ALL');
  const [foreignUnitSearch, setForeignUnitSearch] = useState<string>('');
  const [movementTypeFilter, setMovementTypeFilter] = useState<string>('ALL');
  const [browserSelection, setBrowserSelection] = useState<string>('brw-inventario-contenedores');
  const [selectedLookupKey, setSelectedLookupKey] = useState<string>('');
  const [pickedItem, setPickedItem] = useState<LookupItem | null>(null);

  const loadData = async () => {
    try {
      setLoading(true);
      setError(null);
      const [sumRes, contRes, fUnitsRes, movRes, teamRes, dollyRes] = await Promise.all([
        api.intermodal.getSummary(),
        api.intermodal.getContainers(),
        api.intermodal.getForeignUnits(),
        api.intermodal.getMovements(),
        api.intermodal.getTeamCrews(),
        api.intermodal.getDollyLinks(),
      ]);

      setSummary(sumRes);
      setContainers(contRes || []);
      setForeignUnits(fUnitsRes || []);
      setMovements(movRes || []);
      setTeamCrews(teamRes || []);
      setDollyLinks(dollyRes || []);
    } catch (err: any) {
      setError(err?.message || 'Error al cargar los datos operativos de intermodal');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [selectedCompanyId]);

  const filteredContainers = useMemo(() => {
    return containers.filter((c) => {
      const matchSearch =
        c.containerNumber.toLowerCase().includes(containerSearch.toLowerCase()) ||
        c.shippingLine.toLowerCase().includes(containerSearch.toLowerCase()) ||
        c.currentLocationOrHub.toLowerCase().includes(containerSearch.toLowerCase());
      const matchStatus = containerStatusFilter === 'ALL' || c.status === containerStatusFilter;
      return matchSearch && matchStatus;
    });
  }, [containers, containerSearch, containerStatusFilter]);

  const filteredForeignUnits = useMemo(() => {
    return foreignUnits.filter(
      (u) =>
        u.unitEconomicNumber.toLowerCase().includes(foreignUnitSearch.toLowerCase()) ||
        u.foreignCarrierLine.toLowerCase().includes(foreignUnitSearch.toLowerCase()) ||
        u.foreignPlateNumber.toLowerCase().includes(foreignUnitSearch.toLowerCase())
    );
  }, [foreignUnits, foreignUnitSearch]);

  const filteredMovements = useMemo(() => {
    return movements.filter((m) => {
      return movementTypeFilter === 'ALL' || m.movementType === movementTypeFilter;
    });
  }, [movements, movementTypeFilter]);

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    isPlatformOwner,
    companyOptions,
    loading,
    error,
    summary,
    containers,
    foreignUnits,
    movements,
    teamCrews,
    dollyLinks,
    containerSearch,
    setContainerSearch,
    containerStatusFilter,
    setContainerStatusFilter,
    foreignUnitSearch,
    setForeignUnitSearch,
    movementTypeFilter,
    setMovementTypeFilter,
    browserSelection,
    setBrowserSelection,
    selectedLookupKey,
    setSelectedLookupKey,
    pickedItem,
    setPickedItem,
    loadData,
    filteredContainers,
    filteredForeignUnits,
    filteredMovements,
  };
}
