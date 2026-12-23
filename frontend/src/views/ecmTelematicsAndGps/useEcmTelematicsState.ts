import { useState, useMemo } from 'react';
import { getActiveCompanyId } from '../../api/client';
import {
  EcmDownloadAuditRecordDto,
  RegisterEcmDownloadRequest,
  ReviewEcmAuditRequest,
  AuthorizeExtractionCostRequest,
  EcmCriticalEngineEventDto,
  LogCriticalEngineEventRequest,
  ResolveCriticalEventRequest,
  GpsExternalDeviceHardwareDto,
  RegisterExternalGpsHardwareRequest,
  GpsDeviceReplacementRequestDto,
  RequestHardwareReplacementRequest,
  AuthorizeHardwareReplacementRequest,
  ConfirmHardwareInstallationRequest,
  LatestAssetPositionDto,
  HistoricalPositionPointDto,
  EcmTelematicsDashboardDto,
} from '../../types/modular-engine';

export type EcmTelematicsTabId = 'downloads' | 'events' | 'hardware' | 'replacements' | 'mapping';

export function useEcmTelematicsState(companyIdProp?: number) {
  const selectedCompanyId = companyIdProp || getActiveCompanyId() || 1;
  const [activeTab, setActiveTab] = useState<EcmTelematicsTabId>('downloads');
  const [loading, setLoading] = useState<boolean>(true);
  const [feedback, setFeedback] = useState<{ message: string; type: 'success' | 'error' } | null>(null);

  const [dashboard, setDashboard] = useState<EcmTelematicsDashboardDto | null>(null);
  const [downloads, setDownloads] = useState<EcmDownloadAuditRecordDto[]>([]);
  const [events, setEvents] = useState<EcmCriticalEngineEventDto[]>([]);
  const [hardwares, setHardwares] = useState<GpsExternalDeviceHardwareDto[]>([]);
  const [replacements, setReplacements] = useState<GpsDeviceReplacementRequestDto[]>([]);
  const [latestPositions, setLatestPositions] = useState<LatestAssetPositionDto[]>([]);
  const [selectedUnitTrail, setSelectedUnitTrail] = useState<HistoricalPositionPointDto[]>([]);
  const [selectedUnitIdForTrail, setSelectedUnitIdForTrail] = useState<number>(1);

  const [filterSearch, setFilterSearch] = useState<string>('');

  const [showDownloadModal, setShowDownloadModal] = useState<boolean>(false);
  const [showReviewModal, setShowReviewModal] = useState<boolean>(false);
  const [showCostAuthModal, setShowCostAuthModal] = useState<boolean>(false);
  const [showEventModal, setShowEventModal] = useState<boolean>(false);
  const [showResolveEventModal, setShowResolveEventModal] = useState<boolean>(false);
  const [showHardwareModal, setShowHardwareModal] = useState<boolean>(false);
  const [showReplacementModal, setShowReplacementModal] = useState<boolean>(false);
  const [showAuthReplacementModal, setShowAuthReplacementModal] = useState<boolean>(false);
  const [showInstallModal, setShowInstallModal] = useState<boolean>(false);

  const [selectedDownload, setSelectedDownload] = useState<EcmDownloadAuditRecordDto | null>(null);
  const [selectedEvent, setSelectedEvent] = useState<EcmCriticalEngineEventDto | null>(null);
  const [selectedReplacement, setSelectedReplacement] = useState<GpsDeviceReplacementRequestDto | null>(null);

  const [downloadForm, setDownloadForm] = useState<RegisterEcmDownloadRequest>({
    unitId: 0,
    driverId: 0,
    engineBrand: 'CUMMINS_INSITE',
    ecmOdometrosKm: 0,
    gpsOdometrosKm: 0,
    engineTotalHours: 0,
    idleHours: 0,
    totalFuelConsumedLiters: 0,
    idleFuelConsumedLiters: 0,
    fuelPumpDispensedLiters: 0,
    unitCostPerLiter: 0,
    extractionCost: 0,
    driverResponsible: true,
    notes: '',
  });

  const [reviewForm, setReviewForm] = useState<ReviewEcmAuditRequest>({
    recordId: 0,
    decisionStatus: '',
    finalDeductionAmount: 0,
    reviewNotes: '',
  });

  const [costAuthForm, setCostAuthForm] = useState<AuthorizeExtractionCostRequest>({
    recordId: 0,
    isAuthorized: true,
    authorizationNotes: '',
  });

  const [eventForm, setEventForm] = useState<LogCriticalEngineEventRequest>({
    unitId: 0,
    driverId: 0,
    downloadRecordId: undefined,
    eventType: 'HardBraking',
    metricValue: 0,
    metricUnit: '',
    thresholdLimit: 0,
    durationSeconds: 2,
    latitude: 25.6866,
    longitude: -100.3161,
    geographicReference: '',
    resolutionComments: '',
  });

  const [resolveEventForm, setResolveEventForm] = useState<ResolveCriticalEventRequest>({
    eventId: 0,
    resolutionComments: '',
  });

  const [hardwareForm, setHardwareForm] = useState<RegisterExternalGpsHardwareRequest>({
    unitId: 0,
    providerName: '',
    deviceType: 'TractorModem',
    serialNumber: '',
    imei: '',
    simCardIccid: '',
    carrier: '',
    phoneNumber: '',
    monthlyServiceCost: 0,
    notes: '',
  });

  const [replacementForm, setReplacementForm] = useState<RequestHardwareReplacementRequest>({
    unitId: 0,
    originalHardwareId: 0,
    failureReason: '',
    estimatedReplacementCost: 0,
    chargeToDriver: false,
    responsibleDriverId: 0,
    workshopDiagnosisNotes: '',
  });

  const [authReplacementForm, setAuthReplacementForm] = useState<AuthorizeHardwareReplacementRequest>({
    requestId: 0,
    isApproved: true,
    rejectionOrApprovalNotes: '',
  });

  const [installForm, setConfirmInstallForm] = useState<ConfirmHardwareInstallationRequest>({
    requestId: 0,
    newSerialNumber: '',
    newImei: '',
    installationNotes: '',
  });

  const filteredDownloads = useMemo(() => {
    if (!filterSearch) return downloads;
    const term = filterSearch.toLowerCase();
    return downloads.filter(
      (d) =>
        d.unitEconomicNumber.toLowerCase().includes(term) ||
        d.driverFullName.toLowerCase().includes(term) ||
        d.downloadFolio.toLowerCase().includes(term) ||
        d.engineBrand.toLowerCase().includes(term)
    );
  }, [downloads, filterSearch]);

  const filteredEvents = useMemo(() => {
    if (!filterSearch) return events;
    const term = filterSearch.toLowerCase();
    return events.filter(
      (e) =>
        e.unitEconomicNumber.toLowerCase().includes(term) ||
        e.driverFullName.toLowerCase().includes(term) ||
        e.eventType.toLowerCase().includes(term) ||
        e.geographicReference.toLowerCase().includes(term)
    );
  }, [events, filterSearch]);

  const filteredHardwares = useMemo(() => {
    if (!filterSearch) return hardwares;
    const term = filterSearch.toLowerCase();
    return hardwares.filter(
      (h) =>
        h.unitEconomicNumber.toLowerCase().includes(term) ||
        h.serialNumber.toLowerCase().includes(term) ||
        h.imei.toLowerCase().includes(term) ||
        h.providerName.toLowerCase().includes(term)
    );
  }, [hardwares, filterSearch]);

  const filteredReplacements = useMemo(() => {
    if (!filterSearch) return replacements;
    const term = filterSearch.toLowerCase();
    return replacements.filter(
      (r) =>
        r.unitEconomicNumber.toLowerCase().includes(term) ||
        r.replacementFolio.toLowerCase().includes(term) ||
        r.failureReason.toLowerCase().includes(term)
    );
  }, [replacements, filterSearch]);

  return {
    selectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    setLoading,
    feedback,
    setFeedback,
    dashboard,
    setDashboard,
    downloads,
    setDownloads,
    events,
    setEvents,
    hardwares,
    setHardwares,
    replacements,
    setReplacements,
    latestPositions,
    setLatestPositions,
    selectedUnitTrail,
    setSelectedUnitTrail,
    selectedUnitIdForTrail,
    setSelectedUnitIdForTrail,
    filterSearch,
    setFilterSearch,
    filteredDownloads,
    filteredEvents,
    filteredHardwares,
    filteredReplacements,
    showDownloadModal,
    setShowDownloadModal,
    showReviewModal,
    setShowReviewModal,
    showCostAuthModal,
    setShowCostAuthModal,
    showEventModal,
    setShowEventModal,
    showResolveEventModal,
    setShowResolveEventModal,
    showHardwareModal,
    setShowHardwareModal,
    showReplacementModal,
    setShowReplacementModal,
    showAuthReplacementModal,
    setShowAuthReplacementModal,
    showInstallModal,
    setShowInstallModal,
    selectedDownload,
    setSelectedDownload,
    selectedEvent,
    setSelectedEvent,
    selectedReplacement,
    setSelectedReplacement,
    downloadForm,
    setDownloadForm,
    reviewForm,
    setReviewForm,
    costAuthForm,
    setCostAuthForm,
    eventForm,
    setEventForm,
    resolveEventForm,
    setResolveEventForm,
    hardwareForm,
    setHardwareForm,
    replacementForm,
    setReplacementForm,
    authReplacementForm,
    setAuthReplacementForm,
    installForm,
    setConfirmInstallForm,
  };
}
