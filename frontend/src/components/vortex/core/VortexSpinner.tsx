// Vortex ERP - VortexSpinner Component
// Clean Code & SOLID modularity (< 400 lines)

import React from 'react';
import { Snowflake } from 'lucide-react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';

export interface VortexSpinnerProps {
  variant?: 'radar' | 'bars' | 'cryo' | 'ring';
  size?: 'sm' | 'md' | 'lg';
  color?: string;
  label?: string;
  tokens?: VortexThemeTokens;
}

export const VortexSpinner: React.FC<VortexSpinnerProps> = ({
  variant = 'radar',
  size = 'md',
  color,
  label,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;
  const px = size === 'sm' ? 16 : size === 'lg' ? 30 : 20;

  return (
    <div className="inline-flex items-center gap-2" role="status" aria-live="polite">
      {variant === 'radar' && (
        <span
          className="relative inline-flex items-center justify-center rounded-full animate-spin shrink-0"
          style={{
            width: px,
            height: px,
            border: `1.5px solid ${tokens.borderDefault}`,
            borderTopColor: tokens.accentPrimary,
            borderRightColor: tokens.accentSecondary,
          }}
        >
          <span
            className="w-1.5 h-1.5 rounded-full"
            style={{ backgroundColor: tokens.accentPrimary }}
          />
        </span>
      )}

      {variant === 'bars' && (
        <span className="inline-flex items-end gap-0.5 shrink-0" style={{ height: px }}>
          {[0, 1, 2, 3].map((bar) => (
            <span
              key={bar}
              className="w-1 rounded-sm"
              style={{
                height: '100%',
                backgroundColor: bar % 2 === 0 ? tokens.accentPrimary : tokens.accentSecondary,
                animation: `vortexPulseBar 0.9s ease-in-out ${bar * 0.15}s infinite`,
              }}
            />
          ))}
        </span>
      )}

      {variant === 'cryo' && (
        <span
          className="inline-flex items-center justify-center rounded animate-spin shrink-0"
          style={{
            width: px,
            height: px,
            backgroundColor: tokens.semanticCryoBg,
            border: `1px solid ${tokens.semanticCryoBorder}`,
            color: tokens.semanticCryoText,
            animationDuration: '2.2s',
          }}
        >
          <Snowflake className="w-3.5 h-3.5" />
        </span>
      )}

      {variant === 'ring' && (
        <svg className="animate-spin shrink-0" width={px} height={px} viewBox="0 0 24 24" fill="none">
          <circle
            cx="12"
            cy="12"
            r="9"
            stroke={color || tokens.borderDefault}
            strokeOpacity={color ? 0.28 : 1}
            strokeWidth="2.5"
          />
          <path
            d="M21 12a9 9 0 00-9-9"
            stroke={color || tokens.accentPrimary}
            strokeWidth="2.5"
            strokeLinecap="round"
          />
        </svg>
      )}

      {label && (
        <span
          className="text-[11px] font-mono tracking-wider uppercase truncate"
          style={{ color: tokens.textSecondary }}
        >
          {label}
        </span>
      )}
    </div>
  );
};

