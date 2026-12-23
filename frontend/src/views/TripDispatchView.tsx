import React from 'react';
import {
  Truck,
  FileText,
  ShieldCheck,
  AlertTriangle,
  Plus,
  RefreshCw,
  Send,
  Compass,
  CheckCircle,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs, useVortexI18n,
} from '../components/vortex';

import {
  CreateTripDispatchAuthorizationDto,
  RegisterYardExpressDepartureDto,
  ReportDispatchExceptionDto,
  AddTripRouteStretchDto,
} from '../types/modular-engine';

import { useTripDispatchState } from './tripDispatch/useTripDispatchState';
import { TripDispatchSummaryCards } from './tripDispatch/TripDispatchSummaryCards';
import { TripDispatchControlTable } from './tripDispatch/TripDispatchControlTable';
import { TripDispatchAdvancedTab } from './tripDispatch/TripDispatchAdvancedTab';
import { TripDispatchDocumentsTab } from './tripDispatch/TripDispatchDocumentsTab';
import { TripDispatchExpressTab } from './tripDispatch/TripDispatchExpressTab';
import { TripDispatchExceptionsTab } from './tripDispatch/TripDispatchExceptionsTab';
import { TripDispatchAuditTab } from './tripDispatch/TripDispatchAuditTab';
import { TripDispatchCoreModals } from './tripDispatch/TripDispatchCoreModals';
import { TripDispatchRouteModals } from './tripDispatch/TripDispatchRouteModals';
import { TripDispatchExceptionModals } from './tripDispatch/TripDispatchExceptionModals';

export interface TripDispatchViewProps {
  companyId?: number;
}

