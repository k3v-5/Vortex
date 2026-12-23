// Vortex ERP - VortexStatusBadge Component
// Clean Code & SOLID modularity (< 400 lines)

import React from 'react';
import { Snowflake, CheckCircle2, AlertTriangle, Lock, ShieldCheck } from 'lucide-react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';

export interface VortexStatusBadgeProps {
  status: string;
  labelOverride?: string;
  codeOverride?: string;
  tooltip?: string;
  size?: 'sm' | 'md';
  tokens?: VortexThemeTokens;
  children?: React.ReactNode;
}

export const VortexStatusBadge: React.FC<VortexStatusBadgeProps> = ({
  status,
  labelOverride,
  codeOverride,
  tooltip,
  size = 'md',
  tokens: propTokens,
  children,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t, isEnglish } = useVortexI18n();
  const tokens = propTokens || ctxTokens;

  const normalized = String(status || 'ON_TIME').toUpperCase();

  const map: Record<
    string,
    {
      code: string;
      label: string;
      bg: string;
      text: string;
      border: string;
      Icon: React.ElementType;
    }
  > = {
    CRYO_LOCK: {
      code: 'CRYO',
      label: 'Cryo Lock -20°C',
      bg: tokens.semanticCryoBg,
      text: tokens.semanticCryoText,
      border: tokens.semanticCryoBorder,
      Icon: Snowflake,
    },
    ON_TIME: {
      code: 'TRNS',
      label: isEnglish ? 'Nominal On Route' : 'Nominal En Ruta',
      bg: tokens.semanticOkBg,
      text: tokens.semanticOkText,
      border: tokens.semanticOkBorder,
      Icon: CheckCircle2,
    },
    SLA_WARN: {
      code: 'SLA!',
      label: isEnglish ? 'Thermal Variance' : 'Desviación Térmica',
      bg: tokens.semanticWarnBg,
      text: tokens.semanticWarnText,
      border: tokens.semanticWarnBorder,
      Icon: AlertTriangle,
    },
    CUSTOMS_HOLD: {
      code: 'HOLD',
      label: isEnglish ? 'DODA QR Review' : 'Revisión DODA QR',
      bg: tokens.semanticCritBg,
      text: tokens.semanticCritText,
      border: tokens.semanticCritBorder,
      Icon: Lock,
    },
    SETTLED_EPOD: {
      code: 'EPOD',
      label: isEnglish ? 'Settled CFDI 3.1' : 'Liquidado CFDI 3.1',
      bg: tokens.semanticOkBg,
      text: tokens.semanticOkText,
      border: tokens.semanticOkBorder,
      Icon: ShieldCheck,
    },
  };

  let cfg = map[normalized];
  if (!cfg) {
    if (
      normalized.includes('OK') ||
      normalized.includes('ACTIVO') ||
      normalized.includes('AUTORIZA') ||
      normalized.includes('APROBAD') ||
      normalized.includes('LIQUIDAD') ||
      normalized.includes('VIGENTE') ||
      normalized.includes('CONCILIAD') ||
      normalized.includes('ENTREGAD') ||
      normalized.includes('TIMBRAD') ||
      normalized.includes('PAGAD')
    ) {
      cfg = {
        code: codeOverride || 'OK',
        label: labelOverride || status,
        bg: tokens.semanticOkBg,
        text: tokens.semanticOkText,
        border: tokens.semanticOkBorder,
        Icon: CheckCircle2,
      };
    } else if (
      normalized.includes('WARN') ||
      normalized.includes('PEND') ||
      normalized.includes('RUTA') ||
      normalized.includes('TRANSIT') ||
      normalized.includes('REV') ||
      normalized.includes('PROCESO') ||
      normalized.includes('PARCIAL')
    ) {
      cfg = {
        code: codeOverride || 'PEND',
        label: labelOverride || status,
        bg: tokens.semanticWarnBg,
        text: tokens.semanticWarnText,
        border: tokens.semanticWarnBorder,
        Icon: AlertTriangle,
      };
    } else if (
      normalized.includes('CRIT') ||
      normalized.includes('ERR') ||
      normalized.includes('CANCEL') ||
      normalized.includes('RECHAZ') ||
      normalized.includes('BAJA') ||
      normalized.includes('BLOQ') ||
      normalized.includes('VENCID')
    ) {
      cfg = {
        code: codeOverride || 'CRIT',
        label: labelOverride || status,
        bg: tokens.semanticCritBg,
        text: tokens.semanticCritText,
        border: tokens.semanticCritBorder,
        Icon: Lock,
      };
    } else {
      cfg = {
        code: codeOverride || 'INFO',
        label: labelOverride || status,
        bg: tokens.semanticCryoBg,
        text: tokens.semanticCryoText,
        border: tokens.semanticCryoBorder,
        Icon: Snowflake,
      };
    }
  }

  const IconComp = cfg.Icon;
  const resolvedLabel = t(labelOverride || cfg.label);
  const resolvedCode = codeOverride || cfg.code;
  const statusMeaning =
    cfg.bg === tokens.semanticOkBg
      ? (isEnglish ? 'Favorable or active operational status' : 'Estado operativo favorable o vigente')
      : cfg.bg === tokens.semanticWarnBg
      ? (isEnglish ? 'Requires follow-up or in progress' : 'Requiere seguimiento o en proceso')
      : cfg.bg === tokens.semanticCritBg
      ? (isEnglish ? 'Priority attention, rejected or blocked' : 'Atención prioritaria, rechazo o bloqueo')
      : (isEnglish ? 'Informational operational indicator' : 'Indicador operativo informativo');

  return (
    <span
      data-vtx-tooltip={tooltip || resolvedLabel}
      data-vtx-tooltip-sub={statusMeaning}
      data-vtx-tooltip-badge={resolvedCode}
      className={`inline-flex items-center gap-1.5 max-w-full min-w-0 overflow-hidden font-mono font-semibold tracking-tight select-none whitespace-nowrap rounded cursor-help ${
        size === 'sm' ? 'px-2 py-0.5 text-[10px]' : 'px-2.5 py-1 text-[11px]'
      }`}
      style={{
        backgroundColor: cfg.bg,
        color: cfg.text,
        border: `1px solid ${cfg.border}`,
      }}
    >
      <IconComp className="w-3 h-3 shrink-0" aria-hidden="true" />
      <span className="opacity-75 shrink-0">[{resolvedCode}]</span>
      <span className="truncate min-w-0">{children || resolvedLabel}</span>
    </span>
  );
};

