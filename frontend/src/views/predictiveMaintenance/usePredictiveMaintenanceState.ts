import { useState } from 'react';
import {
  MaintenanceWorkshopDto,
  DiagnosticTroubleCodeDto,
  EcmTelematicsIngestionDto,
  WorkshopMaintenanceIncidentDto,
  PredictiveMaintenancePlanDto,
  PredictiveUnitServiceProjectionDto,
  PredictiveMaintenanceSummaryDto,
  CreateMaintenanceWorkshopRequest,
  CreateDiagnosticTroubleCodeRequest,
  RecordEcmTelematicsRequest,
  ReportWorkshopIncidentRequest,
  ResolveWorkshopIncidentRequest,
  CreatePredictiveMaintenancePlanRequest,
} from '../../types/modular-engine';

export function usePredictiveMaintenanceState() {
  const [activeTab, setActiveTab] = useState<'ecm-telematics' | 'dtc-faults' | 'incidents-dispatch' | 'predictive-plans'>('ecm-telematics');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [summary, setSummary] = useState<PredictiveMaintenanceSummaryDto | null>(null);

  const [workshops, setWorkshops] = useState<MaintenanceWorkshopDto[]>([]);
  const [dtcs, setDtcs] = useState<DiagnosticTroubleCodeDto[]>([]);
  const [telematics, setTelematics] = useState<EcmTelematicsIngestionDto[]>([]);
  const [incidents, setIncidents] = useState<WorkshopMaintenanceIncidentDto[]>([]);
  const [plans, setPlans] = useState<PredictiveMaintenancePlanDto[]>([]);
  const [projections, setProjections] = useState<PredictiveUnitServiceProjectionDto[]>([]);

  const [systemFilter, setSystemFilter] = useState<string>('TODOS');
  const [incidentStatusFilter, setIncidentStatusFilter] = useState<string>('TODOS');
  const [onlyBlockedFilter, setOnlyBlockedFilter] = useState<boolean>(false);
  const [searchTerm, setSearchTerm] = useState<string>('');

  const [showWorkshopModal, setShowWorkshopModal] = useState<boolean>(false);
  const [showDtcModal, setShowDtcModal] = useState<boolean>(false);
  const [showTelematicsModal, setShowTelematicsModal] = useState<boolean>(false);
  const [showIncidentModal, setShowIncidentModal] = useState<boolean>(false);
  const [showResolveModal, setShowResolveModal] = useState<boolean>(false);
  const [showPlanModal, setShowPlanModal] = useState<boolean>(false);
  const [selectedIncident, setSelectedIncident] = useState<WorkshopMaintenanceIncidentDto | null>(null);

  const [workshopForm, setWorkshopForm] = useState<CreateMaintenanceWorkshopRequest>({
    workshopCode: '',
    workshopName: '',
    workshopType: 'PROPIO_PATIO',
    yardLocation: '',
    address: '',
    contactPhone: '',
    managerName: '',
    capacityBays: 0,
    hourlyLaborRate: 0,
  });

  const [dtcForm, setDtcForm] = useState<CreateDiagnosticTroubleCodeRequest>({
    spnCode: 100,
    fmiCode: 1,
    systemCategory: 'MOTOR',
    description: '',
    dashLamp: 'RED_STOP_LAMP',
    recommendedAction: '',
    derateRisk: true,
    maxOperatingHoursBeforeLockout: 0,
  });

  const [telematicsForm, setTelematicsForm] = useState<RecordEcmTelematicsRequest>({
    unitId: 0,
    unitEconomicNumber: '',
    odometerKm: 0,
    engineHours: 0,
    fuelConsumedTotalLiters: 0,
    instantFuelEconomyKmPerLiter: 0,
    defLevelPercentage: 0,
    defConsumedTotalLiters: 0,
    engineCoolantTempCelsius: 88,
    engineOilPressurePsi: 0,
    activeDtcCount: 0,
    telematicsProvider: 'SAMSARA',
    latitude: 25.6866,
    longitude: -100.3161,
    isIgnitionOn: true,
  });

  const [incidentForm, setIncidentForm] = useState<ReportWorkshopIncidentRequest>({
    unitId: 0,
    unitEconomicNumber: '',
    operatorId: 0,
    operatorName: '',
    dtcId: undefined,
    spnFmiCode: '',
    systemCategory: 'MOTOR',
    severityLevel: 'CRITICA',
    dashLamp: 'RED_STOP_LAMP',
    incidentDescription: '',
    latitude: 25.6866,
    longitude: -100.3161,
    workshopId: undefined,
    estimatedLaborCost: 0,
    estimatedPartsCost: 0,
    estimatedTowingCost: 0,
    isDriverChargeable: false,
    driverChargeAmount: 0,
  });

  const [resolveForm, setResolveForm] = useState<ResolveWorkshopIncidentRequest>({
    assignedWorkOrderFolio: '',
    resolutionNotes: '',
    actualLaborCost: 0,
    actualPartsCost: 0,
  });

  const [planForm, setPlanForm] = useState<CreatePredictiveMaintenancePlanRequest>({
    planCode: '',
    planName: '',
    vehicleModelFamily: '',
    serviceType: 'SERVICIO_A',
    intervalKm: 0,
    intervalHours: 0,
    advanceWarningKm: 0,
    advanceWarningHours: 0,
    graceExcessKmAllowed: 0,
    estimatedDurationHours: 6.0,
    checklistSummary: '',
  });

  return {
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    error,
    setError,
    summary,
    setSummary,
    workshops,
    setWorkshops,
    dtcs,
    setDtcs,
    telematics,
    setTelematics,
    incidents,
    setIncidents,
    plans,
    setPlans,
    projections,
    setProjections,
    systemFilter,
    setSystemFilter,
    incidentStatusFilter,
    setIncidentStatusFilter,
    onlyBlockedFilter,
    setOnlyBlockedFilter,
    searchTerm,
    setSearchTerm,
    showWorkshopModal,
    setShowWorkshopModal,
    showDtcModal,
    setShowDtcModal,
    showTelematicsModal,
    setShowTelematicsModal,
    showIncidentModal,
    setShowIncidentModal,
    showResolveModal,
    setShowResolveModal,
    showPlanModal,
    setShowPlanModal,
    selectedIncident,
    setSelectedIncident,
    workshopForm,
    setWorkshopForm,
    dtcForm,
    setDtcForm,
    telematicsForm,
    setTelematicsForm,
    incidentForm,
    setIncidentForm,
    resolveForm,
    setResolveForm,
    planForm,
    setPlanForm,
  };
}
