import { useState, useCallback, useEffect } from 'react';
import { api, getActiveCompanyId } from '../../api/client';
import type {
  WarehouseLocationItem,
  WarehousePartCatalogItem,
  WarehouseRequisitionItem,
  WarehouseStockMovementItem,
  WarehouseMaterialRecoveryItem,
  WarehouseInterTransferItem,
  WarehouseConsignmentReconciliationItem,
  WarehousePartsKpiSummary,
  LookupItem,
} from './types';
import type { useWarehousePartsForms } from './useWarehousePartsForms';

export interface UseWarehousePartsOperationsProps {
  companyId?: number;
  forms: ReturnType<typeof useWarehousePartsForms>;
}

export function useWarehousePartsOperations({
  companyId = getActiveCompanyId(),
  forms,
}: UseWarehousePartsOperationsProps) {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<WarehousePartsKpiSummary>({
    totalInventoryValuation: 0,
    activeWarehousesCount: 0,
    itemsBelowMinimumCount: 0,
    pendingRequisitionsCount: 0,
    inTransitTransfersCount: 0,
    recoveredPartsCount: 0,
  });

  const [locations, setLocations] = useState<WarehouseLocationItem[]>([]);
  const [parts, setParts] = useState<WarehousePartCatalogItem[]>([]);
  const [requisitions, setRequisitions] = useState<WarehouseRequisitionItem[]>([]);
  const [movements, setMovements] = useState<WarehouseStockMovementItem[]>([]);
  const [recoveries, setRecoveries] = useState<WarehouseMaterialRecoveryItem[]>([]);
  const [transfers, setTransfers] = useState<WarehouseInterTransferItem[]>([]);
  const [consignments, setConsignments] = useState<WarehouseConsignmentReconciliationItem[]>([]);

  const [selectedWarehouseId, setSelectedWarehouseId] = useState<number | undefined>(undefined);
  const [searchCatalogTerm, setSearchCatalogTerm] = useState('');
  const [requisitionStatusFilter, setRequisitionStatusFilter] = useState('');

  const [selectedBrowserKey, setSelectedBrowserKey] = useState('brw-general-historico-entradas-almacen');
  const [selectedLookupKey, setSelectedLookupKey] = useState('pick-solicitud-almacen');
  const [selectedLookupItem, setSelectedLookupItem] = useState<LookupItem | null>(null);

  const loadData = useCallback(async () => {
    try {
      setError(null);
      setLoading(true);
      const [
        kpiRes,
        locRes,
        partRes,
        reqRes,
        movRes,
        recRes,
        trfRes,
        csgRes,
      ] = await Promise.allSettled([
        api.warehousePartsRequisition.getKpiSummary(companyId),
        api.warehousePartsRequisition.getLocations(companyId),
        api.warehousePartsRequisition.getPartItems(selectedWarehouseId, searchCatalogTerm, companyId),
        api.warehousePartsRequisition.getRequisitions(selectedWarehouseId, requisitionStatusFilter, companyId),
        api.warehousePartsRequisition.getMovements(selectedWarehouseId, companyId),
        api.warehousePartsRequisition.getMaterialRecoveries(selectedWarehouseId, companyId),
        api.warehousePartsRequisition.getInterTransfers(companyId),
        api.warehousePartsRequisition.getConsignments(companyId),
      ]);

      if (kpiRes.status === 'fulfilled' && kpiRes.value) {
        setKpis(kpiRes.value);
      }
      if (locRes.status === 'fulfilled' && Array.isArray(locRes.value)) {
        setLocations(locRes.value);
      }
      if (partRes.status === 'fulfilled' && Array.isArray(partRes.value)) {
        setParts(partRes.value);
      }
      if (reqRes.status === 'fulfilled' && Array.isArray(reqRes.value)) {
        setRequisitions(reqRes.value);
      }
      if (movRes.status === 'fulfilled' && Array.isArray(movRes.value)) {
        setMovements(movRes.value);
      }
      if (recRes.status === 'fulfilled' && Array.isArray(recRes.value)) {
        setRecoveries(recRes.value);
      }
      if (trfRes.status === 'fulfilled' && Array.isArray(trfRes.value)) {
        setTransfers(trfRes.value);
      }
      if (csgRes.status === 'fulfilled' && Array.isArray(csgRes.value)) {
        setConsignments(csgRes.value);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de almacén y refacciones');
    } finally {
      setLoading(false);
    }
  }, [companyId, selectedWarehouseId, searchCatalogTerm, requisitionStatusFilter]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleCreatePart = async (e?: React.FormEvent | React.MouseEvent) => {
    if (e && 'preventDefault' in e) e.preventDefault();
    try {
      setError(null);
      await api.warehousePartsRequisition.createPartItem(forms.newPartForm, companyId);
      forms.setIsNewPartModalOpen(false);
      loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error creando refacción');
    }
  };

  const handleCreateRequisition = async (e?: React.FormEvent | React.MouseEvent) => {
    if (e && 'preventDefault' in e) e.preventDefault();
    try {
      setError(null);
      await api.warehousePartsRequisition.createRequisition(forms.newRequisitionForm, companyId);
      forms.setIsNewRequisitionModalOpen(false);
      loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error creando requisición');
    }
  };

  const handleApproveRequisition = async (id: number) => {
    try {
      setError(null);
      await api.warehousePartsRequisition.approveRequisition(id, 'SUPERVISOR ALMACEN', companyId);
      loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error aprobando requisición');
    }
  };

  const handleRegisterMovement = async (e?: React.FormEvent | React.MouseEvent) => {
    if (e && 'preventDefault' in e) e.preventDefault();
    try {
      setError(null);
      await api.warehousePartsRequisition.registerMovement(forms.newMovementForm, companyId);
      forms.setIsNewMovementModalOpen(false);
      loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error registrando movimiento');
    }
  };

  const handleRegisterRecovery = async (e?: React.FormEvent | React.MouseEvent) => {
    if (e && 'preventDefault' in e) e.preventDefault();
    try {
      setError(null);
      await api.warehousePartsRequisition.registerMaterialRecovery(forms.newRecoveryForm, companyId);
      forms.setIsNewRecoveryModalOpen(false);
      loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error registrando material recuperado');
    }
  };

  const handleCreateTransfer = async (e?: React.FormEvent | React.MouseEvent) => {
    if (e && 'preventDefault' in e) e.preventDefault();
    try {
      setError(null);
      await api.warehousePartsRequisition.createInterTransfer(forms.newTransferForm, companyId);
      forms.setIsNewTransferModalOpen(false);
      loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error creando traspaso');
    }
  };

  const handleCreateConsignment = async (e?: React.FormEvent | React.MouseEvent) => {
    if (e && 'preventDefault' in e) e.preventDefault();
    try {
      setError(null);
      await api.warehousePartsRequisition.createConsignment(forms.newConsignmentForm, companyId);
      forms.setIsNewConsignmentModalOpen(false);
      loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error creando conciliación de consigna');
    }
  };

  return {
    loading,
    error,
    setError,
    kpis,
    locations,
    parts,
    requisitions,
    movements,
    recoveries,
    transfers,
    consignments,
    selectedWarehouseId,
    setSelectedWarehouseId,
    searchCatalogTerm,
    setSearchCatalogTerm,
    requisitionStatusFilter,
    setRequisitionStatusFilter,
    selectedBrowserKey,
    setSelectedBrowserKey,
    selectedLookupKey,
    setSelectedLookupKey,
    selectedLookupItem,
    setSelectedLookupItem,
    loadData,
    handleCreatePart,
    handleCreateRequisition,
    handleApproveRequisition,
    handleRegisterMovement,
    handleRegisterRecovery,
    handleCreateTransfer,
    handleCreateConsignment,
  };
}
