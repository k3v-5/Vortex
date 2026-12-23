import { useState, useMemo } from 'react';
import {
  DriverDailyAvailabilityRecord,
  RegisterDriverDailyAvailabilityPayload,
  DriverRestCycleNom087,
  EvaluateDriverRestCyclePayload,
  DriverAbsenceIncident,
  RegisterDriverAbsenceIncidentPayload,
  OperationalWorkCell,
  CreateOperationalWorkCellPayload,
  DriverCellAssignment,
  AssignDriverToCellPayload,
  DriverWeeklyShiftSchedule,
  CreateDriverWeeklyShiftSchedulePayload,
  DriverAvailabilityKpis
} from '../../types/modular-engine';

export interface DriverShiftState {
  activeTab: 'availability' | 'rest-cycles' | 'absences' | 'cells' | 'schedules' | 'browsers';
  setActiveTab: (tab: 'availability' | 'rest-cycles' | 'absences' | 'cells' | 'schedules' | 'browsers') => void;
  kpis: DriverAvailabilityKpis;
  setKpis: React.Dispatch<React.SetStateAction<DriverAvailabilityKpis>>;
  dailyRecords: DriverDailyAvailabilityRecord[];
  setDailyRecords: React.Dispatch<React.SetStateAction<DriverDailyAvailabilityRecord[]>>;
  restCycles: DriverRestCycleNom087[];
  setRestCycles: React.Dispatch<React.SetStateAction<DriverRestCycleNom087[]>>;
  absences: DriverAbsenceIncident[];
  setAbsences: React.Dispatch<React.SetStateAction<DriverAbsenceIncident[]>>;
  cells: OperationalWorkCell[];
  setCells: React.Dispatch<React.SetStateAction<OperationalWorkCell[]>>;
  selectedCell: OperationalWorkCell | null;
  setSelectedCell: React.Dispatch<React.SetStateAction<OperationalWorkCell | null>>;
  cellAssignments: DriverCellAssignment[];
  setCellAssignments: React.Dispatch<React.SetStateAction<DriverCellAssignment[]>>;
  schedules: DriverWeeklyShiftSchedule[];
  setSchedules: React.Dispatch<React.SetStateAction<DriverWeeklyShiftSchedule[]>>;
  searchFilter: string;
  setSearchFilter: (v: string) => void;
  statusFilter: string;
  setStatusFilter: (v: string) => void;
  activeBrowserKey: string;
  setActiveBrowserKey: (v: string) => void;
  loading: boolean;
  setLoading: (v: boolean) => void;
  feedbackMsg: { type: 'success' | 'error'; text: string } | null;
  setFeedbackMsg: React.Dispatch<React.SetStateAction<{ type: 'success' | 'error'; text: string } | null>>;
  showDailyModal: boolean;
  setShowDailyModal: (v: boolean) => void;
  showRestModal: boolean;
  setShowRestModal: (v: boolean) => void;
  showAbsenceModal: boolean;
  setShowAbsenceModal: (v: boolean) => void;
  showApproveAbsenceModal: boolean;
  setShowApproveAbsenceModal: (v: boolean) => void;
  selectedAbsenceForApproval: DriverAbsenceIncident | null;
  setSelectedAbsenceForApproval: React.Dispatch<React.SetStateAction<DriverAbsenceIncident | null>>;
  showCellModal: boolean;
  setShowCellModal: (v: boolean) => void;
  showAssignDriverModal: boolean;
  setShowAssignDriverModal: (v: boolean) => void;
  showScheduleModal: boolean;
  setShowScheduleModal: (v: boolean) => void;
  dailyForm: RegisterDriverDailyAvailabilityPayload;
  setDailyForm: React.Dispatch<React.SetStateAction<RegisterDriverDailyAvailabilityPayload>>;
  restForm: EvaluateDriverRestCyclePayload;
  setRestForm: React.Dispatch<React.SetStateAction<EvaluateDriverRestCyclePayload>>;
  absenceForm: RegisterDriverAbsenceIncidentPayload;
  setAbsenceForm: React.Dispatch<React.SetStateAction<RegisterDriverAbsenceIncidentPayload>>;
  approveAbsenceNotes: string;
  setApproveAbsenceNotes: (v: string) => void;
  cellForm: CreateOperationalWorkCellPayload;
  setCellForm: React.Dispatch<React.SetStateAction<CreateOperationalWorkCellPayload>>;
  assignForm: AssignDriverToCellPayload;
  setAssignForm: React.Dispatch<React.SetStateAction<AssignDriverToCellPayload>>;
  scheduleForm: CreateDriverWeeklyShiftSchedulePayload;
  setScheduleForm: React.Dispatch<React.SetStateAction<CreateDriverWeeklyShiftSchedulePayload>>;
  filteredDailyRecords: DriverDailyAvailabilityRecord[];
}

