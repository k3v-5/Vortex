import React, { useEffect } from 'react';
import {
  VortexBlockShell,
  VortexButton,
 useVortexI18n, } from '../components/vortex';
import { RefreshCw, CheckCircle2, AlertTriangle } from 'lucide-react';
import {
  useTireLifecycleState,
  useTireLifecycleOperations,
  TireLifecycleSummaryCards,
  TireLifecycleTabs,
  TireLifecycleModals,
} from './tireLifecycleManagement';

export interface TireLifecycleManagementViewProps {
  companyId?: number;
}

export const TireLifecycleManagementView: React.FC<TireLifecycleManagementViewProps> = () => {
  const { t } = useVortexI18n();
  const state = useTireLifecycleState();
  const ops = useTireLifecycleOperations(state);

  useEffect(() => {
    ops.loadAllData();
  }, []);

  return (
    <VortexBlockShell
      blockId="blk-tirelifecyclemanagement"
      code="MNT-09"
      title={t('Gestión de Ciclo de Vida y Montaje de Neumáticos')}
      subtitle={t('Control por Posición y Ejes · Medición de Milímetros de Rodamiento, Desmontaje, Reparaciones en Ruta y Renovado')}
      businessRulesKey="Maintenance.TireLifecycleManagement"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={ops.loadAllData}
            loading={state.loading} disabled={state.loading}
            icon={RefreshCw}
          >
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {state.feedbackMessage && (
          <div
            className={`p-4 rounded-xl flex items-center justify-between text-sm ${
              state.feedbackMessage.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            <div className="flex items-center gap-2">
              {state.feedbackMessage.type === 'success' ? (
                <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              ) : (
                <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              )}
              <span>{state.feedbackMessage.text}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setFeedbackMessage(null)}
              className="font-bold text-[var(--vtx-textMuted)] hover:text-[var(--vtx-textSecondary)]"
            >
              ×
            </VortexButton>
          </div>
        )}

        <TireLifecycleSummaryCards
          dashboard={state.dashboard}
          specifications={state.specifications}
          roadsideServices={state.roadsideServices}
        />

        <TireLifecycleTabs state={state} />

        <TireLifecycleModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};

export default TireLifecycleManagementView;
