import React, { useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import {
  useRoutePlanningState,
  useRoutePlanningOperations,
  RoutePlanningSummaryCards,
  getRouteColumns,
  getLegColumns,
  getCommercialColumns,
  getExecutionColumns,
  getSequenceColumns,
  RoutePlanningRoutesTab,
  RoutePlanningLegsTab,
  RoutePlanningCommercialTab,
  RoutePlanningParametersTab,
  RoutePlanningExecutionTab,
  RoutePlanningRouteModals,
  RoutePlanningLegAndCommercialModals,
  RoutePlanningSequenceAndExecutionModals,
} from './routePlanning';
import { MasterRouteDto, RouteCategory, RouteExecutionStatus } from '../types/modular-engine';

export interface RoutePlanningViewProps {
  companyId?: number;
}

export const RoutePlanningView: React.FC<RoutePlanningViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useRoutePlanningState();
  const operations = useRoutePlanningOperations(state);

  const {
    activeTab, setActiveTab,
    loading,
    errorMsg,
    successMsg, setSuccessMsg,
    kpis, routes, legs, commercialRoutes, executionLogs,
    selectedRouteId, setSelectedRouteId,
    routeSequence,
    showRouteModal, setShowRouteModal,
    editingRoute, setEditingRoute,
    showApproveModal, setShowApproveModal,
    approvingRoute, setApprovingRoute,
    approveUser, setApproveUser,
    approveComments, setApproveComments,
    showLegModal, setShowLegModal,
    editingLeg, setEditingLeg,
    showCommercialModal, setShowCommercialModal,
    editingCommercial, setEditingCommercial,
    showSequenceModal, setShowSequenceModal,
    showExecutionModal, setShowExecutionModal,
    routeForm, setRouteForm,
    legForm, setLegForm,
    commercialForm, setCommercialForm,
    paramForm, setParamForm,
    executionForm, setExecutionForm,
  } = state;

  useEffect(() => {
    operations.loadAllData();
  }, [companyId]);

  const tabs = [
    { id: 'routes', label: `🛣️ Rutas Maestras e Itinerarios (${routes.length})` },
    { id: 'legs', label: `📍 Tramos Carreteros & Urbanos (${legs.length})` },
    { id: 'commercial', label: `🏭 Convenios Comerciales & Maquilas (${commercialRoutes.length})` },
    { id: 'parameters', label: '🛡️ Parámetros Operativos & Geocercas' },
    { id: 'execution', label: `📝 Bitácora de Ejecución de Tramos (${executionLogs.length})` },
  ];

  const handleOpenNewRoute = () => {
    setEditingRoute(null);
    setRouteForm({
      routeCode: '',
      routeName: '',
      originLocationId: 1,
      originLocationName: '',
      destinationLocationId: 2,
      destinationLocationName: '',
      totalDistanceKm: 0,
      estimatedDurationMinutes: 0,
      tollBoothsCount: 0,
      estimatedTollCostSingle: 0,
      estimatedTollCostFull: 0,
      routeType: RouteCategory.Highway,
      isCriticalRoute: false,
      comments: ''
    });
    setShowRouteModal(true);
  };

  const handleOpenApproveModal = (r: MasterRouteDto) => {
    setApprovingRoute(r);
    setShowApproveModal(true);
  };

  const handleOpenNewLeg = () => {
    setEditingLeg(null);
    setLegForm({
      legCode: '',
      legName: '',
      originLocationId: 1,
      originLocationName: '',
      destinationLocationId: 2,
      destinationLocationName: '',
      distanceKm: 0,
      standardTimeMinutes: 0,
      fullTimeMinutes: 0,
      singleFuelEfficiencyKmpl: 2.85,
      fullFuelEfficiencyKmpl: 2.10,
      isCriticalLeg: false,
      roadType: 'Cuota',
      maxSpeedLimitKmH: 95,
      comments: ''
    });
    setShowLegModal(true);
  };

  const handleOpenNewCommercial = () => {
    setEditingCommercial(null);
    setCommercialForm({
      masterRouteId: routes.length > 0 ? routes[0].id : 0,
      customerId: 0,
      customerName: '',
      agreementFolio: '',
      billingType: 1,
      ratePerKm: 0,
      ratePerTrip: 0,
      ratePerPassenger: 0,
      additionalChargeAmount: 0,
      effectiveStartDateUtc: new Date().toISOString().substring(0, 10),
      effectiveEndDateUtc: new Date(new Date().setFullYear(new Date().getFullYear() + 1)).toISOString().substring(0, 10),
      comments: ''
    });
    setShowCommercialModal(true);
  };

  const routeColumns = getRouteColumns(operations.handleOpenSequenceModal, handleOpenApproveModal);
  const legColumns = getLegColumns((l) => {
    setEditingLeg(l);
    setLegForm({
      legCode: l.legCode,
      legName: l.legName,
      originLocationId: l.originLocationId,
      originLocationName: l.originLocationName,
      destinationLocationId: l.destinationLocationId,
      destinationLocationName: l.destinationLocationName,
      distanceKm: l.distanceKm,
      standardTimeMinutes: l.standardTimeMinutes,
      fullTimeMinutes: l.fullTimeMinutes,
      singleFuelEfficiencyKmpl: l.singleFuelEfficiencyKmpl,
      fullFuelEfficiencyKmpl: l.fullFuelEfficiencyKmpl,
      isCriticalLeg: l.isCriticalLeg,
      roadType: l.roadType,
      maxSpeedLimitKmH: l.maxSpeedLimitKmH,
      comments: l.comments
    });
    setShowLegModal(true);
  });
  const commercialColumns = getCommercialColumns((c) => {
    setEditingCommercial(c);
    setCommercialForm({
      masterRouteId: c.masterRouteId,
      customerId: c.customerId,
      customerName: c.customerName,
      agreementFolio: c.agreementFolio,
      billingType: c.billingType,
      ratePerKm: c.ratePerKm,
      ratePerTrip: c.ratePerTrip,
      ratePerPassenger: c.ratePerPassenger,
      additionalChargeAmount: c.additionalChargeAmount,
      effectiveStartDateUtc: c.effectiveStartDateUtc.substring(0, 10),
      effectiveEndDateUtc: c.effectiveEndDateUtc.substring(0, 10),
      comments: c.comments
    });
    setShowCommercialModal(true);
  });
  const executionColumns = getExecutionColumns();
  const sequenceColumns = getSequenceColumns();

  return (
    <PermissionGuard screenKey="Fleet.ClientcommercialrouteManagement">
      <VortexBlockShell
        blockId="blk-routeplanning"
        code="FLT-25"
        title="Planeación, Asignación y Programación de Rutas"
        subtitle={t('Itinerarios de tramos carreteros, lanzaderas industriales, tarifas por km y sellado Control')}
        businessRulesKey="Fleet.RoutePlanning"
        showBusinessRules={true}
        headerExtra={
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={operations.loadAllData}
            disabled={loading}
            className="flex items-center gap-1.5"
          >
            <RefreshCw className={`w-3.5 h-3.5 ${loading ? 'animate-spin' : ''}`} />
            
            {t('Actualizar')}
          </VortexButton>
        }
      >
        <div className="p-4 space-y-6">
          {errorMsg && (
            <VortexErrorState
              title={t('Error en Planeación de Rutas')}
              message={errorMsg}
              onRetry={operations.loadAllData}
            />
          )}
          {successMsg && (
            <div className="p-4 bg-[var(--vtx-semanticOkBg)] border-l-4 border-[var(--vtx-semanticOkBorder)] rounded text-sm text-[var(--vtx-semanticOkText)] flex justify-between items-center">
              <span>{successMsg}</span>
              <VortexButton variant="ghost" size="xs" onClick={() => setSuccessMsg(null)} className="text-[var(--vtx-semanticOkText)] opacity-80 hover:opacity-100 font-bold">&times;</VortexButton>
            </div>
          )}

          <RoutePlanningSummaryCards
            kpis={kpis}
            routesCount={routes.length}
            legsCount={legs.length}
            commercialCount={commercialRoutes.length}
            criticalCount={routes.filter((r) => r.isCriticalRoute).length}
          />

          <div className="mt-8">
            <VortexTabs
              tabs={tabs}
              activeTab={activeTab}
              onChange={(id) => setActiveTab(id as any)}
            />
          </div>

          {activeTab === 'routes' && (
            <RoutePlanningRoutesTab
              routes={routes}
              columns={routeColumns}
              onNewRoute={handleOpenNewRoute}
            />
          )}

          {activeTab === 'legs' && (
            <RoutePlanningLegsTab
              legs={legs}
              columns={legColumns}
              onNewLeg={handleOpenNewLeg}
            />
          )}

          {activeTab === 'commercial' && (
            <RoutePlanningCommercialTab
              commercialRoutes={commercialRoutes}
              columns={commercialColumns}
              onNewCommercial={handleOpenNewCommercial}
            />
          )}

          {activeTab === 'parameters' && (
            <RoutePlanningParametersTab
              selectedRouteId={selectedRouteId}
              routes={routes}
              paramForm={paramForm}
              loading={loading}
              onSelectRoute={(id) => {
                setSelectedRouteId(id);
                operations.loadRouteDetails(id);
              }}
              onChangeParamForm={setParamForm}
              onSubmit={operations.handleSaveParameters}
            />
          )}

          {activeTab === 'execution' && (
            <RoutePlanningExecutionTab
              executionLogs={executionLogs}
              columns={executionColumns}
              onNewExecution={() => {
                setExecutionForm({
                  tripAssignmentId: 0,
                  tripFolio: '',
                  routeLegId: 0,
                  actualStartTimeUtc: new Date().toISOString(),
                  actualEndTimeUtc: new Date().toISOString(),
                  recordedDistanceKm: 0,
                  fuelConsumedLiters: 0,
                  driverId: 0,
                  driverName: '',
                  vehicleEconomicNumber: '',
                  executionStatus: RouteExecutionStatus.InTransit,
                  deviationReason: ''
                });
                setShowExecutionModal(true);
              }}
            />
          )}

          <RoutePlanningRouteModals
            showRouteModal={showRouteModal}
            editingRoute={editingRoute}
            routeForm={routeForm}
            loading={loading}
            onCloseRouteModal={() => setShowRouteModal(false)}
            onChangeRouteForm={setRouteForm}
            onSubmitRoute={operations.handleCreateOrUpdateRoute}
            showApproveModal={showApproveModal}
            approvingRoute={approvingRoute}
            approveUser={approveUser}
            approveComments={approveComments}
            onCloseApproveModal={() => setShowApproveModal(false)}
            onChangeApproveUser={setApproveUser}
            onChangeApproveComments={setApproveComments}
            onConfirmApprove={operations.handleApproveRoute}
          />

          <RoutePlanningLegAndCommercialModals
            showLegModal={showLegModal}
            editingLeg={editingLeg}
            legForm={legForm}
            loading={loading}
            onCloseLegModal={() => setShowLegModal(false)}
            onChangeLegForm={setLegForm}
            onSubmitLeg={operations.handleCreateOrUpdateLeg}
            showCommercialModal={showCommercialModal}
            editingCommercial={editingCommercial}
            commercialForm={commercialForm}
            routes={routes}
            onCloseCommercialModal={() => setShowCommercialModal(false)}
            onChangeCommercialForm={setCommercialForm}
            onSubmitCommercial={operations.handleCreateOrUpdateCommercial}
          />

          <RoutePlanningSequenceAndExecutionModals
            showSequenceModal={showSequenceModal}
            routeSequence={routeSequence}
            sequenceColumns={sequenceColumns}
            loading={loading}
            onCloseSequenceModal={() => setShowSequenceModal(false)}
            onSaveSequence={operations.handleSaveSequence}
            showExecutionModal={showExecutionModal}
            executionForm={executionForm}
            legs={legs}
            onCloseExecutionModal={() => setShowExecutionModal(false)}
            onChangeExecutionForm={setExecutionForm}
            onSubmitExecution={operations.handleRecordExecution}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default RoutePlanningView;
