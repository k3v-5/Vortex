import React, { useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexEmptyState,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  useRouteOperationsState,
  useRouteOperationsOperations,
  RouteOperationsSummaryCards,
  RouteOperationsRouteList,
  RouteOperationsSelectedRouteHeader,
  RouteOperationsTabs,
  RouteOperationsRouteAndSubsegmentModals,
  RouteOperationsCheckpointAndGeofenceModals,
  RouteOperationsTransitAndComplianceModals,
  RouteOperationsTab,
} from './routeOperations';

export interface RouteOperationsViewProps {
  companyId?: number;
}

export const RouteOperationsView: React.FC<RouteOperationsViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useRouteOperationsState();
  const ops = useRouteOperationsOperations(state);

  const {
    activeTab,
    setActiveTab,
    loading,
    error,
    successMsg,
    kpis,
    routes,
    selectedRoute,
    subsegments,
    checkpoints,
    geofences,
    transitTimes,
    restrictions,
    searchTerm,
    setSearchTerm,
    filterSecurityCorridor,
    setFilterSecurityCorridor,
    showCreateRouteModal,
    setShowCreateRouteModal,
    showSubsegmentModal,
    setShowSubsegmentModal,
    showCheckpointModal,
    setShowCheckpointModal,
    showGeofenceModal,
    setShowGeofenceModal,
    showTransitModal,
    setShowTransitModal,
    showRestrictionModal,
    setShowRestrictionModal,
    showComplianceModal,
    setShowComplianceModal,
    complianceResult,
    newRouteForm,
    setNewRouteForm,
    newSubsegmentForm,
    setNewSubsegmentForm,
    newCheckpointForm,
    setNewCheckpointForm,
    newGeofenceForm,
    setNewGeofenceForm,
    newTransitForm,
    setNewTransitForm,
    newRestrictionForm,
    setNewRestrictionForm,
    complianceForm,
    setComplianceForm,
  } = state;

  useEffect(() => {
    ops.loadData();
  }, [companyId]);

  const tabs = [
    { id: 'routes', label: `Catálogo de Rutas (${routes.length})` },
    { id: 'subsegments', label: `Sub-Tramos y Distancias (${subsegments.length})` },
    { id: 'checkpoints', label: `Checkpoints y Casetas (${checkpoints.length})` },
    { id: 'geofences', label: `Geocercas GPS (${geofences.length})` },
    { id: 'transittimes', label: `Tiempos Horas de Servicio (${transitTimes.length + restrictions.length})` },
  ];

  return (
    <PermissionGuard screenKey="Master.OperationalrouteManagement">
      <VortexBlockShell
        blockId="blk-routeoperations"
        code="FLT-24"
        title="Operación de Rutas en Vivo y Despacho"
        subtitle={t('Control de corredores seguros Seguridad, telemetría satelital, puntos de control y tiempos Horas de Servicio')}
        businessRulesKey="Master.OperationalrouteManagement"
        headerExtra={
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={ops.loadData}
            disabled={loading}
          >
            <RefreshCw className={`w-4 h-4 mr-2 ${loading ? 'animate-spin' : ''}`} />
            
            {t('Sincronizar')}
          </VortexButton>
        }
      >
        <div className="space-y-6">
          <RouteOperationsSummaryCards kpis={kpis} />

          {error && (
            <VortexErrorState
              title={t('Error en Operación de Rutas')}
              message={error}
              onRetry={ops.loadData}
            />
          )}

          {successMsg && (
            <div className="p-4 rounded-lg bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] text-xs">
              {successMsg}
            </div>
          )}

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={(id) => setActiveTab(id as RouteOperationsTab)}
          />

          {loading && routes.length === 0 ? (
            <div className="py-20 flex justify-center">
              <VortexSpinner size="lg" label="Cargando operaciones de ruta y corredores..." />
            </div>
          ) : (
            <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
              <div className="lg:col-span-1">
                <RouteOperationsRouteList
                  routes={routes}
                  selectedRoute={selectedRoute}
                  onSelectRoute={ops.selectRoute}
                  searchTerm={searchTerm}
                  setSearchTerm={setSearchTerm}
                  filterSecurityCorridor={filterSecurityCorridor}
                  setFilterSecurityCorridor={setFilterSecurityCorridor}
                  onSearch={ops.loadData}
                  loading={loading}
                  onOpenNewRoute={() => setShowCreateRouteModal(true)}
                  onOpenCompliance={() => {
                    if (selectedRoute) {
                      setComplianceForm((prev) => ({ ...prev, routeId: selectedRoute.id }));
                      setShowComplianceModal(true);
                    }
                  }}
                />
              </div>

              <div className="lg:col-span-2 space-y-6">
                {selectedRoute ? (
                  <>
                    <RouteOperationsSelectedRouteHeader
                      selectedRoute={selectedRoute}
                      onCertify={ops.handleCertifyRoute}
                    />

                    <RouteOperationsTabs
                      activeTab={activeTab}
                      subsegments={subsegments}
                      checkpoints={checkpoints}
                      geofences={geofences}
                      transitTimes={transitTimes}
                      restrictions={restrictions}
                      onOpenSubsegmentModal={() => setShowSubsegmentModal(true)}
                      onOpenCheckpointModal={() => setShowCheckpointModal(true)}
                      onOpenGeofenceModal={() => setShowGeofenceModal(true)}
                      onOpenTransitModal={() => setShowTransitModal(true)}
                      onOpenRestrictionModal={() => setShowRestrictionModal(true)}
                    />
                  </>
                ) : (
                  <VortexEmptyState
                    title="Seleccione una Ruta Operativa"
                    description="Seleccione una ruta de la lista lateral para visualizar sus sub-tramos, puntos de control, casetas TAG y geocercas satelitales."
                  />
                )}
              </div>
            </div>
          )}

          <RouteOperationsRouteAndSubsegmentModals
            showCreateRouteModal={showCreateRouteModal}
            setShowCreateRouteModal={setShowCreateRouteModal}
            newRouteForm={newRouteForm}
            setNewRouteForm={setNewRouteForm}
            onCreateRoute={ops.handleCreateRoute}
            showSubsegmentModal={showSubsegmentModal}
            setShowSubsegmentModal={setShowSubsegmentModal}
            newSubsegmentForm={newSubsegmentForm}
            setNewSubsegmentForm={setNewSubsegmentForm}
            onAddSubsegment={ops.handleAddSubsegment}
            loading={loading}
          />

          <RouteOperationsCheckpointAndGeofenceModals
            showCheckpointModal={showCheckpointModal}
            setShowCheckpointModal={setShowCheckpointModal}
            newCheckpointForm={newCheckpointForm}
            setNewCheckpointForm={setNewCheckpointForm}
            onAddCheckpoint={ops.handleAddCheckpoint}
            showGeofenceModal={showGeofenceModal}
            setShowGeofenceModal={setShowGeofenceModal}
            newGeofenceForm={newGeofenceForm}
            setNewGeofenceForm={setNewGeofenceForm}
            onAddGeofence={ops.handleAddGeofence}
            loading={loading}
          />

          <RouteOperationsTransitAndComplianceModals
            showTransitModal={showTransitModal}
            setShowTransitModal={setShowTransitModal}
            newTransitForm={newTransitForm}
            setNewTransitForm={setNewTransitForm}
            onAddTransitTime={ops.handleAddTransitTime}
            showRestrictionModal={showRestrictionModal}
            setShowRestrictionModal={setShowRestrictionModal}
            newRestrictionForm={newRestrictionForm}
            setNewRestrictionForm={setNewRestrictionForm}
            onAddRestriction={ops.handleAddRestriction}
            showComplianceModal={showComplianceModal}
            setShowComplianceModal={setShowComplianceModal}
            complianceForm={complianceForm}
            setComplianceForm={setComplianceForm}
            onVerifyCompliance={ops.handleVerifyCompliance}
            complianceResult={complianceResult}
            loading={loading}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default RouteOperationsView;
