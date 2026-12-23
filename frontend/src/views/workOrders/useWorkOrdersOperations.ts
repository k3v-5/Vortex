import { useState, useCallback, useEffect } from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import type { WorkOrderSummary } from './types';
import type { WorkOrdersFormsReturn } from './useWorkOrdersForms';

interface UseWorkOrdersOperationsProps {
  companyId: number;
  forms: WorkOrdersFormsReturn;
}

export const useWorkOrdersOperations = ({
  companyId,
  forms,
}: UseWorkOrdersOperationsProps) => {
  const [orders, setOrders] = useState<WorkOrderSummary[]>([]);
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionSuccess, setActionSuccess] = useState<string | null>(null);

  const fetchOrders = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const statusParam = forms.selectedStatus === 'ALL' ? undefined : forms.selectedStatus;
      const data = await api.getWorkOrders(companyId, statusParam);
      setOrders(data);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Failed to load work orders';
      setError(msg);
    } finally {
      setIsLoading(false);
    }
  }, [companyId, forms.selectedStatus]);

  useEffect(() => {
    fetchOrders();
  }, [fetchOrders]);

  const handleOpenDetail = async (id: number) => {
    setActionError(null);
    try {
      const details = await api.getWorkOrderById(id);
      forms.setSelectedOrder(details);
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al consultar detalle de orden';
      setActionError(msg);
    }
  };

  const handleCreateSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    if (!forms.createForm.unitEconomicNumber) {
      setActionError('Por favor seleccione una unidad de flota.');
      return;
    }
    if (!forms.createForm.workshopName) {
      setActionError('Por favor seleccione un taller.');
      return;
    }

    forms.setIsSubmitting(true);
    setError(null);

    try {
      await api.createWorkOrder({
        ...forms.createForm,
        companyId,
      });
      forms.setIsCreateOpen(false);
      forms.resetCreateForm();
      setActionSuccess('Orden de trabajo creada exitosamente.');
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al crear la orden de trabajo';
      setActionError(msg);
    } finally {
      forms.setIsSubmitting(false);
    }
  };

  const handleAuthorize = async (id: number) => {
    if (!(await vortexConfirm('¿Confirmar autorización presupuestal para esta orden de trabajo de mantenimiento?'))) return;
    forms.setIsActionLoading(true);
    setActionError(null);
    try {
      await api.authorizeWorkOrder(id);
      if (forms.selectedOrder && forms.selectedOrder.id === id) {
        await handleOpenDetail(id);
      }
      setActionSuccess('Orden de trabajo autorizada exitosamente.');
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al autorizar la orden de trabajo';
      setActionError(msg);
    } finally {
      forms.setIsActionLoading(false);
    }
  };

  const handleStartExecution = async (id: number) => {
    forms.setIsActionLoading(true);
    setActionError(null);
    try {
      await api.startWorkOrderExecution(id);
      if (forms.selectedOrder && forms.selectedOrder.id === id) {
        await handleOpenDetail(id);
      }
      setActionSuccess('Ejecución de orden iniciada correctamente.');
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al iniciar ejecución de orden';
      setActionError(msg);
    } finally {
      forms.setIsActionLoading(false);
    }
  };

  const handleUpdateStatus = async (id: number, newStatus: string) => {
    forms.setIsActionLoading(true);
    setActionError(null);
    try {
      await api.updateWorkOrderStatus(id, newStatus);
      if (forms.selectedOrder && forms.selectedOrder.id === id) {
        await handleOpenDetail(id);
      }
      setActionSuccess('Estado de la orden actualizado correctamente.');
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al actualizar estado de la orden';
      setActionError(msg);
    } finally {
      forms.setIsActionLoading(false);
    }
  };

  const handleAddTask = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedOrder) return;
    setActionError(null);
    if (!forms.taskForm.taskName) {
      setActionError('Por favor ingrese la descripción de la tarea.');
      return;
    }

    try {
      await api.addWorkOrderTask(forms.selectedOrder.id, forms.taskForm);
      forms.setIsAddTaskOpen(false);
      forms.resetTaskForm();
      setActionSuccess('Tarea agregada exitosamente.');
      await handleOpenDetail(forms.selectedOrder.id);
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al agregar tarea';
      setActionError(msg);
    }
  };

  const handleAddPart = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedOrder) return;
    setActionError(null);
    if (!forms.partForm.partCode || !forms.partForm.description) {
      setActionError('Por favor especifique código y descripción de la refacción.');
      return;
    }

    try {
      await api.addWorkOrderPart(forms.selectedOrder.id, forms.partForm);
      forms.setIsAddPartOpen(false);
      forms.resetPartForm();
      setActionSuccess('Refacción agregada exitosamente.');
      await handleOpenDetail(forms.selectedOrder.id);
      await fetchOrders();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : 'Error al agregar refacción';
      setActionError(msg);
    }
  };

  return {
    orders,
    isLoading,
    error,
    actionError,
    setActionError,
    actionSuccess,
    setActionSuccess,
    fetchOrders,
    handleOpenDetail,
    handleCreateSubmit,
    handleAuthorize,
    handleStartExecution,
    handleUpdateStatus,
    handleAddTask,
    handleAddPart,
  };
};

export type WorkOrdersOperationsReturn = ReturnType<typeof useWorkOrdersOperations>;
