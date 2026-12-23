import React, { useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import { VortexBlockShell, VortexButton, useVortexI18n } from '../components/vortex';
import {
  useFuelDieselAuditState,
  useFuelDieselAuditOperations,
  FuelDieselAuditSummaryCards,
  FuelDieselAuditTabs,
  FuelDieselAuditVoucherModals,
  FuelDieselAuditEcmAndReconcileModals,
} from './fuelDieselAudit';

interface FuelDieselAuditViewProps {
  companyId?: number;
}

export const FuelDieselAuditView: React.FC<FuelDieselAuditViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useFuelDieselAuditState(companyId);
  const ops = useFuelDieselAuditOperations(state);

  useEffect(() => {
    ops.loadAllData();
  }, [ops.loadAllData]);

  return (
    <VortexBlockShell
      blockId="blk-fuel-diesel-audit"
      code="FLT-12"
      title={t('Auditoría Telemática de Diésel y Combustible')}
      subtitle={t('Emisión de Vales, Despachos en Bomba, Integración ECM CAN-Bus, Conciliación Fiscal y Precios TAR')}
      businessRulesKey="Fuel.FuelDieselAudit"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-2">
          <VortexButton
            onClick={ops.loadAllData}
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

        <FuelDieselAuditSummaryCards dashboard={state.dashboard} />

        <FuelDieselAuditTabs state={state} />

        <FuelDieselAuditVoucherModals state={state} ops={ops} />

        <FuelDieselAuditEcmAndReconcileModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};

export default FuelDieselAuditView;
