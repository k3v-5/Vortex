import { useState } from 'react';
import {
  TowingEquipmentDto,
  CreateTowingEquipmentRequest,
  DollyCouplingAssignmentDto,
  CreateDollyCouplingRequest,
  EquipmentMaintenanceOrderDto,
  CreateEquipmentMaintenanceOrderRequest,
  MaintenanceTaskItemDto,
  CreateMaintenanceTaskItemRequest,
  ReeferTelemetryLogDto,
  RecordReeferTelemetryRequest,
  EquipmentInspectionRecordDto,
  CreateEquipmentInspectionRequest,
  TrailerMaintenanceKpisDto,
} from '../../types/modular-engine';

export type TrailerMaintenanceTabType = 'catalogo' | 'couplings' | 'orders' | 'telemetry' | 'inspections';

export const useTrailerMaintenanceState = () => {
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [activeTab, setActiveTab] = useState<TrailerMaintenanceTabType>('catalogo');

  const [kpis, setKpis] = useState<TrailerMaintenanceKpisDto>({
    totalTrailersAndDollys: 0,
    availableForDispatchCount: 0,
    inWorkshopCount: 0,
    scheduledPreventiveCount: 0,
    activeFullCouplingsCount: 0,
    reeferUnitsCount: 0,
    activeTemperatureAlarmsCount: 0,
    maintenanceCompliancePercentage: 0,
  });

  const [equipments, setEquipments] = useState<TowingEquipmentDto[]>([]);
  const [selectedEquipment, setSelectedEquipment] = useState<TowingEquipmentDto | null>(null);
  const [couplings, setCouplings] = useState<DollyCouplingAssignmentDto[]>([]);
  const [orders, setOrders] = useState<EquipmentMaintenanceOrderDto[]>([]);
  const [selectedOrder, setSelectedOrder] = useState<EquipmentMaintenanceOrderDto | null>(null);
  const [orderTasks, setOrderTasks] = useState<MaintenanceTaskItemDto[]>([]);
  const [telemetryLogs, setTelemetryLogs] = useState<ReeferTelemetryLogDto[]>([]);
  const [inspections, setInspections] = useState<EquipmentInspectionRecordDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [filterType, setFilterType] = useState<string>('all');
  const [filterStatus, setFilterStatus] = useState<string>('all');

  const [showCreateEquipmentModal, setShowCreateEquipmentModal] = useState<boolean>(false);
  const [showCouplingModal, setShowCouplingModal] = useState<boolean>(false);
  const [showCreateOrderModal, setShowCreateOrderModal] = useState<boolean>(false);
  const [showAddTaskModal, setShowAddTaskModal] = useState<boolean>(false);
  const [showTelemetryModal, setShowTelemetryModal] = useState<boolean>(false);
  const [showInspectionModal, setShowInspectionModal] = useState<boolean>(false);

  const [newEquipmentForm, setNewEquipmentForm] = useState<CreateTowingEquipmentRequest>({
    equipmentCode: '',
    equipmentType: 'DryVan53',
    brand: 'Utility',
    modelYear: '2025',
    serialNumber: '',
    licensePlate: '',
    sctPermitNumber: '',
    axleCount: 0,
    tireCount: 0,
    suspensionType: '',
    minimumTireTreadDepthMm: 0,
    hasReeferUnit: false,
    reeferBrand: 'None',
    reeferModel: '',
    reeferSerialNumber: '',
    reeferEngineHours: 0,
    targetSetPointTemperatureCelsius: 0,
    currentKilometers: 0,
    currentLocationYard: '',
    ownershipType: '',
  });

  const [newCouplingForm, setNewCouplingForm] = useState<CreateDollyCouplingRequest>({
    dollyId: 0,
    leadTrailerId: 0,
    trailingTrailerId: 0,
    assignedTractorId: 0,
    assignedTractorCode: '',
    assignedOperatorId: 0,
    assignedOperatorName: '',
    yardLocation: '',
    fifthWheelPinLockVerified: true,
    safetyChainsInspectionPassed: true,
    airBrakeHoseInspectionPassed: true,
    electricalConnector7PinOk: true,
    notes: '',
  });

  const [newOrderForm, setNewOrderForm] = useState<CreateEquipmentMaintenanceOrderRequest>({
    equipmentId: 0,
    orderType: 'PreventiveScheduled',
    priority: 'Normal',
    workshopType: 'Interno',
    workshopLocation: '',
    odometerKmAtService: 0,
    reeferEngineHoursAtService: 0,
    scheduledDateUtc: new Date().toISOString(),
    promisedDeliveryDateUtc: new Date(Date.now() + 86400000 * 2).toISOString(),
    estimatedCostMxn: 0,
    reportedDefectDescription: '',
    assignedTechnicianName: '',
    supervisorApprovedBy: '',
  });

  const [newTaskForm, setNewTaskForm] = useState<CreateMaintenanceTaskItemRequest>({
    maintenanceOrderId: 0,
    taskCode: '',
    taskName: '',
    taskCategory: 'Frenos',
    isPreventive: true,
    standardLaborMinutes: 90,
    actualLaborMinutes: 0,
    costLaborMxn: 0,
    costPartsMxn: 0,
    technicianNotes: '',
  });

  const [newTelemetryForm, setNewTelemetryForm] = useState<RecordReeferTelemetryRequest>({
    equipmentId: 0,
    currentTemperatureCelsius: -18.2,
    setPointTemperatureCelsius: -18.0,
    supplyAirTemperatureCelsius: -20.5,
    returnAirTemperatureCelsius: -18.2,
    ambientTemperatureCelsius: 32.0,
    operatingMode: 'Cooling',
    engineHoursTotal: 0,
    fuelLevelPercent: 0,
    alarmCode: undefined,
    gpsLatitude: 25.6866,
    gpsLongitude: -100.3161,
  });

  const [newInspectionForm, setNewInspectionForm] = useState<CreateEquipmentInspectionRequest>({
    equipmentId: 0,
    inspectionType: 'PreTripYardExit',
    inspectorName: '',
    yardLocation: '',
    tiresConditionOk: true,
    minTreadDepthMeasuredMm: 6.5,
    brakesConditionOk: true,
    lightsElectricalOk: true,
    floorAndRoofIntegrityOk: true,
    doorsAndHingesOk: true,
    reeferOperationOk: true,
    fifthWheelAndKingpinOk: true,
    ctpat17PointSecurityPassed: true,
    defectsIdentifiedCount: 0,
    remarks: '',
  });

  return {
    loading,
    setLoading,
    error,
    setError,
    successMsg,
    setSuccessMsg,
    activeTab,
    setActiveTab,
    kpis,
    setKpis,
    equipments,
    setEquipments,
    selectedEquipment,
    setSelectedEquipment,
    couplings,
    setCouplings,
    orders,
    setOrders,
    selectedOrder,
    setSelectedOrder,
    orderTasks,
    setOrderTasks,
    telemetryLogs,
    setTelemetryLogs,
    inspections,
    setInspections,
    searchTerm,
    setSearchTerm,
    filterType,
    setFilterType,
    filterStatus,
    setFilterStatus,
    showCreateEquipmentModal,
    setShowCreateEquipmentModal,
    showCouplingModal,
    setShowCouplingModal,
    showCreateOrderModal,
    setShowCreateOrderModal,
    showAddTaskModal,
    setShowAddTaskModal,
    showTelemetryModal,
    setShowTelemetryModal,
    showInspectionModal,
    setShowInspectionModal,
    newEquipmentForm,
    setNewEquipmentForm,
    newCouplingForm,
    setNewCouplingForm,
    newOrderForm,
    setNewOrderForm,
    newTaskForm,
    setNewTaskForm,
    newTelemetryForm,
    setNewTelemetryForm,
    newInspectionForm,
    setNewInspectionForm,
  };
};
