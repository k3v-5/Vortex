import { useEffect, useState } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import {
  TripMasterLogDto,
  TripLogisticsTrackingRecordDto,
  CargoLashingAssignmentDto,
  TripEmptyLegRecordDto,
  TripFuelConciliationRecordDto,
  TripLogisticsSummaryDto,
  CreateTripMasterLogRequest,
  CreateTripTrackingRecordRequest,
  CreateCargoLashingAssignmentRequest,
  CreateTripEmptyLegRequest,
  CreateTripFuelConciliationRequest,
  CreateTripCancellationRequest,
} from '../../types/modular-engine';

export type TripLogisticsActiveTab =
  | 'masterLogs'
  | 'trackingRecords'
  | 'lashingAssignments'
  | 'emptyLegs'
  | 'fuelConciliations';

export function useTripLogisticsState(initialCompanyId: number = getActiveCompanyId()) {
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  const [summary, setSummary] = useState<TripLogisticsSummaryDto | null>(null);
  const [masterLogs, setMasterLogs] = useState<TripMasterLogDto[]>([]);
  const [trackingRecords, setTrackingRecords] = useState<TripLogisticsTrackingRecordDto[]>([]);
  const [lashingAssignments, setLashingAssignments] = useState<CargoLashingAssignmentDto[]>([]);
  const [emptyLegs, setEmptyLegs] = useState<TripEmptyLegRecordDto[]>([]);
  const [fuelConciliations, setFuelConciliations] = useState<TripFuelConciliationRecordDto[]>([]);
  const [isLoading, setIsLoading] = useState<boolean>(true);
  const [error, setError] = useState<string | null>(null);
  const [actionError, setActionError] = useState<string | null>(null);
  const [actionErrorStatus, setActionErrorStatus] = useState<number | null>(null);
  const [masterLogFieldErrors, setMasterLogFieldErrors] = useState<Record<string, string>>({});

  const [activeTab, setActiveTab] = useState<TripLogisticsActiveTab>('masterLogs');
  const [filterQuery, setFilterQuery] = useState<string>('');

  const [isMasterLogModalOpen, setIsMasterLogModalOpen] = useState<boolean>(false);
  const [isTrackingModalOpen, setIsTrackingModalOpen] = useState<boolean>(false);
  const [isLashingModalOpen, setIsLashingModalOpen] = useState<boolean>(false);
  const [isEmptyLegModalOpen, setIsEmptyLegModalOpen] = useState<boolean>(false);
  const [isFuelModalOpen, setIsFuelModalOpen] = useState<boolean>(false);
  const [isCancelModalOpen, setIsCancelModalOpen] = useState<boolean>(false);

  const [masterLogForm, setMasterLogForm] = useState<CreateTripMasterLogRequest>({
    folio: '',
    series: 'BIT',
    assignmentOrderId: 0,
    unitId: 0,
    unitEconomicNumber: '',
    trailer1Number: '',
    primaryOperatorId: 0,
    primaryOperatorName: '',
    teamOperatorName: '',
    isTeamCrew: false,
    tripType: 'CARGADO',
    movementType: 'FORANEO',
    corridor: '',
    originTerminal: '',
    destinationTerminal: '',
    scheduledDepartureUtc: new Date().toISOString(),
    scheduledArrivalUtc: new Date(Date.now() + 86400000).toISOString(),
    estimatedTotalKm: 0,
    estimatedFuelLiters: 0,
    operatorAdvanceAmount: 0,
    notes: '',
  });

  const [trackingForm, setTrackingForm] = useState<CreateTripTrackingRecordRequest>({
    tripMasterLogId: 0,
    assignmentOrderId: 0,
    folioBitacora: '',
    unitId: 0,
    currentLocation: '',
    odometerKm: 0,
    status: 'EN_TRANSITO',
    subStatus: 'AUTOPISTA',
    eventTimestampUtc: new Date().toISOString(),
    delayMinutes: 0,
    delayCauseDescription: '',
    isCriticalTracking: false,
    hasRestPeriod: false,
    observations: '',
  });

  const [lashingForm, setLashingForm] = useState<CreateCargoLashingAssignmentRequest>({
    tripMasterLogId: 0,
    assignmentOrderId: 0,
    workerId: 0,
    workerName: '',
    lashingDateUtc: new Date().toISOString(),
    shiftType: 'DIURNO',
    daytimeHours: 0,
    nighttimeHours: 0,
    mealAllowanceIncluded: false,
    isForeignLashing: false,
    isHoliday: false,
    laborCost: 0,
    notes: '',
  });

  const [emptyLegForm, setEmptyLegForm] = useState<CreateTripEmptyLegRequest>({
    tripMasterLogId: 0,
    assignmentOrderId: 0,
    reasonConcept: '',
    originCity: '',
    destinationCity: '',
    authorizedKm: 0,
    actualKm: 0,
    authorizedFuelLiters: 0,
    justificationNotes: '',
  });

  const [fuelForm, setFuelForm] = useState<CreateTripFuelConciliationRequest>({
    tripMasterLogId: 0,
    assignmentOrderId: 0,
    fuelVoucherFolio: '',
    gasStationName: '',
    fuelDateUtc: new Date().toISOString(),
    liters: 0,
    pricePerLiter: 0,
    totalAmount: 0,
    odometerAtRefuel: 0,
    notes: '',
  });

  const [cancelForm, setCancelForm] = useState<CreateTripCancellationRequest>({
    tripMasterLogId: 0,
    assignmentOrderId: 0,
    cancellationReason: '',
    detailedComments: '',
    cancellationDateUtc: new Date().toISOString(),
    penaltyAmount: 0,
    isCustomerPenalized: false,
  });

  const loadData = async () => {
    setIsLoading(true);
    try {
      const [sum, mLogs, tRecs, lAssigns, eLegs, fConcils] = await Promise.all([
        api.tripLogistics.getSummary(),
        api.tripLogistics.getMasterLogs(),
        api.tripLogistics.getTrackingRecords(),
        api.tripLogistics.getLashingAssignments(),
        api.tripLogistics.getEmptyLegs(),
        api.tripLogistics.getFuelConciliations(),
      ]);

      if (sum) setSummary(sum);
      setMasterLogs(mLogs || []);
      setTrackingRecords(tRecs || []);
      setLashingAssignments(lAssigns || []);
      setEmptyLegs(eLegs || []);
      setFuelConciliations(fConcils || []);
    } catch (err: any) {
      setError(err?.message || 'Error cargando datos de bitácoras');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    loadData();
  }, [selectedCompanyId]);

  const clearMasterLogFieldError = (field: string) => {
    setMasterLogFieldErrors((prev) => {
      if (!prev[field]) return prev;
      const next = { ...prev };
      delete next[field];
      return next;
    });
  };

  const resetMasterLogForm = () => {
    setMasterLogForm({
      folio: '',
      series: 'BIT',
      assignmentOrderId: 0,
      unitId: 0,
      unitEconomicNumber: '',
      trailer1Id: null,
      trailer1Number: '',
      primaryOperatorId: 0,
      primaryOperatorName: '',
      teamOperatorId: null,
      teamOperatorName: '',
      isTeamCrew: false,
      tripType: 'CARGADO',
      movementType: 'FORANEO',
      corridor: '',
      originTerminal: '',
      destinationTerminal: '',
      scheduledDepartureUtc: new Date().toISOString(),
      scheduledArrivalUtc: new Date(Date.now() + 86400000).toISOString(),
      estimatedTotalKm: 0,
      estimatedFuelLiters: 0,
      operatorAdvanceAmount: 0,
      notes: '',
    });
    setMasterLogFieldErrors({});
  };

  const handleActionFailure = (prefix: string, err: unknown) => {
    const apiErr = err as { message?: string; status?: number };
    const status = typeof apiErr?.status === 'number' ? apiErr.status : null;
    const rawMsg = apiErr?.message || String(err);
    setActionErrorStatus(status);
    setActionError(status === 400 ? rawMsg.replace(/;\s*/g, ' · ') : `${prefix}: ${rawMsg}`);
  };

  const handleCreateMasterLog = async (e: React.FormEvent) => {
    e.preventDefault();
    const fieldErrors: Record<string, string> = {};
    if (!masterLogForm.folio.trim()) {
      fieldErrors.folio = 'Captura el folio de la bitácora.';
    }
    if (!masterLogForm.unitId || masterLogForm.unitId <= 0 || !masterLogForm.unitEconomicNumber.trim()) {
      fieldErrors.unitId = 'Selecciona una unidad tractocamión del catálogo (F2).';
    }
    if (!masterLogForm.primaryOperatorId || masterLogForm.primaryOperatorId <= 0 || !masterLogForm.primaryOperatorName.trim()) {
      fieldErrors.primaryOperatorId = 'Selecciona un operador titular del catálogo (F2).';
    }
    if (!masterLogForm.originTerminal.trim()) {
      fieldErrors.originTerminal = 'Captura la terminal de origen.';
    }
    if (!masterLogForm.destinationTerminal.trim()) {
      fieldErrors.destinationTerminal = 'Captura la terminal de destino.';
    }
    if (Object.keys(fieldErrors).length > 0) {
      setMasterLogFieldErrors(fieldErrors);
      setActionErrorStatus(400);
      setActionError(null);
      return;
    }

    setMasterLogFieldErrors({});
    setActionError(null);
    setActionErrorStatus(null);
    try {
      await api.tripLogistics.createMasterLog(masterLogForm);
      setIsMasterLogModalOpen(false);
      resetMasterLogForm();
      await loadData();
    } catch (err: unknown) {
      handleActionFailure('Error al registrar bitácora', err);
    }
  };

  const handleCreateTrackingRecord = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionErrorStatus(null);
    try {
      await api.tripLogistics.createTrackingRecord(trackingForm);
      setIsTrackingModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      handleActionFailure('Error al registrar punto de monitoreo', err);
    }
  };

  const handleCreateLashing = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionErrorStatus(null);
    try {
      await api.tripLogistics.createLashingAssignment(lashingForm);
      setIsLashingModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      handleActionFailure('Error al registrar amarre', err);
    }
  };

  const handleCreateEmptyLeg = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionErrorStatus(null);
    try {
      await api.tripLogistics.createEmptyLeg(emptyLegForm);
      setIsEmptyLegModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      handleActionFailure('Error al registrar tramo en vacío', err);
    }
  };

  const handleCreateFuelConciliation = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionErrorStatus(null);
    try {
      await api.tripLogistics.createFuelConciliation(fuelForm);
      setIsFuelModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      handleActionFailure('Error al registrar carga de diesel', err);
    }
  };

  const handleCreateCancellation = async (e: React.FormEvent) => {
    e.preventDefault();
    setActionError(null);
    setActionErrorStatus(null);
    try {
      await api.tripLogistics.createCancellation(cancelForm);
      setIsCancelModalOpen(false);
      await loadData();
    } catch (err: unknown) {
      handleActionFailure('Error al registrar cancelación', err);
    }
  };

  return {
    selectedCompanyId,
    setSelectedCompanyId,
    summary,
    masterLogs,
    trackingRecords,
    lashingAssignments,
    emptyLegs,
    fuelConciliations,
    isLoading,
    error,
    setError,
    actionError,
    setActionError,
    actionErrorStatus,
    setActionErrorStatus,
    masterLogFieldErrors,
    clearMasterLogFieldError,
    resetMasterLogForm,
    activeTab,
    setActiveTab,
    filterQuery,
    setFilterQuery,
    loadData,

    isMasterLogModalOpen,
    setIsMasterLogModalOpen,
    isTrackingModalOpen,
    setIsTrackingModalOpen,
    isLashingModalOpen,
    setIsLashingModalOpen,
    isEmptyLegModalOpen,
    setIsEmptyLegModalOpen,
    isFuelModalOpen,
    setIsFuelModalOpen,
    isCancelModalOpen,
    setIsCancelModalOpen,

    masterLogForm,
    setMasterLogForm,
    trackingForm,
    setTrackingForm,
    lashingForm,
    setLashingForm,
    emptyLegForm,
    setEmptyLegForm,
    fuelForm,
    setFuelForm,
    cancelForm,
    setCancelForm,

    handleCreateMasterLog,
    handleCreateTrackingRecord,
    handleCreateLashing,
    handleCreateEmptyLeg,
    handleCreateFuelConciliation,
    handleCreateCancellation,
  };
}
