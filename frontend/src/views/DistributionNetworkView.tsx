import React, { useEffect } from 'react';
import { RefreshCw, Plus } from 'lucide-react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import {
  useDistributionNetworkState,
  useDistributionNetworkOperations,
  DistributionNetworkSummaryCards,
  DistributionNetworkCentersTab,
  DistributionNetworkBrowsersTab,
  DistributionNetworkProximityTab,
  DistributionNetworkLookupsTab,
  DistributionNetworkCenterAndAddressModals,
  DistributionNetworkScheduleAndClientModals,
  DistributionNetworkSlaAndUserModals,
  DistributionNetworkDetailModal,
} from './distributionNetwork';

export const DistributionNetworkView: React.FC = () => {
  const { t } = useVortexI18n();
  const state = useDistributionNetworkState();
  const ops = useDistributionNetworkOperations(state);

  useEffect(() => {
    ops.loadData();
  }, []);

  return (
    <PermissionGuard screenKey="Fleet.DistributionNetworkManagement">
      <VortexBlockShell
        blockId="blk-distribution-network-root"
        code="DIS-01"
        title={t('Red de Distribución Logística & CEDIS')}
        subtitle={t('Gestión integral de concesionarios, centros de distribución, puntos de enlace, acuerdos SLA y geocercas')}
        businessRulesKey="Logistics.DistributionNetwork"
        headerExtra={
          <div className="flex items-center gap-3">
            <VortexButton
              variant="ghost"
              icon={RefreshCw}
              onClick={ops.loadData}
              loading={state.loading} disabled={state.loading}
            >
              {state.loading ? 'Actualizando...' : 'Actualizar'}
            </VortexButton>
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={ops.handleOpenNewCenterModal}
            >
              Nuevo Centro
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          {state.error && (
            <VortexErrorState
              title={t('Error en Red de Distribución')}
              message={state.error}
              onRetry={ops.loadData}
            />
          )}

          <DistributionNetworkSummaryCards summary={state.summary} />

          <VortexTabs
            tabs={[
              { id: 'centers', label: 'Centros de Distribución & CEDIS' },
              { id: 'map-browser', label: 'Navegación Geográfica & Tramos' },
              { id: 'proximity', label: 'Validación de Geocercas & Proximidad' },
              { id: 'lookups', label: 'Catálogo de Selectores Pick' },
            ]}
            activeTab={state.activeTab}
            onChange={state.setActiveTab}
          />

          {state.activeTab === 'centers' && (
            <DistributionNetworkCentersTab
              loading={state.loading}
              centers={state.centers}
              onOpenDetail={ops.handleOpenDetail}
            />
          )}

          {state.activeTab === 'map-browser' && (
            <DistributionNetworkBrowsersTab />
          )}

          {state.activeTab === 'proximity' && (
            <DistributionNetworkProximityTab
              centers={state.centers}
              proximityRequest={state.proximityRequest}
              setProximityRequest={state.setProximityRequest}
              proximityResult={state.proximityResult}
              validatingProximity={state.validatingProximity}
              onValidateProximity={ops.handleValidateProximity}
            />
          )}

          {state.activeTab === 'lookups' && (
            <DistributionNetworkLookupsTab
              selectedLookupItem={state.selectedLookupItem}
              setSelectedLookupItem={state.setSelectedLookupItem}
            />
          )}

          <DistributionNetworkDetailModal
            isOpen={state.showDetailModal}
            onClose={() => state.setShowDetailModal(false)}
            loadingDetail={state.loadingDetail}
            centerDetail={state.centerDetail}
            onConfigureAddress={(addr) => {
              state.setAddressForm(addr);
              state.setShowAddressModal(true);
            }}
            onConfigureSchedule={(sched) => {
              state.setScheduleForm(sched);
              state.setShowScheduleModal(true);
            }}
            onOpenClientModal={() => state.setShowClientModal(true)}
            onOpenSlaModal={() => state.setShowSlaModal(true)}
            onOpenUserModal={() => state.setShowUserModal(true)}
          />

          <DistributionNetworkCenterAndAddressModals
            showCenterModal={state.showCenterModal}
            onCloseCenterModal={() => state.setShowCenterModal(false)}
            selectedCenterId={state.selectedCenterId}
            centerForm={state.centerForm}
            setCenterForm={state.setCenterForm}
            onSaveCenter={ops.handleSaveCenter}
            showAddressModal={state.showAddressModal}
            onCloseAddressModal={() => state.setShowAddressModal(false)}
            addressForm={state.addressForm}
            setAddressForm={state.setAddressForm}
            onSaveAddress={ops.handleSaveAddress}
          />

          <DistributionNetworkScheduleAndClientModals
            showScheduleModal={state.showScheduleModal}
            onCloseScheduleModal={() => state.setShowScheduleModal(false)}
            scheduleForm={state.scheduleForm}
            setScheduleForm={state.setScheduleForm}
            onSaveSchedule={ops.handleSaveSchedule}
            showClientModal={state.showClientModal}
            onCloseClientModal={() => state.setShowClientModal(false)}
            clientForm={state.clientForm}
            setClientForm={state.setClientForm}
            onSaveClient={ops.handleSaveClient}
          />

          <DistributionNetworkSlaAndUserModals
            showSlaModal={state.showSlaModal}
            onCloseSlaModal={() => state.setShowSlaModal(false)}
            slaForm={state.slaForm}
            setSlaForm={state.setSlaForm}
            onSaveSla={ops.handleSaveSla}
            showUserModal={state.showUserModal}
            onCloseUserModal={() => state.setShowUserModal(false)}
            userForm={state.userForm}
            setUserForm={state.setUserForm}
            onSaveUser={ops.handleSaveUser}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default DistributionNetworkView;
