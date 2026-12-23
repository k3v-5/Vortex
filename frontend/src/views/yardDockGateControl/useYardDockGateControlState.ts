import { useState } from 'react';
import {
  YardDockFacilityDto,
  DockBayDto,
  GateAccessLogDto,
  SecuritySealInspectionDto,
  YardManeuverDto,
  DockDemurrageDto,
  EquipmentToolInspectionDto,
  YardControlSummaryDto,
  CreateYardDockFacilityPayload,
  ConfigureDockBayPayload,
  RegisterGateAccessPayload,
  RegisterSecuritySealInspectionPayload,
  CreateYardManeuverPayload,
  RecordDockDemurragePayload,
  RegisterEquipmentToolInspectionPayload
} from '../../types/modular-engine';

export type YardDockGateTabId = 'gate-access' | 'docks-bays' | 'security-seals' | 'maneuvers' | 'tool-inspections';

export function useYardDockGateControlState() {
  const [activeTab, setActiveTab] = useState<YardDockGateTabId>('gate-access');
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [summary, setSummary] = useState<YardControlSummaryDto | null>(null);

  const [locations, setLocations] = useState<YardDockFacilityDto[]>([]);
  const [selectedLocationId, setSelectedLocationId] = useState<number | undefined>(undefined);
  const [gateLogs, setGateLogs] = useState<GateAccessLogDto[]>([]);
  const [dockBays, setDockBays] = useState<DockBayDto[]>([]);
  const [seals, setSeals] = useState<SecuritySealInspectionDto[]>([]);
  const [maneuvers, setManeuvers] = useState<YardManeuverDto[]>([]);
  const [demurrages, setDemurrages] = useState<DockDemurrageDto[]>([]);
  const [toolInspections, setToolInspections] = useState<EquipmentToolInspectionDto[]>([]);

  const [searchTerm, setSearchTerm] = useState('');

  const [showLocationModal, setShowLocationModal] = useState(false);
  const [showBayModal, setShowBayModal] = useState(false);
  const [showGateModal, setShowGateModal] = useState(false);
  const [gateMovementType, setGateMovementType] = useState<0 | 1>(0);
  const [showSealModal, setShowSealModal] = useState(false);
  const [showAuditSealModal, setShowAuditSealModal] = useState(false);
  const [selectedSealForAudit, setSelectedSealForAudit] = useState<SecuritySealInspectionDto | null>(null);
  const [showManeuverModal, setShowManeuverModal] = useState(false);
  const [showDemurrageModal, setShowDemurrageModal] = useState(false);
  const [showToolModal, setShowToolModal] = useState(false);

  const [locationForm, setLocationForm] = useState<CreateYardDockFacilityPayload>({
    code: '',
    name: '',
    address: '',
    city: '',
    state: '',
    postalCode: '',
    latitude: 25.75,
    longitude: -100.3,
    totalCapacity: 0,
    contactName: '',
    phone: ''
  });

  const [bayForm, setBayForm] = useState<ConfigureDockBayPayload>({
    yardLocationId: 0,
    bayNumber: '',
    section: 'ZONA_NORTE',
    dockType: 0,
    notes: ''
  });

  const [gateForm, setGateForm] = useState<RegisterGateAccessPayload>({
    yardLocationId: 0,
    movementType: 0,
    unitEconomicNumber: '',
    unitPlate: '',
    trailer1Number: '',
    trailer1Plate: '',
    trailer2Number: '',
    trailer2Plate: '',
    dollyNumber: '',
    operatorEmployeeId: 0,
    operatorName: '',
    guardEmployeeId: 0,
    guardName: '',
    odometerKm: 0,
    fuelLevelPercentage: 0,
    tripFolio: '',
    assignmentOrderId: undefined,
    physicalConditionNotes: '',
    hasDiscrepancies: false,
    discrepancyDetails: ''
  });

  const [sealForm, setSealForm] = useState<RegisterSecuritySealInspectionPayload>({
    gateAccessLogId: 0,
    assignmentOrderId: undefined,
    trailerNumber: '',
    sealNumber1: '',
    sealNumber2: '',
    sealNumber3: '',
    sealStatus: 0,
    fiscalAuthorityOrigin: '',
    inspectorName: '',
    photoEvidenceUrl: '',
    discrepancyNotes: ''
  });

  const [auditNotes, setAuditNotes] = useState('');
  const [auditorName, setAuditorName] = useState('Auditor Mesa de Control');

  const [maneuverForm, setManeuverForm] = useState<CreateYardManeuverPayload>({
    yardLocationId: 0,
    yardDockBayId: undefined,
    unitEconomicNumber: '',
    trailerNumber: '',
    maneuverType: 'ACOMODO',
    assignedCrewTeamName: '',
    maneuverOperatorName: '',
    scheduledStartUtc: new Date().toISOString(),
    costAmount: 0,
    notes: ''
  });

  const [demurrageForm, setDemurrageForm] = useState<RecordDockDemurragePayload>({
    yardDockBayId: 0,
    assignmentOrderId: undefined,
    unitEconomicNumber: '',
    trailerNumber: '',
    arrivalAtDockUtc: new Date(Date.now() - 3600000 * 2.5).toISOString(),
    allowedFreeMinutes: 120,
    customerChargeAmount: 0,
    justification: ''
  });

  const [toolForm, setToolForm] = useState<RegisterEquipmentToolInspectionPayload>({
    unitEconomicNumber: '',
    trailerNumber: '',
    operatorName: '',
    hasTarpaulins: true,
    tarpaulinsCount: 0,
    hasChains: true,
    chainsCount: 0,
    hasBinders: true,
    bindersCount: 0,
    hasExtinguisher: true,
    hasReflectiveTriangles: true,
    hasToolkit: true,
    inspectionResult: 0,
    observations: ''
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
    locations,
    setLocations,
    selectedLocationId,
    setSelectedLocationId,
    gateLogs,
    setGateLogs,
    dockBays,
    setDockBays,
    seals,
    setSeals,
    maneuvers,
    setManeuvers,
    demurrages,
    setDemurrages,
    toolInspections,
    setToolInspections,
    searchTerm,
    setSearchTerm,
    showLocationModal,
    setShowLocationModal,
    showBayModal,
    setShowBayModal,
    showGateModal,
    setShowGateModal,
    gateMovementType,
    setGateMovementType,
    showSealModal,
    setShowSealModal,
    showAuditSealModal,
    setShowAuditSealModal,
    selectedSealForAudit,
    setSelectedSealForAudit,
    showManeuverModal,
    setShowManeuverModal,
    showDemurrageModal,
    setShowDemurrageModal,
    showToolModal,
    setShowToolModal,
    locationForm,
    setLocationForm,
    bayForm,
    setBayForm,
    gateForm,
    setGateForm,
    sealForm,
    setSealForm,
    auditNotes,
    setAuditNotes,
    auditorName,
    setAuditorName,
    maneuverForm,
    setManeuverForm,
    demurrageForm,
    setDemurrageForm,
    toolForm,
    setToolForm
  };
}

export type YardDockGateControlState = ReturnType<typeof useYardDockGateControlState>;
