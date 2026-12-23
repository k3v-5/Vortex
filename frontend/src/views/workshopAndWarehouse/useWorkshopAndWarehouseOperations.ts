import { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import type {
  WorkshopWorkOrderDto,
  WorkOrderPartRequisitionDto,
  MechanicLaborActionDto,
  WarehouseStorageLocationDto,
  CatalogPartProductItemDto,
  PreconfiguredMaintenanceKitDto,
  WorkshopAndWarehouseKpisDto,
} from './types';
import type { WorkshopAndWarehouseFormsReturn } from './useWorkshopAndWarehouseForms';

interface UseWorkshopAndWarehouseOperationsProps {
  companyId: number;
  userName: string;
  forms: WorkshopAndWarehouseFormsReturn;
}

export const useWorkshopAndWarehouseOperations = ({
  companyId,
  userName,
  forms,
}: UseWorkshopAndWarehouseOperationsProps) => {
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [kpis, setKpis] = useState<WorkshopAndWarehouseKpisDto | null>(null);
  const [workOrders, setWorkOrders] = useState<WorkshopWorkOrderDto[]>([]);
  const [partRequisitions, setPartRequisitions] = useState<WorkOrderPartRequisitionDto[]>([]);
  const [mechanicActions, setMechanicActions] = useState<MechanicLaborActionDto[]>([]);
  const [warehouseLocations, setWarehouseLocations] = useState<WarehouseStorageLocationDto[]>([]);
  const [catalogParts, setCatalogParts] = useState<CatalogPartProductItemDto[]>([]);
  const [maintenanceKits, setMaintenanceKits] = useState<PreconfiguredMaintenanceKitDto[]>([]);

  const loadData = useCallback(async () => {
    try {
      setError(null);
      setLoading(true);
      const [kpisRes, ordersRes, locsRes, partsRes, kitsRes] = await Promise.all([
        api.workshopWarehouse.getKpis(companyId),
        api.workshopWarehouse.getWorkOrders(companyId),
        api.workshopWarehouse.getWarehouseLocations(companyId),
        api.workshopWarehouse.getCatalogParts(companyId),
        api.workshopWarehouse.getMaintenanceKits(companyId),
      ]);

      setKpis(kpisRes);
      setWorkOrders(ordersRes);
      setWarehouseLocations(locsRes);
      setCatalogParts(partsRes);
      setMaintenanceKits(kitsRes);

      if (ordersRes.length > 0 && forms.selectedWorkOrderId === 0) {
        forms.setSelectedWorkOrderId(ordersRes[0].id);
        const [partsList, laborList] = await Promise.all([
          api.workshopWarehouse.getPartRequisitions(ordersRes[0].id, companyId),
          api.workshopWarehouse.getMechanicActions(ordersRes[0].id, companyId),
        ]);
        setPartRequisitions(partsList);
        setMechanicActions(laborList);
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de taller y almacén');
    } finally {
      setLoading(false);
    }
  }, [companyId, forms]);

  useEffect(() => {
    loadData();
  }, [loadData]);

  const handleSelectWorkOrder = async (orderId: number) => {
    forms.setSelectedWorkOrderId(orderId);
    try {
      setError(null);
      const [partsList, laborList] = await Promise.all([
        api.workshopWarehouse.getPartRequisitions(orderId, companyId),
        api.workshopWarehouse.getMechanicActions(orderId, companyId),
      ]);
      setPartRequisitions(partsList);
      setMechanicActions(laborList);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar detalles de la orden');
    }
  };

  const handleCreateOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.workshopWarehouse.createWorkOrder(forms.orderForm, companyId);
      forms.setShowOrderModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar orden de trabajo');
    }
  };

  const handleCompleteOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedOrderToComplete) return;
    try {
      setError(null);
      await api.workshopWarehouse.completeWorkOrder(
        forms.selectedOrderToComplete.id,
        forms.resolutionNotes,
        companyId
      );
      forms.setShowCompleteModal(false);
      forms.setSelectedOrderToComplete(null);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al completar orden de trabajo');
    }
  };

  const handleRequestPart = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.workshopWarehouse.requestPart(
        { ...forms.requisitionForm, workOrderId: forms.selectedWorkOrderId },
        companyId
      );
      forms.setShowRequisitionModal(false);
      await handleSelectWorkOrder(forms.selectedWorkOrderId);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al solicitar refacción');
    }
  };

  const handleDispatchPart = async (requisitionId: number, qty: number) => {
    try {
      setError(null);
      await api.workshopWarehouse.dispatchPart(requisitionId, qty, userName, companyId);
      await handleSelectWorkOrder(forms.selectedWorkOrderId);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al despachar refacción');
    }
  };

  const handleRecordLabor = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.workshopWarehouse.recordMechanicAction(
        { ...forms.laborForm, workOrderId: forms.selectedWorkOrderId },
        companyId
      );
      forms.setShowLaborModal(false);
      await handleSelectWorkOrder(forms.selectedWorkOrderId);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar mano de obra');
    }
  };

  const handleCreateLocation = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.workshopWarehouse.createWarehouseLocation(forms.locationForm, companyId);
      forms.setShowLocationModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al crear ubicación de bodega');
    }
  };

  const handleCreateProduct = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.workshopWarehouse.createCatalogPart(forms.productForm, companyId);
      forms.setShowProductModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al registrar refacción');
    }
  };

  const handleCreateKit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setError(null);
      await api.workshopWarehouse.createMaintenanceKit(forms.kitForm, companyId);
      forms.setShowKitModal(false);
      await loadData();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al crear kit de mantenimiento');
    }
  };

  return {
    loading,
    error,
    setError,
    kpis,
    workOrders,
    partRequisitions,
    mechanicActions,
    warehouseLocations,
    catalogParts,
    maintenanceKits,
    loadData,
    handleSelectWorkOrder,
    handleCreateOrder,
    handleCompleteOrder,
    handleRequestPart,
    handleDispatchPart,
    handleRecordLabor,
    handleCreateLocation,
    handleCreateProduct,
    handleCreateKit,
  };
};

export type WorkshopAndWarehouseOperationsReturn = ReturnType<typeof useWorkshopAndWarehouseOperations>;
