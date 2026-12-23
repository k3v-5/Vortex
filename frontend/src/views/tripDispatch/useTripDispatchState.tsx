import React, { useState, useEffect } from 'react';
import { api, getActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  TripDispatchAuthorizationDto,
  CreateTripDispatchAuthorizationDto,
  AuthorizeTripDispatchDto,
  ReleaseTripDispatchDto,
  DispatchDocumentRequirementDto,
  TripRouteStretchLogDto,
  AddTripRouteStretchDto,
  RecordCheckpointArrivalDto,
  TripDispatchExceptionDto,
  ReportDispatchExceptionDto,
  ResolveDispatchExceptionDto,
  YardExpressDepartureDto,
  RegisterYardExpressDepartureDto,
  TripDispatchSummaryDto,
} from '../../types/modular-engine';
import {
  createInitialForms,
  formatDateTime,
  getStatusBadge,
} from './tripDispatchHelpers';

export function useTripDispatchState(initialCompanyId: number = getActiveCompanyId()) {
  const { user } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId);

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  const [activeTab, setActiveTab] = useState<
    'control' | 'advanced' | 'documents' | 'express' | 'audit' | 'exceptions'
  >('control');

  const [loading, setLoading] = useState<boolean>(false);
  const [feedbackMessage, setFeedbackMessage] = useState<{
    type: 'success' | 'error';
    text: string;
  } | null>(null);

  const [summary, setSummary] = useState<TripDispatchSummaryDto | null>(null);
  const [dispatches, setDispatches] = useState<TripDispatchAuthorizationDto[]>([]);
  const [requirements, setRequirements] = useState<DispatchDocumentRequirementDto[]>([]);
  const [expressDepartures, setExpressDepartures] = useState<YardExpressDepartureDto[]>([]);
  const [exceptions, setExceptions] = useState<TripDispatchExceptionDto[]>([]);

  const [showCreateModal, setShowCreateModal] = useState<boolean>(false);
  const [showAuthorizeModal, setShowAuthorizeModal] = useState<boolean>(false);
  const [showReleaseModal, setShowReleaseModal] = useState<boolean>(false);
  const [showStretchModal, setShowStretchModal] = useState<boolean>(false);
  const [showCheckpointModal, setShowCheckpointModal] = useState<boolean>(false);
  const [showExceptionModal, setShowExceptionModal] = useState<boolean>(false);
  const [showResolveModal, setShowResolveModal] = useState<boolean>(false);
  const [showExpressModal, setShowExpressModal] = useState<boolean>(false);
  const [showDetailModal, setShowDetailModal] = useState<boolean>(false);

  const [selectedDispatch, setSelectedDispatch] = useState<TripDispatchAuthorizationDto | null>(null);
  const [selectedStretch, setSelectedStretch] = useState<TripRouteStretchLogDto | null>(null);
  const [selectedException, setSelectedException] = useState<TripDispatchExceptionDto | null>(null);

  const initialForms = createInitialForms(selectedCompanyId);
  const [createForm, setCreateForm] = useState<CreateTripDispatchAuthorizationDto>(initialForms.createForm);
  const [authForm, setAuthForm] = useState<AuthorizeTripDispatchDto>(initialForms.authForm);
  const [releaseForm, setReleaseForm] = useState<ReleaseTripDispatchDto>(initialForms.releaseForm);
  const [stretchForm, setStretchForm] = useState<AddTripRouteStretchDto>(initialForms.stretchForm);
  const [checkpointForm, setCheckpointForm] = useState<RecordCheckpointArrivalDto>(initialForms.checkpointForm);
  const [exceptionForm, setExceptionForm] = useState<ReportDispatchExceptionDto>(initialForms.exceptionForm);
  const [resolveForm, setResolveForm] = useState<ResolveDispatchExceptionDto>(initialForms.resolveForm);
  const [expressForm, setExpressForm] = useState<RegisterYardExpressDepartureDto>(initialForms.expressForm);

  const loadData = async () => {
    setLoading(true);
    try {
      const [sumRes, dispRes, reqRes, expRes, excRes] = await Promise.all([
        api.getTripDispatchSummary(selectedCompanyId),
        api.getTripDispatches(selectedCompanyId),
        api.getDispatchDocumentRequirements(selectedCompanyId),
        api.getYardExpressDepartures(selectedCompanyId),
        api.getTripDispatchExceptions(selectedCompanyId),
      ]);
      setSummary(sumRes);
      setDispatches(dispRes);
      setRequirements(reqRes);
      setExpressDepartures(expRes);
      setExceptions(excRes);
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: err?.message || 'Error al cargar datos de despacho.',
      });
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
    setCreateForm((prev: CreateTripDispatchAuthorizationDto) => ({ ...prev, companyId: selectedCompanyId }));
    setExceptionForm((prev: ReportDispatchExceptionDto) => ({ ...prev, companyId: selectedCompanyId }));
    setExpressForm((prev: RegisterYardExpressDepartureDto) => ({ ...prev, companyId: selectedCompanyId }));
  }, [selectedCompanyId]);

  const handleCreateDispatch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.createTripDispatch(createForm);
      setFeedbackMessage({
        type: 'success',
        text: `Despacho ${res.dispatchFolio} creado exitosamente con firma digital Control.`,
      });
      setShowCreateModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err?.message || 'Error al crear despacho.' });
    }
  };

  const handleAuthorizeDispatch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.authorizeTripDispatch(authForm);
      setFeedbackMessage({
        type: 'success',
        text: `Despacho ${res.dispatchFolio} autorizado con firma Control.`,
      });
      setShowAuthorizeModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err?.message || 'Error al autorizar despacho.' });
    }
  };

  const handleReleaseDispatch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.releaseTripDispatchAtGate(releaseForm);
      setFeedbackMessage({
        type: 'success',
        text: `Despacho ${res.dispatchFolio} liberado en caseta. ¡Buen viaje!`,
      });
      setShowReleaseModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: err?.message || 'Error al liberar despacho en caseta.',
      });
    }
  };

  const handleAddStretch = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.addTripRouteStretch(stretchForm);
      setFeedbackMessage({ type: 'success', text: 'Tramo de ruta registrado exitosamente.' });
      setShowStretchModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err?.message || 'Error al agregar tramo.' });
    }
  };

  const handleRecordCheckpoint = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.recordCheckpointArrival(checkpointForm);
      setFeedbackMessage({
        type: 'success',
        text: 'Llegada a punto de control / caseta registrada.',
      });
      setShowCheckpointModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err?.message || 'Error al registrar checkpoint.' });
    }
  };

  const handleReportException = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.reportTripDispatchException({ ...exceptionForm, companyId: selectedCompanyId });
      setFeedbackMessage({
        type: 'success',
        text: 'Incidencia de despacho reportada al centro de control.',
      });
      setShowExceptionModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err?.message || 'Error al reportar excepción.' });
    }
  };

  const handleResolveException = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await api.resolveTripDispatchException(resolveForm);
      setFeedbackMessage({ type: 'success', text: 'Excepción resuelta satisfactoriamente.' });
      setShowResolveModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({ type: 'error', text: err?.message || 'Error al resolver excepción.' });
    }
  };

  const handleRegisterExpress = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      const res = await api.registerYardExpressDeparture({
        ...expressForm,
        companyId: selectedCompanyId,
      });
      setFeedbackMessage({
        type: 'success',
        text: `Salida Express ${res.departureFolio} registrada con éxito.`,
      });
      setShowExpressModal(false);
      await loadData();
    } catch (err: any) {
      setFeedbackMessage({
        type: 'error',
        text: err?.message || 'Error al registrar salida express.',
      });
    }
  };

  return {
    actorName,
    selectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    feedbackMessage,
    setFeedbackMessage,
    summary,
    dispatches,
    requirements,
    expressDepartures,
    exceptions,
    showCreateModal,
    setShowCreateModal,
    showAuthorizeModal,
    setShowAuthorizeModal,
    showReleaseModal,
    setShowReleaseModal,
    showStretchModal,
    setShowStretchModal,
    showCheckpointModal,
    setShowCheckpointModal,
    showExceptionModal,
    setShowExceptionModal,
    showResolveModal,
    setShowResolveModal,
    showExpressModal,
    setShowExpressModal,
    showDetailModal,
    setShowDetailModal,
    selectedDispatch,
    setSelectedDispatch,
    selectedStretch,
    setSelectedStretch,
    selectedException,
    setSelectedException,
    createForm,
    setCreateForm,
    authForm,
    setAuthForm,
    releaseForm,
    setReleaseForm,
    stretchForm,
    setStretchForm,
    checkpointForm,
    setCheckpointForm,
    exceptionForm,
    setExceptionForm,
    resolveForm,
    setResolveForm,
    expressForm,
    setExpressForm,
    loadData,
    formatDateTime,
    getStatusBadge,
    handleCreateDispatch,
    handleAuthorizeDispatch,
    handleReleaseDispatch,
    handleAddStretch,
    handleRecordCheckpoint,
    handleReportException,
    handleResolveException,
    handleRegisterExpress,
  };
}
