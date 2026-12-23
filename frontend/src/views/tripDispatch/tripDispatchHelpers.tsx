import React from 'react';
import {
  Clock,
  FileCheck,
  Truck,
  AlertTriangle,
} from 'lucide-react';
import { VortexStatusBadge } from '../../components/vortex';
import {
  TripDispatchStatusEnum,
  YardDepartureTypeEnum,
  CreateTripDispatchAuthorizationDto,
  AuthorizeTripDispatchDto,
  ReleaseTripDispatchDto,
  AddTripRouteStretchDto,
  RecordCheckpointArrivalDto,
  ReportDispatchExceptionDto,
  ResolveDispatchExceptionDto,
  RegisterYardExpressDepartureDto,
} from '../../types/modular-engine';

export const formatDateTime = (dateStr?: string | null): string => {
  if (!dateStr) return 'N/A';
  return new Date(dateStr).toLocaleString('es-MX', {
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
    hour: '2-digit',
    minute: '2-digit',
  });
};

export const getStatusBadge = (status: TripDispatchStatusEnum): React.ReactNode => {
  switch (status) {
    case TripDispatchStatusEnum.PendienteDocumentacion:
      return (
        <VortexStatusBadge status="warning">
          <Clock className="w-3 h-3 inline mr-1" /> Pendiente Documentos
        </VortexStatusBadge>
      );
    case TripDispatchStatusEnum.ListoParaDespacho:
      return (
        <VortexStatusBadge status="info">
          <FileCheck className="w-3 h-3 inline mr-1" /> Listo para Despacho
        </VortexStatusBadge>
      );
    case TripDispatchStatusEnum.DespachadoEnRuta:
      return (
        <VortexStatusBadge status="active">
          <Truck className="w-3 h-3 inline mr-1" /> En Ruta
        </VortexStatusBadge>
      );
    case TripDispatchStatusEnum.RetenidoEnCaseta:
      return (
        <VortexStatusBadge status="inactive">
          <AlertTriangle className="w-3 h-3 inline mr-1" /> Retenido Caseta
        </VortexStatusBadge>
      );
    case TripDispatchStatusEnum.Cancelado:
      return <VortexStatusBadge status="inactive">Cancelado</VortexStatusBadge>;
    default:
      return <VortexStatusBadge status="neutral">Desconocido</VortexStatusBadge>;
  }
};

export const createInitialForms = (companyId: number) => ({
  createForm: {
    companyId,
    freightOrderId: 0,
    freightOrderFolio: '',
    assignmentOrderId: 0,
    assignmentOrderFolio: '',
    driverEmployeeId: 0,
    driverFullName: '',
    tractorUnitCode: '',
    trailer1Code: '',
    routeOrigin: '',
    routeDestination: '',
    scheduledDepartureTimeUtc: new Date(Date.now() + 3600000 * 2).toISOString(),
    cartaPorteInvoiced: false,
    cartaPorteFiscalUuid: '',
    securitySealNumber1: '',
    securitySealNumber2: '',
    notes: '',
  } as CreateTripDispatchAuthorizationDto,

  authForm: {
    dispatchId: 0,
    authorizerUser: '',
    approved: true,
    securitySealNumber1: '',
    securitySealNumber2: '',
    notes: '',
  } as AuthorizeTripDispatchDto,

  releaseForm: {
    dispatchId: 0,
    gateOfficerUser: '',
    departureOdometerKm: 0,
    securitySealVerified: '',
    notes: '',
  } as ReleaseTripDispatchDto,

  stretchForm: {
    dispatchAuthorizationId: 0,
    dispatchFolio: '',
    stretchOrder: 1,
    originLocationName: '',
    destinationLocationName: '',
    distanceKm: 0,
    estimatedHours: 0,
    isTollHighway: true,
    isCriticalRiskRoute: false,
  } as AddTripRouteStretchDto,

  checkpointForm: {
    stretchLogId: 0,
    arrivalTimeUtc: new Date().toISOString(),
    checkpointComments: '',
    reportedByUser: '',
  } as RecordCheckpointArrivalDto,

  exceptionForm: {
    companyId,
    dispatchAuthorizationId: 0,
    dispatchFolio: '',
    exceptionReasonCode: '',
    description: '',
    delayMinutes: 0,
    reportedByUser: '',
  } as ReportDispatchExceptionDto,

  resolveForm: {
    exceptionId: 0,
    resolutionNotes: '',
    resolvedByUser: '',
  } as ResolveDispatchExceptionDto,

  expressForm: {
    companyId,
    dispatchAuthorizationId: 0,
    dispatchFolio: '',
    departureType: YardDepartureTypeEnum.SalidaExpressPatio,
    tractorUnitCode: '',
    trailerCode: '',
    driverEmployeeId: 0,
    driverFullName: '',
    departureOdometerKm: 0,
    securitySealNumber: '',
    gateOfficerUser: '',
    yardGateLocationCode: '',
  } as RegisterYardExpressDepartureDto,
});
