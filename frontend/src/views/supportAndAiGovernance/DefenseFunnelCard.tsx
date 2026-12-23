import React from 'react';
import { useVortexTheme } from '../../components/vortex';
import { SupportGovernanceDashboard } from '../../types/support-copilot';

interface DefenseFunnelCardProps {
  dashboard: SupportGovernanceDashboard;
}

export const DefenseFunnelCard: React.FC<DefenseFunnelCardProps> = ({
  dashboard,
}) => {
  const { tokens } = useVortexTheme();

  return (
    <div
      className="p-6 rounded-2xl border space-y-4"
      style={{
        backgroundColor: tokens.bgElevated,
        borderColor: tokens.borderDefault,
      }}
    >
      <h3 className="text-sm font-bold font-mono uppercase" style={{ color: tokens.textPrimary }}>
        Embudo de Contención Operativa (Validador en Pantalla → Asistente IA → Ejecutivo Humano)
      </h3>

      <div className="space-y-3 font-mono text-xs">
        <div>
          <div className="flex justify-between mb-1">
            <span className="font-semibold text-[var(--vtx-semanticOkText)]">1ra Línea: Validador Reactivo en Pantalla</span>
            <span>
              {dashboard.tier1ContainmentRate}% ({dashboard.tier1ContainedCount} incidencias bloqueadas y corregidas)
            </span>
          </div>
          <div className="w-full h-3 rounded-full bg-[var(--vtx-bgElevated)] overflow-hidden">
            <div
              className="h-full bg-[var(--vtx-semanticOkText)] rounded-full"
              style={{ width: `${dashboard.tier1ContainmentRate}%` }}
            />
          </div>
        </div>

        <div>
          <div className="flex justify-between mb-1">
            <span className="font-semibold text-[var(--vtx-semanticCryoText)]">2da Línea: Asistente IA de Contexto</span>
            <span>
              {dashboard.tier2ResolutionRate}% ({dashboard.tier2AiHandledCount} resueltas por IA)
            </span>
          </div>
          <div className="w-full h-3 rounded-full bg-[var(--vtx-bgElevated)] overflow-hidden">
            <div
              className="h-full bg-[var(--vtx-semanticCryoText)] rounded-full"
              style={{ width: `${dashboard.tier2ResolutionRate}%` }}
            />
          </div>
        </div>

        <div>
          <div className="flex justify-between mb-1">
            <span className="font-semibold text-[var(--vtx-semanticWarnText)]">3ra Línea: Ejecutivo Humano de Mesa de Ayuda</span>
            <span>
              {dashboard.tier3EscalationRate}% ({dashboard.tier3ExecutiveEscalatedCount} escaladas)
            </span>
          </div>
          <div className="w-full h-3 rounded-full bg-[var(--vtx-bgElevated)] overflow-hidden">
            <div
              className="h-full bg-[var(--vtx-semanticWarnText)] rounded-full"
              style={{ width: `${dashboard.tier3EscalationRate}%` }}
            />
          </div>
        </div>
      </div>
    </div>
  );
};
