import React from 'react';
import { useVortexTheme } from '../VortexThemeContext';
import { VortexThemeTokens } from '../vortex-tokens';

export interface VortexTextareaProps {
  id?: string;
  name?: string;
  label?: React.ReactNode;
  value?: string;
  onChange?: (val: string) => void;
  placeholder?: string;
  rows?: number;
  maxLength?: number;
  showCount?: boolean;
  disabled?: boolean;
  readOnly?: boolean;
  required?: boolean;
  invalid?: boolean;
  size?: 'xs' | 'sm' | 'md' | 'lg';
  className?: string;
  tokens?: VortexThemeTokens;
  onKeyDown?: (e: React.KeyboardEvent<HTMLTextAreaElement>) => void;
  onBlur?: (e: React.FocusEvent<HTMLTextAreaElement>) => void;
}

export const VortexTextarea: React.FC<VortexTextareaProps> = ({
  id,
  name,
  label,
  value,
  onChange,
  placeholder,
  rows = 3,
  maxLength,
  showCount = false,
  disabled = false,
  readOnly = false,
  required = false,
  invalid = false,
  size = 'sm',
  className = '',
  tokens: propTokens,
  onKeyDown,
  onBlur,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const tokens = propTokens || ctxTokens;

  const sizeClasses = {
    xs: 'text-[11px] p-1.5',
    sm: 'text-xs p-2',
    md: 'text-xs p-2.5',
    lg: 'text-sm p-3',
  };

  const textareaElement = (
    <div className={`w-full ${disabled ? 'opacity-60 cursor-not-allowed' : ''}`}>
      <textarea
        id={id}
        name={name}
        value={value ?? ''}
        onChange={(e) => onChange?.(e.target.value)}
        placeholder={placeholder}
        rows={rows}
        maxLength={maxLength}
        disabled={disabled}
        readOnly={readOnly}
        required={required}
        onKeyDown={onKeyDown}
        onBlur={onBlur}
        className={`w-full font-mono rounded-[4px] border transition-colors outline-none resize-y focus:ring-1 ${sizeClasses[size]} ${className}`}
        style={{
          backgroundColor: disabled ? tokens.bgSubtle : tokens.bgSurface,
          borderColor: invalid ? tokens.semanticCritBorder : tokens.borderDefault,
          color: tokens.textPrimary,
          boxShadow: invalid ? `0 0 0 1px ${tokens.semanticCritBorder}` : undefined,
        }}
      />
      {showCount && maxLength && (
        <div className="flex justify-end mt-1 text-[10px] font-mono" style={{ color: tokens.textMuted }}>
          {(value || '').length} / {maxLength}
        </div>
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
        {textareaElement}
      </div>
    );
  }

  return textareaElement;
};
