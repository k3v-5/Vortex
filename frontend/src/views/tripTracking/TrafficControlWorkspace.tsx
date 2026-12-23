import React from 'react';
import { RefreshCw } from 'lucide-react';
import { VortexButton, VortexTabs, VortexSpinner, VortexErrorState, useVortexI18n } from '../../components/vortex';
import { useTrafficControlState } from '../trafficControl/useTrafficControlState';
import { TrafficControlSummaryCards } from '../trafficControl/TrafficControlSummaryCards';
import { TrafficControlMonitoringTab } from '../trafficControl/TrafficControlMonitoringTab';
import { TrafficControlTrackingLogsTab } from '../trafficControl/TrafficControlTrackingLogsTab';
import { TrafficControlReShipmentsTab } from '../trafficControl/TrafficControlReShipmentsTab';
import { TrafficControlAlertsTab } from '../trafficControl/TrafficControlAlertsTab';
import { TrafficControlPlacementsTab } from '../trafficControl/TrafficControlPlacementsTab';
import { TrafficControlPodTab } from '../trafficControl/TrafficControlPodTab';
import { TrafficControlTripModals } from '../trafficControl/TrafficControlTripModals';
import { TrafficControlAlertModals } from '../trafficControl/TrafficControlAlertModals';
import { TrafficControlPodModals } from '../trafficControl/TrafficControlPodModals';

export interface TrafficControlWorkspaceProps {
  companyId: number;
}

export const TrafficControlWorkspace: React.FC<TrafficControlWorkspaceProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useTrafficControlState(companyId);

  return (
    <div className="space-y-6">
      <div className="flex justify-end">
        <VortexButton variant="secondary" size="sm" onClick={state.loadData} icon={RefreshCw}>
          Actualizar Tráfico
        </VortexButton>
      </div>

      {state.error && (
        <VortexErrorState
          title={t('Error en Torre de Control de Tráfico')}
          message={state.error}
          onRetry={state.loadData}
        />
      )}

      <TrafficControlSummaryCards kpis={state.kpis} />

      <VortexTabs
        tabs={state.tabsConfig}
        activeTab={state.activeTab}
        onChange={(tabId) => state.setActiveTab(tabId as typeof state.activeTab)}
      />

      {state.loading ? (
        <div className="flex justify-center items-center py-20">
          <VortexSpinner size="lg" label="Sincronizando telemetría y eventos de tráfico..." />
        </div>
      ) : (
        <>
          {state.activeTab === 'torre_control' && (
            <TrafficControlMonitoringTab
              monitoringItems={state.monitoringItems}
              onOpenStatusModal={state.handleOpenStatusModal}
            />
          )}

          {state.activeTab === 'bitacora_ruta' && (
            <TrafficControlTrackingLogsTab
              trackingLogs={state.trackingLogs}
              onOpenLogModal={() => state.setShowLogModal(true)}
            />
          )}

          {state.activeTab === 'reembarques' && (
            <TrafficControlReShipmentsTab
              reShipments={state.reShipments}
              onOpenReShipmentModal={() => state.setShowReShipmentModal(true)}
              onOpenCompleteModal={state.handleOpenCompleteModal}
            />
          )}

          {state.activeTab === 'panel_alertas' && (
            <TrafficControlAlertsTab
              alerts={state.alerts}
              onOpenAlertModal={() => state.setShowAlertModal(true)}
              onAcknowledgeAlert={state.handleAcknowledgeAlert}
              onOpenResolveModal={state.handleOpenResolveModal}
            />
          )}

          {state.activeTab === 'colocacion_equipo' && (
            <TrafficControlPlacementsTab
              equipmentPlacements={state.equipmentPlacements}
              onOpenPlacementModal={() => state.setShowPlacementModal(true)}
              onUpdatePlacementStatus={state.handleUpdatePlacementStatus}
            />
          )}

          {state.activeTab === 'confirmacion_pod' && (
            <TrafficControlPodTab
              podDocuments={state.podDocuments}
              onOpenPodModal={() => state.setShowPodModal(true)}
              onOpenAuditModal={state.handleOpenAuditModal}
            />
          )}
        </>
      )}

      <TrafficControlTripModals
        showStatusModal={state.showStatusModal}
        onCloseStatusModal={() => state.setShowStatusModal(false)}
        statusForm={state.statusForm}
        setStatusForm={state.setStatusForm}
        onSubmitStatus={state.handleUpdateStatus}
        selectedMonitoringItem={state.selectedMonitoringItem}
        showLogModal={state.showLogModal}
        onCloseLogModal={() => state.setShowLogModal(false)}
        logForm={state.logForm}
        setLogForm={state.setLogForm}
        onSubmitLog={state.handleCreateLog}
        showReShipmentModal={state.showReShipmentModal}
        onCloseReShipmentModal={() => state.setShowReShipmentModal(false)}
        reShipmentForm={state.reShipmentForm}
        setReShipmentForm={state.setReShipmentForm}
        onSubmitReShipment={state.handleCreateReShipment}
        showCompleteModal={state.showCompleteModal}
        onCloseCompleteModal={() => state.setShowCompleteModal(false)}
        completeForm={state.completeForm}
        setCompleteForm={state.setCompleteForm}
        onSubmitComplete={state.handleCompleteReShipment}
        selectedReShipment={state.selectedReShipment}
      />

      <TrafficControlAlertModals
        showAlertModal={state.showAlertModal}
        onCloseAlertModal={() => state.setShowAlertModal(false)}
        alertForm={state.alertForm}
        setAlertForm={state.setAlertForm}
        onSubmitAlert={state.handleTriggerAlert}
        showResolveModal={state.showResolveModal}
        onCloseResolveModal={() => state.setShowResolveModal(false)}
        resolveForm={state.resolveForm}
        setResolveForm={state.setResolveForm}
        onSubmitResolve={state.handleResolveAlert}
        selectedAlert={state.selectedAlert}
      />

      <TrafficControlPodModals
        showPlacementModal={state.showPlacementModal}
        onClosePlacementModal={() => state.setShowPlacementModal(false)}
        placementForm={state.placementForm}
        setPlacementForm={state.setPlacementForm}
        onSubmitPlacement={state.handleCreatePlacement}
        showPodModal={state.showPodModal}
        onClosePodModal={() => state.setShowPodModal(false)}
        podForm={state.podForm}
        setPodForm={state.setPodForm}
        onSubmitPod={state.handleSubmitPod}
        showAuditModal={state.showAuditModal}
        onCloseAuditModal={() => state.setShowAuditModal(false)}
        auditForm={state.auditForm}
        setAuditForm={state.setAuditForm}
        onSubmitAudit={state.handleAuditPod}
        selectedPod={state.selectedPod}
      />
    </div>
  );
};
