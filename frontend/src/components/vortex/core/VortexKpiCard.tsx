// Vortex ERP - VortexKpiCard Component
// Clean Code & SOLID modularity (< 400 lines)

import React from 'react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { VortexComponentSkeleton } from './VortexComponentSkeleton';

export interface VortexKpiCardProps {
  code: string;
  title: string;
  value: string | number;
  unit?: string;
  delta?: string;
  deltaStatus?: 'ok' | 'warn' | 'crit' | 'cryo';
  spark?: number[];
  compactMobile?: boolean;
  skeleton?: boolean;
  tooltip?: string;
  tokens?: VortexThemeTokens;
}

export const VortexKpiCard: React.FC<VortexKpiCardProps> = ({
  code,
  title,
  value,
  unit,
  delta,
  deltaStatus = 'ok',
  spark = [],
  compactMobile = false,
  skeleton = false,
  tooltip,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;

  if (skeleton) return <VortexComponentSkeleton type="kpi" tokens={tokens} />;

  const deltaColors: Record<string, { bg: string; fg: string; border: string }> = {
    ok: { bg: tokens.semanticOkBg, fg: tokens.semanticOkText, border: tokens.semanticOkBorder },
    warn: {
      bg: tokens.semanticWarnBg,
      fg: tokens.semanticWarnText,
      border: tokens.semanticWarnBorder,
    },
    crit: {
      bg: tokens.semanticCritBg,
      fg: tokens.semanticCritText,
      border: tokens.semanticCritBorder,
    },
    cryo: {
      bg: tokens.semanticCryoBg,
      fg: tokens.semanticCryoText,
      border: tokens.semanticCryoBorder,
    },
  };
  const dCol = deltaColors[deltaStatus] || deltaColors.ok;

  return (
    <div
      data-vtx-tooltip={tooltip || `${title}: ${value}${unit ? ` ${unit}` : ''}`}
      data-vtx-tooltip-sub={delta || undefined}
      data-vtx-tooltip-badge={code || undefined}
      className={`${
        compactMobile ? 'p-2.5 gap-1.5' : 'p-3.5 gap-2.5'
      } border rounded-[6px] flex flex-col justify-between min-w-0 vortex-smooth-card`}
      style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
    >
      <div className="flex items-center justify-between gap-1.5 min-w-0">
        <span
          className={`${compactMobile ? 'text-[10px]' : 'text-[11px]'} font-medium truncate`}
          style={{ color: tokens.textSecondary }}
        >
          {title}
        </span>
        {code && (
          <span
            className="text-[9px] font-mono px-1 py-0.5 rounded shrink-0"
            style={{ backgroundColor: tokens.bgElevated, color: tokens.textMuted }}
          >
            {code.replace('KPI-', '')}
          </span>
        )}
      </div>

      <div className="flex items-baseline justify-between gap-1.5 flex-wrap min-w-0">
        <div className="flex items-baseline gap-1 min-w-0">
          <span
            className={`${
              compactMobile ? 'text-base' : 'text-xl'
            } font-bold font-mono tabular-nums tracking-tight truncate`}
            style={{ color: tokens.textPrimary }}
          >
            {value}
          </span>
          {unit && (
            <span className="text-[10px] font-mono shrink-0" style={{ color: tokens.textMuted }}>
              {unit}
            </span>
          )}
        </div>
        {delta && (
          <span
            title={delta}
            className="text-[9px] font-mono font-semibold px-1.5 py-0.5 rounded max-w-full truncate"
            style={{
              backgroundColor: dCol.bg,
              color: dCol.fg,
              border: `1px solid ${dCol.border}`,
            }}
          >
            {delta}
          </span>
        )}
      </div>

      {!compactMobile && spark.length > 0 && (
        <div
          className="flex items-end gap-1 h-5 pt-1 border-t"
          style={{ borderColor: tokens.borderDefault }}
        >
          {spark.map((v, i) => (
            <div
              key={i}
              className="flex-1 rounded-t transition-all"
              style={{
                height: `${Math.max(18, Math.min(100, v))}%`,
                backgroundColor:
                  i === spark.length - 1 ? tokens.accentPrimary : tokens.borderStrong,
              }}
            />
          ))}
        </div>
      )}
    </div>
  );
};

