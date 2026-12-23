// Vortex ERP - VortexCopyChip Component
// Clean Code & SOLID modularity (< 400 lines)

import React, { useState } from 'react';
import { Check, Copy } from 'lucide-react';
import { type VortexThemeTokens, copyTextToClipboard } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';

export interface VortexCopyChipProps {
  label?: string;
  value: string;
  onCopied?: (message: string) => void;
  tokens?: VortexThemeTokens;
}

export const VortexCopyChip: React.FC<VortexCopyChipProps> = ({
  label,
  value,
  onCopied,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { t } = useVortexI18n();
  const tokens = propTokens || ctxTokens;
  const [copied, setCopied] = useState(false);

  const handleCopy = (e: React.MouseEvent) => {
    e.stopPropagation();
    copyTextToClipboard(value);
    setCopied(true);
    if (onCopied) onCopied(`${t(label || 'Identificador')} ${t('copiado')}: ${value}`);
    setTimeout(() => setCopied(false), 1600);
  };

  return (
    <button
      type="button"
      onClick={handleCopy}
      title={`${t('Clic para copiar')} ${label ? t(label) : value}`}
      className="vortex-interactive inline-flex items-center gap-1.5 px-2 py-0.5 rounded font-mono text-[10px] border max-w-full"
      style={{
        backgroundColor: copied ? tokens.semanticOkBg : tokens.bgElevated,
        color: copied ? tokens.semanticOkText : tokens.textSecondary,
        borderColor: copied ? tokens.semanticOkBorder : tokens.borderDefault,
      }}
    >
      <span className="truncate">{value}</span>
      {copied ? (
        <Check className="w-3 h-3 shrink-0" />
      ) : (
        <Copy className="w-3 h-3 shrink-0 opacity-75" />
      )}
    </button>
  );
};

