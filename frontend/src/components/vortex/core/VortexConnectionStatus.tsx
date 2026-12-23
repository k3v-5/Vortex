// Vortex ERP - VortexConnectionStatus Component
// Clean Code & SOLID modularity (< 400 lines)

import React from 'react';
import { Wifi, WifiOff, PauseCircle, Clock } from 'lucide-react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';

export interface VortexConnectionStatusProps {
  state?: 'CONNECTED' | 'STOPPED_ONLINE' | 'STALE_SIGNAL' | 'OFFLINE' | string;
  speed?: number;
  lastPingSec?: number;
  size?: 'sm' | 'md';
  tokens?: VortexThemeTokens;
}

export const VortexConnectionStatus: React.FC<VortexConnectionStatusProps> = ({
  state = 'CONNECTED',
  speed = 0,
  lastPingSec = 4,
  size = 'sm',
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const tokens = propTokens || ctxTokens;

  const configs: Record<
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
    CONNECTED: {
      code: 'LIVE',
      label: `${t('En Ruta')} (${speed} km/h)`,
      bg: tokens.semanticOkBg,
      text: tokens.semanticOkText,
      border: tokens.semanticOkBorder,
      Icon: Wifi,
    },
    STOPPED_ONLINE: {
      code: 'IDLE-OK',
      label: t('Detenido · Transmitiendo'),
      bg: tokens.semanticCryoBg,
      text: tokens.semanticCryoText,
      border: tokens.semanticCryoBorder,
      Icon: PauseCircle,
    },
    STALE_SIGNAL: {
      code: 'STALE',
      label: `${t('Señal Antigua')} (${Math.floor(lastPingSec / 60)}m)`,
      bg: tokens.semanticWarnBg,
      text: tokens.semanticWarnText,
      border: tokens.semanticWarnBorder,
      Icon: Clock,
    },
    OFFLINE: {
      code: 'NO-SIG',
      label: t('Sin Señal GNSS'),
      bg: tokens.semanticCritBg,
      text: tokens.semanticCritText,
      border: tokens.semanticCritBorder,
      Icon: WifiOff,
    },
  };

  const cfg = configs[state] || configs.CONNECTED;
  const IconComp = cfg.Icon;

  return (
    <span
      title={`${t('Estado de telemetría')}: ${cfg.label} · ${t('Último paquete hace')} ${lastPingSec}s`}
      className={`inline-flex items-center gap-1.5 font-mono font-semibold rounded select-none whitespace-nowrap ${
        size === 'sm' ? 'px-2 py-0.5 text-[10px]' : 'px-2.5 py-1 text-[11px]'
      }`}
      style={{
        backgroundColor: cfg.bg,
        color: cfg.text,
        border: `1px solid ${cfg.border}`,
      }}
    >
      <IconComp className="w-3 h-3 shrink-0" />
      <span className="opacity-75">[{cfg.code}]</span>
      <span>{cfg.label}</span>
    </span>
  );
};

