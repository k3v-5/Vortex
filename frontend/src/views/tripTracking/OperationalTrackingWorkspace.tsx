import React, { useMemo } from 'react';
import {
  CheckCircle2,
  Plus,
  RefreshCw,
  AlertCircle,
} from 'lucide-react';
import {
  VortexButton,
  VortexKpiCard,
  VortexTabs,
 useVortexI18n, } from '../../components/vortex';
import type { OperationalTrackingTab } from '../operationalTracking/types';
import { useOperationalTrackingOperations } from '../operationalTracking/useOperationalTrackingOperations';
import { buildTripColumns } from '../operationalTracking/operationalTrackingColumns';
import { OperationalTrackingTabsContent } from '../operationalTracking/OperationalTrackingTabsContent';
import { OperationalTrackingCreateAndEventModals } from '../operationalTracking/OperationalTrackingCreateAndEventModals';
import { OperationalTrackingClosureAndDetailModals } from '../operationalTracking/OperationalTrackingClosureAndDetailModals';

export interface OperationalTrackingWorkspaceProps {
  companyId?: number;
}

export const OperationalTrackingWorkspace: React.FC<OperationalTrackingWorkspaceProps> = ({
  companyId: propCompanyId,
}) => {
  const { t } = useVortexI18n();
  const ops = useOperationalTrackingOperations(propCompanyId);

  const tripColumns = useMemo(
    () =>
      buildTripColumns({
        onViewDetail: ops.handleViewDetail,
        onOpenCheckpointModal: (tripId) => {
          ops.setTargetTripId(tripId);
          ops.setIsCheckpointModalOpen(true);
        },
        onOpenObservationModal: (tripId) => {
          ops.setTargetTripId(tripId);
          ops.setIsObservationModalOpen(true);
        },
        onOpenDeviationModal: (tripId) => {
          ops.setTargetTripId(tripId);
          ops.setIsDeviationModalOpen(true);
        },
        onConfirmLoad: ops.handleConfirmLoad,
        onConfirmUnload: ops.handleConfirmUnload,
        onOpenFinishModal: (trip) => {
          ops.setTargetTripId(trip.id);
          ops.setFinishForm((prev) => ({
            ...prev,
            finalOdometerKm: (trip.currentOdometerKm ?? trip.initialOdometerKm) + 50,
          }));
          ops.setIsFinishModalOpen(true);
        },
        onOpenTruncateModal: (tripId) => {
          ops.setTargetTripId(tripId);
          ops.setIsTruncateModalOpen(true);
        },
      }),
    [ops.companyId]
  );

  const tabItems = [
    { id: 'active-trips', label: 'Torre de Seguimiento', count: ops.summary?.inTransitTrips ?? ops.trips.length },
    { id: 'reefer-telemetry', label: 'Cadena de Frío (Thermos)', count: ops.summary?.refrigeratedTripsInTransit ?? 0 },
    {
      id: 'checkpoints-events',
      label: 'Bitácoras & Escalas',
      count: ops.trips.reduce((acc, t) => acc + (t.currentOdometerKm ? 1 : 0), 0),
    },
    { id: 'incidents-deviations', label: 'Incidencias & Desvíos', count: ops.summary?.pendingObservations ?? 0 },
    { id: 'browsers-lookups', label: 'Navegadores & Consultas' },
  ];

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-end gap-2">
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={ops.loadData}
          disabled={ops.loading}
          loading={ops.loading}
          icon={RefreshCw}
          title={t('Actualizar datos')}
        >
          
          {t('Actualizar')}
        </VortexButton>
        <VortexButton
          variant="primary"
          size="sm"
          onClick={() => ops.setIsCreateTripModalOpen(true)}
          icon={Plus}
        >
          Nueva Bitácora
        </VortexButton>
      </div>

      {ops.actionSuccessMessage && (
        <div className="p-4 rounded-lg bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] flex items-center justify-between">
          <div className="flex items-center gap-2">
            <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
            <span className="text-sm font-medium">{ops.actionSuccessMessage}</span>
          </div>
          <VortexButton variant="ghost" size="xs" onClick={() => ops.setActionSuccessMessage(null)}>
            
            {t('Descartar')}
          </VortexButton>
        </div>
      )}

      {ops.actionErrorMessage && (
        <div className="p-4 rounded-lg bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] flex items-center justify-between">
          <div className="flex items-center gap-2">
            <AlertCircle className="w-5 h-5 flex-shrink-0" />
            <span className="text-sm font-medium">{ops.actionErrorMessage}</span>
          </div>
          <VortexButton variant="ghost" size="xs" onClick={() => ops.setActionErrorMessage(null)}>
            
            {t('Descartar')}
          </VortexButton>
        </div>
      )}

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
        <VortexKpiCard
          code="SEG-01"
          title="Viajes en Tránsito"
          value={ops.summary?.inTransitTrips ?? 0}
          delta={`${ops.summary?.totalTrips ?? ops.trips.length} totales`}
          deltaStatus="ok"
        />
        <VortexKpiCard
          code="SEG-02"
          title={t('Cadena de Frío Activa')}
          value={ops.summary?.refrigeratedTripsInTransit ?? 0}
          delta={`${ops.summary?.temperatureAlertsActive ?? 0} alertas`}
          deltaStatus={ops.summary?.temperatureAlertsActive ? 'crit' : 'cryo'}
        />
        <VortexKpiCard
          code="SEG-03"
          title={t('Incidencias & Alertas')}
          value={ops.summary?.pendingObservations ?? 0}
          delta="Pendientes"
          deltaStatus={ops.summary?.pendingObservations ? 'warn' : 'ok'}
        />
        <VortexKpiCard
          code="SEG-04"
          title="Viajes Concluidos Hoy"
          value={ops.summary?.completedTripsToday ?? 0}
          delta="Completados"
          deltaStatus="ok"
        />
      </div>

      <VortexTabs
        tabs={tabItems}
        activeTab={ops.activeTab}
        onChange={(tabId) => ops.setActiveTab(tabId as OperationalTrackingTab)}
      />

      <OperationalTrackingTabsContent
        activeTab={ops.activeTab}
        companyId={ops.companyId}
        loading={ops.loading}
        trips={ops.trips}
        tripColumns={tripColumns}
        statusFilter={ops.statusFilter}
        setStatusFilter={ops.setStatusFilter}
        refrigeratedOnly={ops.refrigeratedOnly}
        setRefrigeratedOnly={ops.setRefrigeratedOnly}
        selectedBrowserKey={ops.selectedBrowserKey}
        setSelectedBrowserKey={ops.setSelectedBrowserKey}
        selectedLookupKey={ops.selectedLookupKey}
        setSelectedLookupKey={ops.setSelectedLookupKey}
        lookupResult={ops.lookupResult}
        setLookupResult={ops.setLookupResult}
        onViewDetail={ops.handleViewDetail}
        onOpenCheckpointModal={(tripId) => {
          ops.setTargetTripId(tripId);
          ops.setIsCheckpointModalOpen(true);
        }}
        onOpenObservationModal={(tripId) => {
          ops.setTargetTripId(tripId);
          ops.setIsObservationModalOpen(true);
        }}
        onOpenDeviationModal={(tripId) => {
          ops.setTargetTripId(tripId);
          ops.setIsDeviationModalOpen(true);
        }}
      />

      <OperationalTrackingCreateAndEventModals
        targetTripId={ops.targetTripId}
        isCreateTripModalOpen={ops.isCreateTripModalOpen}
        setIsCreateTripModalOpen={ops.setIsCreateTripModalOpen}
        createTripForm={ops.createTripForm}
        setCreateTripForm={ops.setCreateTripForm}
        onCreateTrip={ops.handleCreateTrip}
        isCheckpointModalOpen={ops.isCheckpointModalOpen}
        setIsCheckpointModalOpen={ops.setIsCheckpointModalOpen}
        checkpointForm={ops.checkpointForm}
        setCheckpointForm={ops.setCheckpointForm}
        onAddCheckpoint={ops.handleAddCheckpoint}
        isObservationModalOpen={ops.isObservationModalOpen}
        setIsObservationModalOpen={ops.setIsObservationModalOpen}
        observationForm={ops.observationForm}
        setObservationForm={ops.setObservationForm}
        onAddObservation={ops.handleAddObservation}
        isDeviationModalOpen={ops.isDeviationModalOpen}
        setIsDeviationModalOpen={ops.setIsDeviationModalOpen}
        deviationForm={ops.deviationForm}
        setDeviationForm={ops.setDeviationForm}
        onRecordDeviation={ops.handleRecordDeviation}
      />

      <OperationalTrackingClosureAndDetailModals
        targetTripId={ops.targetTripId}
        isFinishModalOpen={ops.isFinishModalOpen}
        setIsFinishModalOpen={ops.setIsFinishModalOpen}
        finishForm={ops.finishForm}
        setFinishForm={ops.setFinishForm}
        onFinishRoute={ops.handleFinishRoute}
        isTruncateModalOpen={ops.isTruncateModalOpen}
        setIsTruncateModalOpen={ops.setIsTruncateModalOpen}
        truncateForm={ops.truncateForm}
        setTruncateForm={ops.setTruncateForm}
        onTruncateRoute={ops.handleTruncateRoute}
        isDetailModalOpen={ops.isDetailModalOpen}
        setIsDetailModalOpen={ops.setIsDetailModalOpen}
        loadingDetail={ops.loadingDetail}
        selectedTripDetail={ops.selectedTripDetail}
      />
    </div>
  );
};
