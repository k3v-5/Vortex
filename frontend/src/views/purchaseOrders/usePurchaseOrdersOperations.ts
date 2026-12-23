import React, { useState, useEffect, useCallback } from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import {
  PurchaseOrderSummary,
  PurchaseOrderDetails,
  CreatePurchaseOrderPayload,
  AddPurchaseOrderItemPayload,
} from './types';

export const usePurchaseOrdersOperations = (companyId: number) => {
  const { user } = useAuth();

  const [orders, setOrders] = useState<PurchaseOrderSummary[]>([]);
  const [selectedStatus, setSelectedStatus] = useState<string>('ALL');
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [createForm, setCreateForm] = useState<CreatePurchaseOrderPayload>({
    companyId,
    folio: '',
    supplierId: 0,
    supplierName: '',
    requesterId: user?.id || 0,
    requesterName: user?.fullName || user?.username || '',
    warehouseId: 0,
    warehouseName: '',
    destination: '',
    currency: 'MXN',
    notes: '',
    promisedDeliveryDate: new Date(Date.now() + 259200000).toISOString().slice(0, 16),
  });

  useEffect(() => {
    setCreateForm((prev) => ({
      ...prev,
      companyId,
      requesterId: prev.requesterId || user?.id || 0,
      requesterName: prev.requesterName || user?.fullName || user?.username || '',
    }));
  }, [companyId, user]);

  const [selectedOrder, setSelectedOrder] = useState<PurchaseOrderDetails | null>(null);
  const [isActionLoading, setIsActionLoading] = useState(false);

  const [isAddItemOpen, setIsAddItemOpen] = useState(false);
  const [itemForm, setItemForm] = useState<AddPurchaseOrderItemPayload>({
    productId: 0,
    productCode: '',
    description: '',
    quantity: 1,
    unitPrice: 0,
    taxPercentage: 16,
  });

  const fetchOrders = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const statusParam = selectedStatus === 'ALL' ? undefined : selectedStatus;
      const data = await api.getPurchaseOrders(companyId, statusParam);
      setOrders(data);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cargar órdenes de compra';
      setError(msg);
    } finally {
      setIsLoading(false);
    }
  }, [companyId, selectedStatus]);

  useEffect(() => {
    fetchOrders();
  }, [fetchOrders]);

  const handleOpenDetail = async (id: number) => {
    setActionError(null);
    try {
      const details = await api.getPurchaseOrderById(id);
      setSelectedOrder(details);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al consultar detalle de orden de compra';
      setActionError(msg);
    }
  };

  const handleCreateSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    if (!createForm.supplierName) {
      setActionError('Por favor seleccione un proveedor.');
      return;
    }
    if (!createForm.warehouseName) {
      setActionError('Por favor seleccione un almacén.');
      return;
    }

    setIsSubmitting(true);
    setError(null);

    try {
      await api.createPurchaseOrder({
        ...createForm,
        companyId,
      });
      setIsCreateOpen(false);

      setCreateForm({
        companyId,
        folio: '',
        supplierId: 0,
        supplierName: '',
        requesterId: user?.id || 0,
        requesterName: user?.fullName || user?.username || '',
        warehouseId: 0,
        warehouseName: '',
        destination: '',
        currency: 'MXN',
        notes: '',
        promisedDeliveryDate: new Date(Date.now() + 259200000).toISOString().slice(0, 16),
      });
      setActionSuccess('Orden de compra creada exitosamente.');
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear la orden de compra';
      setActionError(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  const handleAuthorize = async (id: number) => {
    if (!(await vortexConfirm('¿Confirmar autorización presupuestal para esta orden de compra?'))) return;
    setIsActionLoading(true);
    setActionError(null);
    try {
      await api.authorizePurchaseOrder(id);
      if (selectedOrder && selectedOrder.id === id) {
        await handleOpenDetail(id);
      }
      setActionSuccess('Orden de compra autorizada correctamente.');
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al autorizar la orden de compra';
      setActionError(msg);
    } finally {
      setIsActionLoading(false);
    }
  };

  const handleReceive = async (id: number) => {
    if (!(await vortexConfirm('¿Confirmar recepción de mercancía en almacén?'))) return;
    setIsActionLoading(true);
    setActionError(null);
    try {
      await api.receivePurchaseOrder(id);
      if (selectedOrder && selectedOrder.id === id) {
        await handleOpenDetail(id);
      }
      setActionSuccess('Recepción de almacén registrada correctamente.');
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al registrar la recepción de almacén';
      setActionError(msg);
    } finally {
      setIsActionLoading(false);
    }
  };

  const handleCancel = async (id: number) => {
    const reason = prompt('Ingrese el motivo de cancelación:');
    if (!reason) return;
    setIsActionLoading(true);
    setActionError(null);
    try {
      await api.cancelPurchaseOrder(id, reason);
      if (selectedOrder && selectedOrder.id === id) {
        await handleOpenDetail(id);
      }
      setActionSuccess('Orden de compra cancelada correctamente.');
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al cancelar la orden de compra';
      setActionError(msg);
    } finally {
      setIsActionLoading(false);
    }
  };

  const handleAddItem = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedOrder) return;
    setActionError(null);
    if (!itemForm.description) {
      setActionError('Por favor especifique la descripción de la partida.');
      return;
    }

    try {
      await api.addPurchaseOrderItem(selectedOrder.id, itemForm);
      setIsAddItemOpen(false);
      setItemForm({
        productId: 0,
        productCode: '',
        description: '',
        quantity: 1,
        unitPrice: 1000,
        taxPercentage: 16,
      });
      setActionSuccess('Partida agregada a la orden de compra.');
      await handleOpenDetail(selectedOrder.id);
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al agregar partida a la orden';
      setActionError(msg);
    }
  };

  return {
    orders,
    selectedStatus,
    setSelectedStatus,
    isLoading,
    error,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    isCreateOpen,
    setIsCreateOpen,
    isSubmitting,
    createForm,
    setCreateForm,
    selectedOrder,
    setSelectedOrder,
    isActionLoading,
    isAddItemOpen,
    setIsAddItemOpen,
    itemForm,
    setItemForm,
    fetchOrders,
    handleOpenDetail,
    handleCreateSubmit,
    handleAuthorize,
    handleReceive,
    handleCancel,
    handleAddItem,
  };
};
