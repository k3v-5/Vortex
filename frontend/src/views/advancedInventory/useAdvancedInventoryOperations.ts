import React, { useState } from 'react';
import { api } from '../../api/client';
import {
  DispatchUreaRequest,
  RunInventoryValuationRequest,
  CreateProductKitRequest,
  StockReorderSimulationResult,
  AdvancedPhysicalInventoryAuditDto,
} from '../../types/modular-engine';
import { useAdvancedInventoryAuditOps } from './useAdvancedInventoryAuditOps';

interface UseAdvancedInventoryOperationsProps {
  selectedCompanyId: number;
  setSuccessMessage: (msg: string | null) => void;
  setErrorMessage: (msg: string | null) => void;
  loadTabData: () => Promise<void>;
  loadKpis: () => Promise<void>;
  selectedAuditForDetails: AdvancedPhysicalInventoryAuditDto | null;
  handleInspectAudit: (audit: AdvancedPhysicalInventoryAuditDto) => Promise<void>;
}

export function useAdvancedInventoryOperations({
  selectedCompanyId,
  setSuccessMessage,
  setErrorMessage,
  loadTabData,
  loadKpis,
  selectedAuditForDetails,
  handleInspectAudit,
}: UseAdvancedInventoryOperationsProps) {
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [modalError, setModalError] = useState<string | null>(null);
  const clearModalError = () => setModalError(null);

  const auditOps = useAdvancedInventoryAuditOps({
    selectedCompanyId,
    setSuccessMessage,
    setErrorMessage,
    loadTabData,
    loadKpis,
    selectedAuditForDetails,
    handleInspectAudit,
    setIsSubmitting,
  });

  const [isUreaModalOpen, setIsUreaModalOpenState] = useState<boolean>(false);
  const [isKitModalOpen, setIsKitModalOpenState] = useState<boolean>(false);
  const [isValuationModalOpen, setIsValuationModalOpenState] = useState<boolean>(false);
  const [activeBrowserKey, setActiveBrowserKey] = useState<string | null>(null);

  const setIsUreaModalOpen = (open: boolean) => {
    setModalError(null);
    setIsUreaModalOpenState(open);
  };

  const setIsKitModalOpen = (open: boolean) => {
    setModalError(null);
    setIsKitModalOpenState(open);
  };

  const setIsValuationModalOpen = (open: boolean) => {
    setModalError(null);
    setIsValuationModalOpenState(open);
  };

  const [ureaForm, setUreaForm] = useState<DispatchUreaRequest>({
    originWarehouseId: 0,
    originWarehouseName: '',
    destinationWarehouseId: 0,
    destinationWarehouseName: '',
    litersDispatched: 0,
    liquidDensityGramsCm3: 1.0905,
    manufacturerBatchNumber: '',
    tankIdentifier: '',
    targetVehicleEconomicNumber: '',
    vehicleOdometerReading: 0,
    unitPricePerLiter: 0,
    operatorOrReceiverName: '',
    dispenserPumpReading: '',
  });

  const [valuationForm, setValuationForm] = useState<RunInventoryValuationRequest>({
    warehouseId: 0,
    warehouseName: '',
    valuationMethod: 'AVERAGE_COST',
    performedByUserName: '',
    auditorNotes: '',
  });

  const [kitForm, setKitForm] = useState<CreateProductKitRequest>({
    kitCode: '',
    kitName: '',
    maintenanceCategory: 'SUSPENSION_D',
    description: '',
    compatibleVehicleModels: '',
    components: [
      {
        productId: 0,
        productCode: '',
        productName: '',
        requiredQuantity: 0,
        unitOfMeasure: 'PZA',
        unitCost: 0,
        isMandatory: true,
      },
      {
        productId: 0,
        productCode: '',
        productName: '',
        requiredQuantity: 0,
        unitOfMeasure: 'PZA',
        unitCost: 0,
        isMandatory: true,
      },
    ],
  });

  const [simCurrentStock, setSimCurrentStock] = useState<number>(0);
  const [simMinStock, setSimMinStock] = useState<number>(0);
  const [simMaxStock, setSimMaxStock] = useState<number>(0);
  const [simDailyConsumption, setSimDailyConsumption] = useState<number>(2.5);
  const [simLeadTimeDays, setSimLeadTimeDays] = useState<number>(7);
  const [simResult, setSimResult] = useState<StockReorderSimulationResult | null>(null);

  const handleDispatchUrea = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.advancedInventory.dispatchUrea(ureaForm, selectedCompanyId);
      setSuccessMessage('Despacho de Urea / AdBlue registrado con verificación de densidad ISO 22241.');
      setIsUreaModalOpenState(false);
      loadTabData();
      loadKpis();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al despachar urea.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleRunValuation = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.advancedInventory.runValuation(valuationForm, selectedCompanyId);
      setSuccessMessage('Valuación integral de inventario certificada exitosamente.');
      setIsValuationModalOpenState(false);
      loadTabData();
      loadKpis();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al ejecutar valuación.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleCreateKit = async (e: React.FormEvent) => {
    e.preventDefault();
    setIsSubmitting(true);
    setModalError(null);
    try {
      await api.advancedInventory.createProductKit(kitForm, selectedCompanyId);
      setSuccessMessage('Kit de refacciones para mantenimiento registrado correctamente.');
      setIsKitModalOpenState(false);
      loadTabData();
      loadKpis();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al crear kit de producto.');
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleSimulateReorder = async () => {
    setIsSubmitting(true);
    setErrorMessage(null);
    try {
      const res = await api.advancedInventory.simulateReorder(
        {
          currentStock: simCurrentStock,
          minimumStock: simMinStock,
          maximumStock: simMaxStock,
          averageDailyConsumption: simDailyConsumption,
          supplierLeadTimeDays: simLeadTimeDays,
        },
        selectedCompanyId
      );
      setSimResult(res);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error en simulación de reorden.');
    } finally {
      setIsSubmitting(false);
    }
  };

  return {
    isSubmitting,
    modalError,
    clearModalError,
    ...auditOps,
    isUreaModalOpen,
    setIsUreaModalOpen,
    isKitModalOpen,
    setIsKitModalOpen,
    isValuationModalOpen,
    setIsValuationModalOpen,
    activeBrowserKey,
    setActiveBrowserKey,
    ureaForm,
    setUreaForm,
    valuationForm,
    setValuationForm,
    kitForm,
    setKitForm,
    simCurrentStock,
    setSimCurrentStock,
    simMinStock,
    setSimMinStock,
    simMaxStock,
    setSimMaxStock,
    simDailyConsumption,
    setSimDailyConsumption,
    simLeadTimeDays,
    setSimLeadTimeDays,
    simResult,
    handleDispatchUrea,
    handleRunValuation,
    handleCreateKit,
    handleSimulateReorder,
  };
}
