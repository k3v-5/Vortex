import { useState, useEffect } from 'react';
import { api } from '../../api/client';
import type {
  ProcurementSupplierPriceListDto,
  ProcurementPriceListItemDto,
  OperationalSupplyItemDto,
  SupplyRequisitionDto,
  SupplyRequisitionItemDto,
  DirectWarehouseReceiptDto,
  SupplierInvoiceMatchRecordDto,
  ProcurementSummaryDto,
} from '../../types/modular-engine';

export function useProcurementSupplierData(selectedCompanyId: number) {
  const [summary, setSummary] = useState<ProcurementSummaryDto | null>(null);
  const [priceLists, setPriceLists] = useState<ProcurementSupplierPriceListDto[]>([]);
  const [priceListItems, setPriceListItems] = useState<ProcurementPriceListItemDto[]>([]);
  const [supplyItems, setSupplyItems] = useState<OperationalSupplyItemDto[]>([]);
  const [requisitions, setRequisitions] = useState<SupplyRequisitionDto[]>([]);
  const [requisitionItems, setRequisitionItems] = useState<SupplyRequisitionItemDto[]>([]);
  const [warehouseReceipts, setWarehouseReceipts] = useState<DirectWarehouseReceiptDto[]>([]);
  const [invoices, setInvoices] = useState<SupplierInvoiceMatchRecordDto[]>([]);

  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionLoading, setActionLoading] = useState<boolean>(false);
  const [selectedPriceList, setSelectedPriceList] = useState<ProcurementSupplierPriceListDto | null>(null);
  const [selectedRequisition, setSelectedRequisition] = useState<SupplyRequisitionDto | null>(null);
  const [selectedDispenseItem, setSelectedDispenseItem] = useState<SupplyRequisitionItemDto | null>(null);
  const [selectedInvoiceRecord, setSelectedInvoiceRecord] = useState<SupplierInvoiceMatchRecordDto | null>(null);

  const loadData = async () => {
    try {
      setError(null);
      setLoading(true);
      const [sumRes, plRes, siRes, reqRes, wrRes, invRes] = await Promise.all([
        api.procurementSuppliers.getSummary(selectedCompanyId),
        api.procurementSuppliers.getPriceLists(selectedCompanyId),
        api.procurementSuppliers.getSupplyItems(selectedCompanyId),
        api.procurementSuppliers.getRequisitions(selectedCompanyId),
        api.procurementSuppliers.getWarehouseReceipts(selectedCompanyId),
        api.procurementSuppliers.getInvoiceMatches(selectedCompanyId),
      ]);

      if (sumRes) setSummary(sumRes);
      if (plRes) setPriceLists(plRes);
      if (siRes) setSupplyItems(siRes);
      if (reqRes) setRequisitions(reqRes);
      if (wrRes) setWarehouseReceipts(wrRes);
      if (invRes) setInvoices(invRes);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos del módulo de adquisiciones');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, [selectedCompanyId]);

  const handleOpenPriceListItems = async (list: ProcurementSupplierPriceListDto) => {
    setSelectedPriceList(list);
    try {
      setError(null);
      setActionLoading(true);
      const items = await api.procurementSuppliers.getPriceListItems(list.id, selectedCompanyId);
      setPriceListItems(items || []);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar artículos de lista de precios');
    } finally {
      setActionLoading(false);
    }
  };

  const handleOpenRequisitionItems = async (req: SupplyRequisitionDto) => {
    setSelectedRequisition(req);
    try {
      setError(null);
      setActionLoading(true);
      const items = await api.procurementSuppliers.getRequisitionItems(req.id, selectedCompanyId);
      setRequisitionItems(items || []);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar detalle de requisición');
    } finally {
      setActionLoading(false);
    }
  };

  return {
    summary,
    priceLists,
    priceListItems,
    setPriceListItems,
    supplyItems,
    requisitions,
    requisitionItems,
    setRequisitionItems,
    warehouseReceipts,
    invoices,
    loading,
    error,
    setError,
    actionLoading,
    setActionLoading,
    selectedPriceList,
    setSelectedPriceList,
    selectedRequisition,
    setSelectedRequisition,
    selectedDispenseItem,
    setSelectedDispenseItem,
    selectedInvoiceRecord,
    setSelectedInvoiceRecord,
    loadData,
    handleOpenPriceListItems,
    handleOpenRequisitionItems,
  };
}
