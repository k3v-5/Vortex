import React from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { PhysicalInventoryAuditDto } from '../../types/modular-engine';
import { WarehouseInventoryState } from './useWarehouseInventoryState';

export const useWarehouseInventoryOperations = (
  companyId: number,
  state: WarehouseInventoryState
) => {
  const {
    setLoading,
    setDashboard,
    setStores,
    setStockItems,
    setInbounds,
    setOutbounds,
    setAudits,
    setKardexMovements,
    setKpi106,
    setExpressIssues,
    setTransfers,
    setCyclicAudits106,
    selectedStoreId,
    searchTerm,
    statusFilter,
    stores,
    expressForm,
    transferForm,
    scheduleAuditForm,
    newStoreForm,
    newStockForm,
    newInboundForm,
    newOutboundForm,
    newAuditForm,
    selectedTransferForConfirm,
    confirmReceiverEmployeeId,
    confirmReceiverName,
    confirmNotes,
    selectedAuditForReconcile,
    reconcileCounts,
    reconcileSupervisor,
    setShowExpressIssueModal,
    setShowTransferModal,
    setShowConfirmTransferModal,
    setSelectedTransferForConfirm,
    setShowScheduleCyclicModal,
    setShowCreateStoreModal,
    setShowCreateStockModal,
    setShowCreateInboundModal,
    setShowCreateOutboundModal,
    setShowCreateAuditModal,
    setShowReconcileModal,
    setSelectedAuditForReconcile,
    setReconcileCounts,
    setNewStockForm,
    setNewInboundForm,
    setNewOutboundForm,
    setNewAuditForm,
    setError,
    setActionError,
  } = state;

  const loadData = async () => {
    try {
      setLoading(true);
      setError(null);
      const [sum, stRes, skRes, inRes, outRes, audRes, kxRes, kpiRes, expRes, trRes, cycRes] = await Promise.all([
        api.getWarehouseDashboardSummary(companyId),
        api.getWarehouseStores({ companyId, search: searchTerm || undefined }),
        api.getWarehouseStockItems({
          companyId,
          warehouseStoreId: selectedStoreId,
          search: searchTerm || undefined,
        }),
        api.getWarehouseInboundReceipts({
          companyId,
          warehouseStoreId: selectedStoreId,
          status: statusFilter || undefined,
        }),
        api.getWarehouseOutboundDispatches({
          companyId,
          warehouseStoreId: selectedStoreId,
          status: statusFilter || undefined,
        }),
        api.getPhysicalInventoryAudits({
          companyId,
          warehouseStoreId: selectedStoreId,
          status: statusFilter || undefined,
        }),
        api.getInventoryKardexMovements({
          companyId,
          warehouseStoreId: selectedStoreId,
        }),
        api.warehouseOperations.getKpiSummary(companyId),
        api.warehouseOperations.getMovements({ companyId, docType: 2 }),
        api.warehouseOperations.getMovements({ companyId, docType: 3 }),
        api.warehouseOperations.getCyclicAudits({ companyId }),
      ]);

      setDashboard(sum);
      setStores(stRes.items || []);
      setStockItems(skRes.items || []);
      setInbounds(inRes.items || []);
      setOutbounds(outRes.items || []);
      setAudits(audRes.items || []);
      setKardexMovements(kxRes.items || []);

      setKpi106(kpiRes);
      setExpressIssues(expRes || []);
      setTransfers(trRes || []);
      setCyclicAudits106(cycRes || []);

      if (stRes.items && stRes.items.length > 0 && !selectedStoreId) {
        setNewStockForm((prev) => ({ ...prev, warehouseStoreId: stRes.items[0].id }));
        setNewInboundForm((prev) => ({ ...prev, warehouseStoreId: stRes.items[0].id }));
        setNewOutboundForm((prev) => ({ ...prev, warehouseStoreId: stRes.items[0].id }));
        setNewAuditForm((prev) => ({ ...prev, warehouseStoreId: stRes.items[0].id }));
      }
    } catch (err: unknown) {
      setError(err instanceof Error ? err.message : 'Error al cargar datos de almacén e inventarios');
    } finally {
      setLoading(false);
    }
  };

  const handleRegisterExpressIssue = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      const sourceStore = stores.find((s) => s.id === expressForm.sourceWarehouseId) || stores[0];
      await api.warehouseOperations.registerExpressIssue({
        companyId,
        sourceWarehouseId: expressForm.sourceWarehouseId,
        sourceWarehouseCode: sourceStore?.code || '',
        workOrderId: expressForm.workOrderId ? Number(expressForm.workOrderId) : null,
        vehicleUnitId: expressForm.vehicleUnitId,
        vehicleEcoNumber: expressForm.vehicleEcoNumber,
        requesterEmployeeId: expressForm.requesterEmployeeId,
        requesterEmployeeName: expressForm.requesterName,
        dispatcherEmployeeId: expressForm.dispatcherEmployeeId,
        dispatcherEmployeeName: expressForm.dispatcherName,
        notes: expressForm.notes,
        items: [
          {
            productId: expressForm.productId,
            productCode: expressForm.productCode,
            productName: expressForm.productName,
            quantity: Number(expressForm.quantity),
            unitPriceMxn: Number(expressForm.unitPrice),
            storageBin: expressForm.storageBin,
            observations: expressForm.notes,
          },
        ],
      });
      setShowExpressIssueModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al registrar salida express: ${err.message || err}`);
    }
  };

  const handleCreateTransfer = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      const srcStore = stores.find((s) => s.id === transferForm.sourceWarehouseId) || stores[0];
      const tgtStore = stores.find((s) => s.id === transferForm.targetWarehouseId) || stores[1] || stores[0];
      await api.warehouseOperations.createTransfer({
        companyId,
        sourceWarehouseId: transferForm.sourceWarehouseId,
        sourceWarehouseCode: srcStore?.code || '',
        targetWarehouseId: transferForm.targetWarehouseId,
        targetWarehouseCode: tgtStore?.code || '',
        dispatcherEmployeeId: transferForm.dispatcherEmployeeId,
        dispatcherEmployeeName: transferForm.dispatcherName,
        notes: transferForm.notes,
        items: [
          {
            productId: transferForm.productId,
            productCode: transferForm.productCode,
            productName: transferForm.productName,
            quantity: Number(transferForm.quantity),
            unitPriceMxn: Number(transferForm.unitPrice),
            observations: transferForm.notes,
          },
        ],
      });
      setShowTransferModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al crear traspaso: ${err.message || err}`);
    }
  };

  const handleConfirmTransferSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedTransferForConfirm) return;
    try {
      setActionError(null);
      await api.warehouseOperations.confirmTransfer({
        movementDocumentId: selectedTransferForConfirm.id,
        receiverEmployeeId: confirmReceiverEmployeeId,
        receiverEmployeeName: confirmReceiverName,
        receptionNotes: confirmNotes,
      });
      setShowConfirmTransferModal(false);
      setSelectedTransferForConfirm(null);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al confirmar recepción de traspaso: ${err.message || err}`);
    }
  };

  const handleScheduleCyclicAudit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      const store = stores.find((s) => s.id === scheduleAuditForm.warehouseId) || stores[0];
      await api.warehouseOperations.scheduleCyclicAudit({
        companyId,
        warehouseId: scheduleAuditForm.warehouseId,
        warehouseCode: store?.code || '',
        abcClassificationFilter: Number(scheduleAuditForm.abcClassification),
        scheduledDateUtc: new Date().toISOString(),
        auditorEmployeeId: scheduleAuditForm.auditorEmployeeId,
        auditorEmployeeName: scheduleAuditForm.auditorName,
      });
      setShowScheduleCyclicModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al programar auditoría cíclica: ${err.message || err}`);
    }
  };

  const handleCreateStore = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.createWarehouseStore({
        ...newStoreForm,
        companyId,
      });
      setShowCreateStoreModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al crear almacén: ${err.message || err}`);
    }
  };

  const handleCreateStockItem = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      await api.createWarehouseStockItem({
        ...newStockForm,
        companyId,
      });
      setShowCreateStockModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al crear artículo en almacén: ${err.message || err}`);
    }
  };

  const handleCreateInbound = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      const folio = newInboundForm.receiptFolio || `REC-${Date.now().toString().slice(-6)}`;
      await api.createWarehouseInboundReceipt({
        ...newInboundForm,
        receiptFolio: folio,
        companyId,
      });
      setShowCreateInboundModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al registrar entrada: ${err.message || err}`);
    }
  };

  const handleReceiveAndStock = async (id: number) => {
    if (!(await vortexConfirm('¿Confirmar recepción de mercancías e ingreso a stock con actualización de Kardex y Costo Promedio?'))) return;
    try {
      setActionError(null);
      await api.receiveAndStockInboundReceipt(id, 'almacenista.operativo', 'Inspección física conforme a remisión');
      await loadData();
    } catch (err: any) {
      setActionError(`Error al procesar recepción: ${err.message || err}`);
    }
  };

  const handleCreateOutbound = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      const folio = newOutboundForm.dispatchFolio || `DSP-${Date.now().toString().slice(-6)}`;
      await api.createWarehouseOutboundDispatch({
        ...newOutboundForm,
        dispatchFolio: folio,
        companyId,
      });
      setShowCreateOutboundModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al registrar despacho: ${err.message || err}`);
    }
  };

  const handleAuthorizeAndDispatch = async (id: number) => {
    if (!(await vortexConfirm('¿Autorizar y despachar refacciones rebajando el inventario físico y registrando el movimiento de Kardex?'))) return;
    try {
      setActionError(null);
      await api.authorizeAndDispatchOutbound(id, 'supervisor.taller');
      await loadData();
    } catch (err: any) {
      setActionError(`Error al despachar: ${err.message || err}`);
    }
  };

  const handleCreateAudit = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionError(null);
      const folio = newAuditForm.auditFolio || `AUD-${Date.now().toString().slice(-6)}`;
      await api.createPhysicalInventoryAudit({
        ...newAuditForm,
        auditFolio: folio,
        companyId,
      });
      setShowCreateAuditModal(false);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al programar auditoría: ${err.message || err}`);
    }
  };

  const openReconcileModal = (audit: PhysicalInventoryAuditDto) => {
    setSelectedAuditForReconcile(audit);
    const initialCounts: { [sku: string]: number } = {};
    audit.items.forEach((it) => {
      initialCounts[it.productCode] = it.countedPhysicalStock > 0 ? it.countedPhysicalStock : it.theoreticalStock;
    });
    setReconcileCounts(initialCounts);
    setShowReconcileModal(true);
  };

  const handleCountChange = (sku: string, value: number) => {
    setReconcileCounts((prev) => ({ ...prev, [sku]: value }));
  };

  const handleReconcileSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedAuditForReconcile) return;
    try {
      setActionError(null);
      const countedItems = Object.keys(reconcileCounts).map((sku) => ({
        productCode: sku,
        countedPhysicalStock: reconcileCounts[sku],
      }));

      await api.reconcilePhysicalAudit(selectedAuditForReconcile.id, {
        physicalInventoryAuditId: selectedAuditForReconcile.id,
        isAuthorizedBySupervisor: true,
        authorizedByUser: reconcileSupervisor,
        countedItems,
      });
      setShowReconcileModal(false);
      setSelectedAuditForReconcile(null);
      await loadData();
    } catch (err: any) {
      setActionError(`Error al conciliar auditoría: ${err.message || err}`);
    }
  };

  return {
    loadData,
    handleRegisterExpressIssue,
    handleCreateTransfer,
    handleConfirmTransferSubmit,
    handleScheduleCyclicAudit,
    handleCreateStore,
    handleCreateStockItem,
    handleCreateInbound,
    handleReceiveAndStock,
    handleCreateOutbound,
    handleAuthorizeAndDispatch,
    handleCreateAudit,
    openReconcileModal,
    handleCountChange,
    handleReconcileSubmit,
  };
};
