import React from 'react';
import { api } from '../../api/client';
import type {
  ProcurementSupplierPriceListDto,
  CreateOrUpdateSupplierPriceListRequest,
  CreateOrUpdatePriceListItemRequest,
  CreateOrUpdateSupplyItemRequest,
  SupplyRequisitionDto,
  CreateSupplyRequisitionRequest,
  AuthorizeRequisitionRequest,
  SupplyRequisitionItemDto,
  DispenseRequisitionItemRequest,
  CreateDirectWarehouseReceiptRequest,
  SupplierInvoiceMatchRecordDto,
  MatchSupplierInvoiceRequest,
  UpdateInvoicePaymentStatusRequest,
} from '../../types/modular-engine';

interface UseProcurementSupplierOperationsProps {
  selectedCompanyId: number;
  setActionLoading: (loading: boolean) => void;
  setError?: (err: string | null) => void;
  loadData: () => Promise<void>;
  selectedPriceList: ProcurementSupplierPriceListDto | null;
  selectedRequisition: SupplyRequisitionDto | null;
  selectedDispenseItem: SupplyRequisitionItemDto | null;
  selectedInvoiceRecord: SupplierInvoiceMatchRecordDto | null;
  setSelectedRequisition: (req: SupplyRequisitionDto | null) => void;
  setPriceListItems: (items: any[]) => void;
  setRequisitionItems: (items: any[]) => void;
  setIsPriceListModalOpen: (open: boolean) => void;
  setIsPriceListItemModalOpen: (open: boolean) => void;
  setIsSupplyItemModalOpen: (open: boolean) => void;
  setIsRequisitionModalOpen: (open: boolean) => void;
  setIsAuthorizeModalOpen: (open: boolean) => void;
  setIsDispenseModalOpen: (open: boolean) => void;
  setIsReceiptModalOpen: (open: boolean) => void;
  setIsInvoiceMatchModalOpen: (open: boolean) => void;
  setIsPaymentStatusModalOpen: (open: boolean) => void;
}

export function useProcurementSupplierOperations({
  selectedCompanyId,
  setActionLoading,
  setError,
  loadData,
  selectedPriceList,
  selectedRequisition,
  selectedDispenseItem,
  selectedInvoiceRecord,
  setSelectedRequisition,
  setPriceListItems,
  setRequisitionItems,
  setIsPriceListModalOpen,
  setIsPriceListItemModalOpen,
  setIsSupplyItemModalOpen,
  setIsRequisitionModalOpen,
  setIsAuthorizeModalOpen,
  setIsDispenseModalOpen,
  setIsReceiptModalOpen,
  setIsInvoiceMatchModalOpen,
  setIsPaymentStatusModalOpen,
}: UseProcurementSupplierOperationsProps) {
  const handleSavePriceList = async (e: React.FormEvent, form: CreateOrUpdateSupplierPriceListRequest) => {
    e.preventDefault();
    try {
      setError?.(null);
      setActionLoading(true);
      await api.procurementSuppliers.savePriceList(form, selectedCompanyId);
      setIsPriceListModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al guardar lista de precios');
    } finally {
      setActionLoading(false);
    }
  };

  const handleSavePriceListItem = async (e: React.FormEvent, form: CreateOrUpdatePriceListItemRequest) => {
    e.preventDefault();
    if (!selectedPriceList) return;
    try {
      setError?.(null);
      setActionLoading(true);
      await api.procurementSuppliers.savePriceListItem(
        { ...form, priceListId: selectedPriceList.id },
        selectedCompanyId
      );
      setIsPriceListItemModalOpen(false);
      const items = await api.procurementSuppliers.getPriceListItems(selectedPriceList.id, selectedCompanyId);
      setPriceListItems(items || []);
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al guardar artículo de lista');
    } finally {
      setActionLoading(false);
    }
  };

  const handleSaveSupplyItem = async (e: React.FormEvent, form: CreateOrUpdateSupplyItemRequest) => {
    e.preventDefault();
    try {
      setError?.(null);
      setActionLoading(true);
      await api.procurementSuppliers.saveSupplyItem(form, selectedCompanyId);
      setIsSupplyItemModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al guardar insumo');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateRequisition = async (e: React.FormEvent, form: CreateSupplyRequisitionRequest) => {
    e.preventDefault();
    try {
      setError?.(null);
      setActionLoading(true);
      await api.procurementSuppliers.createRequisition(form, selectedCompanyId);
      setIsRequisitionModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al crear requisición');
    } finally {
      setActionLoading(false);
    }
  };

  const handleAuthorizeRequisition = async (e: React.FormEvent, form: AuthorizeRequisitionRequest) => {
    e.preventDefault();
    try {
      setError?.(null);
      setActionLoading(true);
      await api.procurementSuppliers.authorizeRequisition(form, selectedCompanyId);
      setIsAuthorizeModalOpen(false);
      await loadData();
      if (selectedRequisition && selectedRequisition.id === form.requisitionId) {
        setSelectedRequisition(null);
      }
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al dictaminar requisición');
    } finally {
      setActionLoading(false);
    }
  };

  const handleDispenseItem = async (e: React.FormEvent, form: DispenseRequisitionItemRequest) => {
    e.preventDefault();
    if (!selectedDispenseItem) return;
    try {
      setError?.(null);
      setActionLoading(true);
      await api.procurementSuppliers.dispenseRequisitionItem(
        { ...form, itemId: selectedDispenseItem.id },
        selectedCompanyId
      );
      setIsDispenseModalOpen(false);
      if (selectedRequisition) {
        const items = await api.procurementSuppliers.getRequisitionItems(selectedRequisition.id, selectedCompanyId);
        setRequisitionItems(items || []);
      }
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al surtir insumo');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateReceipt = async (e: React.FormEvent, form: CreateDirectWarehouseReceiptRequest) => {
    e.preventDefault();
    try {
      setError?.(null);
      setActionLoading(true);
      await api.procurementSuppliers.createWarehouseReceipt(form, selectedCompanyId);
      setIsReceiptModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al registrar entrada directa');
    } finally {
      setActionLoading(false);
    }
  };

  const handleMatchInvoice = async (e: React.FormEvent, form: MatchSupplierInvoiceRequest) => {
    e.preventDefault();
    try {
      setError?.(null);
      setActionLoading(true);
      await api.procurementSuppliers.matchInvoice(form, selectedCompanyId);
      setIsInvoiceMatchModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al conciliar factura de proveedor');
    } finally {
      setActionLoading(false);
    }
  };

  const handleUpdatePaymentStatus = async (e: React.FormEvent, form: UpdateInvoicePaymentStatusRequest) => {
    e.preventDefault();
    if (!selectedInvoiceRecord) return;
    try {
      setError?.(null);
      setActionLoading(true);
      await api.procurementSuppliers.updateInvoicePaymentStatus(
        { ...form, invoiceMatchId: selectedInvoiceRecord.id },
        selectedCompanyId
      );
      setIsPaymentStatusModalOpen(false);
      await loadData();
    } catch (err) {
      setError?.(err instanceof Error ? err.message : 'Error al actualizar estatus de pago en tesorería');
    } finally {
      setActionLoading(false);
    }
  };

  return {
    handleSavePriceList,
    handleSavePriceListItem,
    handleSaveSupplyItem,
    handleCreateRequisition,
    handleAuthorizeRequisition,
    handleDispenseItem,
    handleCreateReceipt,
    handleMatchInvoice,
    handleUpdatePaymentStatus,
  };
}
