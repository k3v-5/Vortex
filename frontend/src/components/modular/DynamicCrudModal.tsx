import React, { useState } from 'react';
import { Save, AlertTriangle } from 'lucide-react';
import { CrudScreenDefinition, FormFieldDefinition, LookupItem } from '../../types/modular-engine';
import { LookupPicker } from './LookupPicker';
import { useVortexTheme, useVortexI18n } from '../vortex';
import { VortexButton, VortexModal } from '../vortex/VortexCoreComponents';
import {
  VortexInput,
  VortexSelect,
  VortexTextarea,
  VortexCheckbox,
} from '../vortex/VortexFormPrimitives';
import { useScopedPermissions } from '../../hooks/usePermissions';
import { useAuth } from '../../contexts/AuthContext';

interface DynamicCrudModalProps {
  definition: CrudScreenDefinition;
  initialData?: Record<string, unknown>;
  isOpen: boolean;
  onClose: () => void;
  onSubmit: (data: Record<string, unknown>) => Promise<void>;
  companyId?: number;
}

export const DynamicCrudModal: React.FC<DynamicCrudModalProps> = ({
  definition,
  initialData = {},
  isOpen,
  onClose,
  onSubmit,
  companyId: propCompanyId,
}) => {
  const { tokens } = useVortexTheme();
  const { t, isEnglish } = useVortexI18n();
  const { user } = useAuth();
  const companyId = propCompanyId ?? user?.activeCompanyId ?? 0;
  const effectiveScreenKey = definition.screenKey || definition.entityKey || definition.browserKey;
  const permissions = useScopedPermissions(effectiveScreenKey);
  const isEditMode = Boolean(initialData && (initialData.id !== undefined || initialData.Id !== undefined));
  const requiredOperation = isEditMode ? 'update' : 'create';
  const hasPermission = isEditMode ? permissions.canUpdate : permissions.canCreate;

  const [formData, setFormData] = useState<Record<string, unknown>>(initialData);
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [isSubmitting, setIsSubmitting] = useState(false);
  const [serverError, setServerError] = useState<string | null>(null);

  if (!isOpen) return null;

  const handleChange = (name: string, value: unknown) => {
    setFormData((prev) => ({ ...prev, [name]: value }));
    if (errors[name]) {
      setErrors((prev) => {
        const next = { ...prev };
        delete next[name];
        return next;
      });
    }
  };

  const validate = (): boolean => {
    const newErrors: Record<string, string> = {};

    definition.fields.forEach((field) => {
      const val = formData[field.name];
      if (field.required && (val === undefined || val === null || val === '')) {
        newErrors[field.name] = `${field.label} ${t('crud.required', 'is required.')}`;
      }
    });

    if (definition.validate) {
      const customErrors = definition.validate(formData);
      if (customErrors) {
        Object.assign(newErrors, customErrors);
      }
    }

    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!validate()) return;

    setIsSubmitting(true);
    setServerError(null);

    try {
      await onSubmit(formData);
      onClose();
    } catch (err: unknown) {
      const msg = err instanceof Error ? err.message : t('crud.saveError', 'Error saving record data');
      setServerError(msg);
    } finally {
      setIsSubmitting(false);
    }
  };

  const renderField = (field: FormFieldDefinition) => {
    const value = formData[field.name];

    switch (field.type) {
      case 'textarea':
        return (
          <VortexTextarea
            value={String(value || '')}
            onChange={(val) => handleChange(field.name, val)}
            placeholder={field.placeholder}
            disabled={field.readOnly}
            rows={3}
            invalid={Boolean(errors[field.name])}
            tokens={tokens}
          />
        );

      case 'checkbox':
        return (
          <div className="pt-2">
            <VortexCheckbox
              id={field.name}
              checked={Boolean(value)}
              onChange={(checked) => handleChange(field.name, checked)}
              label={field.label}
              disabled={field.readOnly}
              tokens={tokens}
            />
          </div>
        );

      case 'select':
        return (
          <VortexSelect
            value={String(value || '')}
            onChange={(val) => handleChange(field.name, val)}
            disabled={field.readOnly}
            invalid={Boolean(errors[field.name])}
            size="md"
            tokens={tokens}
            options={[
              { value: '', label: `-- ${t('common.select', 'Seleccionar')} --` },
              ...(field.options?.map((opt) => ({
                value: String(opt.value),
                label: opt.label,
              })) || []),
            ]}
          />
        );

      case 'lookup':
        return (
          <LookupPicker
            lookupKey={field.lookupKey || field.name}
            value={String(value || '')}
            companyId={companyId}
            disabled={field.readOnly}
            placeholder={
              field.placeholder ||
              (isEnglish
                ? `Select ${field.label.toLowerCase()}...`
                : `Seleccionar ${field.label.toLowerCase()}...`)
            }
            onSelect={(selected: LookupItem | null) => {
              handleChange(field.name, selected ? selected.id : null);
              if (selected) {
                handleChange(`${field.name}_Description`, selected.description);
              }
            }}
          />
        );

      case 'date':
        return (
          <VortexInput
            type="date"
            value={String(value || '')}
            onChange={(val) => handleChange(field.name, val)}
            disabled={field.readOnly}
            invalid={Boolean(errors[field.name])}
            size="md"
            tokens={tokens}
          />
        );

      case 'number':
        return (
          <VortexInput
            type="number"
            value={value !== undefined && value !== null ? Number(value) : ''}
            onChange={(val) => handleChange(field.name, val === '' ? null : Number(val))}
            placeholder={field.placeholder}
            disabled={field.readOnly}
            invalid={Boolean(errors[field.name])}
            size="md"
            className="tabular-nums"
            tokens={tokens}
          />
        );

      default:
        return (
          <VortexInput
            type="text"
            value={String(value || '')}
            onChange={(val) => handleChange(field.name, val)}
            placeholder={field.placeholder}
            disabled={field.readOnly}
            invalid={Boolean(errors[field.name])}
            size="md"
            tokens={tokens}
          />
        );
    }
  };

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      title={definition.title}
      badgeCode={`ABC · ${definition.entityKey.toUpperCase()}`}
      maxWidthClass="max-w-2xl"
      errorMessage={serverError}
      onClearError={() => setServerError(null)}
      tokens={tokens}
    >
      <form onSubmit={handleSubmit} className="space-y-4">
        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {definition.fields.map((field) => (
            <div
              key={field.name}
              className={field.type === 'textarea' ? 'md:col-span-2' : ''}
            >
              {field.type !== 'checkbox' && (
                <label
                  className="block text-[11px] font-mono font-bold uppercase tracking-wider mb-1.5"
                  style={{ color: tokens.textSecondary }}
                >
                  {field.label}
                  {field.required && (
                    <span className="ml-1" style={{ color: tokens.semanticCritText }}>
                      *
                    </span>
                  )}
                </label>
              )}

              {renderField(field)}

              {errors[field.name] && (
                <p
                  className="text-[11px] font-mono mt-1 flex items-center gap-1"
                  style={{ color: tokens.semanticCritText }}
                >
                  <AlertTriangle className="w-3 h-3 shrink-0" />
                  <span>{errors[field.name]}</span>
                </p>
              )}
            </div>
          ))}
        </div>

        <div
          className="pt-4 border-t flex items-center justify-end gap-2"
          style={{ borderColor: tokens.borderDefault }}
        >
          <VortexButton
            variant="secondary"
            size="md"
            disabled={isSubmitting}
            onClick={onClose}
            tokens={tokens}
          >
            {t('common.cancel', 'Cancel')}
          </VortexButton>

          <VortexButton
            type="submit"
            variant="primary"
            size="md"
            icon={Save}
            requires={requiredOperation}
            permissionScreenKey={effectiveScreenKey}
            loading={isSubmitting}
            disabled={isSubmitting || !hasPermission}
            tokens={tokens}
          >
            {t('common.save', 'Save Record')}
          </VortexButton>
        </div>
      </form>
    </VortexModal>
  );
};
