import React, { useState, useEffect, useCallback } from 'react';
import {
  VortexKpiCard,
  VortexButton,
  VortexSelect,
  VortexStatusBadge,
  VortexErrorState,
  VortexSpinner,
  useVortexTheme, useVortexI18n,
} from '../../../components/vortex';
import { api } from '../../../api/client';
import { clearFeatureFlagsCache } from '../../../hooks/useFeatureFlag';
import type { TenantFeatureFlagDto } from '../../../types/screen-control';
import { RotateCcw, Save, Sliders } from 'lucide-react';

interface TenantFeatureFlagsTabProps {
  companyId: number;
  isPlatformOwner: boolean;
}

const LLM_MODE_OPTIONS = [
  { value: 'LOCAL_LLM', label: 'LOCAL_LLM (Modelo local privado sin salida externa)' },
  { value: 'CLOUD_HYBRID', label: 'CLOUD_HYBRID (Nube con enmascaramiento PII obligatorio)' },
  { value: 'LOCAL_RULE_ONLY', label: 'LOCAL_RULE_ONLY (Solo motor local determinista sin LLM)' },
];

const formatCategoryLabel = (category: string): string =>
  category.trim().toUpperCase() === 'RAG' ? 'Base de Conocimiento IA' : category;

export const TenantFeatureFlagsTab: React.FC<TenantFeatureFlagsTabProps> = ({
  companyId,
  isPlatformOwner,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [flags, setFlags] = useState<TenantFeatureFlagDto[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const [savingKey, setSavingKey] = useState<string | null>(null);
  const [error, setError] = useState<string | null>(null);
  const [drafts, setDrafts] = useState<Record<string, { isEnabled: boolean; flagValue: string }>>({});

  const loadFlags = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await api.screenControl.listAdminFlags(companyId);
      setFlags(data);
      const nextDrafts: Record<string, { isEnabled: boolean; flagValue: string }> = {};
      data.forEach((f) => {
        nextDrafts[f.flagKey] = {
          isEnabled: f.effectiveIsEnabled,
          flagValue: f.effectiveValue,
        };
      });
      setDrafts(nextDrafts);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudieron cargar los feature flags.');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    void loadFlags();
  }, [loadFlags]);

  const handleSave = async (flag: TenantFeatureFlagDto, scope: 'TENANT' | 'GLOBAL') => {
    const draft = drafts[flag.flagKey] || {
      isEnabled: flag.effectiveIsEnabled,
      flagValue: flag.effectiveValue,
    };
    setSavingKey(flag.flagKey);
    setError(null);
    try {
      await api.screenControl.saveFlag(
        flag.flagKey,
        {
          isEnabled: draft.isEnabled,
          flagValue: draft.flagValue,
          scope,
          category: flag.category,
        },
        companyId
      );
      clearFeatureFlagsCache();
      await loadFlags();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al guardar configuración del flag.');
    } finally {
      setSavingKey(null);
    }
  };

  const handleResetToGlobal = async (flagKey: string) => {
    setSavingKey(flagKey);
    setError(null);
    try {
      await api.screenControl.deleteTenantFlagOverride(flagKey, companyId);
      clearFeatureFlagsCache();
      await loadFlags();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al restablecer el valor global.');
    } finally {
      setSavingKey(null);
    }
  };

  const enabledCount = flags.filter((f) => f.effectiveIsEnabled).length;
  const overrideCount = flags.filter((f) => f.hasTenantOverride).length;
  const activeLlmMode =
    flags.find((f) => f.flagKey === 'Copilot.LlmMode')?.effectiveValue || 'LOCAL_LLM';

  return (
    <div className="space-y-4">
      {error && (
        <VortexErrorState title={t('Error en Feature Flags')} message={error} onRetry={loadFlags} />
      )}

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
        <VortexKpiCard code="FLG-ALL" title="Total Feature Flags" value={flags.length} delta="Catálogo Activo" />
        <VortexKpiCard code="FLG-ON" title={t('Flags Habilitados')} value={enabledCount} deltaStatus="ok" />
        <VortexKpiCard
          code="FLG-OVR"
          title="Overrides de Empresa"
          value={overrideCount}
          deltaStatus={overrideCount > 0 ? 'cryo' : 'ok'}
        />
        <VortexKpiCard code="LLM-MOD" title={t('Modo IA Activo')} value={activeLlmMode} deltaStatus="cryo" />
      </div>

      <div
        className="border rounded-[6px] overflow-hidden"
        style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
      >
        <div
          className="px-4 py-3 border-b flex items-center justify-between"
          style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
        >
          <div className="flex items-center gap-2">
            <Sliders className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
            <span className="text-xs font-mono font-bold" style={{ color: tokens.textPrimary }}>
              Configuración Híbrida por Empresa (Company #{companyId})
            </span>
          </div>
          {loading && <VortexSpinner size="sm" />}
        </div>

        <div className="divide-y" style={{ borderColor: tokens.borderDefault }}>
          {flags.map((flag) => {
            const draft = drafts[flag.flagKey] || {
              isEnabled: flag.effectiveIsEnabled,
              flagValue: flag.effectiveValue,
            };
            const isLlmFlag = flag.flagKey === 'Copilot.LlmMode';
            const isSaving = savingKey === flag.flagKey;

            return (
              <div
                key={flag.flagKey}
                className="p-4 flex flex-col lg:flex-row lg:items-center justify-between gap-4"
                style={{ borderColor: tokens.borderDefault }}
              >
                <div className="space-y-1 flex-1 min-w-0">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="text-xs font-mono font-bold" style={{ color: tokens.textPrimary }}>
                      {flag.flagKey}
                    </span>
                    <VortexStatusBadge
                      status={flag.hasTenantOverride ? 'CRYO_LOCK' : 'ON_TIME'}
                      labelOverride={flag.hasTenantOverride ? 'Override Empresa' : 'Global'}
                      size="sm"
                    />
                    <span
                      className="text-[10px] font-mono px-1.5 py-0.5 rounded border"
                      style={{
                        backgroundColor: tokens.bgSubtle,
                        borderColor: tokens.borderDefault,
                        color: tokens.textMuted,
                      }}
                    >
                      {formatCategoryLabel(flag.category)}
                    </span>
                  </div>
                  <p className="text-xs" style={{ color: tokens.textSecondary }}>
                    {flag.descriptionEs}
                  </p>
                  <p className="text-[11px] font-mono" style={{ color: tokens.textMuted }}>
                    Valor Global: {flag.globalValue} ({flag.globalIsEnabled ? 'ON' : 'OFF'})
                  </p>
                </div>

                <div className="flex flex-wrap items-center gap-2.5 shrink-0">
                  <VortexButton
                    size="xs"
                    variant={draft.isEnabled ? 'success' : 'ghost'}
                    onClick={() =>
                      setDrafts((prev) => ({
                        ...prev,
                        [flag.flagKey]: {
                          ...draft,
                          isEnabled: !draft.isEnabled,
                          flagValue: isLlmFlag ? draft.flagValue : (!draft.isEnabled ? 'true' : 'false'),
                        },
                      }))
                    }
                  >
                    {draft.isEnabled ? 'ACTIVO' : 'INACTIVO'}
                  </VortexButton>

                  {isLlmFlag && (
                    <div className="w-64">
                      <VortexSelect
                        value={draft.flagValue}
                        onChange={(val) =>
                          setDrafts((prev) => ({
                            ...prev,
                            [flag.flagKey]: { ...draft, flagValue: val },
                          }))
                        }
                        options={LLM_MODE_OPTIONS}
                      />
                    </div>
                  )}

                  <VortexButton
                    size="sm"
                    variant="primary"
                    icon={Save}
                    loading={isSaving}
                    targetKey={`gov.flags.save.${flag.flagKey}`}
                    onClick={() => void handleSave(flag, 'TENANT')}
                  >
                    Guardar Empresa
                  </VortexButton>

                  {isPlatformOwner && (
                    <VortexButton
                      size="sm"
                      variant="secondary"
                      loading={isSaving}
                      onClick={() => void handleSave(flag, 'GLOBAL')}
                    >
                      Fijar Global
                    </VortexButton>
                  )}

                  {flag.hasTenantOverride && (
                    <VortexButton
                      size="sm"
                      variant="ghost"
                      icon={RotateCcw}
                      loading={isSaving}
                      onClick={() => void handleResetToGlobal(flag.flagKey)}
                    >
                      Restablecer
                    </VortexButton>
                  )}
                </div>
              </div>
            );
          })}
        </div>
      </div>
    </div>
  );
};
