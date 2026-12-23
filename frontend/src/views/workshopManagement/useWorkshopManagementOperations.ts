import React from 'react';
import { api } from '../../api/client';
import {
  CreateMaintenanceRoutinePlanRequest,
  CreateWorkshopStandardTaskRequest,
  CreateWorkshopAppointmentRequest,
  CreateExternalWorkshopOrderRequest,
  AuthorizeExternalWorkshopOrderRequest,
  ReceiveExternalWorkshopOrderRequest,
  StartWorkshopTaskTimeLogRequest,
  FinishWorkshopTaskTimeLogRequest,
} from './workshopManagementTypes';
import { useWorkshopManagementForms } from './useWorkshopManagementForms';

export function useWorkshopManagementOperations(
  companyId: number,
  forms: ReturnType<typeof useWorkshopManagementForms>,
  loadAllData: () => Promise<void>,
  showNotification: (type: 'success' | 'error', text: string) => void
) {
  const handleCreateRoutine = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateMaintenanceRoutinePlanRequest = {
        routineCode: forms.routineCode,
        routineName: forms.routineName,
        vehicleTargetType: forms.vehicleTargetType,
        everyKilometers: Number(forms.everyKm),
        everyEngineHours: Number(forms.everyHours),
        everyDays: Number(forms.everyDays),
        warningNoticeKm1: Number(forms.warningKm1),
        warningNoticeKm2: Number(forms.warningKm2),
        estimatedStandardCost: Number(forms.estimatedCost),
        estimatedDurationMinutes: Number(forms.estimatedDurationMin),
        blocksVehicleOnOverdue: forms.blocksOnOverdue,
        notes: forms.routineNotes
      };
      await api.createWorkshopRoutine(payload, companyId);
      showNotification('success', `Rutina preventiva "${forms.routineName}" creada exitosamente.`);
      forms.setShowNewRoutineModal(false);
      await loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al crear rutina: ${err.message}`);
    }
  };

  const handleCreateTask = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateWorkshopStandardTaskRequest = {
        maintenanceRoutinePlanId: forms.taskRoutineId || undefined,
        taskCode: forms.taskCode,
        taskName: forms.taskName,
        specialtyCategory: forms.specialtyCategory,
        description: forms.taskDesc,
        standardMinutes: Number(forms.taskStandardMin),
        standardLaborRatePerHour: Number(forms.taskLaborRate),
        requiresSpareParts: forms.taskRequiresParts,
        isMandatorySecurityPoint: forms.taskIsMandatorySecurity,
        requiredParts: []
      };
      await api.createWorkshopTask(payload, companyId);
      showNotification('success', `Tarea estándar "${forms.taskName}" registrada exitosamente.`);
      forms.setShowNewTaskModal(false);
      await loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al registrar tarea: ${err.message}`);
    }
  };

  const handleCreateAppointment = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateWorkshopAppointmentRequest = {
        unitId: Number(forms.appUnitId),
        economicNumber: forms.appEconomicNumber,
        vehicleType: forms.appVehicleType,
        workshopFacilityId: Number(forms.appFacilityId),
        workshopName: forms.appFacilityName,
        scheduledDateTimeUtc: new Date(forms.appScheduledDate).toISOString(),
        serviceType: forms.appServiceType,
        bayAssigned: forms.appBay,
        operatorName: forms.appOperator,
        reasonForVisit: forms.appReason,
        notes: forms.appNotes
      };
      const res = await api.createWorkshopAppointment(payload, companyId);
      showNotification('success', `Cita programada con folio ${res.appointmentFolio} para la unidad ${forms.appEconomicNumber}.`);
      forms.setShowNewAppointmentModal(false);
      await loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al programar cita: ${err.message}`);
    }
  };

  const handleCreateExternalOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: CreateExternalWorkshopOrderRequest = {
        unitId: Number(forms.extUnitId),
        economicNumber: forms.extEconomic,
        currentOdometerKm: Number(forms.extOdometer),
        vendorSupplierId: Number(forms.extVendorId),
        vendorSupplierName: forms.extVendorName,
        vendorRfc: forms.extVendorRfc,
        vendorContactPhone: forms.extVendorPhone,
        breakdownLocation: forms.extBreakdownLoc,
        failureDescription: forms.extFailureDesc,
        quotedAmount: Number(forms.extQuotedAmount),
        serviceDateUtc: new Date().toISOString(),
        promisedDeliveryDateUtc: forms.extPromisedDate ? new Date(forms.extPromisedDate).toISOString() : undefined,
        notes: forms.extNotes
      };
      const res = await api.createWorkshopExternalOrder(payload, companyId);
      showNotification('success', `Orden externa creada con folio ${res.externalOrderFolio}.`);
      forms.setShowNewExternalOrderModal(false);
      await loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al crear orden externa: ${err.message}`);
    }
  };

  const handleAuthorizeExternalOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedExternalOrder) return;
    try {
      const payload: AuthorizeExternalWorkshopOrderRequest = {
        authorizedAmount: Number(forms.authAmount),
        authorizedByUser: forms.authUser,
        secondAuthorizedByUser: forms.authSecondUser ? forms.authSecondUser : undefined
      };
      const res = await api.authorizeWorkshopExternalOrder(forms.selectedExternalOrder.id, payload, companyId);
      showNotification('success', `Orden ${res.externalOrderFolio} autorizada con sello Control: ${res.authorizationDigitalSealSha256.substring(0, 16)}...`);
      forms.setShowAuthorizeExternalModal(false);
      forms.setSelectedExternalOrder(null);
      await loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al autorizar orden externa: ${err.message}`);
    }
  };

  const handleReceiveExternalOrder = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedExternalOrder) return;
    try {
      const payload: ReceiveExternalWorkshopOrderRequest = {
        actualReceivedDateUtc: new Date().toISOString(),
        receivingTechnician: forms.recTechnician,
        invoicedAmountFinal: Number(forms.recInvoicedAmount),
        associatedCxPInvoiceUuid: forms.recInvoiceUuid,
        inspectionChecklistResult: forms.recChecklist,
        notes: forms.recNotes
      };
      const res = await api.receiveWorkshopExternalOrder(forms.selectedExternalOrder.id, payload, companyId);
      showNotification('success', `Unidad recibida conforme. Orden ${res.externalOrderFolio} cerrada.`);
      forms.setShowReceiveExternalModal(false);
      forms.setSelectedExternalOrder(null);
      await loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al recibir orden externa: ${err.message}`);
    }
  };

  const handleStartKioskTimeLog = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const payload: StartWorkshopTaskTimeLogRequest = {
        workOrderId: Number(forms.kioskWorkOrderId),
        workOrderFolio: forms.kioskWorkOrderFolio,
        workshopStandardTaskId: Number(forms.kioskTaskId),
        mechanicEmployeeId: Number(forms.kioskMechanicId),
        mechanicEmployeeNumber: forms.kioskMechanicNum,
        mechanicName: forms.kioskMechanicName,
        assistantMechanicName: forms.kioskAssistant,
        diagnosticNotes: forms.kioskDiagNotes
      };
      await api.startWorkshopTimeLog(payload, companyId);
      showNotification('success', `Turno de trabajo iniciado en kiosco para ${forms.kioskMechanicName}.`);
      forms.setShowStartKioskModal(false);
      await loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al iniciar turno en kiosco: ${err.message}`);
    }
  };

  const handleFinishKioskTimeLog = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!forms.selectedTimeLog) return;
    try {
      const payload: FinishWorkshopTaskTimeLogRequest = {
        taskStatus: forms.kioskFinishStatus,
        diagnosticNotes: forms.kioskFinishNotes
      };
      const res = await api.finishWorkshopTimeLog(forms.selectedTimeLog.id, payload, companyId);
      showNotification('success', `Tarea finalizada con eficiencia de ${res.efficiencyPercentage}%. Duración real: ${res.actualMinutesElapsed} min.`);
      forms.setShowFinishKioskModal(false);
      forms.setSelectedTimeLog(null);
      await loadAllData();
    } catch (err: any) {
      showNotification('error', `Error al finalizar tarea: ${err.message}`);
    }
  };

  return {
    handleCreateRoutine,
    handleCreateTask,
    handleCreateAppointment,
    handleCreateExternalOrder,
    handleAuthorizeExternalOrder,
    handleReceiveExternalOrder,
    handleStartKioskTimeLog,
    handleFinishKioskTimeLog,
  };
}
