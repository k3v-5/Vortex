import React, { useState } from 'react';
import { PlusCircle, RefreshCw, AlertTriangle, CheckCircle2, XCircle, Radio, Navigation, Compass, Activity, Download } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTabs, useVortexI18n,
} from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import { useTripTrackingState } from './tripTracking/useTripTrackingState';
import { TripTrackingSummaryCards } from './tripTracking/TripTrackingSummaryCards';
import { TripTrackingTowerTab } from './tripTracking/TripTrackingTowerTab';
import { TripTrackingTripsTab } from './tripTracking/TripTrackingTripsTab';
import { TripTrackingCheckpointsTab } from './tripTracking/TripTrackingCheckpointsTab';
import { TripTrackingIncidentsTab } from './tripTracking/TripTrackingIncidentsTab';
import { TripTrackingCreateModal } from './tripTracking/TripTrackingCreateModal';
import { TripTrackingDetailModal } from './tripTracking/TripTrackingDetailModal';
import { TripTrackingActionModals } from './tripTracking/TripTrackingActionModals';
import { TrafficControlWorkspace } from './tripTracking/TrafficControlWorkspace';
import { OperationalTrackingWorkspace } from './tripTracking/OperationalTrackingWorkspace';
import { TripLogisticsWorkspace } from './tripTracking/TripLogisticsWorkspace';

export type TripTrackingWorkspace = 'gps' | 'traffic' | 'operational' | 'logistics';

export interface TripTrackingViewProps {
  companyId?: number;
  initialWorkspace?: TripTrackingWorkspace;
}

