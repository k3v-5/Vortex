import { useEffect, useState } from 'react';
import { api, getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  TripInTransitModificationDto,
  CreateTripInTransitModificationRequest,
  ReopenTripRequest,
  TripScheduleAdjustmentDto,
  CreateTripScheduleAdjustmentRequest,
  CancelRealArrivalRequest,
  TripRequiredSupplyDto,
  CreateTripRequiredSupplyRequest,
  TripSupplyDispersionDto,
  DisperseSupplyToTripRequest,
  TripMovementTypeDto,
  CreateTripMovementTypeRequest,
  TripEmptyConceptDto,
  CreateTripEmptyConceptRequest,
  TripInTransitAuditLogDto,
  ReleaseTripResourceRequest,
  TripInTransitSummaryDto,
} from '../../types/modular-engine';
import { useTripInTransitOperations } from './useTripInTransitOperations';

export type TripInTransitActiveTab =
  | 'modificaciones'
  | 'fechas'
  | 'dispersion'
  | 'catalogos'
  | 'unidades'
  | 'bitacora';

export function useTripInTransitAuditState(initialCompanyId: number = getActiveCompanyId()) {
  const { user } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<TripInTransitActiveTab>('modificaciones');
  const [loading, setLoading] = useState<boolean>(false);
  const [feedback, setFeedback] = useState<{ type: 'success' | 'error'; message: string } | null>(null);

  const [summary, setSummary] = useState<TripInTransitSummaryDto | null>(null);
  const [modifications, setModifications] = useState<TripInTransitModificationDto[]>([]);
  const [schedules, setSchedules] = useState<TripScheduleAdjustmentDto[]>([]);
  const [supplies, setSupplies] = useState<TripRequiredSupplyDto[]>([]);
  const [dispersions, setDispersions] = useState<TripSupplyDispersionDto[]>([]);
  const [movementTypes, setMovementTypes] = useState<TripMovementTypeDto[]>([]);
  const [emptyConcepts, setEmptyConcepts] = useState<TripEmptyConceptDto[]>([]);
  const [auditLogs, setAuditLogs] = useState<TripInTransitAuditLogDto[]>([]);

  const [isModModalOpen, setIsModModalOpen] = useState<boolean>(false);
  const [isAuthModalOpen, setIsAuthModalOpen] = useState<boolean>(false);
  const [selectedModForAuth, setSelectedModForAuth] = useState<TripInTransitModificationDto | null>(null);
  const [authReason, setAuthReason] = useState<string>('');

  const [isReopenModalOpen, setIsReopenModalOpen] = useState<boolean>(false);
  const [isScheduleModalOpen, setIsScheduleModalOpen] = useState<boolean>(false);
  const [isCancelArrivalModalOpen, setIsCancelArrivalModalOpen] = useState<boolean>(false);
  const [isDispersionModalOpen, setIsDispersionModalOpen] = useState<boolean>(false);
  const [isSupplyModalOpen, setIsSupplyModalOpen] = useState<boolean>(false);
  const [isMovementModalOpen, setIsMovementModalOpen] = useState<boolean>(false);
  const [isEmptyConceptModalOpen, setIsEmptyConceptModalOpen] = useState<boolean>(false);
  const [isReleaseModalOpen, setIsReleaseModalOpen] = useState<boolean>(false);
  const [isBitacoraViewerOpen, setIsBitacoraViewerOpen] = useState<boolean>(false);
  const [selectedWaybillForViewer, setSelectedWaybillForViewer] = useState<string>('');

  const [modForm, setModForm] = useState<CreateTripInTransitModificationRequest>({
    companyId: selectedCompanyId,
    tripAssignmentId: 0,
    waybillNumber: '',
    previousTractorCode: '',
    previousTrailerCode: '',
    previousOperatorName: '',
    previousRouteName: '',
    newTractorCode: '',
    newTrailerCode: '',
    newOperatorName: '',
    newRouteName: '',
    modificationType: 'TRACTOR_SWAP',
    reason: '',
    hasCustomsClearance: false,
    isUnderActiveGpsEscort: false,
  });

  const [reopenForm, setReopenForm] = useState<ReopenTripRequest>({
    tripAssignmentId: 0,
    waybillNumber: '',
    daysSinceCompletion: 0,
    isSettledOrInvoiced: false,
    reason: '',
    performedBy: actorName,
  });

  const [scheduleForm, setScheduleForm] = useState<CreateTripScheduleAdjustmentRequest>({
    companyId: selectedCompanyId,
    tripAssignmentId: 0,
    waybillNumber: '',
    scheduleEventType: 'DESTINATION_ARRIVAL',
    adjustedDateTimeUtc: new Date().toISOString(),
    adjustmentLocationType: 'IN_TRANSIT',
    justification: '',
    delayReasonCode: 'TRAFFIC',
    clientNotified: false,
  });

  const [cancelArrivalForm, setCancelArrivalForm] = useState<CancelRealArrivalRequest>({
    tripAssignmentId: 0,
    waybillNumber: '',
    reason: '',
    performedBy: actorName,
  });

  const [dispersionForm, setDispersionForm] = useState<DisperseSupplyToTripRequest>({
    companyId: selectedCompanyId,
    tripAssignmentId: 0,
    waybillNumber: '',
    requiredSupplyId: 0,
    supplyName: '',
    dispersedQuantity: 1,
    unitOfMeasure: 'PZA',
    dispersedBy: actorName,
  });

  const [supplyForm, setSupplyForm] = useState<CreateTripRequiredSupplyRequest>({
    companyId: selectedCompanyId,
    itemCode: '',
    itemName: '',
    defaultRequiredQuantity: 1,
    unitOfMeasure: 'PZA',
    itemCategory: 'SECURITY_SEAL',
    requiresSerialNumberAudit: false,
  });

  const [movementForm, setMovementForm] = useState<CreateTripMovementTypeRequest>({
    companyId: selectedCompanyId,
    movementCode: '',
    description: '',
    operatorRateAmount: 0,
    isLoaded: true,
    requiresCustomerOrder: false,
  });

  const [emptyConceptForm, setEmptyConceptForm] = useState<CreateTripEmptyConceptRequest>({
    companyId: selectedCompanyId,
    conceptCode: '',
    description: '',
    isPayableToDriver: true,
    isBillableToCustomer: false,
    defaultRate: 0,
  });

  const [releaseForm, setReleaseForm] = useState<ReleaseTripResourceRequest>({
    companyId: selectedCompanyId,
    tripAssignmentId: 0,
    waybillNumber: '',
    resourceType: 'TRACTOR',
    resourceId: 0,
    resourceCode: '',
    reason: '',
    performedBy: actorName,
  });

  const loadData = async (companyId: number) => {
    setLoading(true);
    try {
      const [sumRes, modsRes, schedRes, supRes, dispRes, movRes, empRes] = await Promise.all([
        api.tripTransitAudit.getSummary(companyId),
        api.tripTransitAudit.getModifications({ companyId }),
        api.tripTransitAudit.getSchedules({ companyId }),
        api.tripTransitAudit.getSupplies(companyId),
        api.tripTransitAudit.getDispersions({ companyId }),
        api.tripTransitAudit.getMovementTypes(companyId),
        api.tripTransitAudit.getEmptyConcepts(companyId),
      ]);

      if (sumRes) setSummary(sumRes);
      setModifications(modsRes || []);
      setSchedules(schedRes || []);
      setSupplies(supRes || []);
      setDispersions(dispRes || []);
      setMovementTypes(movRes || []);
      setEmptyConcepts(empRes || []);

      if (modsRes && modsRes.length > 0) {
        const logs = await api.tripTransitAudit.getAuditLogs(companyId, modsRes[0].tripAssignmentId);
        setAuditLogs(logs || []);
      }
    } catch (err: any) {
      setFeedback({ type: 'error', message: err?.message || 'Error al sincronizar datos de auditoría de tránsito.' });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData(selectedCompanyId);
    setModForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setScheduleForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setDispersionForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setSupplyForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setMovementForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setEmptyConceptForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
    setReleaseForm((prev) => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  const operations = useTripInTransitOperations({
    actorName,
    selectedCompanyId,
    modForm,
    selectedModForAuth,
    authReason,
    reopenForm,
    scheduleForm,
    cancelArrivalForm,
    dispersionForm,
    supplyForm,
    movementForm,
    emptyConceptForm,
    releaseForm,
    setLoading,
    setFeedback,
    setIsModModalOpen,
    setIsAuthModalOpen,
    setSelectedModForAuth,
    setAuthReason,
    setIsReopenModalOpen,
    setIsScheduleModalOpen,
    setIsCancelArrivalModalOpen,
    setIsDispersionModalOpen,
    setIsSupplyModalOpen,
    setIsMovementModalOpen,
    setIsEmptyConceptModalOpen,
    setIsReleaseModalOpen,
    loadData,
  });

  return {
    actorName,
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    feedback,
    setFeedback,
    summary,
    modifications,
    schedules,
    supplies,
    dispersions,
    movementTypes,
    emptyConcepts,
    auditLogs,
    loadData,

    isModModalOpen,
    setIsModModalOpen,
    isAuthModalOpen,
    setIsAuthModalOpen,
    selectedModForAuth,
    setSelectedModForAuth,
    authReason,
    setAuthReason,
    isReopenModalOpen,
    setIsReopenModalOpen,
    isScheduleModalOpen,
    setIsScheduleModalOpen,
    isCancelArrivalModalOpen,
    setIsCancelArrivalModalOpen,
    isDispersionModalOpen,
    setIsDispersionModalOpen,
    isSupplyModalOpen,
    setIsSupplyModalOpen,
    isMovementModalOpen,
    setIsMovementModalOpen,
    isEmptyConceptModalOpen,
    setIsEmptyConceptModalOpen,
    isReleaseModalOpen,
    setIsReleaseModalOpen,
    isBitacoraViewerOpen,
    setIsBitacoraViewerOpen,
    selectedWaybillForViewer,
    setSelectedWaybillForViewer,

    modForm,
    setModForm,
    reopenForm,
    setReopenForm,
    scheduleForm,
    setScheduleForm,
    cancelArrivalForm,
    setCancelArrivalForm,
    dispersionForm,
    setDispersionForm,
    supplyForm,
    setSupplyForm,
    movementForm,
    setMovementForm,
    emptyConceptForm,
    setEmptyConceptForm,
    releaseForm,
    setReleaseForm,

    ...operations,
  };
}
