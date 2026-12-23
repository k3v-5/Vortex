// Vortex ERP - VortexValidatedInput Component
// Clean Code & SOLID modularity (< 400 lines)

import React, { useState, useEffect } from 'react';
import { AlertTriangle } from 'lucide-react';
import { type VortexThemeTokens } from '../vortex-tokens';
import { useVortexTheme } from '../VortexThemeContext';
import { useVortexI18n } from '../VortexI18nContext';
import { useScreenDiagnostics } from '../VortexScreenDiagnosticAssistant';

export interface VortexValidatedInputProps {
  id?: string;
  type?: string;
  label: string;
  value: string;
  onChange: (val: string) => void;
  ruleType?: 'ISO6346' | 'RFC' | 'UUID' | 'DECIMAL' | 'REQUIRED' | string;
  validationRule?: string;
  helperText?: string;
  autoSaveStatus?: string;
  placeholder?: string;
  disabled?: boolean;
  readOnly?: boolean;
  tokens?: VortexThemeTokens;
}

export const VortexValidatedInput: React.FC<VortexValidatedInputProps> = ({
  id,
  type = 'text',
  label,
  value,
  onChange,
  ruleType,
  validationRule,
  helperText,
  autoSaveStatus,
  placeholder,
  disabled = false,
  readOnly = false,
  tokens: propTokens,
}) => {
  const { tokens: ctxTokens } = useVortexTheme();
  const { isEnglish } = useVortexI18n();
  const tokens = propTokens || ctxTokens;
  const { reportFieldStatus } = useScreenDiagnostics();

  const effectiveRule = ruleType || validationRule || 'REQUIRED';
  const [isTouched, setIsTouched] = useState(false);
  let isValid = true;
  let errorMsg = '';

  if (effectiveRule === 'ISO6346') {
    const regex = /^[A-Z]{4}-\d{6}-\d$/;
    isValid = regex.test(value);
    if (!isValid) {
      errorMsg = isEnglish
        ? 'Invalid ISO-6346 container format. Example: MSKU-908412-0'
        : 'Formato de contenedor ISO-6346 inválido. Ejemplo: MSKU-908412-0';
    }
  } else if (effectiveRule === 'RFC') {
    const regex = /^[A-Z&Ñ]{3,4}\d{6}[A-Z0-9]{3}$/;
    isValid = regex.test(value);
    if (!isValid) {
      errorMsg = isEnglish
        ? 'Invalid SAT RFC (12 to 13 alphanumeric characters with check digits).'
        : 'RFC SAT inválido (12 a 13 caracteres alfanuméricos con homoclave).';
    }
  } else if (effectiveRule === 'UUID') {
    const regex = /^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$/;
    isValid = regex.test(value);
    if (!isValid) {
      errorMsg = isEnglish
        ? 'Invalid SAT fiscal UUID (36-character 8-4-4-4-12 format).'
        : 'UUID fiscal del SAT inválido (formato de 36 caracteres 8-4-4-4-12).';
    }
  } else if (effectiveRule === 'DECIMAL') {
    const num = Number(value);
    isValid = value.trim() !== '' && !isNaN(num) && num >= 0;
    if (!isValid) {
      errorMsg = isEnglish
        ? 'Enter a valid numeric amount greater than or equal to 0.00.'
        : 'Ingresa un importe numérico válido mayor o igual a 0.00.';
    }
  } else if (effectiveRule === 'REQUIRED') {
    isValid = value.trim().length > 0;
    if (!isValid) {
      errorMsg = isEnglish ? 'This field is required.' : 'Este campo es obligatorio.';
    }
  }

  const showError = !isValid && (isTouched || value.length > 0);

  useEffect(() => {
    reportFieldStatus(
      {
        fieldName: id || label,
        fieldLabel: label,
        ruleType: effectiveRule,
        errorCode: `VAL-${effectiveRule}`,
        severity: 'ERROR',
        errorMessage: errorMsg,
        currentRawValue: value,
      },
      isValid
    );
  }, [id, label, effectiveRule, errorMsg, value, isValid, reportFieldStatus]);

  return (
    <div className="space-y-1.5">
      <div className="flex items-center justify-between gap-2">
        <label
          htmlFor={id}
          className="text-xs font-semibold uppercase tracking-wider font-mono"
          style={{ color: tokens.textPrimary }}
        >
          {label}
        </label>
        {autoSaveStatus && (
          <span className="text-[10px] font-mono" style={{ color: tokens.textMuted }}>
            {autoSaveStatus}
          </span>
        )}
      </div>
      <div className="relative">
        <input
          id={id}
          type={type}
          value={value}
          disabled={disabled}
          readOnly={readOnly}
          placeholder={placeholder}
          onBlur={() => setIsTouched(true)}
          onChange={(e) => {
            if (!isTouched) setIsTouched(true);
            onChange(
              effectiveRule === 'ISO6346' || effectiveRule === 'RFC'
                ? e.target.value.toUpperCase()
                : e.target.value
            );
          }}
          aria-invalid={showError}
          className="w-full min-h-[42px] px-3 py-2 rounded-[6px] font-mono text-xs border transition-colors focus:outline-none disabled:opacity-55"
          style={{
            backgroundColor: tokens.bgElevated,
            color: tokens.textPrimary,
            borderColor: showError
              ? tokens.semanticCritBorder
              : isValid && value.length > 0
              ? tokens.semanticOkBorder
              : tokens.borderDefault,
          }}
        />
        {(showError || (isValid && value.length > 0)) && (
          <span
            className="absolute right-2.5 top-1/2 -translate-y-1/2 text-[10px] font-mono font-bold px-1.5 py-0.5 rounded"
            style={{
              backgroundColor: isValid ? tokens.semanticOkBg : tokens.semanticCritBg,
              color: isValid ? tokens.semanticOkText : tokens.semanticCritText,
            }}
          >
            {isValid ? 'VALID' : 'INVALID'}
          </span>
        )}
      </div>
      {showError ? (
        <p
          className="text-[11px] font-mono flex items-center gap-1.5"
          style={{ color: tokens.semanticCritText }}
          role="alert"
        >
          <AlertTriangle className="w-3.5 h-3.5 shrink-0" />
          <span>{errorMsg}</span>
        </p>
      ) : (
        helperText && (
          <p className="text-[11px] font-mono" style={{ color: tokens.textMuted }}>
            {helperText}
          </p>
        )
      )}
    </div>
  );
};

