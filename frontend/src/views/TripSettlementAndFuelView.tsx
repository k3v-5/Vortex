import React, { useEffect } from 'react';
import { RefreshCw, PlusCircle, CheckCircle2, X } from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  useTripSettlementAndFuelState,
  useTripSettlementAndFuelOperations,
  TripSettlementAndFuelSummaryCards,
  TripSettlementAndFuelTabs,
  TripSettlementDetailModal,
  TripSettlementFormModals,
  TripSettlementActionModals,
  TripSettlementFuelModals,
} from './tripSettlementAndFuel';

export interface TripSettlementAndFuelViewProps {
  companyId?: number;
}

export const TripSettlementAndFuelView: React.FC<TripSettlementAndFuelViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useTripSettlementAndFuelState(companyId);
  const operations = useTripSettlementAndFuelOperations(companyId, state);

  useEffect(() => {
    operations.loadData();
  }, [companyId]);

  const tabs = [
    { id: 'settlements', label: `1. Liquidaciones de Viaje (${state.settlements.length})` },
    { id: 'fuel', label: `2. Cargas de Diésel (${state.fuelLoads.length})` },
    { id: 'audit', label: '3. Auditoría de Rendimiento (km/L)' },
  ];

  return (
    <div className="space-y-6">
      <VortexBlockShell
        blockId="blk-settlements"
        code="ST-01"
        title={t('Liquidación de Viajes y Rendimiento de Combustible')}
        subtitle={t('Liquidación de fletes a operadores, auditoría de rendimiento diésel (km/L), conciliación de casetas y anticipos')}
        businessRulesKey="Fuel.DieselSettlement"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-2">
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={operations.loadData}
              loading={state.loading} disabled={state.loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
            {state.activeTab === 'settlements' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => state.setShowCreateSettlementModal(true)}
                icon={PlusCircle}
              >
                Nueva Liquidación
              </VortexButton>
            )}
            {state.activeTab === 'fuel' && (
              <VortexButton
                variant="primary"
                size="sm"
                onClick={() => state.setShowCreateFuelModal(true)}
                icon={PlusCircle}
              >
                Registrar Carga Diésel
              </VortexButton>
            )}
          </div>
        }
      />

      <TripSettlementAndFuelSummaryCards
        settlements={state.settlements}
        fuelLoads={state.fuelLoads}
      />

      {state.errorMsg && (
        <VortexErrorState
          code="ERR-SETTLEMENT"
          title={t('Error en Liquidación de Viajes')}
          message={state.errorMsg}
          onRetry={operations.loadData}
        />
      )}

      {state.successMsg && (
        <div
          style={{
            backgroundColor: tokens.semanticOkBg,
            borderColor: tokens.semanticOkBorder,
            color: tokens.semanticOkText,
          }}
          className="p-3.5 border rounded-xl flex items-center justify-between text-xs"
        >
          <div className="flex items-center gap-2 font-medium">
            <CheckCircle2 className="w-4 h-4 shrink-0" />
            <span>{state.successMsg}</span>
          </div>
          <VortexButton
            variant="ghost"
            size="xs"
            onClick={() => state.setSuccessMsg(null)}
            icon={X}
          />
        </div>
      )}

      <VortexTabs
        tabs={tabs}
        activeTab={state.activeTab}
        onChange={(id) => state.setActiveTab(id as 'settlements' | 'fuel' | 'audit')}
      />

      <TripSettlementAndFuelTabs
        activeTab={state.activeTab}
        tokens={tokens}
        settlements={state.settlements}
        fuelLoads={state.fuelLoads}
        searchFilter={state.searchFilter}
        setSearchFilter={state.setSearchFilter}
        statusFilter={state.statusFilter}
        setStatusFilter={state.setStatusFilter}
        fuelSearch={state.fuelSearch}
        setFuelSearch={state.setFuelSearch}
        sourceFilter={state.sourceFilter}
        setSourceFilter={state.setSourceFilter}
        auditFuelPrice={state.auditFuelPrice}
        setAuditFuelPrice={state.setAuditFuelPrice}
        onOpenCreateSettlement={() => state.setShowCreateSettlementModal(true)}
        onOpenCreateFuel={() => state.setShowCreateFuelModal(true)}
        onViewDetail={operations.handleViewDetail}
        onAddExpense={(id) => {
          state.setActiveSettlementId(id);
          state.setShowAddExpenseModal(true);
        }}
        onAddAdvance={(id) => {
          state.setActiveSettlementId(id);
          state.setShowAddAdvanceModal(true);
        }}
        onAuthorize={(id) => {
          state.setActiveSettlementId(id);
          state.setShowAuthorizeModal(true);
        }}
        onDisburse={(id) => {
          state.setActiveSettlementId(id);
          state.setShowPayModal(true);
        }}
        onAuditFuel={operations.handleRunFuelAudit}
        onViewFuelDetail={operations.handleViewFuelDetail}
      />

      {state.showDetailModal && state.selectedSettlement && (
        <TripSettlementDetailModal
          selectedSettlement={state.selectedSettlement}
          tokens={tokens}
          onClose={() => state.setShowDetailModal(false)}
        />
      )}

      <TripSettlementFormModals
        tokens={tokens}
        loading={state.loading}
        showCreateSettlementModal={state.showCreateSettlementModal}
        onCloseCreateSettlement={() => state.setShowCreateSettlementModal(false)}
        newSettlement={state.newSettlement}
        setNewSettlement={state.setNewSettlement}
        onSubmitCreateSettlement={operations.handleCreateSettlement}
        showAddExpenseModal={state.showAddExpenseModal}
        onCloseAddExpense={() => state.setShowAddExpenseModal(false)}
        newExpense={state.newExpense}
        setNewExpense={state.setNewExpense}
        onSubmitAddExpense={operations.handleAddExpense}
        showAddAdvanceModal={state.showAddAdvanceModal}
        onCloseAddAdvance={() => state.setShowAddAdvanceModal(false)}
        newAdvance={state.newAdvance}
        setNewAdvance={state.setNewAdvance}
        onSubmitAddAdvance={operations.handleAddAdvance}
      />

      <TripSettlementActionModals
        tokens={tokens}
        loading={state.loading}
        showAuthorizeModal={state.showAuthorizeModal}
        onCloseAuthorize={() => state.setShowAuthorizeModal(false)}
        authPayload={state.authPayload}
        setAuthPayload={state.setAuthPayload}
        onSubmitAuthorize={operations.handleAuthorize}
        showPayModal={state.showPayModal}
        onClosePay={() => state.setShowPayModal(false)}
        payBankRef={state.payBankRef}
        setPayBankRef={state.setPayBankRef}
        onSubmitPay={operations.handlePay}
      />

      <TripSettlementFuelModals
        tokens={tokens}
        loading={state.loading}
        showCreateFuelModal={state.showCreateFuelModal}
        onCloseCreateFuel={() => state.setShowCreateFuelModal(false)}
        newFuelLoad={state.newFuelLoad}
        setNewFuelLoad={state.setNewFuelLoad}
        onSubmitCreateFuel={operations.handleCreateFuelLoad}
        showAuditModal={state.showAuditModal}
        onCloseAuditModal={() => state.setShowAuditModal(false)}
        auditResult={state.auditResult}
        showFuelDetailModal={state.showFuelDetailModal}
        onCloseFuelDetailModal={() => state.setShowFuelDetailModal(false)}
        selectedFuelDetail={state.selectedFuelDetail}
      />
    </div>
  );
};
