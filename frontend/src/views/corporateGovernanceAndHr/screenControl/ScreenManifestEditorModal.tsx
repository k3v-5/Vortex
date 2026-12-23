import React, { useState, useEffect } from 'react';
import {
  VortexModal,
  VortexButton,
  VortexFormField,
  VortexInput,
  VortexSelect,
  VortexStatusBadge,
  VortexTabs,
  useVortexTheme, useVortexI18n,
} from '../../../components/vortex';
import type {
  ScreenManifestDetailDto,
  ScreenSensitivityLevel,
  UpsertScreenManifestRequest,
} from '../../../types/screen-control';
import { Save } from 'lucide-react';

interface ScreenManifestEditorModalProps {
  isOpen: boolean;
  manifest: ScreenManifestDetailDto | null;
  saving: boolean;
  onClose: () => void;
  onSave: (screenKey: string, payload: UpsertScreenManifestRequest) => Promise<void>;
}

const SENSITIVITY_OPTIONS: Array<{ value: ScreenSensitivityLevel; label: string }> = [
  { value: 'PUBLIC', label: 'PUBLIC (Acceso público autenticado)' },
  { value: 'INTERNAL', label: 'INTERNAL (Operativo estándar)' },
  { value: 'PII', label: 'PII (Datos personales / fiscales)' },
  { value: 'RESTRICTED', label: 'RESTRICTED (Dirección / Seguridad / Nómina)' },
];

