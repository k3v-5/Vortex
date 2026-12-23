import React, { useId } from 'react';
import { useVortexTheme } from '../VortexThemeContext';

export interface VortexFileInputProps {
  id?: string;
  label: React.ReactNode;
  accept?: string;
  file: File | null;
  onFileChange: (file: File | null) => void;
  required?: boolean;
  disabled?: boolean;
  hint?: string;
  className?: string;
}

export const VortexFileInput: React.FC<VortexFileInputProps> = ({
  id,
  label,
  accept,
  file,
  onFileChange,
  required = false,
  disabled = false,
  hint,
  className = '',
}) => {
  const { tokens } = useVortexTheme();
  const generatedId = useId();
  const inputId = id || `vtx-file-${generatedId}`;

  return (
    <div className={`w-full space-y-1 ${className}`}>
      <label htmlFor={inputId} className="block text-xs font-semibold" style={{ color: tokens.textPrimary }}>
        {label}
        {required && <span className="ml-0.5" style={{ color: tokens.semanticCritText }}>*</span>}
      </label>
      <input
        id={inputId}
        type="file"
        accept={accept}
        required={required && !file}
        disabled={disabled}
        onChange={(e) => onFileChange(e.target.files?.[0] || null)}
        className="block w-full text-xs rounded-[4px] border file:mr-3 file:border-0 file:px-3 file:py-2 file:text-xs file:font-semibold file:cursor-pointer disabled:opacity-60 disabled:cursor-not-allowed"
        style={{
          backgroundColor: tokens.bgSurface,
          borderColor: tokens.borderDefault,
          color: tokens.textPrimary,
        }}
      />
      {file && (
        <p className="text-[11px] font-mono truncate" style={{ color: tokens.textMuted }}>
          {file.name} · {Math.max(1, Math.round(file.size / 1024))} KB
        </p>
      )}
      {hint && (
        <p className="text-[11px]" style={{ color: tokens.textMuted }}>
          {hint}
        </p>
      )}
    </div>
  );
};