export const TripDispatchView: React.FC<TripDispatchViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const {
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
  } = useTripDispatchState(initialCompanyId);

  return (
    <VortexBlockShell
      blockId="blk-tripdispatch"
      code="FLT-26"
      title={t('Despacho Operativo & Bitácoras de Tráfico')}
      subtitle="Operaciones de Flota · Mesa de Control de Salidas, Validación de Carta Porte CFDI 4.0, Sellos ISO 17712 y Salidas Express"
      businessRulesKey="Fleet.TripDispatch"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4 bg-[var(--vtx-bgSurface)] p-5 rounded-xl border border-[var(--vtx-borderDefault)] shadow-sm">
          <div className="flex items-center gap-2">
            <div className="p-2 bg-[var(--vtx-accentPrimary)] rounded-lg text-[var(--vtx-accentPrimaryFg)]">
              <Truck className="w-6 h-6" />
            </div>
            <div>
              <h1 className="text-2xl font-bold text-[var(--vtx-textPrimary)]">
                
                {t('Despacho Operativo & Bitácoras de Tráfico')}
              </h1>
              <p className="text-sm text-[var(--vtx-textMuted)]">
                Mesa de control de salidas, validación de Carta Porte CFDI 4.0, sellos ISO 17712 y salidas express
              </p>
            </div>
          </div>

          <div className="flex items-center gap-3">
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              disabled={loading}
            >
              <RefreshCw className={`w-4 h-4 mr-1 inline ${loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>

            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => {
                setCreateForm((prev: CreateTripDispatchAuthorizationDto) => ({
                  ...prev,
                  companyId: selectedCompanyId,
                }));
                setShowCreateModal(true);
              }}
            >
              <Plus className="w-4 h-4 mr-1 inline" />
              Nuevo Despacho
            </VortexButton>
          </div>
        </div>

        {feedbackMessage && (
          <div
            className={`p-4 rounded-xl border flex items-center justify-between ${
              feedbackMessage.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            <div className="flex items-center gap-2">
              {feedbackMessage.type === 'success' ? (
                <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              ) : (
                <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              )}
              <span className="text-sm font-medium">{feedbackMessage.text}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => setFeedbackMessage(null)}>
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <TripDispatchSummaryCards summary={summary} />

        <VortexTabs
          activeTab={activeTab}
          onChange={(id) => setActiveTab(id as any)}
          tabs={[
            { id: 'control', label: 'Mesa de Despacho Operativo', icon: Truck },
            { id: 'advanced', label: 'Despacho Avanzado SAT & Carta Porte', icon: ShieldCheck },
            { id: 'documents', label: `Expediente Documental (${requirements.length})`, icon: FileText },
            { id: 'express', label: `Salidas Express de Patio (${expressDepartures.length})`, icon: Send },
            { id: 'exceptions', label: `Excepciones e Incidencias (${exceptions.length})`, icon: AlertTriangle },
            { id: 'audit', label: 'Auditoría de Salidas & Tramos', icon: Compass },
          ]}
        />

        {activeTab === 'control' && (
          <TripDispatchControlTable
            dispatches={dispatches}
            onViewDetail={(item) => {
              setSelectedDispatch(item);
              setShowDetailModal(true);
            }}
            onAuthorize={(item) => {
              setSelectedDispatch(item);
              setAuthForm({
                dispatchId: item.id,
                authorizerUser: actorName,
                approved: true,
                securitySealNumber1: item.securitySealNumber1 || '',
                securitySealNumber2: item.securitySealNumber2 || '',
                notes: '',
              });
              setShowAuthorizeModal(true);
            }}
            onRelease={(item) => {
              setSelectedDispatch(item);
              setReleaseForm({
                dispatchId: item.id,
                gateOfficerUser: actorName,
                departureOdometerKm: 0,
                securitySealVerified: item.securitySealNumber1 || '',
                notes: '',
              });
              setShowReleaseModal(true);
            }}
            getStatusBadge={getStatusBadge}
            formatDateTime={formatDateTime}
          />
        )}

        {activeTab === 'advanced' && (
          <TripDispatchAdvancedTab
            dispatches={dispatches}
            getStatusBadge={getStatusBadge}
          />
        )}

        {activeTab === 'documents' && (
          <TripDispatchDocumentsTab requirements={requirements} />
        )}

        {activeTab === 'express' && (
          <TripDispatchExpressTab
            expressDepartures={expressDepartures}
            onNewExpress={() => {
              setExpressForm((prev: RegisterYardExpressDepartureDto) => ({
                ...prev,
                companyId: selectedCompanyId,
              }));
              setShowExpressModal(true);
            }}
            formatDateTime={formatDateTime}
          />
        )}

        {activeTab === 'exceptions' && (
          <TripDispatchExceptionsTab
            exceptions={exceptions}
            onReportException={() => {
              setExceptionForm((prev: ReportDispatchExceptionDto) => ({
                ...prev,
                companyId: selectedCompanyId,
              }));
              setShowExceptionModal(true);
            }}
            onResolveException={(exc) => {
              setSelectedException(exc);
              setResolveForm({
                exceptionId: exc.id,
                resolutionNotes: '',
                resolvedByUser: actorName,
              });
              setShowResolveModal(true);
            }}
          />
        )}

        {activeTab === 'audit' && (
          <TripDispatchAuditTab
            dispatches={dispatches}
            onAddStretch={(disp) => {
              setSelectedDispatch(disp);
              setStretchForm((prev: AddTripRouteStretchDto) => ({
                ...prev,
                dispatchAuthorizationId: disp.id,
                dispatchFolio: disp.dispatchFolio,
                originLocationName: disp.routeOrigin,
                destinationLocationName: disp.routeDestination,
              }));
              setShowStretchModal(true);
            }}
            onCheckpoint={(s) => {
              setSelectedStretch(s);
              setCheckpointForm({
                stretchLogId: s.id,
                arrivalTimeUtc: new Date().toISOString(),
                checkpointComments: '',
                reportedByUser: actorName,
              });
              setShowCheckpointModal(true);
            }}
            getStatusBadge={getStatusBadge}
            formatDateTime={formatDateTime}
          />
        )}

        <TripDispatchCoreModals
          showCreateModal={showCreateModal}
          onCloseCreate={() => setShowCreateModal(false)}
          createForm={createForm}
          setCreateForm={setCreateForm}
          onSubmitCreate={handleCreateDispatch}
          showAuthorizeModal={showAuthorizeModal}
          onCloseAuthorize={() => setShowAuthorizeModal(false)}
          authForm={authForm}
          setAuthForm={setAuthForm}
          onSubmitAuthorize={handleAuthorizeDispatch}
          showReleaseModal={showReleaseModal}
          onCloseRelease={() => setShowReleaseModal(false)}
          releaseForm={releaseForm}
          setReleaseForm={setReleaseForm}
          onSubmitRelease={handleReleaseDispatch}
          showDetailModal={showDetailModal}
          onCloseDetail={() => setShowDetailModal(false)}
          selectedDispatch={selectedDispatch}
        />

        <TripDispatchRouteModals
          showExpressModal={showExpressModal}
          onCloseExpress={() => setShowExpressModal(false)}
          expressForm={expressForm}
          setExpressForm={setExpressForm}
          onSubmitExpress={handleRegisterExpress}
          showStretchModal={showStretchModal}
          onCloseStretch={() => setShowStretchModal(false)}
          stretchForm={stretchForm}
          setStretchForm={setStretchForm}
          onSubmitStretch={handleAddStretch}
          showCheckpointModal={showCheckpointModal}
          onCloseCheckpoint={() => setShowCheckpointModal(false)}
          checkpointForm={checkpointForm}
          setCheckpointForm={setCheckpointForm}
          onSubmitCheckpoint={handleRecordCheckpoint}
          selectedStretch={selectedStretch}
        />

        <TripDispatchExceptionModals
          showExceptionModal={showExceptionModal}
          onCloseException={() => setShowExceptionModal(false)}
          exceptionForm={exceptionForm}
          setExceptionForm={setExceptionForm}
          onSubmitException={handleReportException}
          dispatches={dispatches}
          showResolveModal={showResolveModal}
          onCloseResolve={() => setShowResolveModal(false)}
          resolveForm={resolveForm}
          setResolveForm={setResolveForm}
          onSubmitResolve={handleResolveException}
          selectedException={selectedException}
        />
      </div>
    </VortexBlockShell>
  );
};
