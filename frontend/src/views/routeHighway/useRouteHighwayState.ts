import { useState, useMemo } from 'react';
import {
  HighwaySegmentDto,
  GeographicLocalityDto,
  SegmentMovementClassificationDto,
  RouteTrajectoryGeometryDto,
  RouteMapCheckpointDto,
  RoutePlanningSummaryDto,
  CreateOrUpdateHighwaySegmentPayload,
  CreateOrUpdateGeographicLocalityPayload,
  RegisterMovementClassificationPayload,
  RegisterTrajectoryGeometryPayload,
  CreateRouteCheckpointPayload,
  LookupItem
} from '../../types/modular-engine';

export type RouteHighwayTab = 'segments' | 'localities' | 'movements' | 'trajectories' | 'browsers';

export const useRouteHighwayState = () => {
  const [activeTab, setActiveTab] = useState<RouteHighwayTab>('segments');
  const [loading, setLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);

  const [summary, setSummary] = useState<RoutePlanningSummaryDto | null>(null);
  const [segments, setSegments] = useState<HighwaySegmentDto[]>([]);
  const [localities, setLocalities] = useState<GeographicLocalityDto[]>([]);
  const [movements, setMovements] = useState<SegmentMovementClassificationDto[]>([]);
  const [trajectories, setTrajectories] = useState<RouteTrajectoryGeometryDto[]>([]);
  const [checkpoints, setCheckpoints] = useState<RouteMapCheckpointDto[]>([]);

  const [segmentSearch, setSegmentSearch] = useState<string>('');
  const [criticalFilter, setCriticalFilter] = useState<'ALL' | 'CRITICAL' | 'STANDARD'>('ALL');
  const [localitySearch, setLocalitySearch] = useState<string>('');
  const [stateFilter, setStateFilter] = useState<string>('');
  const [browserSelection, setBrowserSelection] = useState<string>('brw-master-detalle-ruta-2');
  const [selectedLookupKey, setSelectedLookupKey] = useState<string>('');
  const [pickedItem, setPickedItem] = useState<LookupItem | null>(null);

  const [showSegmentModal, setShowSegmentModal] = useState<boolean>(false);
  const [editingSegment, setEditingSegment] = useState<HighwaySegmentDto | null>(null);
  const [showLocalityModal, setShowLocalityModal] = useState<boolean>(false);
  const [editingLocality, setEditingLocality] = useState<GeographicLocalityDto | null>(null);
  const [showMovementModal, setShowMovementModal] = useState<boolean>(false);
  const [showTrajectoryModal, setShowTrajectoryModal] = useState<boolean>(false);
  const [showCheckpointModal, setShowCheckpointModal] = useState<boolean>(false);

  const [segmentForm, setSegmentForm] = useState<CreateOrUpdateHighwaySegmentPayload>({
    segmentCode: '',
    segmentName: '',
    originLocalityId: 0,
    destinationLocalityId: 0,
    distanceKm: 0,
    distanceMiles: 0,
    standardTransitHours: 0,
    fullTransitHours: 0,
    fuelEfficiencySingle: 2.8,
    fuelEfficiencyFull: 2.1,
    isCriticalRoute: false,
    isEmptyReturn: false,
    avoidTollBooths: false,
    sctHighwayConfiguration: '',
    isHazmatCertified: false,
    highwayGroup: '',
    tollBoothSummary: '',
    estimatedTollCostMxn: 0,
    notes: ''
  });

  const [localityForm, setLocalityForm] = useState<CreateOrUpdateGeographicLocalityPayload>({
    localityCode: '',
    name: '',
    state: '',
    municipality: '',
    postalCode: '',
    latitude: 25.6866,
    longitude: -100.3161,
    hubType: 'PATIO',
    contactPhone: '',
    hasOperatingGeofence: true,
    geofenceRadiusMeters: 500
  });

  const [movementForm, setMovementForm] = useState<RegisterMovementClassificationPayload>({
    classificationCode: '',
    description: '',
    movementType: 'CARGADO',
    driverPayRateMultiplier: 1.0,
    fuelAllowanceFactor: 1.0,
    requiresAuthorizedSecurityEscort: false
  });

  const [trajectoryForm, setTrajectoryForm] = useState<RegisterTrajectoryGeometryPayload>({
    segmentId: 0,
    trajectoryName: '',
    routeType: '',
    originLat: 25.6866,
    originLon: -100.3161,
    originName: '',
    destLat: 27.4862,
    destLon: -99.5058,
    destName: '',
    distanceKm: 0,
    durationFormatted: '',
    encodedWaypointsJson: ''
  });

  const [checkpointForm, setCheckpointForm] = useState<CreateRouteCheckpointPayload>({
    segmentId: 0,
    checkpointName: '',
    latitude: 26.5,
    longitude: -100.1,
    radiusMeters: 300,
    geofenceCategory: 'PARADOR_SEGURO',
    isMandatoryReport: true,
    maxDwellTimeMinutes: 30
  });

  const filteredSegments = useMemo(() => {
    return segments.filter((seg) => {
      const matchesSearch =
        seg.segmentCode.toLowerCase().includes(segmentSearch.toLowerCase()) ||
        seg.segmentName.toLowerCase().includes(segmentSearch.toLowerCase()) ||
        seg.originLocalityName.toLowerCase().includes(segmentSearch.toLowerCase()) ||
        seg.destinationLocalityName.toLowerCase().includes(segmentSearch.toLowerCase());

      const matchesCritical =
        criticalFilter === 'ALL' ||
        (criticalFilter === 'CRITICAL' && seg.isCriticalRoute) ||
        (criticalFilter === 'STANDARD' && !seg.isCriticalRoute);

      return matchesSearch && matchesCritical;
    });
  }, [segments, segmentSearch, criticalFilter]);

  const filteredLocalities = useMemo(() => {
    return localities.filter((loc) => {
      const matchesSearch =
        loc.localityCode.toLowerCase().includes(localitySearch.toLowerCase()) ||
        loc.name.toLowerCase().includes(localitySearch.toLowerCase()) ||
        loc.municipality.toLowerCase().includes(localitySearch.toLowerCase()) ||
        loc.postalCode.includes(localitySearch);

      const matchesState = !stateFilter || stateFilter === 'ALL' || loc.state === stateFilter;
      return matchesSearch && matchesState;
    });
  }, [localities, localitySearch, stateFilter]);

  const uniqueStates = useMemo(() => {
    const set = new Set(localities.map((l) => l.state).filter(Boolean));
    return Array.from(set).sort();
  }, [localities]);

  return {
    activeTab, setActiveTab,
    loading, setLoading,
    error, setError,
    summary, setSummary,
    segments, setSegments,
    localities, setLocalities,
    movements, setMovements,
    trajectories, setTrajectories,
    checkpoints, setCheckpoints,
    segmentSearch, setSegmentSearch,
    criticalFilter, setCriticalFilter,
    localitySearch, setLocalitySearch,
    stateFilter, setStateFilter,
    browserSelection, setBrowserSelection,
    selectedLookupKey, setSelectedLookupKey,
    pickedItem, setPickedItem,
    showSegmentModal, setShowSegmentModal,
    editingSegment, setEditingSegment,
    showLocalityModal, setShowLocalityModal,
    editingLocality, setEditingLocality,
    showMovementModal, setShowMovementModal,
    showTrajectoryModal, setShowTrajectoryModal,
    showCheckpointModal, setShowCheckpointModal,
    segmentForm, setSegmentForm,
    localityForm, setLocalityForm,
    movementForm, setMovementForm,
    trajectoryForm, setTrajectoryForm,
    checkpointForm, setCheckpointForm,
    filteredSegments,
    filteredLocalities,
    uniqueStates,
  };
};

export type RouteHighwayState = ReturnType<typeof useRouteHighwayState>;
