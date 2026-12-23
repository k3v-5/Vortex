import { useCallback } from 'react';
import { api } from '../../api/client';
import { FleetPreventiveState } from './useFleetPreventiveState';

export function useFleetPreventiveOperations(state: FleetPreventiveState) {
  const {
    selectedPlan,
    setSelectedPlan,
    selectedBillableOrder,
    setSelectedBillableOrder,
    selectedForecastForOdo,
    newOdometerKms,
    appointmentForm,
    planForm,
    taskForm,
    assignForm,
    systemForm,
    classificationForm,
    faultForm,
    billableOrderForm,
    partForm,
    satFiscalUuidInput,
    setKpis,
    setForecasts,
    setPlans,
    setAssignments,
    setSystems,
    setClassifications,
    setAppointments,
    setFaultNotices,
    setBillableOrders,
    setLoading,
    setActionLoading,
    setErrorMessage,
    setModalError,
    setSuccessMessage,
    setShowOdometerModal,
    setShowAppointmentModal,
    setShowPlanModal,
    setShowTaskModal,
    setShowAssignModal,
    setShowSystemModal,
    setShowClassificationModal,
    setShowFaultModal,
    setShowBillableOrderModal,
    setShowAddPartModal,
    setShowBillOrderModal,
  } = state;

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setErrorMessage(null);
      const [
        kpisRes,
        forecastsRes,
        plansRes,
        assignmentsRes,
        systemsRes,
        classificationsRes,
        appointmentsRes,
        faultsRes,
        billableRes,
      ] = await Promise.all([
        api.fleetMaintenance.getKpis(),
        api.fleetMaintenance.getForecasts(),
        api.fleetMaintenance.getPlans(),
        api.fleetMaintenance.getAssignments(),
        api.fleetMaintenance.getMechanicalSystems(),
        api.fleetMaintenance.getClassifications(),
        api.fleetMaintenance.getAppointments(),
        api.fleetMaintenance.getFaultNotices(),
        api.fleetMaintenance.getBillableOrders(),
      ]);

      setKpis(kpisRes);
      setForecasts(forecastsRes);
      setPlans(plansRes);
      if (plansRes.length > 0 && !selectedPlan) {
        setSelectedPlan(plansRes[0]);
      }
      setAssignments(assignmentsRes);
      setSystems(systemsRes);
      setClassifications(classificationsRes);
      setAppointments(appointmentsRes);
      setFaultNotices(faultsRes);
      setBillableOrders(billableRes);
      if (billableRes.length > 0 && !selectedBillableOrder) {
        setSelectedBillableOrder(billableRes[0]);
      }
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al sincronizar con el servidor.');
    } finally {
      setLoading(false);
    }
  }, [
    selectedPlan,
    selectedBillableOrder,
    setKpis,
    setForecasts,
    setPlans,
    setSelectedPlan,
    setAssignments,
    setSystems,
    setClassifications,
    setAppointments,
    setFaultNotices,
    setBillableOrders,
    setSelectedBillableOrder,
    setLoading,
    setErrorMessage,
  ]);

  const handleUpdateOdometer = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedForecastForOdo) return;
    try {
      setActionLoading(true);
      const val = parseInt(newOdometerKms, 10);
      if (isNaN(val) || val < 0) {
        throw new Error('Ingrese un kilometraje válido.');
      }
      await api.fleetMaintenance.updateOdometer(selectedForecastForOdo.vehicleId, val);
      setSuccessMessage(`Kilometraje actualizado exitosamente para la unidad ${selectedForecastForOdo.economicNumber}.`);
      setShowOdometerModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al actualizar odómetro.');
    } finally {
      setActionLoading(false);
    }
  };

  const handleScheduleAppointment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setModalError(null);
      await api.fleetMaintenance.scheduleAppointment(appointmentForm);
      setSuccessMessage('Cita de mantenimiento preventivo programada con éxito.');
      setShowAppointmentModal(false);
      loadData();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al agendar cita de taller.');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreatePlan = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.fleetMaintenance.createPlan(planForm);
      setSuccessMessage('Plan de mantenimiento preventivo registrado.');
      setShowPlanModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al crear plan preventivo.');
    } finally {
      setActionLoading(false);
    }
  };

  const handleAddTask = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.fleetMaintenance.addTaskToPlan(taskForm);
      setSuccessMessage('Tarea agregada exitosamente a la matriz del plan.');
      setShowTaskModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al agregar tarea.');
    } finally {
      setActionLoading(false);
    }
  };

  const handleAssignVehicle = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.fleetMaintenance.createAssignment(assignForm);
      setSuccessMessage(`Plan asignado a la unidad ${assignForm.economicNumber}.`);
      setShowAssignModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al asignar plan a unidad.');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateSystem = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.fleetMaintenance.createMechanicalSystem(systemForm);
      setSuccessMessage('Sistema mecánico registrado en el catálogo maestro.');
      setShowSystemModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al registrar sistema mecánico.');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateClassification = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.fleetMaintenance.createClassification(classificationForm);
      setSuccessMessage('Clasificación de servicio preventivo agregada.');
      setShowClassificationModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al registrar clasificación.');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateFaultNotice = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      setModalError(null);
      await api.fleetMaintenance.reportNoticeOfFault(faultForm);
      setSuccessMessage('Aviso previo de falla reportado y transmitido a jefatura de taller.');
      setShowFaultModal(false);
      loadData();
    } catch (err: unknown) {
      setModalError(err instanceof Error ? err.message : 'Error al reportar aviso de falla.');
    } finally {
      setActionLoading(false);
    }
  };

  const handleCreateBillableOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.fleetMaintenance.createBillableOrder(billableOrderForm);
      setSuccessMessage('Orden de mantenimiento a terceros registrada para facturación.');
      setShowBillableOrderModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al crear orden facturable.');
    } finally {
      setActionLoading(false);
    }
  };

  const handleAddPart = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      setActionLoading(true);
      await api.fleetMaintenance.addAssociatedPart(partForm);
      setSuccessMessage('Refacción asociada vinculada a la orden de mantenimiento.');
      setShowAddPartModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al agregar refacción.');
    } finally {
      setActionLoading(false);
    }
  };

  const handleAuthorizeAndBill = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedBillableOrder) return;
    try {
      setActionLoading(true);
      await api.fleetMaintenance.authorizeAndBillOrder(selectedBillableOrder.id, satFiscalUuidInput || undefined);
      setSuccessMessage(`Orden ${selectedBillableOrder.workOrderFolio} autorizada, sellada con token criptográfico y timbrada.`);
      setShowBillOrderModal(false);
      loadData();
    } catch (err: unknown) {
      setErrorMessage(err instanceof Error ? err.message : 'Error al autorizar y facturar orden.');
    } finally {
      setActionLoading(false);
    }
  };

  return {
    loadData,
    handleUpdateOdometer,
    handleScheduleAppointment,
    handleCreatePlan,
    handleAddTask,
    handleAssignVehicle,
    handleCreateSystem,
    handleCreateClassification,
    handleCreateFaultNotice,
    handleCreateBillableOrder,
    handleAddPart,
    handleAuthorizeAndBill,
  };
}
