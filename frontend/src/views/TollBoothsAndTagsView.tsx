import React, { useMemo, useEffect } from 'react';
import {
  CreditCard,
  Clock,
  AlertTriangle,
  RefreshCw,
  MapPin,
  ShieldCheck,
  Check,
  Navigation,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs, useVortexI18n,
} from '../components/vortex';
import {
  useTollBoothsAndTagsState,
  useTollBoothsAndTagsOperations,
  getCrossColumns,
  getDisputeColumns,
  getBoothColumns,
  TollBoothsAndTagsSummaryCards,
  TollBoothsAndTagsCrossesTab,
  TollBoothsAndTagsTagsTab,
  TollBoothsAndTagsDisputesTab,
  TollBoothsAndTagsBoothsTab,
  TollBoothsAndTagsRoutesTab,
  TollBoothsAndTagsBoothAndTagModals,
  TollBoothsAndTagsRouteAndCrossModals,
  TollBoothsAndTagsReconcileAndDisputeModals,
} from './tollBoothsAndTags';

export interface TollBoothsAndTagsViewProps {
  companyId?: number;
}

export const TollBoothsAndTagsView: React.FC<TollBoothsAndTagsViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId()
}) => {
  const { t } = useVortexI18n();
  const state = useTollBoothsAndTagsState();
  const operations = useTollBoothsAndTagsOperations({
    companyId: initialCompanyId,
    setLoading: state.setLoading,
    setErrorMsg: state.setErrorMsg,
    setSuccessMsg: state.setSuccessMsg,
    setDashboard: state.setDashboard,
    setCrosses: state.setCrosses,
    setTags: state.setTags,
    setBooths: state.setBooths,
    setRoutes: state.setRoutes,
    setDisputes: state.setDisputes,
    newBooth: state.newBooth,
    setNewBooth: state.setNewBooth,
    setShowCreateBoothModal: state.setShowCreateBoothModal,
    newTag: state.newTag,
    setNewTag: state.setNewTag,
    setShowCreateTagModal: state.setShowCreateTagModal,
    newRoute: state.newRoute,
    setNewRoute: state.setNewRoute,
    setShowCreateRouteModal: state.setShowCreateRouteModal,
    newCross: state.newCross,
    setNewCross: state.setNewCross,
    setShowCreateCrossModal: state.setShowCreateCrossModal,
    selectedCross: state.selectedCross,
    reconcileDto: state.reconcileDto,
    setShowReconcileCrossModal: state.setShowReconcileCrossModal,
    associateUuidDto: state.associateUuidDto,
    setShowAssociateUuidModal: state.setShowAssociateUuidModal,
    selectedDispute: state.selectedDispute,
    createDisputeDto: state.createDisputeDto,
    setShowCreateDisputeModal: state.setShowCreateDisputeModal,
    resolveDisputeDto: state.resolveDisputeDto,
    setShowResolveDisputeModal: state.setShowResolveDisputeModal,
  });

  useEffect(() => {
    operations.loadData();
  }, [initialCompanyId]);

  const crossColumns = useMemo(() => getCrossColumns({
    setSelectedCross: state.setSelectedCross,
    setReconcileDto: state.setReconcileDto,
    setShowReconcileCrossModal: state.setShowReconcileCrossModal,
    setAssociateUuidDto: state.setAssociateUuidDto,
    setShowAssociateUuidModal: state.setShowAssociateUuidModal,
    handleApproveCross: operations.handleApproveCross,
    setCreateDisputeDto: state.setCreateDisputeDto,
    setShowCreateDisputeModal: state.setShowCreateDisputeModal,
  }), [operations.handleApproveCross]);

  const disputeColumns = useMemo(() => getDisputeColumns({
    setSelectedDispute: state.setSelectedDispute,
    setResolveDisputeDto: state.setResolveDisputeDto,
    setShowResolveDisputeModal: state.setShowResolveDisputeModal,
  }), []);

  const boothColumns = useMemo(() => getBoothColumns(), []);

  const tabs = [
    { id: 'crosses', label: `Cruces & Conciliación (${state.crosses.length})`, icon: Clock },
    { id: 'tags', label: `Tags de Telepeaje (${state.tags.length})`, icon: CreditCard },
    { id: 'disputes', label: `Aclaraciones & Disputas (${state.disputes.length})`, icon: ShieldCheck },
    { id: 'booths', label: `Casetas & Tarifas (${state.booths.length})`, icon: MapPin },
    { id: 'routes', label: `Rutas Carreteras (${state.routes.length})`, icon: Navigation },
  ];

  return (
    <PermissionGuard screenKey="Master.TollBoothsAndTagsManagement">
      <VortexBlockShell
        blockId="blk-tollboothsandtags"
        code="MST-18"
        title={t('Gestión de Casetas de Peaje, Tags IAVE y Conciliación CFDI')}
        subtitle={t('Gobernanza Maestra y Operaciones · Control Carretero, Asignación RFID, Auditoría de Cruces vs Viajes y Fiscalización SAT')}
        businessRulesKey="Master.TollBoothsAndTags"
        showBusinessRules={true}
        headerExtra={
          <VortexButton
            onClick={operations.loadData}
            loading={state.loading} disabled={state.loading}
            variant="secondary"
            size="sm"
            icon={RefreshCw}
          >
            
            {t('Actualizar')}
          </VortexButton>
        }
      >
        <div className="p-4 space-y-6">
          {state.errorMsg && (
            <div className="bg-[var(--vtx-semanticCritBg)] border-l-4 border-[var(--vtx-semanticCritBorder)] p-4 rounded-r-md flex items-center justify-between">
              <div className="flex items-center gap-2 text-[var(--vtx-semanticCritText)] text-sm font-medium">
                <AlertTriangle className="w-5 h-5 flex-shrink-0" />
                <span>{state.errorMsg}</span>
              </div>
              <VortexButton variant="ghost" size="sm" onClick={() => state.setErrorMsg(null)}>×</VortexButton>
            </div>
          )}

          {state.successMsg && (
            <div className="bg-[var(--vtx-semanticOkBg)] border-l-4 border-[var(--vtx-semanticOkBorder)] p-4 rounded-r-md flex items-center justify-between">
              <div className="flex items-center gap-2 text-[var(--vtx-semanticOkText)] text-sm font-medium">
                <Check className="w-5 h-5 flex-shrink-0" />
                <span>{state.successMsg}</span>
              </div>
              <VortexButton variant="ghost" size="sm" onClick={() => state.setSuccessMsg(null)}>×</VortexButton>
            </div>
          )}

          {state.dashboard && (
            <TollBoothsAndTagsSummaryCards dashboard={state.dashboard} />
          )}

          <VortexTabs
            tabs={tabs}
            activeTab={state.activeTab}
            onChange={(tabId) => state.setActiveTab(tabId as any)}
          />

          {state.activeTab === 'crosses' && (
            <TollBoothsAndTagsCrossesTab
              crosses={state.crosses}
              columns={crossColumns}
              searchCrossTerm={state.searchCrossTerm}
              setSearchCrossTerm={state.setSearchCrossTerm}
              crossStatusFilter={state.crossStatusFilter}
              setCrossStatusFilter={state.setCrossStatusFilter}
              onOpenCreateCrossModal={() => state.setShowCreateCrossModal(true)}
            />
          )}

          {state.activeTab === 'tags' && (
            <TollBoothsAndTagsTagsTab
              tags={state.tags}
              onOpenCreateTagModal={() => state.setShowCreateTagModal(true)}
            />
          )}

          {state.activeTab === 'disputes' && (
            <TollBoothsAndTagsDisputesTab
              disputes={state.disputes}
              columns={disputeColumns}
            />
          )}

          {state.activeTab === 'booths' && (
            <TollBoothsAndTagsBoothsTab
              booths={state.booths}
              columns={boothColumns}
              onOpenCreateBoothModal={() => state.setShowCreateBoothModal(true)}
            />
          )}

          {state.activeTab === 'routes' && (
            <TollBoothsAndTagsRoutesTab
              routes={state.routes}
              onOpenCreateRouteModal={() => state.setShowCreateRouteModal(true)}
            />
          )}

          <TollBoothsAndTagsBoothAndTagModals
            showCreateBoothModal={state.showCreateBoothModal}
            setShowCreateBoothModal={state.setShowCreateBoothModal}
            handleCreateBooth={operations.handleCreateBooth}
            newBooth={state.newBooth}
            setNewBooth={state.setNewBooth}
            modalBoothCodeId={state.modalBoothCodeId}
            modalBoothNameId={state.modalBoothNameId}
            modalHighwaySectionId={state.modalHighwaySectionId}
            modalConcessionaireNameId={state.modalConcessionaireNameId}
            modalBoothStateId={state.modalBoothStateId}
            modalBoothMunicipalityId={state.modalBoothMunicipalityId}
            modalRateC5Id={state.modalRateC5Id}
            modalRateC9Id={state.modalRateC9Id}
            showCreateTagModal={state.showCreateTagModal}
            setShowCreateTagModal={state.setShowCreateTagModal}
            handleCreateTag={operations.handleCreateTag}
            newTag={state.newTag}
            setNewTag={state.setNewTag}
            modalTagNumberId={state.modalTagNumberId}
            modalTagProviderId={state.modalTagProviderId}
            modalTagVehicleId={state.modalTagVehicleId}
            modalTagDriverId={state.modalTagDriverId}
            modalTagBalanceId={state.modalTagBalanceId}
          />

          <TollBoothsAndTagsRouteAndCrossModals
            showCreateRouteModal={state.showCreateRouteModal}
            setShowCreateRouteModal={state.setShowCreateRouteModal}
            handleCreateRoute={operations.handleCreateRoute}
            newRoute={state.newRoute}
            setNewRoute={state.setNewRoute}
            modalRouteCodeId={state.modalRouteCodeId}
            modalRouteNameId={state.modalRouteNameId}
            modalRouteOriginId={state.modalRouteOriginId}
            modalRouteDestId={state.modalRouteDestId}
            modalRouteDistId={state.modalRouteDistId}
            modalRouteCostC5Id={state.modalRouteCostC5Id}
            modalRouteCostC9Id={state.modalRouteCostC9Id}
            showCreateCrossModal={state.showCreateCrossModal}
            setShowCreateCrossModal={state.setShowCreateCrossModal}
            handleCreateCross={operations.handleCreateCross}
            newCross={state.newCross}
            setNewCross={state.setNewCross}
            modalCrossTagId={state.modalCrossTagId}
            modalCrossBoothNameId={state.modalCrossBoothNameId}
            modalCrossHighwayId={state.modalCrossHighwayId}
            modalCrossVehicleId={state.modalCrossVehicleId}
            modalCrossAxleId={state.modalCrossAxleId}
            modalCrossAmountId={state.modalCrossAmountId}
          />

          <TollBoothsAndTagsReconcileAndDisputeModals
            showReconcileCrossModal={state.showReconcileCrossModal}
            setShowReconcileCrossModal={state.setShowReconcileCrossModal}
            selectedCross={state.selectedCross}
            handleReconcileCross={operations.handleReconcileCross}
            reconcileDto={state.reconcileDto}
            setReconcileDto={state.setReconcileDto}
            modalReconcileFolioId={state.modalReconcileFolioId}
            modalReconcileDriverId={state.modalReconcileDriverId}
            modalReconcileVehicleId={state.modalReconcileVehicleId}
            showAssociateUuidModal={state.showAssociateUuidModal}
            setShowAssociateUuidModal={state.setShowAssociateUuidModal}
            handleAssociateUuid={operations.handleAssociateUuid}
            associateUuidDto={state.associateUuidDto}
            setAssociateUuidDto={state.setAssociateUuidDto}
            modalAssociateUuidId={state.modalAssociateUuidId}
            showCreateDisputeModal={state.showCreateDisputeModal}
            setShowCreateDisputeModal={state.setShowCreateDisputeModal}
            handleCreateDispute={operations.handleCreateDispute}
            createDisputeDto={state.createDisputeDto}
            setCreateDisputeDto={state.setCreateDisputeDto}
            modalDisputeReasonId={state.modalDisputeReasonId}
            modalDisputeAmountId={state.modalDisputeAmountId}
            modalDisputeTicketId={state.modalDisputeTicketId}
            modalDisputeNotesId={state.modalDisputeNotesId}
            showResolveDisputeModal={state.showResolveDisputeModal}
            setShowResolveDisputeModal={state.setShowResolveDisputeModal}
            selectedDispute={state.selectedDispute}
            handleResolveDispute={operations.handleResolveDispute}
            resolveDisputeDto={state.resolveDisputeDto}
            setResolveDisputeDto={state.setResolveDisputeDto}
            modalResolveStatusId={state.modalResolveStatusId}
            modalResolveRefundId={state.modalResolveRefundId}
            modalResolveNotesId={state.modalResolveNotesId}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
