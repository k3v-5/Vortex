import { useState, useEffect, useCallback, useMemo } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  ItAssetsKpisDto,
  ComputerAssetDto,
  ComputerTypeDto,
  ComputerAccessoryDto,
  ComputerAssignmentDto,
  VehicleTechAccessoryDto,
  AssetInvoiceRecordDto,
  DigitalFileVaultItemDto,
} from '../../types/modular-engine';

export function useItAssetsData(initialCompanyId?: number) {
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId()
  );
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  const [kpis, setKpis] = useState<ItAssetsKpisDto | null>(null);
  const [computers, setComputers] = useState<ComputerAssetDto[]>([]);
  const [computerTypes, setComputerTypes] = useState<ComputerTypeDto[]>([]);
  const [accessories, setAccessories] = useState<ComputerAccessoryDto[]>([]);
  const [assignments, setAssignments] = useState<ComputerAssignmentDto[]>([]);
  const [vehicleTech, setVehicleTech] = useState<VehicleTechAccessoryDto[]>([]);
  const [invoices, setInvoices] = useState<AssetInvoiceRecordDto[]>([]);
  const [vaultFiles, setVaultFiles] = useState<DigitalFileVaultItemDto[]>([]);

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [{ value: String(selectedCompanyId), label: `Empresa #${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = useCallback((newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  }, []);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError(null);

      const [kpisRes, computersRes, typesRes, accsRes, assignsRes, vTechRes, invsRes, vaultRes] = await Promise.all([
        api.itAssets.getKpis(selectedCompanyId),
        api.itAssets.getComputers(selectedCompanyId),
        api.itAssets.getTypes(selectedCompanyId),
        api.itAssets.getAccessories(selectedCompanyId),
        api.itAssets.getAssignments(selectedCompanyId),
        api.itAssets.getVehicleTech(selectedCompanyId),
        api.itAssets.getInvoices(selectedCompanyId),
        api.itAssets.getVaultFiles(selectedCompanyId),
      ]);

      setKpis(kpisRes);
      setComputers(computersRes);
      setComputerTypes(typesRes);
      setAccessories(accsRes);
      setAssignments(assignsRes);
      setVehicleTech(vTechRes);
      setInvoices(invsRes);
      setVaultFiles(vaultRes);
    } catch (err: any) {
      setError(err?.message || 'Error al conectar con los servicios de Activos de TI.');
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
    isPlatformOwner,
    companyOptions,
    loading,
    setLoading,
    error,
    setError,
    kpis,
    computers,
    computerTypes,
    accessories,
    assignments,
    vehicleTech,
    invoices,
    vaultFiles,
    loadData,
  };
}
