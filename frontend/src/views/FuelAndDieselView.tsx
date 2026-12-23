import React, { useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import { VortexBlockShell, VortexButton, useVortexI18n } from '../components/vortex';
import {
  useFuelAndDieselState,
  useFuelAndDieselOperations,
  FuelAndDieselSummaryCards,
  FuelAndDieselTabs,
  FuelAndDieselVoucherModals,
  FuelAndDieselChargeModals,
  FuelAndDieselSecondaryModals,
} from './fuelAndDiesel';

interface FuelAndDieselViewProps {
  companyId?: number;
}

export const FuelAndDieselView: React.FC<FuelAndDieselViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useFuelAndDieselState(companyId);
  const ops = useFuelAndDieselOperations(state);

  useEffect(() => {
    ops.loadData();
  }, [ops.loadData]);

  return (
    <VortexBlockShell
      blockId="blk-fuelanddiesel"
      code="FLT-10"
      title={t('Gestión Integral de Combustible y Diésel')}
      subtitle={t('Gestión de Energía y Combustible · Vales Electrónicos, Cargas en Ruta, Conciliación Bancaria, Importación de Layouts y Dispersión a Liquidación')}
      businessRulesKey="Fuel.FuelAndDiesel"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-2">
          <VortexButton
            onClick={ops.loadData}
            loading={state.loading}
            variant="secondary"
            size="sm"
            icon={RefreshCw}
          >
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-4">
        {state.feedbackMessage && (
          <div
            className={`p-3 rounded-lg text-xs font-semibold flex items-center justify-between shadow-sm ${
              state.feedbackMessage.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            <span>{state.feedbackMessage.text}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setFeedbackMessage(null)}
            >
              ✕
            </VortexButton>
          </div>
        )}

        <FuelAndDieselSummaryCards summary={state.summary} />

        <FuelAndDieselTabs state={state} ops={ops} />

        <FuelAndDieselVoucherModals state={state} ops={ops} />

        <FuelAndDieselChargeModals state={state} ops={ops} />

        <FuelAndDieselSecondaryModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};

export default FuelAndDieselView;
