import React, { useEffect } from 'react';
import {
  RefreshCw,
  AlertTriangle,
  Milestone,
  MapPin,
  Activity,
  Navigation,
  Layers,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner, useVortexI18n,
} from '../components/vortex';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  useRouteHighwayState,
  useRouteHighwayOperations,
  RouteHighwaySummaryCards,
  RouteHighwaySegmentsTab,
  RouteHighwayLocalitiesTab,
  RouteHighwayMovementsTab,
  RouteHighwayTrajectoriesTab,
  RouteHighwayBrowsersTab,
  RouteHighwaySegmentModal,
  RouteHighwayLocalityModal,
  RouteHighwaySecondaryModals,
  RouteHighwayTab,
} from './routeHighway';
import { HighwaySegmentDto, GeographicLocalityDto } from '../types/modular-engine';

export interface RouteHighwayAndLocalityViewProps {
  companyId?: number;
}

export const RouteHighwayAndLocalityView: React.FC<RouteHighwayAndLocalityViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useRouteHighwayState();
  const ops = useRouteHighwayOperations(state);

  const {
    activeTab,
    setActiveTab,
    loading,
    error,
    summary,
    segments,
    localities,
    movements,
    trajectories,
    checkpoints,
    segmentSearch,
    setSegmentSearch,
    criticalFilter,
    setCriticalFilter,
    localitySearch,
    setLocalitySearch,
    stateFilter,
    setStateFilter,
    browserSelection,
    setBrowserSelection,
    selectedLookupKey,
    setSelectedLookupKey,
    pickedItem,
    setPickedItem,
    showSegmentModal,
    setShowSegmentModal,
    editingSegment,
    setEditingSegment,
    showLocalityModal,
    setShowLocalityModal,
    editingLocality,
    setEditingLocality,
    showMovementModal,
    setShowMovementModal,
    showTrajectoryModal,
    setShowTrajectoryModal,
    showCheckpointModal,
    setShowCheckpointModal,
    segmentForm,
    setSegmentForm,
    localityForm,
    setLocalityForm,
    movementForm,
    setMovementForm,
    trajectoryForm,
    setTrajectoryForm,
    checkpointForm,
    setCheckpointForm,
    uniqueStates,
  } = state;

  useEffect(() => {
    ops.loadData();
  }, [companyId]);

  const tabs = [
    { id: 'segments', label: 'Tramos Carreteros', icon: Milestone },
    { id: 'localities', label: 'Localidades y Patios', icon: MapPin },
    { id: 'movements', label: 'Clasificación Movimientos', icon: Activity },
    { id: 'trajectories', label: 'Satelital y Checkpoints', icon: Navigation },
    { id: 'browsers', label: 'Navegadores y Búsqueda', icon: Layers },
  ];

  const handleOpenNewSegment = () => {
    setEditingSegment(null);
    setSegmentForm({
      segmentCode: '',
      segmentName: '',
      originLocalityId: localities[0]?.id || 1,
      destinationLocalityId: localities[1]?.id || 2,
      distanceKm: 180,
      distanceMiles: 111.8,
      standardTransitHours: 2.8,
      fullTransitHours: 3.5,
      fuelEfficiencySingle: 2.8,
      fuelEfficiencyFull: 2.1,
      isCriticalRoute: false,
      isEmptyReturn: false,
      avoidTollBooths: false,
      sctHighwayConfiguration: 'ET4',
      isHazmatCertified: false,
      highwayGroup: 'Corredor Noreste',
      tollBoothSummary: 'Autopista Federal Cuota',
      estimatedTollCostMxn: 520,
      notes: '',
    });
    setShowSegmentModal(true);
  };

  const handleOpenEditSegment = (seg: HighwaySegmentDto) => {
    setEditingSegment(seg);
    setSegmentForm({
      segmentCode: seg.segmentCode,
      segmentName: seg.segmentName,
      originLocalityId: seg.originLocalityId,
      destinationLocalityId: seg.destinationLocalityId,
      distanceKm: seg.distanceKm,
      distanceMiles: seg.distanceMiles,
      standardTransitHours: seg.standardTransitHours,
      fullTransitHours: seg.fullTransitHours,
      fuelEfficiencySingle: seg.fuelEfficiencySingle,
      fuelEfficiencyFull: seg.fuelEfficiencyFull,
      isCriticalRoute: seg.isCriticalRoute,
      isEmptyReturn: seg.isEmptyReturn,
      avoidTollBooths: seg.avoidTollBooths,
      sctHighwayConfiguration: seg.sctHighwayConfiguration,
      isHazmatCertified: seg.isHazmatCertified,
      highwayGroup: seg.highwayGroup,
      tollBoothSummary: seg.tollBoothSummary,
      estimatedTollCostMxn: seg.estimatedTollCostMxn,
      notes: seg.notes,
    });
    setShowSegmentModal(true);
  };

  const handleOpenNewLocality = () => {
    setEditingLocality(null);
    setLocalityForm({
      localityCode: '',
      name: '',
      state: 'Nuevo León',
      municipality: 'Monterrey',
      postalCode: '64000',
      latitude: 25.6866,
      longitude: -100.3161,
      hubType: 'PATIO',
      contactPhone: '',
      hasOperatingGeofence: true,
      geofenceRadiusMeters: 500,
    });
    setShowLocalityModal(true);
  };

  const handleOpenEditLocality = (loc: GeographicLocalityDto) => {
    setEditingLocality(loc);
    setLocalityForm({
      localityCode: loc.localityCode,
      name: loc.name,
      state: loc.state,
      municipality: loc.municipality,
      postalCode: loc.postalCode,
      latitude: loc.latitude,
      longitude: loc.longitude,
      hubType: loc.hubType,
      contactPhone: loc.contactPhone,
      hasOperatingGeofence: loc.hasOperatingGeofence,
      geofenceRadiusMeters: loc.geofenceRadiusMeters,
    });
    setShowLocalityModal(true);
  };

  return (
    <PermissionGuard screenKey="Fleet.HighwaysegmentManagement">
      <VortexBlockShell
        blockId="blk-routehighway"
        code="FLT-26"
        title={t('Cartografía, Tramos Carreteros y Localidades')}
        subtitle={t('Gestión de red vial SCT, tramos federales, casetas y geocercas satelitales')}
        businessRulesKey="Fleet.HighwaysegmentManagement"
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
          <RouteHighwaySummaryCards
            summary={summary}
            segmentsCount={segments.length}
            localitiesCount={localities.length}
            criticalCount={segments.filter((s) => s.isCriticalRoute).length}
          />

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={(id) => setActiveTab(id as RouteHighwayTab)}
          />

          {loading ? (
            <div className="py-20 flex justify-center">
              <VortexSpinner size="lg" label="Cargando cartografía y tramos carreteros..." />
            </div>
          ) : error ? (
            <div className="p-4 rounded-lg bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] flex items-center gap-3">
              <AlertTriangle className="w-5 h-5 flex-shrink-0" />
              <span>{error}</span>
            </div>
          ) : (
            <>
              {activeTab === 'segments' && (
                <RouteHighwaySegmentsTab
                  segments={segments}
                  segmentSearch={segmentSearch}
                  setSegmentSearch={setSegmentSearch}
                  criticalFilter={criticalFilter}
                  setCriticalFilter={setCriticalFilter}
                  onNewSegment={handleOpenNewSegment}
                  onEditSegment={handleOpenEditSegment}
                />
              )}

              {activeTab === 'localities' && (
                <RouteHighwayLocalitiesTab
                  localities={localities}
                  localitySearch={localitySearch}
                  setLocalitySearch={setLocalitySearch}
                  stateFilter={stateFilter}
                  setStateFilter={setStateFilter}
                  uniqueStates={uniqueStates}
                  onNewLocality={handleOpenNewLocality}
                  onEditLocality={handleOpenEditLocality}
                />
              )}

              {activeTab === 'movements' && (
                <RouteHighwayMovementsTab
                  movements={movements}
                  onNewMovement={() => setShowMovementModal(true)}
                />
              )}

              {activeTab === 'trajectories' && (
                <RouteHighwayTrajectoriesTab
                  trajectories={trajectories}
                  checkpoints={checkpoints}
                  onNewTrajectory={() => setShowTrajectoryModal(true)}
                  onNewCheckpoint={() => setShowCheckpointModal(true)}
                />
              )}

              {activeTab === 'browsers' && (
                <RouteHighwayBrowsersTab
                  companyId={companyId}
                  browserSelection={browserSelection}
                  setBrowserSelection={setBrowserSelection}
                  selectedLookupKey={selectedLookupKey}
                  setSelectedLookupKey={setSelectedLookupKey}
                  pickedItem={pickedItem}
                  setPickedItem={setPickedItem}
                />
              )}
            </>
          )}

          <RouteHighwaySegmentModal
            isOpen={showSegmentModal}
            onClose={() => setShowSegmentModal(false)}
            editingSegment={editingSegment}
            segmentForm={segmentForm}
            setSegmentForm={setSegmentForm}
            localities={localities}
            onSubmit={ops.handleSaveSegment}
          />

          <RouteHighwayLocalityModal
            isOpen={showLocalityModal}
            onClose={() => setShowLocalityModal(false)}
            editingLocality={editingLocality}
            localityForm={localityForm}
            setLocalityForm={setLocalityForm}
            onSubmit={ops.handleSaveLocality}
          />

          <RouteHighwaySecondaryModals
            showMovementModal={showMovementModal}
            setShowMovementModal={setShowMovementModal}
            movementForm={movementForm}
            setMovementForm={setMovementForm}
            onSaveMovement={ops.handleSaveMovement}
            showTrajectoryModal={showTrajectoryModal}
            setShowTrajectoryModal={setShowTrajectoryModal}
            trajectoryForm={trajectoryForm}
            setTrajectoryForm={setTrajectoryForm}
            onSaveTrajectory={ops.handleSaveTrajectory}
            showCheckpointModal={showCheckpointModal}
            setShowCheckpointModal={setShowCheckpointModal}
            checkpointForm={checkpointForm}
            setCheckpointForm={setCheckpointForm}
            onSaveCheckpoint={ops.handleSaveCheckpoint}
            segments={segments}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
export default RouteHighwayAndLocalityView;
