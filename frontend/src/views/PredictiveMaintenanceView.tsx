import React, { useEffect } from 'react';
import { RefreshCw, Activity, AlertTriangle, ShieldAlert, Sliders } from 'lucide-react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSpinner,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import {
  usePredictiveMaintenanceState,
  usePredictiveMaintenanceOperations,
  PredictiveMaintenanceSummaryCards,
  PredictiveMaintenanceEcmTab,
  PredictiveMaintenanceDtcTab,
  PredictiveMaintenanceIncidentsTab,
  PredictiveMaintenancePlansTab,
  PredictiveMaintenanceTelematicsAndDtcModal,
  PredictiveMaintenancePlanAndWorkshopModal,
  PredictiveMaintenanceIncidentModals,
} from './predictiveMaintenance';

export interface PredictiveMaintenanceViewProps {
  companyId?: number;
}

export const PredictiveMaintenanceView: React.FC<PredictiveMaintenanceViewProps> = () => {
  const { t } = useVortexI18n();
  const state = usePredictiveMaintenanceState();
  const operations = usePredictiveMaintenanceOperations(state);

  const {
    activeTab,
    setActiveTab,
    loading,
    error,
    summary,
    workshops,
    dtcs,
    telematics,
    incidents,
    plans,
    projections,
    systemFilter,
    setSystemFilter,
    incidentStatusFilter,
    setIncidentStatusFilter,
    onlyBlockedFilter,
    setOnlyBlockedFilter,
    searchTerm,
    setSearchTerm,
    showWorkshopModal,
    setShowWorkshopModal,
    showDtcModal,
    setShowDtcModal,
    showTelematicsModal,
    setShowTelematicsModal,
    showIncidentModal,
    setShowIncidentModal,
    showResolveModal,
    setShowResolveModal,
    showPlanModal,
    setShowPlanModal,
    selectedIncident,
    workshopForm,
    setWorkshopForm,
    dtcForm,
    setDtcForm,
    telematicsForm,
    setTelematicsForm,
    incidentForm,
    setIncidentForm,
    resolveForm,
    setResolveForm,
    planForm,
    setPlanForm,
  } = state;

  useEffect(() => {
    operations.loadAllData();
  }, [systemFilter, incidentStatusFilter, onlyBlockedFilter]);

  return (
    <PermissionGuard screenKey="Workshop.EcmtelematicsingestionManagement">
      <VortexBlockShell
        blockId="blk-predictivemaintenance"
        code="FLT-20"
        title={t('Mantenimiento Predictivo y Telemetría ECM J1939')}
        subtitle={t('Diagnóstico SAE J1939/DTC en tiempo real, lámparas Red Stop, bloqueo de despacho y proyección de PM')}
        businessRulesKey="Fleet.PredictiveMaintenance"
        showBusinessRules={true}
        headerExtra={
          <VortexButton
            onClick={() => operations.loadAllData()}
            loading={loading} disabled={loading}
            variant="secondary"
            icon={RefreshCw}
          >
            {loading ? 'Sincronizando...' : 'Sincronizar'}
          </VortexButton>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Mantenimiento Predictivo')}
              message={error}
              onRetry={operations.loadAllData}
            />
          )}

          <PredictiveMaintenanceSummaryCards summary={summary} />

          <div className="border-b border-[var(--vtx-borderDefault)]">
            <VortexTabs
              activeTab={activeTab}
              onChange={(tab) => setActiveTab(tab as any)}
              tabs={[
                { id: 'ecm-telematics', label: 'Telemetría ECM & Diagnóstico J1939', icon: Activity },
                { id: 'dtc-faults', label: 'Monitor de Fallas DTC & Alertas de Taller', icon: AlertTriangle },
                { id: 'incidents-dispatch', label: 'Incidencias Activas & Bloqueo en Despacho', icon: ShieldAlert },
                { id: 'predictive-plans', label: 'Planes Predictivos & Proyección de Servicios', icon: Sliders },
              ]}
            />
          </div>

          {loading && !summary ? (
            <div className="py-12 flex justify-center">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <>
              {activeTab === 'ecm-telematics' && (
                <PredictiveMaintenanceEcmTab
                  telematics={telematics}
                  searchTerm={searchTerm}
                  onSearchChange={setSearchTerm}
                  onOpenTelematicsModal={() => setShowTelematicsModal(true)}
                />
              )}

              {activeTab === 'dtc-faults' && (
                <PredictiveMaintenanceDtcTab
                  dtcs={dtcs}
                  systemFilter={systemFilter}
                  onSystemFilterChange={setSystemFilter}
                  onOpenDtcModal={() => setShowDtcModal(true)}
                />
              )}

              {activeTab === 'incidents-dispatch' && (
                <PredictiveMaintenanceIncidentsTab
                  incidents={incidents}
                  incidentStatusFilter={incidentStatusFilter}
                  onStatusFilterChange={setIncidentStatusFilter}
                  onlyBlockedFilter={onlyBlockedFilter}
                  onOnlyBlockedChange={setOnlyBlockedFilter}
                  onOpenIncidentModal={() => setShowIncidentModal(true)}
                  onResolveIncident={operations.openResolveModal}
                />
              )}

              {activeTab === 'predictive-plans' && (
                <PredictiveMaintenancePlansTab
                  projections={projections}
                  plans={plans}
                  workshops={workshops}
                  onOpenPlanModal={() => setShowPlanModal(true)}
                  onOpenWorkshopModal={() => setShowWorkshopModal(true)}
                />
              )}
            </>
          )}

          <PredictiveMaintenanceTelematicsAndDtcModal
            showDtcModal={showDtcModal}
            onCloseDtcModal={() => setShowDtcModal(false)}
            dtcForm={dtcForm}
            onDtcFormChange={setDtcForm}
            onSubmitDtc={operations.handleCreateDtc}
            showTelematicsModal={showTelematicsModal}
            onCloseTelematicsModal={() => setShowTelematicsModal(false)}
            telematicsForm={telematicsForm}
            onTelematicsFormChange={setTelematicsForm}
            onSubmitTelematics={operations.handleRecordTelematics}
          />

          <PredictiveMaintenancePlanAndWorkshopModal
            showWorkshopModal={showWorkshopModal}
            onCloseWorkshopModal={() => setShowWorkshopModal(false)}
            workshopForm={workshopForm}
            onWorkshopFormChange={setWorkshopForm}
            onSubmitWorkshop={operations.handleCreateWorkshop}
            showPlanModal={showPlanModal}
            onClosePlanModal={() => setShowPlanModal(false)}
            planForm={planForm}
            onPlanFormChange={setPlanForm}
            onSubmitPlan={operations.handleCreatePlan}
          />

          <PredictiveMaintenanceIncidentModals
            showIncidentModal={showIncidentModal}
            onCloseIncidentModal={() => setShowIncidentModal(false)}
            incidentForm={incidentForm}
            onIncidentFormChange={setIncidentForm}
            onSubmitIncident={operations.handleReportIncident}
            workshops={workshops}
            showResolveModal={showResolveModal}
            onCloseResolveModal={() => setShowResolveModal(false)}
            selectedIncident={selectedIncident}
            resolveForm={resolveForm}
            onResolveFormChange={setResolveForm}
            onSubmitResolve={operations.handleResolveIncident}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default PredictiveMaintenanceView;