export function useDriverShiftState(companyId: number): DriverShiftState {
  const [activeTab, setActiveTab] = useState<'availability' | 'rest-cycles' | 'absences' | 'cells' | 'schedules' | 'browsers'>('availability');

  const [kpis, setKpis] = useState<DriverAvailabilityKpis>({
    totalDriversAvailable: 0,
    driversInTransit: 0,
    driversInRest: 0,
    driversWithAbsence: 0,
    activeWorkCells: 0,
    nom087ViolationsCount: 0,
    onCallGuardsAvailable: 0,
    teamDriversCount: 0,
    complianceRatePercentage: 0
  });

  const [dailyRecords, setDailyRecords] = useState<DriverDailyAvailabilityRecord[]>([]);
  const [restCycles, setRestCycles] = useState<DriverRestCycleNom087[]>([]);
  const [absences, setAbsences] = useState<DriverAbsenceIncident[]>([]);
  const [cells, setCells] = useState<OperationalWorkCell[]>([]);
  const [selectedCell, setSelectedCell] = useState<OperationalWorkCell | null>(null);
  const [cellAssignments, setCellAssignments] = useState<DriverCellAssignment[]>([]);
  const [schedules, setSchedules] = useState<DriverWeeklyShiftSchedule[]>([]);

  const [searchFilter, setSearchFilter] = useState<string>('');
  const [statusFilter, setStatusFilter] = useState<string>('');
  const [activeBrowserKey, setActiveBrowserKey] = useState<string>('browser-disponibilidad-unidades');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMsg, setFeedbackMsg] = useState<{ type: 'success' | 'error'; text: string } | null>(null);

  const [showDailyModal, setShowDailyModal] = useState<boolean>(false);
  const [showRestModal, setShowRestModal] = useState<boolean>(false);
  const [showAbsenceModal, setShowAbsenceModal] = useState<boolean>(false);
  const [showApproveAbsenceModal, setShowApproveAbsenceModal] = useState<boolean>(false);
  const [selectedAbsenceForApproval, setSelectedAbsenceForApproval] = useState<DriverAbsenceIncident | null>(null);
  const [showCellModal, setShowCellModal] = useState<boolean>(false);
  const [showAssignDriverModal, setShowAssignDriverModal] = useState<boolean>(false);
  const [showScheduleModal, setShowScheduleModal] = useState<boolean>(false);

  const [dailyForm, setDailyForm] = useState<RegisterDriverDailyAvailabilityPayload>({
    companyId,
    availabilityDateUtc: new Date().toISOString().split('T')[0],
    driverId: 0,
    driverName: '',
    driverEmployeeNumber: '',
    assignedTractorId: 0,
    tractorEconomicNumber: '',
    assignedTrailerId: 0,
    trailerEconomicNumber: '',
    operationalCellId: 0,
    operationalCellName: '',
    availabilityStatus: 'DISPONIBLE',
    drivingHoursAccumulated: 0,
    restHoursAccumulated: 0,
    isOnCallGuard: false,
    isTeamDrivingEligible: true,
    notes: '',
    createdBy: ''
  });

  const [restForm, setRestForm] = useState<EvaluateDriverRestCyclePayload>({
    companyId,
    driverId: 0,
    driverName: '',
    shiftDateUtc: new Date().toISOString().split('T')[0],
    drivingHoursAccumulated: 0,
    restHoursAccumulated: 0,
    lastBreakStartUtc: undefined,
    lastBreakDurationMinutes: 30,
    continuousDrivingHoursWithoutBreak: 0,
    auditorUser: ''
  });

  const [absenceForm, setAbsenceForm] = useState<RegisterDriverAbsenceIncidentPayload>({
    companyId,
    driverId: 0,
    driverName: '',
    absenceTypeCode: '',
    absenceTypeName: '',
    startDateUtc: new Date(Date.now() + 86400000 * 2).toISOString().split('T')[0],
    endDateUtc: new Date(Date.now() + 86400000 * 3).toISOString().split('T')[0],
    totalDaysCount: 0,
    isPreNotified: true,
    noticeDateUtc: new Date().toISOString().split('T')[0],
    supportingDocumentFolio: '',
    reason: '',
    createdBy: ''
  });

  const [approveAbsenceNotes, setApproveAbsenceNotes] = useState<string>('');

  const [cellForm, setCellForm] = useState<CreateOperationalWorkCellPayload>({
    companyId,
    cellCode: '',
    cellName: '',
    supervisorUserId: 0,
    supervisorName: '',
    primaryOperatingZone: '',
    targetDriversCapacity: 0,
    notes: '',
    createdBy: ''
  });

  const [assignForm, setAssignForm] = useState<AssignDriverToCellPayload>({
    operationalWorkCellId: 0,
    companyId,
    driverId: 0,
    driverName: '',
    driverCategory: '',
    isPostureroGuard: false,
    designatedTractorId: 0,
    designatedTractorEconomicNumber: '',
    designatedTrailerId: 0,
    designatedTrailerEconomicNumber: '',
    isTeamDrivingEligible: false,
    teamPartnerDriverId: undefined,
    teamPartnerDriverName: undefined,
    createdBy: ''
  });

  const [scheduleForm, setScheduleForm] = useState<CreateDriverWeeklyShiftSchedulePayload>({
    companyId,
    driverId: 0,
    driverName: '',
    weekNumber: 0,
    year: 2026,
    shiftPatternName: '',
    mondayActive: true,
    mondayStartTime: '',
    mondayEndTime: '',
    tuesdayActive: true,
    tuesdayStartTime: '',
    tuesdayEndTime: '',
    wednesdayActive: true,
    wednesdayStartTime: '',
    wednesdayEndTime: '',
    thursdayActive: true,
    thursdayStartTime: '',
    thursdayEndTime: '',
    fridayActive: true,
    fridayStartTime: '',
    fridayEndTime: '',
    saturdayActive: false,
    saturdayStartTime: undefined,
    saturdayEndTime: undefined,
    sundayActive: false,
    sundayStartTime: undefined,
    sundayEndTime: undefined,
    createdBy: ''
  });

  const filteredDailyRecords = useMemo(() => {
    return dailyRecords.filter(r => {
      const matchSearch = !searchFilter ||
        r.driverName.toLowerCase().includes(searchFilter.toLowerCase()) ||
        r.driverEmployeeNumber.toLowerCase().includes(searchFilter.toLowerCase()) ||
        (r.tractorEconomicNumber && r.tractorEconomicNumber.toLowerCase().includes(searchFilter.toLowerCase()));
      const matchStatus = !statusFilter || r.availabilityStatus === statusFilter;
      return matchSearch && matchStatus;
    });
  }, [dailyRecords, searchFilter, statusFilter]);

  return {
    activeTab,
    setActiveTab,
    kpis,
    setKpis,
    dailyRecords,
    setDailyRecords,
    restCycles,
    setRestCycles,
    absences,
    setAbsences,
    cells,
    setCells,
    selectedCell,
    setSelectedCell,
    cellAssignments,
    setCellAssignments,
    schedules,
    setSchedules,
    searchFilter,
    setSearchFilter,
    statusFilter,
    setStatusFilter,
    activeBrowserKey,
    setActiveBrowserKey,
    loading,
    setLoading,
    feedbackMsg,
    setFeedbackMsg,
    showDailyModal,
    setShowDailyModal,
    showRestModal,
    setShowRestModal,
    showAbsenceModal,
    setShowAbsenceModal,
    showApproveAbsenceModal,
    setShowApproveAbsenceModal,
    selectedAbsenceForApproval,
    setSelectedAbsenceForApproval,
    showCellModal,
    setShowCellModal,
    showAssignDriverModal,
    setShowAssignDriverModal,
    showScheduleModal,
    setShowScheduleModal,
    dailyForm,
    setDailyForm,
    restForm,
    setRestForm,
    absenceForm,
    setAbsenceForm,
    approveAbsenceNotes,
    setApproveAbsenceNotes,
    cellForm,
    setCellForm,
    assignForm,
    setAssignForm,
    scheduleForm,
    setScheduleForm,
    filteredDailyRecords
  };
}
