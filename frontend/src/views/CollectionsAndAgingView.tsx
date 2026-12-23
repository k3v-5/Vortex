import React, { useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexErrorState,
  VortexTabs,
 useVortexI18n, } from '../components/vortex';
import {
  useCollectionsAndAgingState,
  useCollectionsAndAgingOperations,
  CollectionsAndAgingSummaryCards,
  CollectionsAndAgingInvoicesTab,
  CollectionsAndAgingMatrixTab,
  CollectionsAndAgingForecastsTab,
  CollectionsAndAgingAddendasAndRulesTabs,
  CollectionsAndAgingInvoiceAndForecastModals,
  CollectionsAndAgingPaymentAndAddendaModals,
} from './collectionsAndAging';

export const CollectionsAndAgingView: React.FC = () => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useCollectionsAndAgingState();
  const ops = useCollectionsAndAgingOperations(state);

  useEffect(() => {
    ops.loadData();
  }, [state.bucketFilter, state.onlyOutstanding]);

  return (
    <PermissionGuard screenKey="Treasury.CollectionsAndAgingManagement">
      <VortexBlockShell
        blockId="blk-collectionsandaging"
        code="TRZ-03"
        title={t('Mesa de Control de Cobranza & Aging AR')}
        subtitle={t('Pronóstico de flujo semanal/mensual, antigüedad de saldos, validación de addendas comerciales retail y conciliación bancaria SPEI.')}
        businessRulesKey="Treasury.CollectionsAndAging"
        showBusinessRules={true}
        headerExtra={
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={ops.loadData}
          >
            <RefreshCw className={`w-3.5 h-3.5 mr-1 ${state.loading ? 'animate-spin' : ''}`} />
            
            {t('Actualizar')}
          </VortexButton>
        }
      >
        <div className="space-y-6">
          {state.feedbackMessage && state.feedbackMessage.type === 'error' && (
            <VortexErrorState
              title={t('Error en Mesa de Cobranza y Aging')}
              message={state.feedbackMessage.text}
              onRetry={ops.loadData}
            />
          )}
          {state.feedbackMessage && state.feedbackMessage.type === 'success' && (
            <div
              className="p-4 rounded-xl flex justify-between items-center text-sm"
              style={{
                background: tokens.semanticOkBg,
                border: `1px solid ${tokens.semanticOkBorder}`,
                color: tokens.semanticOkText,
              }}
            >
              <span className="font-medium">{state.feedbackMessage.text}</span>
              <VortexButton
                size="xs"
                variant="ghost"
                onClick={() => state.setFeedbackMessage(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <CollectionsAndAgingSummaryCards dashboard={state.dashboard} />

          <VortexTabs
            activeTab={state.activeTab}
            onChangeTab={(key) => state.setActiveTab(key as any)}
            tabs={[
              { id: 'invoices', label: 'Facturas & Cartera' },
              { id: 'aging', label: 'Matriz Aging AR' },
              { id: 'forecasts', label: 'Pronósticos de Flujo' },
              { id: 'addendas', label: 'Addendas Retail Masivas' },
              { id: 'billingRules', label: 'Reglas de Facturación' },
            ]}
          />

          {state.activeTab === 'invoices' && (
            <CollectionsAndAgingInvoicesTab
              tokens={tokens}
              searchTerm={state.searchTerm}
              setSearchTerm={state.setSearchTerm}
              bucketFilter={state.bucketFilter}
              setBucketFilter={state.setBucketFilter}
              onlyOutstanding={state.onlyOutstanding}
              setOnlyOutstanding={state.setOnlyOutstanding}
              invoices={state.invoices}
              onRecalculateAging={ops.handleRecalculateAging}
              onOpenNewInvoiceModal={() => state.setShowNewInvoiceModal(true)}
              onReconcile={(inv) => {
                state.setSelectedInvoice(inv);
                state.setReconcileForm((prev: any) => ({ ...prev, actualCollectedAmount: inv.outstandingBalance }));
                state.setShowReconcileModal(true);
              }}
              onAddenda={(inv) => {
                state.setSelectedInvoice(inv);
                state.setShowAddendaModal(true);
              }}
            />
          )}

          {state.activeTab === 'aging' && (
            <CollectionsAndAgingMatrixTab
              tokens={tokens}
              agingSummary={state.agingSummary}
            />
          )}

          {state.activeTab === 'forecasts' && (
            <CollectionsAndAgingForecastsTab
              tokens={tokens}
              forecasts={state.forecasts}
              onOpenNewForecastModal={() => {
                state.setNewForecastForm((prev: any) => ({
                  ...prev,
                  selectedInvoiceIds: state.invoices.filter((i) => i.outstandingBalance > 0).slice(0, 5).map((i) => i.id),
                }));
                state.setShowNewForecastModal(true);
              }}
              onOpenCloseForecastModal={(fc) => {
                state.setSelectedForecast(fc);
                state.setShowCloseForecastModal(true);
              }}
            />
          )}

          {(state.activeTab === 'addendas' || state.activeTab === 'billingRules') && (
            <CollectionsAndAgingAddendasAndRulesTabs
              tokens={tokens}
              activeTab={state.activeTab}
              billingRules={state.billingRules}
            />
          )}

          <CollectionsAndAgingInvoiceAndForecastModals
            tokens={tokens}
            showNewInvoiceModal={state.showNewInvoiceModal}
            setShowNewInvoiceModal={state.setShowNewInvoiceModal}
            newInvoiceForm={state.newInvoiceForm}
            setNewInvoiceForm={state.setNewInvoiceForm}
            onCreateInvoice={ops.handleCreateInvoice}
            showCloseForecastModal={state.showCloseForecastModal}
            setShowCloseForecastModal={state.setShowCloseForecastModal}
            selectedForecast={state.selectedForecast}
            closeForecastForm={state.closeForecastForm}
            setCloseForecastForm={state.setCloseForecastForm}
            onCloseForecast={ops.handleCloseForecast}
            showNewForecastModal={state.showNewForecastModal}
            setShowNewForecastModal={state.setShowNewForecastModal}
            newForecastForm={state.newForecastForm}
            setNewForecastForm={state.setNewForecastForm}
            invoices={state.invoices}
            onCreateForecast={ops.handleCreateForecast}
          />

          <CollectionsAndAgingPaymentAndAddendaModals
            tokens={tokens}
            showReconcileModal={state.showReconcileModal}
            setShowReconcileModal={state.setShowReconcileModal}
            selectedInvoice={state.selectedInvoice}
            reconcileForm={state.reconcileForm}
            setReconcileForm={state.setReconcileForm}
            onReconcilePayment={ops.handleReconcilePayment}
            showAddendaModal={state.showAddendaModal}
            setShowAddendaModal={state.setShowAddendaModal}
            addendaForm={state.addendaForm}
            setAddendaForm={state.setAddendaForm}
            onAttachAddenda={ops.handleAttachAddenda}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default CollectionsAndAgingView;
