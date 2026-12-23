import React, { useEffect } from 'react';
import { VortexBlockShell, VortexButton, VortexErrorState, useVortexI18n } from '../components/vortex';
import { RefreshCw } from 'lucide-react';
import {
  useFreightBillingState,
  useFreightBillingOperations,
  FreightBillingSummaryCards,
  FreightBillingTabs,
  FreightBillingModals,
} from './freightBilling';

interface FreightBillingViewProps {
  companyId?: number;
}

export const FreightBillingView: React.FC<FreightBillingViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useFreightBillingState();
  const ops = useFreightBillingOperations(state, companyId);

  useEffect(() => {
    ops.loadData();
  }, [ops.loadData]);

  return (
    <VortexBlockShell
      blockId="blk-freightbilling"
      code="FLT-09"
      title={t('Facturación de Fletes y CFDI 4.0 Carta Porte')}
      subtitle="Operaciones de Flota · Emisión Masiva de Fletes, Retención IVA 4%, Timbrado Multi-PAC con Failover y Addendas Comerciales"
      businessRulesKey="Fleet.FreightBilling"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={ops.loadData}
            loading={state.loading}
            icon={RefreshCw}
          >
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-4">
        {state.actionMessage?.type === 'error' && (
          <VortexErrorState
            title={t('Error en Facturación de Fletes')}
            message={state.actionMessage.text}
            onRetry={ops.loadData}
          />
        )}

        {state.actionMessage && state.actionMessage.type !== 'error' && (
          <div
            className={`p-3 rounded-lg text-xs font-semibold flex items-center justify-between shadow-sm ${
              state.actionMessage.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCryoBg)] border border-[var(--vtx-semanticCryoBorder)] text-[var(--vtx-semanticCryoText)]'
            }`}
          >
            <span>{state.actionMessage.text}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setActionMessage(null)}
            >
              ✕
            </VortexButton>
          </div>
        )}

        <FreightBillingSummaryCards stats={state.stats} />

        <FreightBillingTabs state={state} ops={ops} />

        <FreightBillingModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};

export default FreightBillingView;
