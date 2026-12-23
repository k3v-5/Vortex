import { useState } from 'react';
import { VORTEX_NORDIC_THEME } from '../../components/vortex';
import type {
  FleetTeamCrewDto,
  CreateOrUpdateFleetTeamCrewRequest,
  FleetUnitOperationalStatusDto,
  CreateOrUpdateUnitStatusRequest,
  FleetUnitStatusTransitionDto,
  FleetUnitGroupDto,
  FleetUnitCategoryDto,
  FleetForeignUnitTransferDto,
  CreateOrUpdateForeignUnitRequest,
  FleetTeamShiftLogDto,
  RegisterShiftLogRequest,
  ModifyAssignedUnitOrOperatorRequest,
  FleetTeamSummaryDto,
} from '../../types/modular-engine';

export type FleetTeamCrewTab = 'teams' | 'shifts' | 'reassign' | 'statuses' | 'transitions' | 'foreign' | 'groups';

export const initialTeamForm: CreateOrUpdateFleetTeamCrewRequest = {
  id: null,
  teamCode: '',
  name: '',
  tractorUnitId: 0,
  tractorUnitEconomicNumber: '',
  primaryOperatorId: 0,
  primaryOperatorName: '',
  secondaryOperatorId: null,
  secondaryOperatorName: '',
  trailer1Id: null,
  trailer1EconomicNumber: '',
  trailer2Id: null,
  trailer2EconomicNumber: '',
  dollyId: null,
  dollyEconomicNumber: '',
  operatingBaseId: 0,
  operatingBaseName: '',
  projectId: null,
  projectName: '',
  isMultipleTripsAllowed: true,
  isSpecializedHazmat: false,
  isRefrigeratedCertified: true,
  status: 'Activo',
  comments: '',
};

export const initialShiftForm: RegisterShiftLogRequest = {
  teamId: 0,
  tripId: null,
  activeOperatorId: 0,
  activeOperatorName: '',
  shiftStartUtc: new Date().toISOString().slice(0, 16),
  shiftEndUtc: new Date().toISOString().slice(0, 16),
  drivingHours: 0,
  odometerStart: 0,
  odometerEnd: 0,
  startLocation: '',
  endLocation: '',
  notes: '',
};

export const initialReassignForm: ModifyAssignedUnitOrOperatorRequest = {
  tripId: null,
  orderId: null,
  teamId: null,
  newUnitId: null,
  newUnitEconomicNumber: '',
  newPrimaryOperatorId: null,
  newPrimaryOperatorName: '',
  newSecondaryOperatorId: null,
  newSecondaryOperatorName: '',
  newTrailer1Id: null,
  newTrailer1EconomicNumber: '',
  newTrailer2Id: null,
  newTrailer2EconomicNumber: '',
  reason: '',
  notes: '',
};

export const initialStatusForm: CreateOrUpdateUnitStatusRequest = {
  id: null,
  statusCode: '',
  name: '',
  description: '',
  colorHex: VORTEX_NORDIC_THEME.light.semanticOkText,
  requiresReason: false,
  allowsDispatch: true,
  isActive: true,
};

export const initialForeignForm: CreateOrUpdateForeignUnitRequest = {
  id: null,
  unitEconomicNumber: '',
  vin: '',
  usDotNumber: '',
  mcNumber: '',
  foreignPlateState: 'TX',
  foreignPlateNumber: '',
  sctCrossBorderPermit: '',
  carrierOwner: '',
  crossBorderStatus: 'Vigente',
  notes: '',
};

export const useFleetTeamCrewState = () => {
  const [summary, setSummary] = useState<FleetTeamSummaryDto | null>(null);
  const [teams, setTeams] = useState<FleetTeamCrewDto[]>([]);
  const [statuses, setStatuses] = useState<FleetUnitOperationalStatusDto[]>([]);
  const [transitions, setTransitions] = useState<FleetUnitStatusTransitionDto[]>([]);
  const [groups, setGroups] = useState<FleetUnitGroupDto[]>([]);
  const [categories, setCategories] = useState<FleetUnitCategoryDto[]>([]);
  const [foreignUnits, setForeignUnits] = useState<FleetForeignUnitTransferDto[]>([]);
  const [shifts, setShifts] = useState<FleetTeamShiftLogDto[]>([]);

  const [loading, setLoading] = useState<boolean>(true);
  const [actionLoading, setActionLoading] = useState<boolean>(false);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [activeTab, setActiveTab] = useState<FleetTeamCrewTab>('teams');

  const [teamSearch, setTeamSearch] = useState<string>('');
  const [teamStatusFilter, setTeamStatusFilter] = useState<string>('ALL');

  const [isTeamModalOpen, setIsTeamModalOpen] = useState<boolean>(false);
  const [isShiftModalOpen, setIsShiftModalOpen] = useState<boolean>(false);
  const [isStatusModalOpen, setIsStatusModalOpen] = useState<boolean>(false);
  const [isForeignModalOpen, setIsForeignModalOpen] = useState<boolean>(false);

  const [teamForm, setTeamForm] = useState<CreateOrUpdateFleetTeamCrewRequest>(initialTeamForm);
  const [shiftForm, setShiftForm] = useState<RegisterShiftLogRequest>(initialShiftForm);
  const [reassignForm, setReassignForm] = useState<ModifyAssignedUnitOrOperatorRequest>(initialReassignForm);
  const [statusForm, setStatusForm] = useState<CreateOrUpdateUnitStatusRequest>(initialStatusForm);
  const [foreignForm, setForeignForm] = useState<CreateOrUpdateForeignUnitRequest>(initialForeignForm);

  return {
    summary,
    setSummary,
    teams,
    setTeams,
    statuses,
    setStatuses,
    transitions,
    setTransitions,
    groups,
    setGroups,
    categories,
    setCategories,
    foreignUnits,
    setForeignUnits,
    shifts,
    setShifts,
    loading,
    setLoading,
    actionLoading,
    setActionLoading,
    error,
    setError,
    actionError,
    setActionError,
    activeTab,
    setActiveTab,
    teamSearch,
    setTeamSearch,
    teamStatusFilter,
    setTeamStatusFilter,
    isTeamModalOpen,
    setIsTeamModalOpen,
    isShiftModalOpen,
    setIsShiftModalOpen,
    isStatusModalOpen,
    setIsStatusModalOpen,
    isForeignModalOpen,
    setIsForeignModalOpen,
    teamForm,
    setTeamForm,
    shiftForm,
    setShiftForm,
    reassignForm,
    setReassignForm,
    statusForm,
    setStatusForm,
    foreignForm,
    setForeignForm,
  };
};

export type FleetTeamCrewState = ReturnType<typeof useFleetTeamCrewState>;
