import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState,
  useVortexI18n,
} from '../components/vortex';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import { getActiveCompanyId } from '../api/client';
import { CheckCircle2, X } from 'lucide-react';
import {
  useEcmTelematicsState,
  useEcmTelematicsOperations,
  EcmTelematicsSummaryCards,
  EcmTelematicsTabs,
  EcmTelematicsDownloadModals,
  EcmTelematicsEventModals,
  EcmTelematicsHardwareModals,
} from './ecmTelematicsAndGps';

interface EcmTelematicsAndGpsViewProps {
  companyId?: number;
}

export const EcmTelematicsAndGpsView: React.FC<EcmTelematicsAndGpsViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useEcmTelematicsState(companyId);
  const ops = useEcmTelematicsOperations(state);

  const {
    feedback,
    setFeedback,
    dashboard,
    downloads,
    events,
    hardwares,
    replacements,
    latestPositions,
    selectedUnitTrail,
    selectedUnitIdForTrail,
    activeTab,
    setActiveTab,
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
  } = state;

  return (
    <PermissionGuard screenKey="Fleet.EcmTelematicsAndGpsManagement">
      <VortexBlockShell
        blockId="blk-ecmtelematicsandgps"
        code="FLT-05"
        title={t('Telemetría ECM de Motor y Monitoreo GPS')}
        subtitle={t('Operaciones de Flota · Descargas Telemáticas Detroit/Cummins/Volvo, Conciliación de Odómetro, Eventos Críticos y Reposición de Hardware')}
        businessRulesKey="Fleet.EcmTelematicsAndGps"
        showBusinessRules={true}
      >
        <div className="space-y-6">
          {feedback?.type === 'error' && (
            <VortexErrorState
              title={t('Error Telemático ECM')}
              message={feedback.message}
              onRetry={ops.loadData}
            />
          )}

          {feedback?.type === 'success' && (
            <div className="p-4 rounded-xl flex items-center justify-between text-sm border bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]">
              <div className="flex items-center space-x-2">
                <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
                <span>{feedback.message}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                icon={X}
                onClick={() => setFeedback(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <EcmTelematicsSummaryCards
            dashboard={dashboard}
            downloadsCount={downloads.length}
            replacementsCount={replacements.length}
            hardwaresCount={hardwares.length}
          />

          <EcmTelematicsTabs
            activeTab={activeTab}
            onChangeTab={setActiveTab}
            filterSearch={filterSearch}
            setFilterSearch={setFilterSearch}
            downloads={downloads}
            events={events}
            hardwares={hardwares}
            replacements={replacements}
            filteredDownloads={filteredDownloads}
            filteredEvents={filteredEvents}
            filteredHardwares={filteredHardwares}
            filteredReplacements={filteredReplacements}
            latestPositions={latestPositions}
            selectedUnitTrail={selectedUnitTrail}
            selectedUnitIdForTrail={selectedUnitIdForTrail}
            onSelectUnitForTrail={ops.handleSelectUnitForTrail}
            onOpenDownloadModal={() => setShowDownloadModal(true)}
            onOpenEventModal={() => setShowEventModal(true)}
            onOpenHardwareModal={() => setShowHardwareModal(true)}
            onOpenReplacementModal={() => setShowReplacementModal(true)}
            onOpenReview={(d) => {
              setSelectedDownload(d);
              setReviewForm({
                recordId: d.id,
                decisionStatus: d.auditStatus,
                finalDeductionAmount: d.deductionAmountToDriver,
                reviewNotes: d.notes || '',
              });
              setShowReviewModal(true);
            }}
            onOpenCostAuth={(d) => {
              setSelectedDownload(d);
              setCostAuthForm({
                recordId: d.id,
                isAuthorized: true,
                authorizationNotes: 'VoBo técnico de extracción',
              });
              setShowCostAuthModal(true);
            }}
            onOpenResolveEvent={(e) => {
              setSelectedEvent(e);
              setResolveEventForm({
                eventId: e.id,
                resolutionComments: '',
              });
              setShowResolveEventModal(true);
            }}
            onUpdateHardwareStatus={ops.handleUpdateHardwareStatus}
            onOpenAuthReplacement={(r) => {
              setSelectedReplacement(r);
              setAuthReplacementForm({
                requestId: r.id,
                isApproved: true,
                rejectionOrApprovalNotes: 'Aprobado dictamen para adquisición y reposición.',
              });
              setShowAuthReplacementModal(true);
            }}
            onOpenInstallReplacement={(r) => {
              setSelectedReplacement(r);
              setConfirmInstallForm({
                requestId: r.id,
                newSerialNumber: '',
                newImei: '',
                installationNotes: '',
              });
              setShowInstallModal(true);
            }}
          />

          <EcmTelematicsDownloadModals
            showDownloadModal={showDownloadModal}
            onCloseDownloadModal={() => setShowDownloadModal(false)}
            downloadForm={downloadForm}
            setDownloadForm={setDownloadForm}
            onSubmitDownload={ops.handleCreateDownload}
            showReviewModal={showReviewModal}
            onCloseReviewModal={() => setShowReviewModal(false)}
            selectedDownload={selectedDownload}
            reviewForm={reviewForm}
            setReviewForm={setReviewForm}
            onSubmitReview={ops.handleReviewAudit}
            showCostAuthModal={showCostAuthModal}
            onCloseCostAuthModal={() => setShowCostAuthModal(false)}
            costAuthForm={costAuthForm}
            setCostAuthForm={setCostAuthForm}
            onSubmitCostAuth={ops.handleAuthorizeCost}
          />

          <EcmTelematicsEventModals
            showEventModal={showEventModal}
            onCloseEventModal={() => setShowEventModal(false)}
            eventForm={eventForm}
            setEventForm={setEventForm}
            onSubmitEvent={ops.handleLogEvent}
            showResolveEventModal={showResolveEventModal}
            onCloseResolveEventModal={() => setShowResolveEventModal(false)}
            selectedEvent={selectedEvent}
            resolveEventForm={resolveEventForm}
            setResolveEventForm={setResolveEventForm}
            onSubmitResolveEvent={ops.handleResolveEvent}
          />

          <EcmTelematicsHardwareModals
            showHardwareModal={showHardwareModal}
            onCloseHardwareModal={() => setShowHardwareModal(false)}
            hardwareForm={hardwareForm}
            setHardwareForm={setHardwareForm}
            onSubmitHardware={ops.handleCreateHardware}
            showReplacementModal={showReplacementModal}
            onCloseReplacementModal={() => setShowReplacementModal(false)}
            replacementForm={replacementForm}
            setReplacementForm={setReplacementForm}
            onSubmitReplacement={ops.handleRequestReplacement}
            showAuthReplacementModal={showAuthReplacementModal}
            onCloseAuthReplacementModal={() => setShowAuthReplacementModal(false)}
            selectedReplacement={selectedReplacement}
            authReplacementForm={authReplacementForm}
            setAuthReplacementForm={setAuthReplacementForm}
            onSubmitAuthReplacement={ops.handleAuthorizeReplacement}
            showInstallModal={showInstallModal}
            onCloseInstallModal={() => setShowInstallModal(false)}
            installForm={installForm}
            setInstallForm={setConfirmInstallForm}
            onSubmitInstall={ops.handleConfirmInstallation}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
