import React, { useId } from 'react';
import { useVortexTheme } from '../VortexThemeContext';
import { VortexThemeTokens } from '../vortex-tokens';

// ============================================================================
// VortexCheckbox
// ============================================================================

export interface VortexCheckboxProps {
  id?: string;
  name?: string;
  checked?: boolean;
  onChange?: (checked: boolean) => void;
  label?: React.ReactNode;
  description?: string;
  disabled?: boolean;
  className?: string;
  tokens?: VortexThemeTokens;
}

export const VortexCheckbox: React.FC<VortexCheckboxProps> = ({
  id: propId,
  name,
  checked = false,
  onChange,
  label,
  description,
  disabled = false,
  className = '',
  tokens: propTokens,
}) => {
  const autoId = useId();
  const id = propId || autoId;
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;

  return (
    <label
      htmlFor={id}
      className={`inline-flex items-start gap-2 cursor-pointer select-none font-mono text-xs ${
        disabled ? 'opacity-50 cursor-not-allowed' : ''
      } ${className}`}
    >
      <input
        id={id}
        name={name}
        type="checkbox"
        checked={checked}
        onChange={(e) => !disabled && onChange?.(e.target.checked)}
        disabled={disabled}
        className="sr-only"
      />
      <span
        className="w-4 h-4 rounded-[3px] border flex items-center justify-center shrink-0 mt-0.5 transition-colors"
        style={{
          backgroundColor: checked ? tokens.accentPrimary : tokens.bgSurface,
          borderColor: checked ? tokens.accentPrimary : tokens.borderDefault,
          color: tokens.accentPrimaryFg,
        }}
      >
        {checked && (
          <svg className="w-2.5 h-2.5 fill-current" viewBox="0 0 12 12">
            <path d="M10.28 2.28L4 8.56 1.72 6.28a.75.75 0 00-1.06 1.06l3 3a.75.75 0 001.06 0l7-7a.75.75 0 00-1.06-1.06z" />
          </svg>
        )}
      </span>
      {label && (
        <div className="flex flex-col">
          <span style={{ color: tokens.textPrimary }}>{label}</span>
          {description && (
            <span className="text-[10px]" style={{ color: tokens.textMuted }}>
              {description}
            </span>
          )}
        </div>
      )}
    </label>
  );
};

// ============================================================================
// VortexSwitch
// ============================================================================

export interface VortexSwitchProps {
  id?: string;
  checked: boolean;
  onChange: (checked: boolean) => void;
  label?: React.ReactNode;
  disabled?: boolean;
  tokens?: VortexThemeTokens;
}

export const VortexSwitch: React.FC<VortexSwitchProps> = ({
  id: propId,
  checked,
  onChange,
  label,
  disabled = false,
  tokens: propTokens,
}) => {
  const autoId = useId();
  const id = propId || autoId;
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;

  return (
    <label
      htmlFor={id}
      className={`inline-flex items-center gap-2 cursor-pointer select-none font-mono text-xs ${
        disabled ? 'opacity-50 cursor-not-allowed' : ''
      }`}
    >
      <input
        id={id}
        type="checkbox"
        checked={checked}
        onChange={(e) => !disabled && onChange(e.target.checked)}
        disabled={disabled}
        className="sr-only"
      />
      <span
        className="w-8 h-4 rounded-full p-0.5 transition-colors flex items-center shrink-0"
        style={{
          backgroundColor: checked ? tokens.accentPrimary : tokens.borderDefault,
        }}
      >
        <span
          className={`w-3 h-3 rounded-full transition-transform ${
            checked ? 'translate-x-4' : 'translate-x-0'
          }`}
          style={{ backgroundColor: tokens.accentPrimaryFg }}
        />
      </span>
      {label && <span style={{ color: tokens.textPrimary }}>{label}</span>}
    </label>
  );
};

// ============================================================================
// VortexRadio
// ============================================================================

export interface VortexRadioProps {
  id?: string;
  name?: string;
  value?: string | number;
  checked: boolean;
  onChange: (val: string) => void;
  label?: React.ReactNode;
  disabled?: boolean;
  className?: string;
  tokens?: VortexThemeTokens;
}

export const VortexRadio: React.FC<VortexRadioProps> = ({
  id: propId,
  name,
  value,
  checked,
  onChange,
  label,
  disabled = false,
  className = '',
  tokens: propTokens,
}) => {
  const autoId = useId();
  const id = propId || autoId;
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;

  return (
    <label
      htmlFor={id}
      className={`inline-flex items-center gap-2 cursor-pointer select-none font-mono text-xs ${
        disabled ? 'opacity-50 cursor-not-allowed' : ''
      } ${className}`}
    >
      <input
        id={id}
        name={name}
        type="radio"
        value={value}
        checked={checked}
        onChange={() => !disabled && onChange(String(value ?? ''))}
        disabled={disabled}
        className="sr-only"
      />
      <span
        className="w-4 h-4 rounded-full border flex items-center justify-center shrink-0 transition-colors"
        style={{
          borderColor: checked ? tokens.accentPrimary : tokens.borderDefault,
          backgroundColor: tokens.bgSurface,
        }}
      >
        {checked && (
          <span
            className="w-2 h-2 rounded-full"
            style={{ backgroundColor: tokens.accentPrimary }}
          />
        )}
      </span>
      {label && <span style={{ color: tokens.textPrimary }}>{label}</span>}
    </label>
  );
};