export const TripTrackingView: React.FC<TripTrackingViewProps> = ({
  companyId = getActiveCompanyId(),
  initialWorkspace = 'gps',
}) => {
  const { t: vt } = useVortexI18n();
  const [workspace, setWorkspace] = useState<TripTrackingWorkspace>(initialWorkspace);
  const state = useTripTrackingState(companyId);

  return (
    <VortexBlockShell
      blockId="blk-triptracking"
      code="FLT-31"
      title="Torre de Control Logística & Monitoreo Satelital"
      subtitle="Seguimiento GPS en vivo, checkpoints, alertas, bitácoras de ruta, reembarques, colocación de equipo y confirmación POD."
    >
      <div className="space-y-6">
        <VortexTabs
          tabs={[
            { id: 'gps', label: 'Monitoreo GPS & Bitácoras', icon: Radio },
            { id: 'traffic', label: 'Tráfico, Reembarques & POD', icon: Navigation },
            { id: 'operational', label: 'Seguimiento Operativo & Frío', icon: Activity },
            { id: 'logistics', label: 'Logística, Amarres & Diésel', icon: Compass },
          ]}
          activeTab={workspace}
          onChange={(tab) => setWorkspace(tab as TripTrackingWorkspace)}
        />

        {workspace === 'traffic' ? (
          <TrafficControlWorkspace companyId={companyId} />
        ) : workspace === 'operational' ? (
          <OperationalTrackingWorkspace companyId={companyId} />
        ) : workspace === 'logistics' ? (
          <TripLogisticsWorkspace companyId={companyId} />
        ) : (
          <>
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div className="flex items-center gap-3">
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => state.setShowCreateModal(true)}
              icon={PlusCircle}
            >
              Nueva Bitácora
            </VortexButton>

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={state.handleExportCsv}
              disabled={state.filteredTrips.length === 0}
              icon={Download}
            >
              
              {vt('Exportar CSV')}
            </VortexButton>

            <VortexButton
              variant="ghost"
              size="sm"
              onClick={state.loadData}
              disabled={state.loading}
              title={vt('Refrescar datos')}
            >
              <RefreshCw className={`w-4 h-4 ${state.loading ? 'animate-spin' : ''}`} />
            </VortexButton>
          </div>
        </div>

        {state.error && (
          <div className="p-4 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-xl flex items-center justify-between text-[var(--vtx-semanticCritText)] text-sm">
            <div className="flex items-center gap-3">
              <AlertTriangle className="w-5 h-5 flex-shrink-0" />
              <span>{state.error}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setError(null)}>
              <XCircle className="w-4 h-4" />
            </VortexButton>
          </div>
        )}

        {state.successMsg && (
          <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-xl flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
            <div className="flex items-center gap-3">
              <CheckCircle2 className="w-5 h-5 flex-shrink-0" />
              <span>{state.successMsg}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setSuccessMsg(null)}>
              <XCircle className="w-4 h-4" />
            </VortexButton>
          </div>
        )}

        <TripTrackingSummaryCards summary={state.summary} />

        <div className="flex flex-col md:flex-row items-stretch md:items-center justify-between gap-4">
          <VortexTabs
            tabs={state.tabItems}
            activeTab={state.activeTab}
            onChange={(t) => state.setActiveTab(t as any)}
          />

          <div className="flex flex-wrap items-center gap-2">
            <div className="w-60">
              <VortexInput
                value={state.searchTerm}
                onChange={state.setSearchTerm}
                placeholder="Buscar folio, operador, tracto..."
              />
            </div>

            <VortexSelect
              value={state.statusFilter}
              onChange={state.setStatusFilter}
              options={[
                { value: 'TODOS', label: 'Todos los estatus' },
                { value: 'Programado', label: 'Programado' },
                { value: 'EnTransito', label: 'En Tránsito' },
                { value: 'AlertaCritica', label: 'Alerta Crítica' },
                { value: 'Concluido', label: 'Concluido' },
              ]}
            />

            <VortexButton
              size="xs"
              variant={state.hasPanicOrCritical ? 'danger' : 'ghost'}
              onClick={() => state.setHasPanicOrCritical((v) => !v)}
            >
              Críticos / Pánico
            </VortexButton>

            <VortexButton
              size="xs"
              variant={state.routeDeviationOnly ? 'cryo' : 'ghost'}
              onClick={() => state.setRouteDeviationOnly((v) => !v)}
            >
              Desvío de Ruta
            </VortexButton>

            <VortexButton size="xs" variant="secondary" onClick={state.loadData} disabled={state.loading}>
              Aplicar
            </VortexButton>
          </div>
        </div>

        {state.activeTab === 'tower' && (
          <TripTrackingTowerTab
            trips={state.filteredTrips}
            onOpenDetail={(trip) => {
              state.setSelectedTrip(trip);
              state.setShowDetailModal(true);
            }}
            onOpenIncident={(trip) => {
              state.setSelectedTrip(trip);
              state.setIncidentForm((prev) => ({ ...prev, masterTrackingId: trip.id }));
              state.setShowIncidentModal(true);
            }}
            onOpenPing={(trip) => {
              state.setSelectedTrip(trip);
              state.setPingForm((prev) => ({
                ...prev,
                masterTrackingId: trip.id,
                speedKph: trip.lastSpeedKph || 80,
              }));
              state.setShowPingModal(true);
            }}
            onOpenClose={(trip) => {
              state.setSelectedTrip(trip);
              state.setCloseForm((prev) => ({ ...prev, masterTrackingId: trip.id }));
              state.setShowCloseModal(true);
            }}
          />
        )}

        {state.activeTab === 'trips' && (
          <TripTrackingTripsTab
            trips={state.filteredTrips}
            onOpenDetail={(trip) => {
              state.setSelectedTrip(trip);
              state.setShowDetailModal(true);
            }}
          />
        )}

        {state.activeTab === 'checkpoints' && (
          <TripTrackingCheckpointsTab
            trips={state.filteredTrips}
            onRecordArrival={(trip, checkpointId) => {
              state.setSelectedTrip(trip);
              state.handleRecordArrival(checkpointId);
            }}
            onUpdateOperationState={state.handleCheckpointOperationState}
          />
        )}

        {state.activeTab === 'incidents' && (
          <TripTrackingIncidentsTab
            trips={state.filteredTrips}
            onOpenResolve={(trip, inc) => {
              state.setSelectedTrip(trip);
              state.setSelectedIncident(inc);
              state.setResolveForm((prev) => ({ ...prev, incidentId: inc.id }));
              state.setShowResolveModal(true);
            }}
          />
        )}

        <TripTrackingDetailModal
          isOpen={state.showDetailModal}
          onClose={() => state.setShowDetailModal(false)}
          selectedTrip={state.selectedTrip}
          onRecordArrival={state.handleRecordArrival}
          onOpenAddIncident={(trip) => {
            state.setSelectedTrip(trip);
            state.setIncidentForm((prev) => ({ ...prev, masterTrackingId: trip.id }));
            state.setShowIncidentModal(true);
          }}
          onOpenResolveIncident={(trip, inc) => {
            state.setSelectedTrip(trip);
            state.setSelectedIncident(inc);
            state.setResolveForm((prev) => ({ ...prev, incidentId: inc.id }));
            state.setShowResolveModal(true);
          }}
        />

        <TripTrackingCreateModal
          isOpen={state.showCreateModal}
          onClose={() => state.setShowCreateModal(false)}
          createForm={state.createForm}
          setCreateForm={state.setCreateForm}
          onSubmit={state.handleCreateTracking}
          loading={state.loading}
        />

        <TripTrackingActionModals
          selectedTrip={state.selectedTrip}
          selectedIncident={state.selectedIncident}
          loading={state.loading}
          showIncidentModal={state.showIncidentModal}
          onCloseIncidentModal={() => state.setShowIncidentModal(false)}
          incidentForm={state.incidentForm}
          setIncidentForm={state.setIncidentForm}
          onSubmitIncident={state.handleReportIncident}
          showResolveModal={state.showResolveModal}
          onCloseResolveModal={() => state.setShowResolveModal(false)}
          resolveForm={state.resolveForm}
          setResolveForm={state.setResolveForm}
          onSubmitResolve={state.handleResolveIncident}
          showPingModal={state.showPingModal}
          onClosePingModal={() => state.setShowPingModal(false)}
          pingForm={state.pingForm}
          setPingForm={state.setPingForm}
          onSubmitPing={state.handleIngestPing}
          showCloseModal={state.showCloseModal}
          onCloseCloseModal={() => state.setShowCloseModal(false)}
          closeForm={state.closeForm}
          setCloseForm={state.setCloseForm}
          onSubmitClose={state.handleCloseTrip}
        />
          </>
        )}
      </div>
    </VortexBlockShell>
  );
};

export default TripTrackingView;
