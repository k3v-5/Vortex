import { useState, useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import {
  AdvancedInventoryDashboardKpis,
  AdvancedPhysicalInventoryAuditDto,
  WarehouseStockTransferDto,
  UreaTransferDispersionDto,
  InventoryValuationBatchDto,
  InventoryValuationItemDto,
  WarehouseProductKitDto,
  WarehouseAdjustmentReceiptDto,
  PhysicalInventoryDetailDto,
} from '../../types/modular-engine';
import { AdvancedInventoryTabId } from './types';

export function useAdvancedInventoryData(
  selectedCompanyId: number,
  activeTab: AdvancedInventoryTabId
) {
  const [kpis, setKpis] = useState<AdvancedInventoryDashboardKpis | null>(null);
  const [audits, setAudits] = useState<AdvancedPhysicalInventoryAuditDto[]>([]);
  const [transfers, setTransfers] = useState<WarehouseStockTransferDto[]>([]);
  const [ureaDispersions, setUreaDispersions] = useState<UreaTransferDispersionDto[]>([]);
  const [valuations, setValuations] = useState<InventoryValuationBatchDto[]>([]);
  const [criticalItems, setCriticalItems] = useState<InventoryValuationItemDto[]>([]);
  const [kits, setKits] = useState<WarehouseProductKitDto[]>([]);
  const [adjustments, setAdjustments] = useState<WarehouseAdjustmentReceiptDto[]>([]);

  const [selectedAuditForDetails, setSelectedAuditForDetails] = useState<AdvancedPhysicalInventoryAuditDto | null>(null);
  const [auditDetails, setAuditDetails] = useState<PhysicalInventoryDetailDto[]>([]);

  const [isLoadingKpis, setIsLoadingKpis] = useState<boolean>(false);
  const [isLoadingData, setIsLoadingData] = useState<boolean>(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);

  const loadKpis = useCallback(async () => {
    setIsLoadingKpis(true);
    try {
      const res = await api.advancedInventory.getDashboardKpis(selectedCompanyId);
      setKpis(res);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al cargar KPIs de inventario.');
    } finally {
      setIsLoadingKpis(false);
    }
  }, [selectedCompanyId]);

  const loadTabData = useCallback(async () => {
    setIsLoadingData(true);
    setErrorMessage(null);
    try {
      if (activeTab === 'audits') {
        const res = await api.advancedInventory.getPhysicalAudits({
          companyId: selectedCompanyId,
          page: 1,
          pageSize: 50,
        });
        setAudits(res.items || []);
      } else if (activeTab === 'transfers') {
        const res = await api.advancedInventory.getStockTransfers({
          companyId: selectedCompanyId,
          page: 1,
          pageSize: 50,
        });
        setTransfers(res.items || []);
      } else if (activeTab === 'urea') {
        const res = await api.advancedInventory.getUreaDispersions({
          companyId: selectedCompanyId,
          page: 1,
          pageSize: 50,
        });
        setUreaDispersions(res.items || []);
      } else if (activeTab === 'valuation') {
        const resVal = await api.advancedInventory.getValuations({
          companyId: selectedCompanyId,
          page: 1,
          pageSize: 20,
        });
        setValuations(resVal.items || []);
        const resCrit = await api.advancedInventory.getCriticalStockItems(selectedCompanyId, 1);
        setCriticalItems(resCrit || []);
      } else if (activeTab === 'kits') {
        const res = await api.advancedInventory.getProductKits({
          companyId: selectedCompanyId,
          page: 1,
          pageSize: 50,
        });
        setKits(res.items || []);
      } else if (activeTab === 'adjustments') {
        const res = await api.advancedInventory.getAdjustmentReceipts({
          companyId: selectedCompanyId,
          page: 1,
          pageSize: 50,
        });
        setAdjustments(res.items || []);
      }
    } catch (err: unknown) {
      const errorMsg =
        err instanceof Error ? err.message : 'Error al consultar los registros de almacén e inventario.';
      setErrorMessage(errorMsg);
    } finally {
      setIsLoadingData(false);
    }
  }, [selectedCompanyId, activeTab]);

  useEffect(() => {
    loadKpis();
  }, [loadKpis]);

  useEffect(() => {
    loadTabData();
  }, [loadTabData]);

  const handleInspectAudit = async (audit: AdvancedPhysicalInventoryAuditDto) => {
    setSelectedAuditForDetails(audit);
    try {
      const details = await api.advancedInventory.getAuditDetails(audit.id, selectedCompanyId);
      setAuditDetails(details || []);
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al consultar partidas de auditoría.');
    }
  };

  return {
    kpis,
    audits,
    transfers,
    ureaDispersions,
    valuations,
    criticalItems,
    kits,
    adjustments,
    selectedAuditForDetails,
    setSelectedAuditForDetails,
    auditDetails,
    isLoadingKpis,
    isLoadingData,
    errorMessage,
    setErrorMessage,
    successMessage,
    setSuccessMessage,
    loadKpis,
    loadTabData,
    handleInspectAudit,
  };
}
