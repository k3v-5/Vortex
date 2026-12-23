import React from 'react';
import { Activity, AlertTriangle, ShieldAlert } from 'lucide-react';

export function getSeverityBadge(severity: string): React.ReactElement {
  switch (severity?.toUpperCase()) {
    case 'CRITICA':
      return (
        <span className="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)] border border-[color:var(--vtx-semanticCritBorder)] animate-pulse">
          <ShieldAlert className="w-3 h-3" /> Crítica
        </span>
      );
    case 'ADVERTENCIA':
      return (
        <span className="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)] border border-[color:var(--vtx-semanticWarnBorder)]">
          <AlertTriangle className="w-3 h-3" /> Advertencia
        </span>
      );
    default:
      return (
        <span className="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-semibold bg-[color:var(--vtx-semanticCryoBg)] text-[color:var(--vtx-semanticCryoText)] border border-[color:var(--vtx-semanticCryoBorder)]">
          <Activity className="w-3 h-3" /> Informativa
        </span>
      );
  }
}

export function getHealthBadge(health: string): React.ReactElement {
  switch (health?.toUpperCase()) {
    case 'OPTIMO':
      return (
        <span className="px-2 py-0.5 rounded text-xs font-bold bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]">
          ÓPTIMO
        </span>
      );
    case 'EN_META':
      return (
        <span className="px-2 py-0.5 rounded text-xs font-bold bg-[color:var(--vtx-semanticOkBg)] text-[color:var(--vtx-semanticOkText)]">
          EN META
        </span>
      );
    case 'ALERTA_PREVENTIVA':
    case 'ALERTA':
      return (
        <span className="px-2 py-0.5 rounded text-xs font-bold bg-[color:var(--vtx-semanticWarnBg)] text-[color:var(--vtx-semanticWarnText)]">
          ALERTA
        </span>
      );
    case 'CRITICO':
    case 'RIESGO_ALTO':
      return (
        <span className="px-2 py-0.5 rounded text-xs font-bold bg-[color:var(--vtx-semanticCritBg)] text-[color:var(--vtx-semanticCritText)]">
          CRÍTICO
        </span>
      );
    default:
      return (
        <span className="px-2 py-0.5 rounded text-xs font-bold bg-[color:var(--vtx-bgSubtle)] text-[color:var(--vtx-textPrimary)]">
          {health}
        </span>
      );
  }
}
