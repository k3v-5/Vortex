import { useState } from 'react';
import {
  MasterRouteDto,
  CreateMasterRouteCommand,
  RouteLegDto,
  CreateRouteLegCommand,
  RouteLegSequenceDto,
  ClientCommercialRouteDto,
  CreateClientCommercialRouteCommand,
  SaveRouteOperationalParametersCommand,
  RouteLegExecutionLogDto,
  RecordRouteLegExecutionCommand,
  RoutePlanningKpisDto,
  RouteCategory,
  RouteBillingType,
  RouteExecutionStatus
} from '../../types/modular-engine';

export type RoutePlanningTab = 'routes' | 'legs' | 'commercial' | 'parameters' | 'execution';

export const useRoutePlanningState = () => {
  const [activeTab, setActiveTab] = useState<RoutePlanningTab>('routes');
  const [loading, setLoading] = useState<boolean>(false);
  const [errorMsg, setErrorMsg] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [kpis, setKpis] = useState<RoutePlanningKpisDto | null>(null);
  const [routes, setRoutes] = useState<MasterRouteDto[]>([]);
  const [legs, setLegs] = useState<RouteLegDto[]>([]);
  const [commercialRoutes, setCommercialRoutes] = useState<ClientCommercialRouteDto[]>([]);
  const [executionLogs, setExecutionLogs] = useState<RouteLegExecutionLogDto[]>([]);

  const [selectedRouteId, setSelectedRouteId] = useState<number | null>(null);
  const [routeSequence, setRouteSequence] = useState<RouteLegSequenceDto[]>([]);

  const [showRouteModal, setShowRouteModal] = useState<boolean>(false);
  const [editingRoute, setEditingRoute] = useState<MasterRouteDto | null>(null);
  const [showApproveModal, setShowApproveModal] = useState<boolean>(false);
  const [approvingRoute, setApprovingRoute] = useState<MasterRouteDto | null>(null);
  const [approveUser, setApproveUser] = useState<string>('');
  const [approveComments, setApproveComments] = useState<string>('');

  const [showLegModal, setShowLegModal] = useState<boolean>(false);
  const [editingLeg, setEditingLeg] = useState<RouteLegDto | null>(null);

  const [showCommercialModal, setShowCommercialModal] = useState<boolean>(false);
  const [editingCommercial, setEditingCommercial] = useState<ClientCommercialRouteDto | null>(null);

  const [showSequenceModal, setShowSequenceModal] = useState<boolean>(false);
  const [showExecutionModal, setShowExecutionModal] = useState<boolean>(false);

  const [routeForm, setRouteForm] = useState<CreateMasterRouteCommand>({
    routeCode: '',
    routeName: '',
    originLocationId: 0,
    originLocationName: '',
    destinationLocationId: 0,
    destinationLocationName: '',
    totalDistanceKm: 0,
    estimatedDurationMinutes: 0,
    tollBoothsCount: 0,
    estimatedTollCostSingle: 0,
    estimatedTollCostFull: 0,
    routeType: RouteCategory.Highway,
    isCriticalRoute: false,
    comments: ''
  });

  const [legForm, setLegForm] = useState<CreateRouteLegCommand>({
    legCode: '',
    legName: '',
    originLocationId: 0,
    originLocationName: '',
    destinationLocationId: 0,
    destinationLocationName: '',
    distanceKm: 0,
    standardTimeMinutes: 0,
    fullTimeMinutes: 0,
    singleFuelEfficiencyKmpl: 2.85,
    fullFuelEfficiencyKmpl: 2.10,
    isCriticalLeg: false,
    roadType: 'Cuota',
    maxSpeedLimitKmH: 95,
    comments: ''
  });

  const [commercialForm, setCommercialForm] = useState<CreateClientCommercialRouteCommand>({
    masterRouteId: 0,
    customerId: 0,
    customerName: '',
    agreementFolio: '',
    billingType: RouteBillingType.PerKilometer,
    ratePerKm: 0,
    ratePerTrip: 0,
    ratePerPassenger: 0,
    additionalChargeAmount: 0,
    effectiveStartDateUtc: new Date().toISOString().substring(0, 10),
    effectiveEndDateUtc: new Date(new Date().setFullYear(new Date().getFullYear() + 1)).toISOString().substring(0, 10),
    comments: ''
  });

  const [paramForm, setParamForm] = useState<SaveRouteOperationalParametersCommand>({
    masterRouteId: 0,
    parameterType: '',
    vehicleAssetType: '',
    isHazardousMaterialAllowed: false,
    maxAllowedStops: 4,
    gpsGeofenceRadiusMeters: 250,
    allowNightDriving: true,
    mandatoryCheckpointsCount: 0
  });

  const [executionForm, setExecutionForm] = useState<RecordRouteLegExecutionCommand>({
    tripAssignmentId: 0,
    tripFolio: '',
    routeLegId: 0,
    actualStartTimeUtc: new Date().toISOString(),
    actualEndTimeUtc: new Date().toISOString(),
    recordedDistanceKm: 0,
    fuelConsumedLiters: 0,
    driverId: 0,
    driverName: '',
    vehicleEconomicNumber: '',
    executionStatus: RouteExecutionStatus.InTransit,
    deviationReason: ''
  });

  return {
    activeTab, setActiveTab,
    loading, setLoading,
    errorMsg, setErrorMsg,
    successMsg, setSuccessMsg,
    kpis, setKpis,
    routes, setRoutes,
    legs, setLegs,
    commercialRoutes, setCommercialRoutes,
    executionLogs, setExecutionLogs,
    selectedRouteId, setSelectedRouteId,
    routeSequence, setRouteSequence,
    showRouteModal, setShowRouteModal,
    editingRoute, setEditingRoute,
    showApproveModal, setShowApproveModal,
    approvingRoute, setApprovingRoute,
    approveUser, setApproveUser,
    approveComments, setApproveComments,
    showLegModal, setShowLegModal,
    editingLeg, setEditingLeg,
    showCommercialModal, setShowCommercialModal,
    editingCommercial, setEditingCommercial,
    showSequenceModal, setShowSequenceModal,
    showExecutionModal, setShowExecutionModal,
    routeForm, setRouteForm,
    legForm, setLegForm,
    commercialForm, setCommercialForm,
    paramForm, setParamForm,
    executionForm, setExecutionForm,
  };
};

export type RoutePlanningState = ReturnType<typeof useRoutePlanningState>;
