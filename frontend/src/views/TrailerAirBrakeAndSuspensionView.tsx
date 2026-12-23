import React from 'react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton, useVortexI18n,
} from '../components/vortex';
import { CheckCircle2, AlertTriangle } from 'lucide-react';
import {
  useTrailerAirBrakeState,
  useTrailerAirBrakeOperations,
  TrailerAirBrakeSummaryCards,
  TrailerAirBrakeTabs,
  TrailerAirBrakeModals,
} from './trailerAirBrakeAndSuspension';

export interface TrailerAirBrakeAndSuspensionViewProps {
  companyId?: number;
}

export const TrailerAirBrakeAndSuspensionView: React.FC<TrailerAirBrakeAndSuspensionViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const state = useTrailerAirBrakeState(initialCompanyId);
  const ops = useTrailerAirBrakeOperations(state);

  return (
    <VortexBlockShell
      blockId="blk-trailerairbrakeandsuspension"
      code="FLT-21"
      title={t('Mantenimiento de Remolques, Frenos de Aire y Suspensión')}
      subtitle="Operaciones de Flota · Diagnóstico Físico-Mecánico, Calibración de Vástagos, Circuitos Neumáticos y Certificación Físico-Mecánica-SCT"
      businessRulesKey="Fleet.TrailerAirBrakeAndSuspension"
      showBusinessRules={true}
    >
      <div className="p-4 space-y-6">
        {state.feedback && (
          <div
            className={`p-4 rounded-lg flex items-center justify-between text-sm ${
              state.feedback.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
            }`}
          >
            <div className="flex items-center gap-2">
              {state.feedback.type === 'success' ? (
                <CheckCircle2 className="w-4 h-4" />
              ) : (
                <AlertTriangle className="w-4 h-4" />
              )}
              <span>{state.feedback.message}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="sm"
              onClick={() => state.setFeedback(null)}
            >
              ×
            </VortexButton>
          </div>
        )}

        <TrailerAirBrakeSummaryCards kpis={state.kpis} />

        <TrailerAirBrakeTabs state={state} ops={ops} />

        <TrailerAirBrakeModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};
