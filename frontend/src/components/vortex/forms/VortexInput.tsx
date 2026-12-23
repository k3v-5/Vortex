import React from 'react';
import { useVortexTheme } from '../VortexThemeContext';
import { VortexThemeTokens } from '../vortex-tokens';
import { useScreenDiagnostics } from '../diagnostics/ScreenDiagnosticContext';

export interface VortexInputProps {
  id?: string;
  name?: string;
  label?: React.ReactNode;
  type?: 'text' | 'number' | 'date' | 'time' | 'datetime-local' | 'email' | 'search' | 'password' | 'tel' | 'url' | 'range' | 'color';
  value?: string | number;
  onChange?: (val: string) => void;
  placeholder?: string;
  autoComplete?: string;
  disabled?: boolean;
  readOnly?: boolean;
  required?: boolean;
  autoFocus?: boolean;
  min?: number | string;
  max?: number | string;
  step?: number | string;
  maxLength?: number;
  className?: string;
  targetKey?: string;
  size?: 'xs' | 'sm' | 'md' | 'lg';
  invalid?: boolean;
  leadingIcon?: React.ElementType;
  icon?: React.ElementType;
  trailingIcon?: React.ElementType;
  onKeyDown?: (e: React.KeyboardEvent<HTMLInputElement>) => void;
  onBlur?: (e: React.FocusEvent<HTMLInputElement>) => void;
  onFocus?: (e: React.FocusEvent<HTMLInputElement>) => void;
  tokens?: VortexThemeTokens;
}

export const VortexInput: React.FC<VortexInputProps> = ({
  id,
  name,
  label,
  type = 'text',
  value,
  onChange,
  placeholder,
  autoComplete,
  disabled = false,
  readOnly = false,
  required = false,
  autoFocus = false,
  min,
  max,
  step,
  maxLength,
  className = '',
  targetKey,
  size = 'sm',
  invalid = false,
  leadingIcon: PropLeadingIcon,
  icon: PropIcon,
  trailingIcon: TrailingIcon,
  onKeyDown,
  onBlur,
  onFocus,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { reportFieldStatus } = useScreenDiagnostics();
  const tokens = propTokens || ctxTokens;
  const LeadingIcon = PropLeadingIcon || PropIcon;

  const handleBlur = (e: React.FocusEvent<HTMLInputElement>) => {
    const fieldKey = targetKey || name || id;
    if (fieldKey && (required || invalid)) {
      const textVal = String(e.target.value ?? '').trim();
      const missing = required && textVal.length === 0;
      const isValid = !missing && !invalid;
      const fieldLabel = typeof label === 'string' ? label.replace(/[:*]+$/, '').trim() : fieldKey;
      reportFieldStatus(
        {
          fieldName: fieldKey,
          fieldLabel,
          ruleType: missing ? 'REQUIRED' : 'VALIDATION',
          errorCode: missing ? 'FIELD_REQUIRED' : 'FIELD_INVALID',
          severity: 'ERROR',
          errorMessage: missing
            ? `El campo "${fieldLabel}" es obligatorio.`
            : `El campo "${fieldLabel}" requiere corrección.`,
          currentRawValue: type === 'password' ? '[REDACTADO]' : textVal.slice(0, 80),
        },
        isValid
      );
    }
    onBlur?.(e);
  };

  const sizeClasses = {
    xs: 'h-6 px-2 text-[11px]',
    sm: 'h-8 px-2.5 text-xs',
    md: 'h-9 px-3 text-xs',
    lg: 'h-10 px-3.5 text-sm',
  };

  const padLeft = LeadingIcon ? (size === 'xs' ? 'pl-6' : 'pl-8') : '';
  const padRight = TrailingIcon ? (size === 'xs' ? 'pr-6' : 'pr-8') : '';

  const inputElement = (
    <div className={`relative flex items-center w-full ${disabled ? 'opacity-60 cursor-not-allowed' : ''}`}>
      {LeadingIcon && (
        <span
          className="absolute left-2.5 flex items-center pointer-events-none text-xs"
          style={{ color: tokens.textMuted }}
        >
          <LeadingIcon className="w-3.5 h-3.5" />
        </span>
      )}
      <input
        id={id}
        name={name}
        data-vtx-target={targetKey || undefined}
        type={type}
        value={value ?? ''}
        onChange={(e) => onChange?.(e.target.value)}
        placeholder={placeholder}
        autoComplete={autoComplete}
        disabled={disabled}
        readOnly={readOnly}
        required={required}
        autoFocus={autoFocus}
        min={min}
        max={max}
        step={step}
        maxLength={maxLength}
        onKeyDown={onKeyDown}
        onBlur={handleBlur}
        onFocus={onFocus}
        className={`w-full font-mono rounded-[4px] border transition-colors outline-none focus:ring-1 ${sizeClasses[size]} ${padLeft} ${padRight} ${readOnly && !disabled ? 'cursor-not-allowed opacity-85' : ''} ${className}`}
        style={{
          backgroundColor: (disabled || readOnly) ? tokens.bgSubtle : tokens.bgSurface,
          borderColor: invalid ? tokens.semanticCritBorder : tokens.borderDefault,
          color: tokens.textPrimary,
          boxShadow: invalid ? `0 0 0 1px ${tokens.semanticCritBorder}` : undefined,
        }}
      />
      {TrailingIcon && (
        <span
          className="absolute right-2.5 flex items-center pointer-events-none text-xs"
          style={{ color: tokens.textMuted }}
        >
          <TrailingIcon className="w-3.5 h-3.5" />
        </span>
      )}
    </div>
  );

  if (label) {
    return (
      <div className="w-full space-y-1">
        <label className="block text-xs font-semibold" style={{ color: tokens.textPrimary }}>
          {label}
          {required && <span className="ml-0.5" style={{ color: tokens.semanticCritText }}>*</span>}
        </label>
        {inputElement}
      </div>
    );
  }

  return inputElement;
};
