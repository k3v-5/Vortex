import {
  UpdateTrafficMonitoringStatusRequest,
  RecordTripTrackingLogRequest,
  CreateTripReShipmentRequest,
  CompleteTripReShipmentRequest,
  TriggerTripAlertRequest,
  ResolveTrafficAlertRequest,
  CreateFleetEquipmentPlacementRequest,
  SubmitTripProofOfDeliveryRequest,
  AuditProofOfDeliveryRequest,
} from '../../types/modular-engine';

export const createInitialStatusForm = (companyId: number): UpdateTrafficMonitoringStatusRequest => ({
  id: 0,
  companyId,
  currentStatus: 'EN_RUTA',
  delayMinutes: 0,
  lastReportLocation: '',
  progressPercent: 0,
  isPanicTriggered: false,
});

export const createInitialLogForm = (companyId: number): RecordTripTrackingLogRequest => ({
  companyId,
  tripFolio: '',
  assignmentOrderId: 0,
  unitCode: '',
  operatorName: '',
  checkpointName: '',
  eventType: 'CHECKPOINT_PASO',
  odometerKm: 0,
  speedKmh: 0,
  fuelLevelPercent: 0,
  comments: '',
  severityLevel: 'NORMAL',
  reportedBySource: '',
});

export const createInitialReShipmentForm = (
  companyId: number,
  actorName: string
): CreateTripReShipmentRequest => ({
  companyId,
  folio: '',
  originalAssignmentOrderId: 0,
  originalTripFolio: '',
  newAssignmentOrderId: undefined,
  newTripFolio: '',
  originUnitCode: '',
  targetUnitCode: '',
  transferTerminal: '',
  transferReason: '',
  authorizedBy: actorName,
  scheduledTransferUtc: new Date().toISOString(),
  transferredPalletsCount: 0,
  transferredWeightTons: 0,
});

export const createInitialCompleteForm = (
  companyId: number
): CompleteTripReShipmentRequest => ({
  id: 0,
  companyId,
  newAssignmentOrderId: undefined,
  newTripFolio: '',
  completedByNotes: '',
});

export const createInitialAlertForm = (companyId: number): TriggerTripAlertRequest => ({
  companyId,
  alertCode: '',
  tripFolio: '',
  unitCode: '',
  alertCategory: 'DESVIO_RUTA',
  alertSeverity: 'ALTA',
  description: '',
  location: '',
});

export const createInitialResolveForm = (
  companyId: number,
  actorName: string
): ResolveTrafficAlertRequest => ({
  id: 0,
  companyId,
  resolvedBy: actorName,
  resolutionNotes: '',
});

export const createInitialPlacementForm = (
  companyId: number
): CreateFleetEquipmentPlacementRequest => ({
  companyId,
  placementFolio: '',
  customerId: 0,
  customerName: '',
  originLocationId: undefined,
  originLocationName: '',
  destinationLocationName: '',
  unitCode: '',
  trailerCode: '',
  placementDateUtc: new Date().toISOString(),
  targetLoadingDateUtc: new Date(Date.now() + 6 * 3600000).toISOString(),
  tariffAmount: 0,
  currency: 'MXN',
  observations: '',
});

export const createInitialPodForm = (
  companyId: number
): SubmitTripProofOfDeliveryRequest => ({
  companyId,
  tripFolio: '',
  assignmentOrderId: 0,
  waybillFolio: '',
  documentType: 'POD',
  receivedByName: '',
  receivedDateUtc: new Date().toISOString(),
  fileStorageUri: '',
  fileSizeBytes: 0,
  isSignedPod: true,
  hasStamp: true,
});

export const createInitialAuditForm = (
  companyId: number,
  actorName: string
): AuditProofOfDeliveryRequest => ({
  id: 0,
  companyId,
  validationStatus: 'APROBADO',
  auditedBy: actorName,
  auditNotes: '',
});
