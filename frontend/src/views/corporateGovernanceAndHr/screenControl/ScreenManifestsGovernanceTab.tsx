import React, { useState, useEffect, useCallback, useMemo } from 'react';
import {
  VortexKpiCard,
  VortexButton,
  VortexDataTable,
  VortexInput,
  VortexSelect,
  VortexStatusBadge,
  VortexErrorState,
  VortexSpinner,
  useVortexTheme,
 useVortexI18n, } from '../../../components/vortex';
import { api } from '../../../api/client';
import type {
  ScreenManifestDetailDto,
  ScreenManifestSummaryDto,
  UpsertScreenManifestRequest,
} from '../../../types/screen-control';
import { ScreenManifestEditorModal } from './ScreenManifestEditorModal';
import { Edit3, Search, ShieldCheck } from 'lucide-react';

interface ScreenManifestsGovernanceTabProps {
  companyId: number;
}

export const ScreenManifestsGovernanceTab: React.FC<ScreenManifestsGovernanceTabProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [manifests, setManifests] = useState<ScreenManifestSummaryDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [search, setSearch] = useState('');
  const [moduleFilter, setModuleFilter] = useState('ALL');
  const [selectedDetail, setSelectedDetail] = useState<ScreenManifestDetailDto | null>(null);
  const [saving, setSaving] = useState(false);

  const loadManifests = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await api.screenControl.listManifests(companyId);
      setManifests(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudieron cargar los manifiestos.');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    void loadManifests();
  }, [loadManifests]);

  const handleOpenDetail = async (screenKey: string) => {
    try {
      const detail = await api.screenControl.getManifestDetail(screenKey, companyId);
      setSelectedDetail(detail);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al obtener detalle de pantalla.');
    }
  };

  const handleSaveManifest = async (screenKey: string, payload: UpsertScreenManifestRequest) => {
    setSaving(true);
    setError(null);
    try {
      await api.screenControl.saveManifest(screenKey, payload, companyId);
      setSelectedDetail(null);
      await loadManifests();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al guardar manifiesto.');
    } finally {
      setSaving(false);
    }
  };

  const modules = useMemo(() => {
    const distinct = Array.from(new Set(manifests.map((m) => m.moduleCode))).sort();
    return [{ value: 'ALL', label: 'Todos los Módulos' }, ...distinct.map((m) => ({ value: m, label: m }))];
  }, [manifests]);

  const filtered = useMemo(() => {
    const q = search.trim().toLowerCase();
    return manifests.filter((m) => {
      if (moduleFilter !== 'ALL' && m.moduleCode !== moduleFilter) return false;
      if (!q) return true;
      return (
        m.screenKey.toLowerCase().includes(q) ||
        m.titleEs.toLowerCase().includes(q) ||
        m.routePath.toLowerCase().includes(q)
      );
    });
  }, [manifests, search, moduleFilter]);

  const totalFields = manifests.reduce((acc, m) => acc + m.fieldCount, 0);
  const sensitiveFields = manifests.reduce((acc, m) => acc + m.restrictedOrPiiFieldCount, 0);
  const totalRules = manifests.reduce((acc, m) => acc + m.ruleCount, 0);

  return (
    <div className="space-y-4">
      {error && (
        <VortexErrorState
          title={t('Error en Catálogo de Pantallas')}
          message={error}
          onRetry={loadManifests}
        />
      )}

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
        <VortexKpiCard code="SCR-CTL" title="Pantallas Controladas" value={manifests.length} delta="Cobertura Activa" />
        <VortexKpiCard code="FLD-CNT" title={t('Campos Documentados')} value={totalFields} deltaStatus="ok" />
        <VortexKpiCard code="SEC-PII" title={t('Campos PII / Restringidos')} value={sensitiveFields} deltaStatus="warn" />
        <VortexKpiCard code="RUL-LNK" title="Reglas Vinculadas" value={totalRules} deltaStatus="cryo" />
      </div>

      <div
        className="p-3 rounded-[6px] border flex flex-wrap items-center justify-between gap-3"
        style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
      >
        <div className="flex flex-wrap items-center gap-3 flex-1">
          <div className="w-72">
            <VortexInput
              leadingIcon={Search}
              placeholder={t('Buscar por pantalla, clave o ruta...')}
              value={search}
              onChange={setSearch}
              targetKey="gov.manifests.search"
            />
          </div>
          <div className="w-52">
            <VortexSelect
              value={moduleFilter}
              onChange={setModuleFilter}
              options={modules}
              targetKey="gov.manifests.moduleFilter"
            />
          </div>
        </div>
        {loading && <VortexSpinner size="sm" />}
      </div>

      <VortexDataTable>
          <thead>
            <tr
              className="border-b font-mono uppercase text-[10px]"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
                color: tokens.textMuted,
              }}
            >
              <th className="py-2.5 px-3 text-left">ID</th>
              <th className="py-2.5 px-3 text-left">{t('Módulo')}</th>
              <th className="py-2.5 px-3 text-left">{t('Pantalla y Clave Canónica')}</th>
              <th className="py-2.5 px-3 text-left">Permiso RBAC</th>
              <th className="py-2.5 px-3 text-left">Piso Sensibilidad</th>
              <th className="py-2.5 px-3 text-right">Campos / PII</th>
              <th className="py-2.5 px-3 text-right">Reglas</th>
              <th className="py-2.5 px-3 text-right">{t('Acciones')}</th>
            </tr>
          </thead>
          <tbody className="divide-y" style={{ borderColor: tokens.borderDefault }}>
            {filtered.map((item) => (
              <tr key={item.screenKey} style={{ borderColor: tokens.borderDefault }}>
                <td className="py-2.5 px-3 font-mono" style={{ color: tokens.textMuted }}>
                  {item.menuNodeId ?? '-'}
                </td>
                <td className="py-2.5 px-3 font-mono font-bold" style={{ color: tokens.accentPrimary }}>
                  {item.moduleCode}
                </td>
                <td className="py-2.5 px-3">
                  <div className="font-semibold" style={{ color: tokens.textPrimary }}>
                    {item.titleEs}
                  </div>
                  <div className="text-[11px] font-mono" style={{ color: tokens.textMuted }}>
                    {item.screenKey} · {item.routePath}
                  </div>
                </td>
                <td className="py-2.5 px-3 font-mono text-[11px]" style={{ color: tokens.textSecondary }}>
                  {item.requiredPermission}
                </td>
                <td className="py-2.5 px-3">
                  <VortexStatusBadge
                    status={item.minSensitivityLevel === 'RESTRICTED' ? 'CRYO_LOCK' : 'ON_TIME'}
                    labelOverride={item.minSensitivityLevel}
                    size="sm"
                  />
                </td>
                <td className="py-2.5 px-3 text-right font-mono" style={{ color: tokens.textPrimary }}>
                  {item.fieldCount} /{' '}
                  <span style={{ color: item.restrictedOrPiiFieldCount > 0 ? tokens.semanticWarnText : tokens.textMuted }}>
                    {item.restrictedOrPiiFieldCount}
                  </span>
                </td>
                <td className="py-2.5 px-3 text-right font-mono" style={{ color: tokens.textSecondary }}>
                  {item.ruleCount}
                </td>
                <td className="py-2.5 px-3 text-right">
                  <VortexButton
                    size="xs"
                    variant="secondary"
                    icon={Edit3}
                    onClick={() => void handleOpenDetail(item.screenKey)}
                  >
                    Inspeccionar
                  </VortexButton>
                </td>
              </tr>
            ))}
            {filtered.length === 0 && !loading && (
              <tr>
                <td colSpan={8} className="py-8 text-center text-xs" style={{ color: tokens.textMuted }}>
                  <ShieldCheck className="w-5 h-5 mx-auto mb-1 opacity-50" />
                  Sin manifiestos que coincidan con el filtro aplicado.
                </td>
              </tr>
            )}
          </tbody>
        </VortexDataTable>

      <ScreenManifestEditorModal
        isOpen={Boolean(selectedDetail)}
        manifest={selectedDetail}
        saving={saving}
        onClose={() => setSelectedDetail(null)}
        onSave={handleSaveManifest}
      />
    </div>
  );
};
