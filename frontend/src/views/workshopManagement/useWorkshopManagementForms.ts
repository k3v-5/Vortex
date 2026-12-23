import { useState } from 'react';
import {
  MaintenanceType,
  WorkshopTaskStatus,
  ExternalWorkshopOrderDto,
  WorkshopMechanicTimeLogDto,
} from './workshopManagementTypes';

export function useWorkshopManagementForms() {
  // Modals & Selections
  const [showNewRoutineModal, setShowNewRoutineModal] = useState<boolean>(false);
  const [showNewTaskModal, setShowNewTaskModal] = useState<boolean>(false);
  const [showNewAppointmentModal, setShowNewAppointmentModal] = useState<boolean>(false);
  const [showNewExternalOrderModal, setShowNewExternalOrderModal] = useState<boolean>(false);
  const [showAuthorizeExternalModal, setShowAuthorizeExternalModal] = useState<boolean>(false);
  const [showReceiveExternalModal, setShowReceiveExternalModal] = useState<boolean>(false);
  const [showStartKioskModal, setShowStartKioskModal] = useState<boolean>(false);
  const [showFinishKioskModal, setShowFinishKioskModal] = useState<boolean>(false);

  const [selectedExternalOrder, setSelectedExternalOrder] = useState<ExternalWorkshopOrderDto | null>(null);
  const [selectedTimeLog, setSelectedTimeLog] = useState<WorkshopMechanicTimeLogDto | null>(null);

  // Routine form
  const [routineCode, setRoutineCode] = useState<string>('');
  const [routineName, setRoutineName] = useState<string>('');
  const [vehicleTargetType, setVehicleTargetType] = useState<string>('Tractocamion');
  const [everyKm, setEveryKm] = useState<number>(0);
  const [everyHours, setEveryHours] = useState<number>(0);
  const [everyDays, setEveryDays] = useState<number>(90);
  const [warningKm1, setWarningKm1] = useState<number>(0);
  const [warningKm2, setWarningKm2] = useState<number>(0);
  const [estimatedCost, setEstimatedCost] = useState<number>(0);
  const [estimatedDurationMin, setEstimatedDurationMin] = useState<number>(180);
  const [blocksOnOverdue, setBlocksOnOverdue] = useState<boolean>(true);
  const [routineNotes, setRoutineNotes] = useState<string>('');

  // Task form
  const [taskRoutineId, setTaskRoutineId] = useState<number | undefined>(undefined);
  const [taskCode, setTaskCode] = useState<string>('');
  const [taskName, setTaskName] = useState<string>('');
  const [specialtyCategory, setSpecialtyCategory] = useState<string>('SistemaFrenos');
  const [taskDesc, setTaskDesc] = useState<string>('');
  const [taskStandardMin, setTaskStandardMin] = useState<number>(60);
  const [taskLaborRate, setTaskLaborRate] = useState<number>(0);
  const [taskRequiresParts, setTaskRequiresParts] = useState<boolean>(false);
  const [taskIsMandatorySecurity, setTaskIsMandatorySecurity] = useState<boolean>(true);

  // Appointment form
  const [appUnitId, setAppUnitId] = useState<number>(1);
  const [appEconomicNumber, setAppEconomicNumber] = useState<string>('');
  const [appVehicleType, setAppVehicleType] = useState<string>('Tractocamion');
  const [appFacilityId, setAppFacilityId] = useState<number>(1);
  const [appFacilityName, setAppFacilityName] = useState<string>('');
  const [appScheduledDate, setAppScheduledDate] = useState<string>(new Date().toISOString().substring(0, 16));
  const [appServiceType, setAppServiceType] = useState<MaintenanceType>(MaintenanceType.Preventivo);
  const [appBay, setAppBay] = useState<string>('');
  const [appOperator, setAppOperator] = useState<string>('');
  const [appReason, setAppReason] = useState<string>('');
  const [appNotes, setAppNotes] = useState<string>('');

  // External order form
  const [extUnitId, setExtUnitId] = useState<number>(2);
  const [extEconomic, setExtEconomic] = useState<string>('');
  const [extOdometer, setExtOdometer] = useState<number>(0);
  const [extVendorId, setExtVendorId] = useState<number>(5);
  const [extVendorName, setExtVendorName] = useState<string>('');
  const [extVendorRfc, setExtVendorRfc] = useState<string>('');
  const [extVendorPhone, setExtVendorPhone] = useState<string>('');
  const [extBreakdownLoc, setExtBreakdownLoc] = useState<string>('');
  const [extFailureDesc, setExtFailureDesc] = useState<string>('');
  const [extQuotedAmount, setExtQuotedAmount] = useState<number>(0);
  const [extPromisedDate, setExtPromisedDate] = useState<string>(new Date(Date.now() + 86400000 * 2).toISOString().substring(0, 10));
  const [extNotes, setExtNotes] = useState<string>('');

  // Authorize & Receive external order forms
  const [authAmount, setAuthAmount] = useState<number>(0);
  const [authUser, setAuthUser] = useState<string>('');
  const [authSecondUser, setAuthSecondUser] = useState<string>('');
  const [recTechnician, setRecTechnician] = useState<string>('');
  const [recInvoicedAmount, setRecInvoicedAmount] = useState<number>(0);
  const [recInvoiceUuid, setRecInvoiceUuid] = useState<string>('');
  const [recChecklist, setRecChecklist] = useState<string>('');
  const [recNotes, setRecNotes] = useState<string>('');

  // Kiosk form
  const [kioskWorkOrderId, setKioskWorkOrderId] = useState<number>(101);
  const [kioskWorkOrderFolio, setKioskWorkOrderFolio] = useState<string>('');
  const [kioskTaskId, setKioskTaskId] = useState<number>(1);
  const [kioskMechanicId, setKioskMechanicId] = useState<number>(44);
  const [kioskMechanicNum, setKioskMechanicNum] = useState<string>('');
  const [kioskMechanicName, setKioskMechanicName] = useState<string>('');
  const [kioskAssistant, setKioskAssistant] = useState<string>('');
  const [kioskDiagNotes, setKioskDiagNotes] = useState<string>('');
  const [kioskFinishStatus, setKioskFinishStatus] = useState<WorkshopTaskStatus>(WorkshopTaskStatus.Terminado);
  const [kioskFinishNotes, setKioskFinishNotes] = useState<string>('');

  return {
    showNewRoutineModal, setShowNewRoutineModal,
    showNewTaskModal, setShowNewTaskModal,
    showNewAppointmentModal, setShowNewAppointmentModal,
    showNewExternalOrderModal, setShowNewExternalOrderModal,
    showAuthorizeExternalModal, setShowAuthorizeExternalModal,
    showReceiveExternalModal, setShowReceiveExternalModal,
    showStartKioskModal, setShowStartKioskModal,
    showFinishKioskModal, setShowFinishKioskModal,
    selectedExternalOrder, setSelectedExternalOrder,
    selectedTimeLog, setSelectedTimeLog,

    routineCode, setRoutineCode,
    routineName, setRoutineName,
    vehicleTargetType, setVehicleTargetType,
    everyKm, setEveryKm,
    everyHours, setEveryHours,
    everyDays, setEveryDays,
    warningKm1, setWarningKm1,
    warningKm2, setWarningKm2,
    estimatedCost, setEstimatedCost,
    estimatedDurationMin, setEstimatedDurationMin,
    blocksOnOverdue, setBlocksOnOverdue,
    routineNotes, setRoutineNotes,

    taskRoutineId, setTaskRoutineId,
    taskCode, setTaskCode,
    taskName, setTaskName,
    specialtyCategory, setSpecialtyCategory,
    taskDesc, setTaskDesc,
    taskStandardMin, setTaskStandardMin,
    taskLaborRate, setTaskLaborRate,
    taskRequiresParts, setTaskRequiresParts,
    taskIsMandatorySecurity, setTaskIsMandatorySecurity,

    appUnitId, setAppUnitId,
    appEconomicNumber, setAppEconomicNumber,
    appVehicleType, setAppVehicleType,
    appFacilityId, setAppFacilityId,
    appFacilityName, setAppFacilityName,
    appScheduledDate, setAppScheduledDate,
    appServiceType, setAppServiceType,
    appBay, setAppBay,
    appOperator, setAppOperator,
    appReason, setAppReason,
    appNotes, setAppNotes,

    extUnitId, setExtUnitId,
    extEconomic, setExtEconomic,
    extOdometer, setExtOdometer,
    extVendorId, setExtVendorId,
    extVendorName, setExtVendorName,
    extVendorRfc, setExtVendorRfc,
    extVendorPhone, setExtVendorPhone,
    extBreakdownLoc, setExtBreakdownLoc,
    extFailureDesc, setExtFailureDesc,
    extQuotedAmount, setExtQuotedAmount,
    extPromisedDate, setExtPromisedDate,
    extNotes, setExtNotes,

    authAmount, setAuthAmount,
    authUser, setAuthUser,
    authSecondUser, setAuthSecondUser,
    recTechnician, setRecTechnician,
    recInvoicedAmount, setRecInvoicedAmount,
    recInvoiceUuid, setRecInvoiceUuid,
    recChecklist, setRecChecklist,
    recNotes, setRecNotes,

    kioskWorkOrderId, setKioskWorkOrderId,
    kioskWorkOrderFolio, setKioskWorkOrderFolio,
    kioskTaskId, setKioskTaskId,
    kioskMechanicId, setKioskMechanicId,
    kioskMechanicNum, setKioskMechanicNum,
    kioskMechanicName, setKioskMechanicName,
    kioskAssistant, setKioskAssistant,
    kioskDiagNotes, setKioskDiagNotes,
    kioskFinishStatus, setKioskFinishStatus,
    kioskFinishNotes, setKioskFinishNotes,
  };
}
