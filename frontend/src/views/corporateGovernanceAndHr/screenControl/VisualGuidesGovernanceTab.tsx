import React, { useState, useEffect, useCallback } from 'react';
import {
  VortexKpiCard,
  VortexButton,
  VortexDataTable,
  VortexStatusBadge,
  VortexErrorState,
  VortexSpinner,
  openVisualGuide,
  useVortexTheme,
 useVortexI18n, } from '../../../components/vortex';
import { api } from '../../../api/client';
import type { ScreenVisualGuideDto } from '../../../types/screen-control';
import { Archive, CheckCircle2, Eye } from 'lucide-react';

interface VisualGuidesGovernanceTabProps {
  companyId: number;
}

export const VisualGuidesGovernanceTab: React.FC<VisualGuidesGovernanceTabProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [guides, setGuides] = useState<ScreenVisualGuideDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [busyId, setBusyId] = useState<number | null>(null);
  const [error, setError] = useState<string | null>(null);

  const loadGuides = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await api.screenControl.listAdminGuides(companyId);
      setGuides(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudieron cargar las guías visuales.');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    void loadGuides();
  }, [loadGuides]);

  const handleSetApproval = async (guideId: number, status: 'APPROVED' | 'ARCHIVED') => {
    setBusyId(guideId);
    setError(null);
    try {
      await api.screenControl.setGuideApproval(guideId, status, companyId);
      await loadGuides();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al actualizar estatus de la guía.');
    } finally {
      setBusyId(null);
    }
  };

  const approvedCount = guides.filter((g) => g.approvalStatus === 'APPROVED').length;
  const draftCount = guides.filter((g) => g.approvalStatus === 'DRAFT').length;
  const totalSteps = guides.reduce((acc, g) => acc + g.steps.length, 0);

  return (
    <div className="space-y-4">
      {error && (
        <VortexErrorState title={t('Error en Guías Visuales')} message={error} onRetry={loadGuides} />
      )}

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
        <VortexKpiCard code="VGD-TOT" title={t('Guías Registradas')} value={guides.length} />
        <VortexKpiCard code="VGD-APR" title="Aprobadas" value={approvedCount} deltaStatus="ok" />
        <VortexKpiCard
          code="VGD-DRF"
          title={t('En Revisión (Draft)')}
          value={draftCount}
          deltaStatus={draftCount > 0 ? 'warn' : 'ok'}
        />
        <VortexKpiCard code="VGD-STP" title={t('Hotspots / Pasos')} value={totalSteps} deltaStatus="cryo" />
      </div>

      <div
        className="border rounded-[6px] overflow-x-auto"
        style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
      >
        <div
          className="px-4 py-2.5 border-b flex items-center justify-between"
          style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
        >
          <span className="text-xs font-mono font-bold" style={{ color: tokens.textPrimary }}>
            Catálogo de Guías Visuales y Hotspots por Pantalla
          </span>
          {loading && <VortexSpinner size="sm" />}
        </div>

        <VortexDataTable className="border-0 rounded-none">
          <thead>
            <tr
              className="border-b font-mono uppercase text-[10px]"
              style={{
                backgroundColor: tokens.bgElevated,
                borderColor: tokens.borderDefault,
                color: tokens.textMuted,
              }}
            >
              <th className="py-2.5 px-3 text-left">Pantalla</th>
              <th className="py-2.5 px-3 text-left">{t('Código y Título')}</th>
              <th className="py-2.5 px-3 text-left">Recurso S3</th>
              <th className="py-2.5 px-3 text-left">{t('Estatus')}</th>
              <th className="py-2.5 px-3 text-right">Pasos</th>
              <th className="py-2.5 px-3 text-right">{t('Acciones')}</th>
            </tr>
          </thead>
          <tbody className="divide-y" style={{ borderColor: tokens.borderDefault }}>
            {guides.map((g) => (
              <tr key={g.id} style={{ borderColor: tokens.borderDefault }}>
                <td className="py-2.5 px-3 font-mono text-[11px]" style={{ color: tokens.accentPrimary }}>
                  {g.screenKey}
                </td>
                <td className="py-2.5 px-3">
                  <div className="font-semibold" style={{ color: tokens.textPrimary }}>
                    {g.titleEs}
                  </div>
                  <div className="text-[11px] font-mono" style={{ color: tokens.textMuted }}>
                    {g.guideCode}
                  </div>
                </td>
                <td className="py-2.5 px-3 font-mono text-[11px]" style={{ color: tokens.textSecondary }}>
                  {g.assetObjectKey}
                </td>
                <td className="py-2.5 px-3">
                  <VortexStatusBadge
                    status={g.approvalStatus === 'APPROVED' ? 'ON_TIME' : 'DELAYED'}
                    labelOverride={g.approvalStatus}
                    size="sm"
                  />
                </td>
                <td className="py-2.5 px-3 text-right font-mono" style={{ color: tokens.textPrimary }}>
                  {g.steps.length}
                </td>
                <td className="py-2.5 px-3 text-right">
                  <div className="inline-flex items-center gap-1.5">
                    <VortexButton
                      size="xs"
                      variant="secondary"
                      icon={Eye}
                      onClick={() => openVisualGuide({ adminPreviewGuide: g })}
                    >
                      Vista Previa
                    </VortexButton>
                    {g.approvalStatus !== 'APPROVED' && (
                      <VortexButton
                        size="xs"
                        variant="success"
                        icon={CheckCircle2}
                        loading={busyId === g.id}
                        onClick={() => void handleSetApproval(g.id, 'APPROVED')}
                      >
                        
                        {t('Aprobar')}
                      </VortexButton>
                    )}
                    {g.approvalStatus !== 'ARCHIVED' && (
                      <VortexButton
                        size="xs"
                        variant="ghost"
                        icon={Archive}
                        loading={busyId === g.id}
                        onClick={() => void handleSetApproval(g.id, 'ARCHIVED')}
                      >
                        Archivar
                      </VortexButton>
                    )}
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </VortexDataTable>
      </div>
    </div>
  );
};
