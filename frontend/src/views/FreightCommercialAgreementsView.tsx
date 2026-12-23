import React, { useEffect } from 'react';
import {
  DollarSign,
  CreditCard,
  CheckCircle,
  Plus,
  RefreshCw,
  AlertCircle,
  ArrowRightLeft,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  useVortexTheme,
  VortexButton,
  VortexBlockShell,
  VortexTabs, useVortexI18n,
} from '../components/vortex';
import { useFreightCommercialState } from './freightCommercialAgreements/useFreightCommercialState';
import { useFreightCommercialOperations } from './freightCommercialAgreements/useFreightCommercialOperations';
import { FreightCommercialSummaryCards } from './freightCommercialAgreements/FreightCommercialSummaryCards';
import { FreightCommercialTabs } from './freightCommercialAgreements/FreightCommercialTabs';
import { FreightCommercialModals } from './freightCommercialAgreements/FreightCommercialModals';

export interface FreightCommercialAgreementsViewProps {
  companyId?: number;
}

export const FreightCommercialAgreementsView: React.FC<FreightCommercialAgreementsViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useFreightCommercialState(companyId);
  const operations = useFreightCommercialOperations(state);

  const {
    selectedCompanyId,
    activeTab,
    setActiveTab,
    kpis,
    loadingKpis,
    gridRefreshKey,
    actionFeedback,
    setActionFeedback,
    setDepositForm,
    setShowDepositModal,
    setRefundForm,
    setShowRefundModal,
    setCreditNoteForm,
    setShowCreditNoteModal,
    setPaymentAppForm,
    setShowPaymentAppModal,
  } = state;

  const { loadKpis, handleRefreshAll, formatCurrency } = operations;

  useEffect(() => {
    loadKpis();
  }, [loadKpis]);

  return (
    <VortexBlockShell
      blockId="blk-freightcommercialagreements"
      code="COM-11"
      title={t('Convenios Comerciales y Depósitos de Clientes')}
      subtitle="Operaciones Comerciales · Acuerdos de Flete, Depósitos en Garantía, Notas de Crédito y Mesa de Aplicación de Pagos"
      businessRulesKey="Commercial.FreightCommercialAgreements"
      headerExtra={
        <div className="flex flex-wrap items-center gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={handleRefreshAll}
          >
            <RefreshCw className="w-3.5 h-3.5 mr-1" />
            
            {t('Sincronizar')}
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => {
              setDepositForm(prev => ({
                ...prev,
                depositFolio: `DEP-${Date.now().toString().slice(-6)}`,
              }));
              setShowDepositModal(true);
            }}
          >
            <DollarSign className="w-3.5 h-3.5 mr-1" />
            Registrar Depósito
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => {
              setRefundForm(prev => ({
                ...prev,
                refundFolio: `DEV-${Date.now().toString().slice(-6)}`,
              }));
              setShowRefundModal(true);
            }}
          >
            <ArrowRightLeft className="w-3.5 h-3.5 mr-1" />
            Devolución
          </VortexButton>
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={() => {
              setCreditNoteForm(prev => ({
                ...prev,
                creditNoteFolio: `NC-${Date.now().toString().slice(-6)}`,
              }));
              setShowCreditNoteModal(true);
            }}
          >
            <CreditCard className="w-3.5 h-3.5 mr-1" />
            Emitir NC
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => {
              setPaymentAppForm(prev => ({
                ...prev,
                applicationFolio: `APP-${Date.now().toString().slice(-6)}`,
                details: [],
              }));
              setShowPaymentAppModal(true);
            }}
          >
            <Plus className="w-3.5 h-3.5 mr-1" />
            Aplicar Pagos
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {actionFeedback && (
          <div
            className={`p-4 rounded-lg flex items-center justify-between text-sm ${
              actionFeedback.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
            }`}
          >
            <div className="flex items-center gap-2">
              {actionFeedback.type === 'success' ? <CheckCircle className="w-5 h-5" /> : <AlertCircle className="w-5 h-5" />}
              <span>{actionFeedback.message}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => setActionFeedback(null)}
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <FreightCommercialSummaryCards
          tokens={tokens}
          kpis={kpis}
          loadingKpis={loadingKpis}
          formatCurrency={formatCurrency}
        />

        <div className="rounded-xl border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] overflow-hidden shadow-sm p-4 space-y-4">
          <VortexTabs
            tokens={tokens}
            tabs={[
              { id: 'convenios', label: 'Convenios Comerciales' },
              { id: 'productos_folios', label: 'Productos y Adendas' },
              { id: 'depositos', label: 'Depósitos en Garantía' },
              { id: 'devoluciones', label: 'Devoluciones' },
              { id: 'notas_credito', label: 'Notas de Crédito' },
              { id: 'aplicaciones_pago', label: 'Aplicaciones de Pago' },
            ]}
            activeTab={activeTab}
            onChange={setActiveTab}
          />

          <FreightCommercialTabs
            activeTab={activeTab}
            selectedCompanyId={selectedCompanyId}
            gridRefreshKey={gridRefreshKey}
          />
        </div>

        <FreightCommercialModals state={state} operations={operations} />
      </div>
    </VortexBlockShell>
  );
};
