import { useState } from 'react';
import {
  OperationalRouteDto,
  CreateOperationalRouteRequest,
  RouteSubSegmentDto,
  CreateRouteSubSegmentRequest,
  RouteCheckpointDto,
  CreateRouteCheckpointRequest,
  RouteGeofenceDto,
  CreateRouteGeofenceRequest,
  RouteTransitTimeMatrixDto,
  CreateRouteTransitTimeMatrixRequest,
  RouteSafetyRestrictionDto,
  CreateRouteSafetyRestrictionRequest,
  VerifyRouteComplianceRequest,
  RouteTelemetryComplianceResultDto,
  RouteAuditSummaryDto,
} from '../../types/modular-engine';

export type RouteOperationsTab = 'routes' | 'subsegments' | 'checkpoints' | 'geofences' | 'transittimes';

export const useRouteOperationsState = () => {
  const [activeTab, setActiveTab] = useState<RouteOperationsTab>('routes');
  const [loading, setLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [successMsg, setSuccessMsg] = useState<string | null>(null);

  const [kpis, setKpis] = useState<RouteAuditSummaryDto | null>(null);

  const [routes, setRoutes] = useState<OperationalRouteDto[]>([]);
  const [selectedRoute, setSelectedRoute] = useState<OperationalRouteDto | null>(null);
  const [subsegments, setSubsegments] = useState<RouteSubSegmentDto[]>([]);
  const [checkpoints, setCheckpoints] = useState<RouteCheckpointDto[]>([]);
  const [geofences, setGeofences] = useState<RouteGeofenceDto[]>([]);
  const [transitTimes, setTransitTimes] = useState<RouteTransitTimeMatrixDto[]>([]);
  const [restrictions, setRestrictions] = useState<RouteSafetyRestrictionDto[]>([]);

  const [searchTerm, setSearchTerm] = useState<string>('');
  const [filterSecurityCorridor, setFilterSecurityCorridor] = useState<boolean | undefined>(undefined);

  const [showCreateRouteModal, setShowCreateRouteModal] = useState<boolean>(false);
  const [showSubsegmentModal, setShowSubsegmentModal] = useState<boolean>(false);
  const [showCheckpointModal, setShowCheckpointModal] = useState<boolean>(false);
  const [showGeofenceModal, setShowGeofenceModal] = useState<boolean>(false);
  const [showTransitModal, setShowTransitModal] = useState<boolean>(false);
  const [showRestrictionModal, setShowRestrictionModal] = useState<boolean>(false);
  const [showComplianceModal, setShowComplianceModal] = useState<boolean>(false);
  const [complianceResult, setComplianceResult] = useState<RouteTelemetryComplianceResultDto | null>(null);

  const [newRouteForm, setNewRouteForm] = useState<CreateOperationalRouteRequest>({
    routeCode: '',
    name: '',
    description: '',
    originLocationId: 0,
    originLocationName: '',
    destinationLocationId: 0,
    destinationLocationName: '',
    distanceKm: 0,
    estimatedTransitHours: 0,
    standardTollCost: 0,
    fullTollCost: 0,
    routeType: 'BorderCrossing',
    sctAuthorizedRouteCode: '',
    isSecurityCorridor: true,
    hasDangerousMaterialsRestriction: false,
  });

  const [newSubsegmentForm, setNewSubsegmentForm] = useState<CreateRouteSubSegmentRequest>({
    routeId: 0,
    sequenceOrder: 1,
    segmentCode: '',
    originPointName: '',
    destinationPointName: '',
    distanceKm: 0,
    estimatedDurationMinutes: 75,
    roadType: 'Cuota',
    hasTollPlaza: true,
    tollCost: 0,
    highwayName: '',
    concessionaireName: '',
    maxAllowedSpeedKmH: 0,
  });

  const [newCheckpointForm, setNewCheckpointForm] = useState<CreateRouteCheckpointRequest>({
    routeId: 0,
    checkpointCode: '',
    name: '',
    checkpointType: 'TollPlaza',
    latitude: 20.3211,
    longitude: -99.9822,
    sequenceOrder: 1,
    isMandatoryStop: false,
    maxAllowedStayMinutes: 10,
    hasArmedSecurityGuard: true,
    hasCctvSurveillance: true,
    hasFuelStation: false,
    hasSafeParking: true,
    tagIaveIdentifier: '',
  });

  const [newGeofenceForm, setNewGeofenceForm] = useState<CreateRouteGeofenceRequest>({
    routeId: 0,
    geofenceCode: '',
    name: '',
    geofenceType: 'CorridorBuffer',
    centerLatitude: 20.3211,
    centerLongitude: -99.9822,
    radiusMeters: 500,
    polygonCoordinatesGeoJson: '',
    maxAllowedDeviationMeters: 300,
    actionOnDeviation: '',
  });

  const [newTransitForm, setNewTransitForm] = useState<CreateRouteTransitTimeMatrixRequest>({
    routeId: 0,
    vehicleConfigurationType: '',
    cargoType: '',
    minTransitHours: 0,
    maxTransitHours: 0,
    maxSpeedHighwayKmH: 0,
    maxSpeedUrbanKmH: 0,
    maxContinuousDrivingHours: 0,
    mandatoryRestMinutes: 30,
    nightDrivingAllowed: false,
    restrictedHoursStart: '',
    restrictedHoursEnd: '',
  });

  const [newRestrictionForm, setNewRestrictionForm] = useState<CreateRouteSafetyRestrictionRequest>({
    routeId: 0,
    restrictionCode: '',
    restrictionType: '',
    severityLevel: 'StrictBlocking',
    description: '',
    requiresSecurityEscort: true,
    requiresArmedConvoy: true,
  });

  const [complianceForm, setComplianceForm] = useState<VerifyRouteComplianceRequest>({
    routeId: 0,
    currentLatitude: 25.6866,
    currentLongitude: -100.3161,
    deviationMeters: 180.0,
    currentSpeedKmH: 0,
    vehicleConfigurationType: '',
    currentTime: '',
    hasArmedEscort: true,
  });

  return {
    activeTab, setActiveTab,
    loading, setLoading,
    error, setError,
    successMsg, setSuccessMsg,
    kpis, setKpis,
    routes, setRoutes,
    selectedRoute, setSelectedRoute,
    subsegments, setSubsegments,
    checkpoints, setCheckpoints,
    geofences, setGeofences,
    transitTimes, setTransitTimes,
    restrictions, setRestrictions,
    searchTerm, setSearchTerm,
    filterSecurityCorridor, setFilterSecurityCorridor,
    showCreateRouteModal, setShowCreateRouteModal,
    showSubsegmentModal, setShowSubsegmentModal,
    showCheckpointModal, setShowCheckpointModal,
    showGeofenceModal, setShowGeofenceModal,
    showTransitModal, setShowTransitModal,
    showRestrictionModal, setShowRestrictionModal,
    showComplianceModal, setShowComplianceModal,
    complianceResult, setComplianceResult,
    newRouteForm, setNewRouteForm,
    newSubsegmentForm, setNewSubsegmentForm,
    newCheckpointForm, setNewCheckpointForm,
    newGeofenceForm, setNewGeofenceForm,
    newTransitForm, setNewTransitForm,
    newRestrictionForm, setNewRestrictionForm,
    complianceForm, setComplianceForm,
  };
};

export type RouteOperationsState = ReturnType<typeof useRouteOperationsState>;
