import { useState } from 'react';
import {
  PreventiveMaintenanceKpiDto,
  MechanicalSystemDto,
  CreateMechanicalSystemDto,
  PreventiveClassificationDto,
  CreatePreventiveClassificationDto,
  PreventivePlanDto,
  CreatePreventivePlanDto,
  CreatePlanTaskDto,
  VehiclePreventiveAssignmentDto,
  CreateVehicleAssignmentDto,
  PreventiveServiceForecastDto,
  WorkshopAppointmentDto,
  CreateWorkshopAppointmentDto,
  WorkshopNoticeOfFaultDto,
  CreateWorkshopNoticeOfFaultDto,
  MaintenanceBillableOrderDto,
  CreateMaintenanceBillableOrderDto,
  AddAssociatedPartDto,
} from '../../types/modular-engine';

export function useFleetPreventiveState() {
  const [activeTab, setActiveTab] = useState<string>('forecasts');

  const [kpis, setKpis] = useState<PreventiveMaintenanceKpiDto | null>(null);
  const [forecasts, setForecasts] = useState<PreventiveServiceForecastDto[]>([]);
  const [plans, setPlans] = useState<PreventivePlanDto[]>([]);
  const [selectedPlan, setSelectedPlan] = useState<PreventivePlanDto | null>(null);
  const [assignments, setAssignments] = useState<VehiclePreventiveAssignmentDto[]>([]);
  const [systems, setSystems] = useState<MechanicalSystemDto[]>([]);
  const [classifications, setClassifications] = useState<PreventiveClassificationDto[]>([]);
  const [appointments, setAppointments] = useState<WorkshopAppointmentDto[]>([]);
  const [faultNotices, setFaultNotices] = useState<WorkshopNoticeOfFaultDto[]>([]);
  const [billableOrders, setBillableOrders] = useState<MaintenanceBillableOrderDto[]>([]);
  const [selectedBillableOrder, setSelectedBillableOrder] = useState<MaintenanceBillableOrderDto | null>(null);

  const [loading, setLoading] = useState<boolean>(true);
  const [actionLoading, setActionLoading] = useState<boolean>(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);
  const [modalError, setModalError] = useState<string | null>(null);
  const [successMessage, setSuccessMessage] = useState<string | null>(null);
  const clearModalError = () => setModalError(null);

  // Odometer modal
  const [showOdometerModal, setShowOdometerModal] = useState<boolean>(false);
  const [selectedForecastForOdo, setSelectedForecastForOdo] = useState<PreventiveServiceForecastDto | null>(null);
  const [newOdometerKms, setNewOdometerKms] = useState<string>('');

  // Appointment modal
  const [showAppointmentModal, setShowAppointmentModalState] = useState<boolean>(false);
  const setShowAppointmentModal = (show: boolean) => {
    setModalError(null);
    setShowAppointmentModalState(show);
  };
  const [appointmentForm, setAppointmentForm] = useState<CreateWorkshopAppointmentDto>({
    vehicleId: 0,
    economicNumber: '',
    planId: 0,
    workshopFacilityName: '',
    assignedBaySlot: '',
    scheduledStartUtc: new Date().toISOString().substring(0, 16),
    scheduledEndUtc: new Date(Date.now() + 4 * 3600000).toISOString().substring(0, 16),
    assignedLeadMechanic: '',
    remarks: '',
  });

  // Plan modal
  const [showPlanModal, setShowPlanModal] = useState<boolean>(false);
  const [planForm, setPlanForm] = useState<CreatePreventivePlanDto>({
    classificationId: 0,
    planCode: '',
    planTitle: '',
    targetVehicleType: 'Tractocamión',
    intervalKilometers: 0,
    intervalDays: 0,
    toleranceKilometers: 0,
    toleranceDays: 0,
    estimatedTotalCost: 0,
  });

  // Task modal
  const [showTaskModal, setShowTaskModal] = useState<boolean>(false);
  const [taskForm, setTaskForm] = useState<CreatePlanTaskDto>({
    planId: 0,
    systemId: 0,
    taskCode: '',
    taskName: '',
    actionType: 'Inspección',
    standardHours: 0,
    isCriticalSafetyItem: false,
    displaySequence: 1,
  });

  // Assign modal
  const [showAssignModal, setShowAssignModal] = useState<boolean>(false);
  const [assignForm, setAssignForm] = useState<CreateVehicleAssignmentDto>({
    planId: 0,
    vehicleId: 0,
    economicNumber: '',
    vehicleModel: '',
    startingOdometerKms: 0,
  });

  // System modal
  const [showSystemModal, setShowSystemModal] = useState<boolean>(false);
  const [systemForm, setSystemForm] = useState<CreateMechanicalSystemDto>({
    systemCode: '',
    name: '',
    description: '',
    subsystemCategory: 'Motor',
    displayOrder: 1,
  });

  // Classification modal
  const [showClassificationModal, setShowClassificationModal] = useState<boolean>(false);
  const [classificationForm, setClassificationForm] = useState<CreatePreventiveClassificationDto>({
    classificationCode: '',
    name: '',
    description: '',
    estimatedDurationHours: 4,
    standardLaborCost: 0,
    requiresDockPit: true,
  });

  // Fault Notice modal
  const [showFaultModal, setShowFaultModalState] = useState<boolean>(false);
  const setShowFaultModal = (show: boolean) => {
    setModalError(null);
    setShowFaultModalState(show);
  };
  const [faultForm, setFaultForm] = useState<CreateWorkshopNoticeOfFaultDto>({
    vehicleId: 0,
    economicNumber: '',
    operatorWorkerId: null,
    operatorName: '',
    systemId: 0,
    severity: 'Media',
    reportedLocationDesc: '',
    latitude: 19.4326,
    longitude: -99.1332,
    diagnosticTroubleCodes: '',
    operatorComments: '',
    requiresRoadRescue: false,
  });

  // Billable Order modal
  const [showBillableOrderModal, setShowBillableOrderModal] = useState<boolean>(false);
  const [billableOrderForm, setBillableOrderForm] = useState<CreateMaintenanceBillableOrderDto>({
    workOrderFolio: '',
    vehicleId: 0,
    economicNumber: '',
    isExternalClientVehicle: true,
    clientBeneficiaryId: null,
    clientName: '',
    clientTaxId: '',
    quotedLaborHours: 0,
    laborHourlyRate: 0,
    partsSubtotal: 0,
  });

  // Add Part modal
  const [showAddPartModal, setShowAddPartModal] = useState<boolean>(false);
  const [partForm, setPartForm] = useState<AddAssociatedPartDto>({
    billableOrderId: 0,
    partNumber: '',
    partDescription: '',
    brand: '',
    quantity: 0,
    unitOfMeasure: 'PZA',
    unitCost: 0,
    unitPriceCharged: 0,
    warehouseLocationCode: '',
    isOemCertified: true,
  });

  // Bill Order modal
  const [showBillOrderModal, setShowBillOrderModal] = useState<boolean>(false);
  const [satFiscalUuidInput, setSatFiscalUuidInput] = useState<string>('');

  const [selectedBrowserClave, setSelectedBrowserClave] = useState<string>('brw-pronostico-preventivo-calendario');

  return {
    activeTab,
    setActiveTab,
    kpis,
    setKpis,
    forecasts,
    setForecasts,
    plans,
    setPlans,
    selectedPlan,
    setSelectedPlan,
    assignments,
    setAssignments,
    systems,
    setSystems,
    classifications,
    setClassifications,
    appointments,
    setAppointments,
    faultNotices,
    setFaultNotices,
    billableOrders,
    setBillableOrders,
    selectedBillableOrder,
    setSelectedBillableOrder,
    loading,
    setLoading,
    actionLoading,
    setActionLoading,
    errorMessage,
    setErrorMessage,
    modalError,
    setModalError,
    clearModalError,
    successMessage,
    setSuccessMessage,
    showOdometerModal,
    setShowOdometerModal,
    selectedForecastForOdo,
    setSelectedForecastForOdo,
    newOdometerKms,
    setNewOdometerKms,
    showAppointmentModal,
    setShowAppointmentModal,
    appointmentForm,
    setAppointmentForm,
    showPlanModal,
    setShowPlanModal,
    planForm,
    setPlanForm,
    showTaskModal,
    setShowTaskModal,
    taskForm,
    setTaskForm,
    showAssignModal,
    setShowAssignModal,
    assignForm,
    setAssignForm,
    showSystemModal,
    setShowSystemModal,
    systemForm,
    setSystemForm,
    showClassificationModal,
    setShowClassificationModal,
    classificationForm,
    setClassificationForm,
    showFaultModal,
    setShowFaultModal,
    faultForm,
    setFaultForm,
    showBillableOrderModal,
    setShowBillableOrderModal,
    billableOrderForm,
    setBillableOrderForm,
    showAddPartModal,
    setShowAddPartModal,
    partForm,
    setPartForm,
    showBillOrderModal,
    setShowBillOrderModal,
    satFiscalUuidInput,
    setSatFiscalUuidInput,
    selectedBrowserClave,
    setSelectedBrowserClave,
  };
}

export type FleetPreventiveState = ReturnType<typeof useFleetPreventiveState>;
