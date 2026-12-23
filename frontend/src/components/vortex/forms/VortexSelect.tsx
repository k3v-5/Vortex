import React from 'react';
import { useVortexTheme } from '../VortexThemeContext';
import { VortexThemeTokens } from '../vortex-tokens';

export interface VortexSelectOption {
  value: string | number;
  label: string;
  disabled?: boolean;
}

export interface VortexSelectProps {
  id?: string;
  name?: string;
  label?: React.ReactNode;
  value?: string | number;
  onChange: (val: string) => void;
  options?: VortexSelectOption[];
  placeholder?: string;
  disabled?: boolean;
  required?: boolean;
  size?: 'xs' | 'sm' | 'md' | 'lg';
  invalid?: boolean;
  className?: string;
  targetKey?: string;
  tokens?: VortexThemeTokens;
  children?: React.ReactNode;
  ariaLabel?: string;
  title?: string;
}

export const VortexSelect: React.FC<VortexSelectProps> = ({
  id,
  name,
  label,
  value,
  onChange,
  options,
  placeholder,
  disabled = false,
  required = false,
  size = 'sm',
  invalid = false,
  className = '',
  targetKey,
  tokens: propTokens,
  children,
  ariaLabel,
  title,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;

  const sizeClasses = {
    xs: 'h-6 pl-2 pr-6 text-[11px]',
    sm: 'h-8 pl-2.5 pr-7 text-xs',
    md: 'h-9 pl-3 pr-8 text-xs',
    lg: 'h-10 pl-3.5 pr-9 text-sm',
  };

  const selectElement = (
    <div className={`relative inline-block w-full ${disabled ? 'opacity-60 cursor-not-allowed' : ''}`}>
      <select
        id={id}
        name={name}
        data-vtx-target={targetKey || undefined}
        aria-label={ariaLabel}
        title={title}
        value={value ?? ''}
        onChange={(e) => onChange(e.target.value)}
        disabled={disabled}
        required={required}
        className={`w-full font-mono rounded-[4px] border appearance-none transition-colors outline-none cursor-pointer focus:ring-1 ${sizeClasses[size]} ${className}`}
        style={{
          backgroundColor: disabled ? tokens.bgSubtle : tokens.bgSurface,
          borderColor: invalid ? tokens.semanticCritBorder : tokens.borderDefault,
          color: tokens.textPrimary,
        }}
      >
        {placeholder && (
          <option value="" disabled>
            {placeholder}
          </option>
        )}
        {options
          ? options.map((opt) => (
              <option key={String(opt.value)} value={opt.value} disabled={opt.disabled}>
                {opt.label}
              </option>
            ))
          : children}
      </select>
      <span
        className="absolute right-2.5 top-1/2 -translate-y-1/2 pointer-events-none text-xs"
        style={{ color: tokens.textMuted }}
      >
        ▼
      </span>
    </div>
  );

  if (label) {
    return (
      <div className="w-full space-y-1">
        <label className="block text-xs font-semibold" style={{ color: tokens.textPrimary }}>
          {label}
          {required && <span className="ml-0.5" style={{ color: tokens.semanticCritText }}>*</span>}
        </label>
        {selectElement}
      </div>
    );
  }

  return selectElement;
};