export const ScreenManifestEditorModal: React.FC<ScreenManifestEditorModalProps> = ({
  isOpen,
  manifest,
  saving,
  onClose,
  onSave,
}) => {
  const { t: vt } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [innerTab, setInnerTab] = useState<'general' | 'fields' | 'rules'>('general');
  const [draft, setDraft] = useState<ScreenManifestDetailDto | null>(manifest);

  useEffect(() => {
    setDraft(manifest);
    setInnerTab('general');
  }, [manifest]);

  if (!draft) return null;

  const handleFieldSensitivityChange = (fieldKey: string, level: ScreenSensitivityLevel) => {
    setDraft((prev) =>
      prev
        ? {
            ...prev,
            fields: prev.fields.map((f) =>
              f.fieldKey === fieldKey ? { ...f, sensitivityLevel: level } : f
            ),
          }
        : null
    );
  };

  const handleFieldRequiredToggle = (fieldKey: string) => {
    setDraft((prev) =>
      prev
        ? {
            ...prev,
            fields: prev.fields.map((f) =>
              f.fieldKey === fieldKey ? { ...f, isRequired: !f.isRequired } : f
            ),
          }
        : null
    );
  };

  const handleSubmit = async () => {
    const payload: UpsertScreenManifestRequest = {
      menuNodeId: draft.menuNodeId,
      moduleCode: draft.moduleCode,
      routePath: draft.routePath,
      titleEs: draft.titleEs,
      titleEn: draft.titleEn,
      purposeEs: draft.purposeEs,
      purposeEn: draft.purposeEn,
      requiredPermission: draft.requiredPermission,
      minSensitivityLevel: draft.minSensitivityLevel,
      version: draft.version,
      isActive: draft.isActive,
      fields: draft.fields.map(({ id: _id, ...rest }) => rest),
      actions: draft.actions.map(({ id: _id, isPermitted: _p, ...rest }) => rest),
      businessRules: draft.businessRules.map((r) => ({
        ruleKey: r.ruleKey,
        friendlyTitleEs: r.friendlyTitleEs,
        friendlyTitleEn: r.friendlyTitleEn,
        explanationEs: r.explanationEs,
        explanationEn: r.explanationEn,
        expectedErrorMessageEs: r.expectedErrorMessageEs,
        expectedErrorMessageEn: r.expectedErrorMessageEn,
        isActive: r.isActive,
      })),
    };
    await onSave(draft.screenKey, payload);
  };

  return (
    <VortexModal
      isOpen={isOpen}
      onClose={onClose}
      badgeCode={draft.moduleCode}
      title={draft.titleEs}
      subtitle={`${draft.screenKey} · Ruta ${draft.routePath}`}
      maxWidthClass="max-w-4xl"
      footer={
        <div className="flex items-center justify-end gap-2">
          <VortexButton variant="secondary" onClick={onClose} disabled={saving}>
            
            {vt('Cancelar')}
          </VortexButton>
          <VortexButton variant="primary" icon={Save} loading={saving} onClick={() => void handleSubmit()}>
            Guardar Manifiesto
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-4">
        <VortexTabs
          activeTab={innerTab}
          onChangeTab={(t) => setInnerTab(t)}
          tabs={[
            { id: 'general', label: 'Metadatos y Nivel' },
            { id: 'fields', label: 'Campos y Sensibilidad', badge: draft.fields.length },
            { id: 'rules', label: 'Reglas Vinculadas', badge: draft.businessRules.length },
          ]}
        />

        {innerTab === 'general' && (
          <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
            <VortexFormField label="Título (ES)" required>
              <VortexInput
                value={draft.titleEs}
                onChange={(val) => setDraft({ ...draft, titleEs: val })}
              />
            </VortexFormField>
            <VortexFormField label="Title (EN)" required>
              <VortexInput
                value={draft.titleEn}
                onChange={(val) => setDraft({ ...draft, titleEn: val })}
              />
            </VortexFormField>
            <VortexFormField label="Propósito Funcional (ES)" required className="md:col-span-2">
              <VortexInput
                value={draft.purposeEs}
                onChange={(val) => setDraft({ ...draft, purposeEs: val })}
              />
            </VortexFormField>
            <VortexFormField label="Nivel Mínimo de Sensibilidad">
              <VortexSelect
                value={draft.minSensitivityLevel}
                onChange={(val) =>
                  setDraft({ ...draft, minSensitivityLevel: val as ScreenSensitivityLevel })
                }
                options={SENSITIVITY_OPTIONS}
              />
            </VortexFormField>
            <VortexFormField label="Permiso RBAC Requerido">
              <VortexInput
                value={draft.requiredPermission}
                onChange={(val) => setDraft({ ...draft, requiredPermission: val })}
              />
            </VortexFormField>
          </div>
        )}

        {innerTab === 'fields' && (
          <div className="space-y-2 max-h-96 overflow-y-auto pr-1">
            {draft.fields.map((f) => (
              <div
                key={f.fieldKey}
                className="p-3 rounded-[4px] border flex flex-col sm:flex-row sm:items-center justify-between gap-3"
                style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
              >
                <div className="space-y-0.5">
                  <div className="flex items-center gap-2">
                    <span className="text-xs font-mono font-bold" style={{ color: tokens.textPrimary }}>
                      {f.labelEs}
                    </span>
                    <span className="text-[10px] font-mono" style={{ color: tokens.textMuted }}>
                      [{f.domTargetId}]
                    </span>
                  </div>
                  <p className="text-[11px] font-mono" style={{ color: tokens.textSecondary }}>
                    
                    {vt('Tipo:')} {f.dataType} · Regla: {f.validationRuleExpr || 'Ninguna'}
                  </p>
                </div>

                <div className="flex items-center gap-2 shrink-0">
                  <VortexButton
                    size="xs"
                    variant={f.isRequired ? 'cryo' : 'ghost'}
                    onClick={() => handleFieldRequiredToggle(f.fieldKey)}
                  >
                    {f.isRequired ? 'OBLIGATORIO' : 'OPCIONAL'}
                  </VortexButton>
                  <div className="w-44">
                    <VortexSelect
                      size="xs"
                      value={f.sensitivityLevel}
                      onChange={(val) =>
                        handleFieldSensitivityChange(f.fieldKey, val as ScreenSensitivityLevel)
                      }
                      options={SENSITIVITY_OPTIONS.map((o) => ({ value: o.value, label: o.value }))}
                    />
                  </div>
                </div>
              </div>
            ))}
          </div>
        )}

        {innerTab === 'rules' && (
          <div className="space-y-2.5 max-h-96 overflow-y-auto pr-1">
            {draft.businessRules.map((rule) => (
              <div
                key={rule.ruleKey}
                className="p-3 rounded-[4px] border space-y-1"
                style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
              >
                <div className="flex items-center justify-between gap-2">
                  <span className="text-xs font-mono font-bold" style={{ color: tokens.textPrimary }}>
                    {rule.ruleKey} — {rule.friendlyTitleEs}
                  </span>
                  <VortexStatusBadge
                    status={rule.isCompanyOverride ? 'CRYO_LOCK' : 'ON_TIME'}
                    labelOverride={rule.isCompanyOverride ? 'Empresa' : 'Global'}
                    size="sm"
                  />
                </div>
                <p className="text-xs" style={{ color: tokens.textSecondary }}>
                  {rule.explanationEs}
                </p>
                {rule.expectedErrorMessageEs && (
                  <p className="text-[11px] font-mono" style={{ color: tokens.semanticWarnText }}>
                    Error esperado: {rule.expectedErrorMessageEs}
                  </p>
                )}
              </div>
            ))}
          </div>
        )}
      </div>
    </VortexModal>
  );
};
