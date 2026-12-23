import React from 'react';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { VortexThemeTokens } from '../vortex-tokens';

export interface VortexFormFieldProps {
  label?: string;
  required?: boolean;
  hint?: string;
  tooltip?: string;
  error?: string;
  htmlFor?: string;
  layout?: 'stack' | 'inline';
  targetKey?: string;
  className?: string;
  tokens?: VortexThemeTokens;
  children: React.ReactNode;
}

export const VortexFormField: React.FC<VortexFormFieldProps> = ({
  label,
  required = false,
  hint,
  tooltip,
  error,
  htmlFor,
  layout = 'stack',
  targetKey,
  className = '',
  tokens: propTokens,
  children,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { isEnglish } = useVortexI18n();
  const tokens = propTokens || ctxTokens;

  const isInline = layout === 'inline';

  return (
    <div
      data-vtx-target={targetKey || undefined}
      className={`${isInline ? 'flex items-center justify-between gap-3' : 'space-y-1'} ${className}`}
    >
      {label && (
        <label
          htmlFor={htmlFor}
          data-vtx-tooltip={tooltip || hint || undefined}
          className="text-[11px] font-mono font-bold flex items-center gap-1 select-none"
          style={{ color: error ? tokens.semanticCritText : tokens.textSecondary }}
        >
          <span>{label}</span>
          {required && (
            <span
              data-vtx-tooltip={isEnglish ? 'Required field' : 'Campo obligatorio'}
              className="font-bold text-[12px] cursor-help"
              style={{ color: tokens.semanticCritText }}
            >
              *
            </span>
          )}
        </label>
      )}
      <div className={isInline ? 'flex-1' : ''}>
        {children}
        {error && (
          <p className="text-[10px] font-mono mt-1 flex items-center gap-1" style={{ color: tokens.semanticCritText }}>
            <span>⚠</span>
            <span>{error}</span>
          </p>
        )}
        {!error && hint && (
          <p className="text-[10px] font-mono mt-0.5" style={{ color: tokens.textMuted }}>
            {hint}
          </p>
        )}
      </div>
    </div>
  );
};
