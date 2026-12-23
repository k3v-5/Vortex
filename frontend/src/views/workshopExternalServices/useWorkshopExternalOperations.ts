import { useState, useCallback } from 'react';
import { api } from '../../api/client';
import {
  ExternalRepairWorkOrderDto,
  ShopBayAppointmentCalendarDto,
  PreventativeMaintenanceScheduleDto,
  CreateExternalRepairWorkOrderDto,
  AuthorizeExternalWorkOrderDto,
  CompleteExternalWorkOrderDto,
  CreateShopBayAppointmentDto,
  ConfirmShopBayAppointmentDto,
  ReceiveUnitAtShopBayDto,
  CreatePreventativeScheduleDto,
  UpdateOdometerPreventativeDto,
  CreateMaintenanceTaskStandardDto,
  CreateTaskRequiredSupplyDto,
} from '../../types/modular-engine';

interface UseWorkshopExternalOperationsProps {
  loadAllData: () => Promise<void>;
  showNotification: (type: 'success' | 'error', text: string) => void;
  handleSelectTaskForSupplies: (taskId: number) => Promise<void>;
  selectedTaskIdForSupplies: number;
}

export const useWorkshopExternalOperations = ({
  loadAllData,
  showNotification,
  handleSelectTaskForSupplies,
  selectedTaskIdForSupplies,
}: UseWorkshopExternalOperationsProps) => {
  const [showCreateOrderModal, setShowCreateOrderModal] = useState<boolean>(false);
  const [showAuthOrderModal, setShowAuthOrderModal] = useState<boolean>(false);
  const [showCompleteOrderModal, setShowCompleteOrderModal] = useState<boolean>(false);
  const [selectedOrderForAction, setSelectedOrderForAction] = useState<ExternalRepairWorkOrderDto | null>(null);

  const [showCreateApptModal, setShowCreateApptModal] = useState<boolean>(false);
  const [showConfirmApptModal, setShowConfirmApptModal] = useState<boolean>(false);
  const [showReceiveUnitModal, setShowReceiveUnitModal] = useState<boolean>(false);
  const [selectedApptForAction, setSelectedApptForAction] = useState<ShopBayAppointmentCalendarDto | null>(null);

  const [showCreateScheduleModal, setShowCreateScheduleModal] = useState<boolean>(false);
  const [showUpdateOdometerModal, setShowUpdateOdometerModal] = useState<boolean>(false);
  const [selectedScheduleForOdometer, setSelectedScheduleForOdometer] = useState<PreventativeMaintenanceScheduleDto | null>(null);

  const [showCreateTaskModal, setShowCreateTaskModal] = useState<boolean>(false);
  const [showCreateSupplyModal, setShowCreateSupplyModal] = useState<boolean>(false);

  const [createOrderForm, setCreateOrderForm] = useState<CreateExternalRepairWorkOrderDto>({
    unitTractorId: 0,
    tractorEconomicNumber: '',
    tractorPlate: '',
    currentOdometerKm: 0,
    vendorId: 0,
    vendorName: '',
    vendorRfc: '',
    vendorContactPhone: '',
    driverEmployeeId: 0,
    driverFullName: '',
    serviceCategory: 'SISTEMA_FRENOS',
    failureDescription: '',
    failureLocationHighway: '',
    authorizedBudgetMxn: 0,
    authorizedByUsername: '',
  });

  const [authOrderForm, setAuthOrderForm] = useState<AuthorizeExternalWorkOrderDto>({
    workOrderId: 0,
    approvedBudgetMxn: 0,
    authorizedByUsername: '',
    comments: '',
  });

  const [completeOrderForm, setCompleteOrderForm] = useState<CompleteExternalWorkOrderDto>({
    workOrderId: 0,
    actualCostMxn: 0,
    invoiceUuid: '',
    receivedByUsername: '',
    completionSummary: '',
  });

  const [createApptForm, setCreateApptForm] = useState<CreateShopBayAppointmentDto>({
    unitTractorId: 0,
    tractorEconomicNumber: '',
    tractorPlate: '',
    workshopId: 0,
    workshopName: '',
    scheduledDateUtc: new Date(Date.now() + 86400000).toISOString(),
    estimatedDurationHours: 4,
    reasonCategory: '',
    operationalComments: '',
  });

  const [confirmApptForm, setConfirmApptForm] = useState<ConfirmShopBayAppointmentDto>({
    appointmentId: 0,
    confirmedByUsername: '',
    confirmationNotes: '',
  });

  const [receiveUnitForm, setReceiveUnitForm] = useState<ReceiveUnitAtShopBayDto>({
    appointmentId: 0,
    receivedByMechanicUsername: '',
    associatedWorkOrderId: 0,
  });

  const [createScheduleForm, setCreateScheduleForm] = useState<CreatePreventativeScheduleDto>({
    unitTractorId: 0,
    tractorEconomicNumber: '',
    tractorPlate: '',
    maintenancePlanName: '',
    serviceIntervalKm: 0,
    serviceIntervalDays: 0,
    lastMaintenanceOdometerKm: 0,
    lastMaintenanceDateUtc: new Date(Date.now() - 30 * 86400000).toISOString(),
    currentOdometerKm: 0,
  });

  const [updateOdometerForm, setUpdateOdometerForm] = useState<UpdateOdometerPreventativeDto>({
    scheduleId: 0,
    currentOdometerKm: 0,
  });

  const [createTaskForm, setCreateTaskForm] = useState<CreateMaintenanceTaskStandardDto>({
    taskCode: '',
    taskName: '',
    description: '',
    vehicleSystemCode: '',
    standardHours: 0,
    standardMinutes: 15,
    isPreventative: true,
    triggerIntervalKm: 0,
    blocksUnitDispatch: true,
  });

  const [createSupplyForm, setCreateSupplyForm] = useState<CreateTaskRequiredSupplyDto>({
    taskId: 0,
    partItemCode: '',
    partDescription: '',
    warehouseId: 0,
    standardQuantity: 0,
    unitOfMeasure: 'PZA',
    estimatedUnitCostMxn: 0,
    isMandatoryReplacement: true,
  });

  const handleCreateOrder = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.workshopExternalServices.createExternalOrder(createOrderForm);
      showNotification('success', 'Orden de mantenimiento externo creada con éxito.');
      setShowCreateOrderModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification('error', `Fallo al registrar orden externa: ${err.message || err}`);
    }
  }, [createOrderForm, loadAllData, showNotification]);

  const handleAuthorizeOrder = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.workshopExternalServices.authorizeExternalOrder(authOrderForm);
      showNotification('success', 'Presupuesto autorizado y sello digital Control generado.');
      setShowAuthOrderModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification('error', `Fallo al autorizar orden externa: ${err.message || err}`);
    }
  }, [authOrderForm, loadAllData, showNotification]);

  const handleCompleteOrder = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.workshopExternalServices.completeExternalOrder(completeOrderForm);
      showNotification('success', 'Orden externa concluida y vinculada a factura CXP exitosamente.');
      setShowCompleteOrderModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al concluir orden: ${err.message || err}`);
    }
  }, [completeOrderForm, loadAllData, showNotification]);

  const handleCreateAppt = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.workshopExternalServices.createAppointment(createApptForm);
      showNotification('success', 'Cita de bahía programada correctamente.');
      setShowCreateApptModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification('error', `Fallo al programar cita: ${err.message || err}`);
    }
  }, [createApptForm, loadAllData, showNotification]);

  const handleConfirmAppt = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.workshopExternalServices.confirmAppointment(confirmApptForm);
      showNotification('success', 'Cita y bahía de taller confirmadas.');
      setShowConfirmApptModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al confirmar cita: ${err.message || err}`);
    }
  }, [confirmApptForm, loadAllData, showNotification]);

  const handleReceiveUnit = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.workshopExternalServices.receiveUnitAtShopBay(receiveUnitForm);
      showNotification('success', 'Unidad recibida en bahía. Mantenimiento en proceso.');
      setShowReceiveUnitModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al recibir unidad: ${err.message || err}`);
    }
  }, [receiveUnitForm, loadAllData, showNotification]);

  const handleCreateSchedule = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.workshopExternalServices.createPreventativeSchedule(createScheduleForm);
      showNotification('success', 'Programa preventivo registrado exitosamente.');
      setShowCreateScheduleModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al registrar programa: ${err.message || err}`);
    }
  }, [createScheduleForm, loadAllData, showNotification]);

  const handleUpdateOdometer = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.workshopExternalServices.updateOdometerPreventative(updateOdometerForm);
      showNotification('success', 'Odómetro sincronizado y estatus de preventivo recalculado.');
      setShowUpdateOdometerModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al sincronizar odómetro: ${err.message || err}`);
    }
  }, [updateOdometerForm, loadAllData, showNotification]);

  const handleCreateTask = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.workshopExternalServices.createMaintenanceTask(createTaskForm);
      showNotification('success', 'Tarea estándar agregada al catálogo maestro.');
      setShowCreateTaskModal(false);
      loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al registrar tarea: ${err.message || err}`);
    }
  }, [createTaskForm, loadAllData, showNotification]);

  const handleCreateSupply = useCallback(async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.workshopExternalServices.createTaskSupply({
        ...createSupplyForm,
        taskId: selectedTaskIdForSupplies,
      });
      showNotification('success', 'Insumo/refacción vinculada a la tarea estándar.');
      setShowCreateSupplyModal(false);
      handleSelectTaskForSupplies(selectedTaskIdForSupplies);
    } catch (err: any) {
      showNotification('error', `Error al asociar refacción: ${err.message || err}`);
    }
  }, [createSupplyForm, selectedTaskIdForSupplies, handleSelectTaskForSupplies, showNotification]);

  return {
    showCreateOrderModal,
    setShowCreateOrderModal,
    showAuthOrderModal,
    setShowAuthOrderModal,
    showCompleteOrderModal,
    setShowCompleteOrderModal,
    selectedOrderForAction,
    setSelectedOrderForAction,
    showCreateApptModal,
    setShowCreateApptModal,
    showConfirmApptModal,
    setShowConfirmApptModal,
    showReceiveUnitModal,
    setShowReceiveUnitModal,
    selectedApptForAction,
    setSelectedApptForAction,
    showCreateScheduleModal,
    setShowCreateScheduleModal,
    showUpdateOdometerModal,
    setShowUpdateOdometerModal,
    selectedScheduleForOdometer,
    setSelectedScheduleForOdometer,
    showCreateTaskModal,
    setShowCreateTaskModal,
    showCreateSupplyModal,
    setShowCreateSupplyModal,
    createOrderForm,
    setCreateOrderForm,
    authOrderForm,
    setAuthOrderForm,
    completeOrderForm,
    setCompleteOrderForm,
    createApptForm,
    setCreateApptForm,
    confirmApptForm,
    setConfirmApptForm,
    receiveUnitForm,
    setReceiveUnitForm,
    createScheduleForm,
    setCreateScheduleForm,
    updateOdometerForm,
    setUpdateOdometerForm,
    createTaskForm,
    setCreateTaskForm,
    createSupplyForm,
    setCreateSupplyForm,
    handleCreateOrder,
    handleAuthorizeOrder,
    handleCompleteOrder,
    handleCreateAppt,
    handleConfirmAppt,
    handleReceiveUnit,
    handleCreateSchedule,
    handleUpdateOdometer,
    handleCreateTask,
    handleCreateSupply,
  };
};
