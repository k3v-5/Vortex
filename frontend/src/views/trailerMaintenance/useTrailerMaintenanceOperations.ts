import React from 'react';
import { api } from '../../api/client';
import { vortexConfirm } from '../../components/vortex';
import {
  TowingEquipmentDto,
  EquipmentMaintenanceOrderDto,
  TowingEquipmentType,
  TowingEquipmentStatus,
} from '../../types/modular-engine';
import { useTrailerMaintenanceState } from './useTrailerMaintenanceState';

type TrailerMaintenanceState = ReturnType<typeof useTrailerMaintenanceState>;

export const useTrailerMaintenanceOperations = (state: TrailerMaintenanceState) => {
  const {
    setLoading,
    setError,
    setSuccessMsg,
    setKpis,
    setEquipments,
    setCouplings,
    setOrders,
    selectedEquipment,
    setSelectedEquipment,
    selectedOrder,
    setSelectedOrder,
    setOrderTasks,
    setTelemetryLogs,
    setInspections,
    searchTerm,
    filterType,
    filterStatus,
    setShowCreateEquipmentModal,
    setShowCouplingModal,
    setShowCreateOrderModal,
    setShowAddTaskModal,
    setShowTelemetryModal,
    setShowInspectionModal,
    newEquipmentForm,
    newCouplingForm,
    newOrderForm,
    setNewOrderForm,
    newTaskForm,
    setNewTaskForm,
    newTelemetryForm,
    setNewTelemetryForm,
    newInspectionForm,
    setNewInspectionForm,
  } = state;

  const loadData = async () => {
    setLoading(true);
    setError(null);
    try {
      const [kpiRes, pagedRes, couplingsRes, ordersRes] = await Promise.all([
        api.trailerMaintenance.getKpis(),
        api.trailerMaintenance.getEquipments({
          page: 1,
          pageSize: 50,
          searchTerm: searchTerm || undefined,
          equipmentType: filterType === 'all' ? undefined : (filterType as TowingEquipmentType),
          status: filterStatus === 'all' ? undefined : (filterStatus as TowingEquipmentStatus),
        }),
        api.trailerMaintenance.getCouplings(),
        api.trailerMaintenance.getOrders(),
      ]);

      setKpis(kpiRes);
      setEquipments(pagedRes.items);
      setCouplings(couplingsRes);
      setOrders(ordersRes);

      if (pagedRes.items.length > 0 && !selectedEquipment) {
        await selectEquipment(pagedRes.items[0]);
      }
    } catch (err: any) {
      setError(err?.message || 'Error al cargar datos de mantenimiento de remolques.');
    } finally {
      setLoading(false);
    }
  };

  const selectEquipment = async (eq: TowingEquipmentDto) => {
    setSelectedEquipment(eq);
    setNewOrderForm((prev) => ({
      ...prev,
      equipmentId: eq.id,
      odometerKmAtService: eq.currentKilometers,
      reeferEngineHoursAtService: eq.reeferEngineHours,
    }));
    setNewTelemetryForm((prev) => ({
      ...prev,
      equipmentId: eq.id,
      setPointTemperatureCelsius: eq.targetSetPointTemperatureCelsius,
      engineHoursTotal: eq.reeferEngineHours,
    }));
    setNewInspectionForm((prev) => ({ ...prev, equipmentId: eq.id }));

    try {
      const [telem, insp] = await Promise.all([
        eq.hasReeferUnit ? api.trailerMaintenance.getTelemetry(eq.id, 20) : Promise.resolve([]),
        api.trailerMaintenance.getInspections(eq.id),
      ]);
      setTelemetryLogs(telem);
      setInspections(insp);
    } catch (err: any) {
      setError(err?.message || 'Error al cargar datos satélites del equipo.');
    }
  };

  const selectOrder = async (order: EquipmentMaintenanceOrderDto) => {
    setSelectedOrder(order);
    setNewTaskForm((prev) => ({ ...prev, maintenanceOrderId: order.id }));
    try {
      const tasks = await api.trailerMaintenance.getTasks(order.id);
      setOrderTasks(tasks);
    } catch (err: any) {
      setError(err?.message || 'Error al cargar tareas de la orden.');
    }
  };

  const handleCreateEquipment = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const created = await api.trailerMaintenance.createEquipment(newEquipmentForm);
      setSuccessMsg(`Equipo ${created.equipmentCode} registrado exitosamente con sello de seguridad.`);
      setShowCreateEquipmentModal(false);
      await loadData();
      await selectEquipment(created);
    } catch (err: any) {
      setError(err?.message || 'Error al registrar equipo.');
    } finally {
      setLoading(false);
    }
  };

  const handleCoupleDolly = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const coupled = await api.trailerMaintenance.coupleDolly(newCouplingForm);
      setSuccessMsg(`Configuración Full acoplada: Dolly ${coupled.dollyCode} con ${coupled.leadTrailerCode} y ${coupled.trailingTrailerCode}.`);
      setShowCouplingModal(false);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al acoplar dolly.');
    } finally {
      setLoading(false);
    }
  };

  const handleDecouple = async (couplingId: number) => {
    if (!(await vortexConfirm('¿Confirma desacoplar la configuración Full y liberar los equipos en patio?'))) return;
    setLoading(true);
    setError(null);
    try {
      await api.trailerMaintenance.decoupleDolly({
        couplingId,
        yardLocation: 'Patio Maniobras',
        notes: 'Desacoplamiento regular por fin de viaje / mantenimiento',
      });
      setSuccessMsg('Configuración Full desacoplada exitosamente.');
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al desacoplar.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);
    try {
      const created = await api.trailerMaintenance.createOrder(newOrderForm);
      setSuccessMsg(`Orden ${created.folio} creada para equipo ${created.equipmentCode}.`);
      setShowCreateOrderModal(false);
      await loadData();
      await selectOrder(created);
    } catch (err: any) {
      setError(err?.message || 'Error al crear orden de taller.');
    } finally {
      setLoading(false);
    }
  };

  const handleCertifyOrder = async (orderId: number) => {
    setLoading(true);
    setError(null);
    try {
      const certified = await api.trailerMaintenance.certifyOrder(orderId);
      setSuccessMsg(`Orden ${certified.folio} certificada y cerrada con sello criptográfico.`);
      await loadData();
      if (selectedOrder && selectedOrder.id === orderId) {
        await selectOrder(certified);
      }
    } catch (err: any) {
      setError(err?.message || 'Error al certificar orden.');
    } finally {
      setLoading(false);
    }
  };

  const handleAddTask = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedOrder) return;
    setLoading(true);
    setError(null);
    try {
      await api.trailerMaintenance.addTask(selectedOrder.id, newTaskForm);
      setSuccessMsg('Partida de tarea agregada a la orden de mantenimiento.');
      setShowAddTaskModal(false);
      await selectOrder(selectedOrder);
    } catch (err: any) {
      setError(err?.message || 'Error al agregar tarea.');
    } finally {
      setLoading(false);
    }
  };

  const handleCompleteTask = async (taskId: number) => {
    setLoading(true);
    setError(null);
    try {
      await api.trailerMaintenance.completeTask(taskId, 'Verificación de calidad concluida');
      setSuccessMsg('Tarea marcada como completada.');
      if (selectedOrder) {
        await selectOrder(selectedOrder);
      }
    } catch (err: any) {
      setError(err?.message || 'Error al completar tarea.');
    } finally {
      setLoading(false);
    }
  };

  const handleRecordTelemetry = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedEquipment) return;
    setLoading(true);
    setError(null);
    try {
      const log = await api.trailerMaintenance.recordTelemetry(newTelemetryForm);
      if (log.isTemperatureDeviationExceeded) {
        setError(`Alerta de desviación: Temp ${log.currentTemperatureCelsius}°C excede tolerancia.`);
      } else {
        setSuccessMsg(`Telemetría registrada: Temp ${log.currentTemperatureCelsius}°C dentro de tolerancia.`);
      }
      setShowTelemetryModal(false);
      await selectEquipment(selectedEquipment);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar telemetría.');
    } finally {
      setLoading(false);
    }
  };

  const handleCreateInspection = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedEquipment) return;
    setLoading(true);
    setError(null);
    try {
      const insp = await api.trailerMaintenance.createInspection(newInspectionForm);
      setSuccessMsg(`Inspección ${insp.inspectionFolio} registrada con dictamen: ${insp.canDispatch ? 'APROBADA' : 'RECHAZADA'}.`);
      setShowInspectionModal(false);
      await selectEquipment(selectedEquipment);
      await loadData();
    } catch (err: any) {
      setError(err?.message || 'Error al registrar inspección.');
    } finally {
      setLoading(false);
    }
  };

  return {
    loadData,
    selectEquipment,
    selectOrder,
    handleCreateEquipment,
    handleCoupleDolly,
    handleDecouple,
    handleCreateOrder,
    handleCertifyOrder,
    handleAddTask,
    handleCompleteTask,
    handleRecordTelemetry,
    handleCreateInspection,
  };
};
