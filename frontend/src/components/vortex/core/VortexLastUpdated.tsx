// Vortex ERP - VortexLastUpdated Component
// Clean Code & SOLID modularity (< 400 lines)

import React from 'react';
import { RotateCcw } from 'lucide-react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';

export interface VortexLastUpdatedProps {
  secondsAgo: number;
  onSyncNow?: () => void;
  syncing?: boolean;
  tokens?: VortexThemeTokens;
}

export const VortexLastUpdated: React.FC<VortexLastUpdatedProps> = ({
  secondsAgo,
  onSyncNow,
  syncing = false,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const tokens = propTokens || ctxTokens;
  const isStale = secondsAgo > 30;

  return (
    <div
      className="inline-flex items-center gap-2 px-2.5 py-1 rounded-[6px] border text-[11px] font-mono"
      style={{
        backgroundColor: tokens.bgElevated,
        borderColor: isStale ? tokens.semanticWarnBorder : tokens.borderDefault,
        color: isStale ? tokens.semanticWarnText : tokens.textSecondary,
      }}
    >
      <span
        className={`w-2 h-2 rounded-full shrink-0 ${syncing ? 'animate-ping' : ''}`}
        style={{ backgroundColor: isStale ? tokens.semanticWarnText : tokens.semanticOkText }}
      />
      <span className="tabular-nums truncate">
        {syncing
          ? t('Sincronizando telemetría CAN-Bus...')
          : `${t('Última señal hace')} ${secondsAgo} s · CST (UTC-6)`}
      </span>
      {onSyncNow && (
        <button
          type="button"
          onClick={onSyncNow}
          disabled={syncing}
          title={t('Forzar sincronización inmediata')}
          className="vortex-interactive p-1 rounded hover:opacity-80 disabled:opacity-40"
          style={{ color: tokens.accentPrimary }}
          aria-label={t('Sincronizar ahora')}
        >
          <RotateCcw className={`w-3 h-3 ${syncing ? 'animate-spin' : ''}`} />
        </button>
      )}
    </div>
  );
};

