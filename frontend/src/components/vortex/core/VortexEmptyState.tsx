// Vortex ERP - VortexEmptyState Component
// Clean Code & SOLID modularity (< 400 lines)

import React from 'react';
import { Search } from 'lucide-react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexButton } from './VortexButton';

export interface VortexEmptyStateProps {
  title: string;
  description: string;
  actionLabel?: string;
  onAction?: () => void;
  tokens?: VortexThemeTokens;
}

export const VortexEmptyState: React.FC<VortexEmptyStateProps> = ({
  title,
  description,
  actionLabel,
  onAction,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const tokens = propTokens || ctxTokens;

  return (
    <div
      className="p-8 rounded-[6px] border text-center space-y-3"
      style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
    >
      <Search className="w-8 h-8 mx-auto opacity-50" style={{ color: tokens.textMuted }} />
      <div className="space-y-1 max-w-md mx-auto">
        <h4 className="text-xs font-bold font-mono uppercase" style={{ color: tokens.textPrimary }}>
          {t(title)}
        </h4>
        <p className="text-xs" style={{ color: tokens.textSecondary }}>
          {t(description)}
        </p>
      </div>
      {actionLabel && onAction && (
        <div className="pt-1">
          <VortexButton variant="primary" size="sm" onClick={onAction} tokens={tokens}>
            {t(actionLabel)}
          </VortexButton>
        </div>
      )}
    </div>
  );
};

