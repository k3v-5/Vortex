import { useCallback } from 'react';
import { api } from '../../api/client';
import type { FreightOrderState } from './useFreightOrderState';

export function useFreightOrderOperations(state: FreightOrderState) {
  const {
    activeCompanyId,
    filterText,
    statusFilter,
    selectedOrder,
    setSelectedOrder,
    setLoading,
    setMessage,
    setSummary,
    setOrders,
    setPendingAssignmentOrders,
    setPendingDispatchOrders,
    setPendingInvoicingOrders,
    setCloningLogs,
    createOrderForm,
    setShowCreateModal,
    confirmUserName,
    setShowConfirmModal,
    assignForm,
    setShowAssignModal,
    deliverForm,
    setShowDeliverModal,
    invoiceForm,
    setShowInvoiceModal,
    cloneForm,
    setShowCloneModal,
    productForm,
    setShowAddProductModal,
    chargeForm,
    setShowAddChargeModal,
    attachmentForm,
    setShowAddAttachmentModal,
  } = state;

  const loadData = useCallback(async () => {
    setLoading(true);
    try {
      const [sumRes, ordersRes, pendingAssignRes, pendingDispRes, pendingInvRes, cloneRes] = await Promise.all([
        api.getFreightOrderSummary(activeCompanyId),
        api.getFreightOrders({ companyId: activeCompanyId, filter: filterText, status: statusFilter }),
        api.getPendingAssignmentFreightOrders(activeCompanyId),
        api.getPendingDispatchFreightOrders(activeCompanyId),
        api.getPendingInvoicingFreightOrders(activeCompanyId),
        api.getFreightOrderCloningLogs(activeCompanyId),
      ]);

      setSummary(sumRes);
      setOrders(ordersRes);
      setPendingAssignmentOrders(pendingAssignRes);
      setPendingDispatchOrders(pendingDispRes);
      setPendingInvoicingOrders(pendingInvRes);
      setCloningLogs(cloneRes);

      if (selectedOrder) {
        const refreshed = ordersRes.find((o) => o.id === selectedOrder.id);
        if (refreshed) {
          setSelectedOrder(refreshed);
        }
      } else if (ordersRes.length > 0) {
        setSelectedOrder(ordersRes[0]);
      }
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al cargar datos de pedidos';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  }, [
    activeCompanyId,
    filterText,
    statusFilter,
    selectedOrder,
    setSelectedOrder,
    setLoading,
    setMessage,
    setSummary,
    setOrders,
    setPendingAssignmentOrders,
    setPendingDispatchOrders,
    setPendingInvoicingOrders,
    setCloningLogs,
  ]);

  const handleCreateOrder = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    setLoading(true);
    try {
      await api.createFreightOrder({ ...createOrderForm, companyId: activeCompanyId });
      setMessage({ text: 'Orden de pedido creada exitosamente en estatus Borrador.', type: 'success' });
      setShowCreateModal(false);
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al crear pedido';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleConfirmOrder = async () => {
    if (!selectedOrder) return;
    setLoading(true);
    try {
      const updated = await api.confirmFreightOrder(selectedOrder.id, confirmUserName);
      setMessage({
        text: `Pedido ${updated.folio} confirmado exitosamente con sello digital Control.`,
        type: 'success',
      });
      setShowConfirmModal(false);
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al confirmar pedido';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAssignDispatch = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    setLoading(true);
    try {
      const updated = await api.assignFreightOrderToDispatch(assignForm.id, assignForm);
      setMessage({
        text: `Pedido ${updated.folio} asignado a Orden de Asignación ${updated.assignmentOrderFolio} y unidad ${updated.assignedTractorCode}.`,
        type: 'success',
      });
      setShowAssignModal(false);
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al asignar a despacho';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleDeliver = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    setLoading(true);
    try {
      const updated = await api.markFreightOrderDelivered(deliverForm.id, deliverForm);
      setMessage({
        text: `Pedido ${updated.folio} marcado como Entregado. Listo para facturación.`,
        type: 'success',
      });
      setShowDeliverModal(false);
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al registrar entrega';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleInvoice = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    setLoading(true);
    try {
      const updated = await api.invoiceFreightOrder(invoiceForm.id, invoiceForm);
      setMessage({
        text: `Pedido ${updated.folio} facturado formalmente con UUID SAT ${updated.invoiceUuid}.`,
        type: 'success',
      });
      setShowInvoiceModal(false);
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al facturar pedido';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleCloneOrder = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    setLoading(true);
    try {
      const newOrder = await api.cloneFreightOrder(cloneForm);
      setMessage({
        text: `Pedido clonado exitosamente. Nuevo folio generado: ${newOrder.folio}.`,
        type: 'success',
      });
      setShowCloneModal(false);
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al clonar pedido';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAddProduct = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    if (!selectedOrder) return;
    setLoading(true);
    try {
      await api.addFreightOrderProduct(selectedOrder.id, { ...productForm, freightOrderId: selectedOrder.id });
      setMessage({ text: 'Mercancía agregada exitosamente al pedido.', type: 'success' });
      setShowAddProductModal(false);
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al agregar mercancía';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleDeleteProduct = async (productId: number) => {
    if (!selectedOrder) return;
    setLoading(true);
    try {
      await api.removeFreightOrderProduct(productId);
      setMessage({ text: 'Partida eliminada correctamente del pedido.', type: 'success' });
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al eliminar mercancía';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAddCharge = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    if (!selectedOrder) return;
    setLoading(true);
    try {
      await api.addFreightOrderCharge(selectedOrder.id, { ...chargeForm, freightOrderId: selectedOrder.id });
      setMessage({ text: 'Cargo comercial adicional registrado con desglose de impuestos LIVA.', type: 'success' });
      setShowAddChargeModal(false);
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al agregar cargo';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleAddAttachment = async (e?: React.SyntheticEvent) => {
    e?.preventDefault();
    if (!selectedOrder) return;
    setLoading(true);
    try {
      await api.addFreightOrderAttachment(selectedOrder.id, { ...attachmentForm, freightOrderId: selectedOrder.id });
      setMessage({ text: 'Documento adjunto almacenado en el repositorio digital del pedido.', type: 'success' });
      setShowAddAttachmentModal(false);
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al adjuntar archivo';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  const handleMarkInTransit = async (order: { id: number; folio: string }) => {
    setLoading(true);
    try {
      await api.updateFreightOrderStatus(order.id, {
        id: order.id,
        newStatus: 'EnTransito',
        notes: 'Salida de patio confirmada hacia carretera.',
      });
      setMessage({ text: `Pedido ${order.folio} pasó a En Tránsito.`, type: 'success' });
      await loadData();
    } catch (err: unknown) {
      const errMsg = err instanceof Error ? err.message : 'Error al actualizar estatus';
      setMessage({ text: errMsg, type: 'error' });
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    handleCreateOrder,
    handleConfirmOrder,
    handleAssignDispatch,
    handleDeliver,
    handleInvoice,
    handleCloneOrder,
    handleAddProduct,
    handleDeleteProduct,
    handleAddCharge,
    handleAddAttachment,
    handleMarkInTransit,
  };
}
