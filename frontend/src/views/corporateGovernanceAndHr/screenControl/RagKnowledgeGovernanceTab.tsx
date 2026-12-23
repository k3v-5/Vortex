import React, { useState, useEffect, useCallback } from 'react';
import {
  VortexKpiCard,
  VortexButton,
  VortexInput,
  VortexStatusBadge,
  VortexErrorState,
  VortexSpinner,
  openVisualGuide,
  triggerUiSpotlight,
  useVortexTheme,
 useVortexI18n, } from '../../../components/vortex';
import { api } from '../../../api/client';
import type {
  RagIndexRunResultDto,
  RagIndexStatusDto,
  RagSearchResponseDto,
} from '../../../types/screen-control';
import { AlertTriangle, DatabaseZap, RefreshCw, Search, ShieldCheck } from 'lucide-react';

interface RagKnowledgeGovernanceTabProps {
  companyId: number;
}

export const RagKnowledgeGovernanceTab: React.FC<RagKnowledgeGovernanceTabProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [status, setStatus] = useState<RagIndexStatusDto | null>(null);
  const [lastRun, setLastRun] = useState<RagIndexRunResultDto | null>(null);
  const [query, setQuery] = useState('licencia federal operador despacho');
  const [screenFilter, setScreenFilter] = useState('');
  const [searchResult, setSearchResult] = useState<RagSearchResponseDto | null>(null);
  const [loading, setLoading] = useState(false);
  const [reindexing, setReindexing] = useState(false);
  const [searching, setSearching] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const loadStatus = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const data = await api.screenControl.getRagStatus(companyId);
      setStatus(data);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudo cargar el estado de la base de conocimiento IA.');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    void loadStatus();
  }, [loadStatus]);

  const handleReindex = async () => {
    setReindexing(true);
    setError(null);
    try {
      const run = await api.screenControl.reindexRag(companyId);
      setLastRun(run);
      await loadStatus();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al ejecutar reindexación incremental.');
    } finally {
      setReindexing(false);
    }
  };

  const handleSearch = async () => {
    if (!query.trim()) return;
    setSearching(true);
    setError(null);
    try {
      const res = await api.screenControl.adminSearchRag(
        {
          query: query.trim(),
          activeScreenKey: screenFilter.trim() || null,
          topK: 6,
        },
        companyId
      );
      setSearchResult(res);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error en consulta híbrida de conocimiento IA.');
    } finally {
      setSearching(false);
    }
  };

  const triggerHintAction = (hint: string) => {
    const guideMatch = hint.match(/^\[\[UI_GUIDE:([^|\]]+)\|/);
    if (guideMatch) {
      openVisualGuide({ guideCode: guideMatch[1] });
      return;
    }
    const focusMatch = hint.match(/^\[\[UI_FOCUS:([^|\]]+)\|([^\]]+)\]\]$/);
    if (focusMatch) {
      const target = focusMatch[1].includes('::') ? focusMatch[1].split('::')[1] : focusMatch[1];
      triggerUiSpotlight({ targetKey: target, title: focusMatch[2] });
    }
  };

  return (
    <div className="space-y-4">
      {error && (
        <VortexErrorState title={t('Error en Base de Conocimiento IA')} message={error} onRetry={loadStatus} />
      )}

      {status?.isDegraded && (
        <div
          className="p-3 rounded-[6px] border flex flex-wrap items-center justify-between gap-3"
          style={{
            backgroundColor: tokens.semanticWarnBg,
            borderColor: tokens.semanticWarnBorder,
            color: tokens.semanticWarnText,
          }}
        >
          <div className="flex items-start gap-2.5 min-w-0">
            <AlertTriangle className="w-4 h-4 shrink-0 mt-0.5" />
            <div className="space-y-0.5 text-xs">
              <div className="font-mono font-bold">
                Respaldo vectorial local activo ({status.degradedFallbackChunks ?? 0} fragmentos degradados)
              </div>
              <div style={{ color: tokens.textSecondary }}>
                Proveedor activo: {status.activeProviderType ?? 'LOCAL_HASH'} ({status.activeDimensions ?? 768} dimensiones).
                Ejecute una reindexación incremental cuando el servicio de embeddings esté disponible.
              </div>
            </div>
          </div>
          <VortexStatusBadge
            status="SLA_WARN"
            codeOverride="DEGRADADO"
            labelOverride={`${status.degradedFallbackChunks ?? 0} en respaldo`}
            size="sm"
          />
        </div>
      )}

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
        <VortexKpiCard
          code="KB-CHK"
          title={t('Fragmentos Activos')}
          value={status?.totalActiveChunks ?? 0}
          delta={`Pantallas: ${status?.coveredScreenCount ?? 0} · ${status?.vectorEngine ?? 'HNSW'}`}
          deltaStatus={status?.isDegraded ? 'warn' : 'ok'}
        />
        <VortexKpiCard
          code="KB-SCR"
          title={t('Manifiestos y Campos')}
          value={status?.manifestChunks ?? 0}
          delta={`${status?.embeddingModel ?? 'ollama:nomic-embed-text@768'}${status?.activeDimensions ? ` · ${status.activeDimensions}d` : ''}`}
          deltaStatus={status?.isDegraded ? 'warn' : 'ok'}
        />
        <VortexKpiCard
          code="KB-RUL"
          title={t('Reglas y Guías Visuales')}
          value={(status?.ruleChunks ?? 0) + (status?.guideChunks ?? 0)}
          deltaStatus="cryo"
        />
        <VortexKpiCard
          code="KB-AUD"
          title={t('Conocimiento Auditado')}
          value={status?.auditedKnowledgeChunks ?? 0}
          deltaStatus="ok"
        />
      </div>

      <div
        className="p-4 rounded-[6px] border space-y-3"
        style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
      >
        <div className="flex flex-wrap items-center justify-between gap-3">
          <div className="flex items-center gap-2">
            <DatabaseZap className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
            <span className="text-xs font-mono font-bold" style={{ color: tokens.textPrimary }}>
              Indexación Incremental y Simulador Híbrido (Vectorial + Léxico)
            </span>
          </div>
          <div className="flex items-center gap-2">
            {loading && <VortexSpinner size="sm" />}
            {status && (
              <VortexStatusBadge
                status={status.isDegraded ? 'SLA_WARN' : 'ON_TIME'}
                codeOverride={status.isDegraded ? 'DEGR' : 'VEC'}
                labelOverride={
                  status.isDegraded
                    ? `Respaldo (${status.degradedFallbackChunks ?? 0})`
                    : `${status.activeProviderType ?? 'NEURAL'} · ${status.activeDimensions ?? 768}d`
                }
                size="sm"
              />
            )}
            <VortexButton
              size="sm"
              variant="primary"
              icon={RefreshCw}
              loading={reindexing}
              onClick={() => void handleReindex()}
            >
              Reindexar Incrementalmente
            </VortexButton>
          </div>
        </div>

        {lastRun && (
          <div
            className="p-2.5 rounded-[4px] border text-xs font-mono flex flex-wrap items-center gap-4"
            style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault, color: tokens.textSecondary }}
          >
            <span>Insertados: <strong style={{ color: tokens.semanticOkText }}>{lastRun.chunksInserted}</strong></span>
            <span>Actualizados: <strong style={{ color: tokens.semanticCryoText }}>{lastRun.chunksUpdated}</strong></span>
            <span>Sin cambios: <strong>{lastRun.chunksUnchanged}</strong></span>
            <span>Desactivados: <strong>{lastRun.chunksDeactivated}</strong></span>
            <span>Total activos: <strong>{lastRun.totalActiveChunks}</strong></span>
          </div>
        )}

        <div className="grid grid-cols-1 md:grid-cols-12 gap-2.5 pt-1">
          <div className="md:col-span-6">
            <VortexInput
              leadingIcon={Search}
              placeholder={t('Consulta semántica (ej. licencia federal, RFC CFDI, CURP...)')}
              value={query}
              onChange={setQuery}
              onKeyDown={(e) => e.key === 'Enter' && void handleSearch()}
            />
          </div>
          <div className="md:col-span-4">
            <VortexInput
              placeholder="ScreenKey opcional (ej. Fleet.AssignmentOrderBrowser)"
              value={screenFilter}
              onChange={setScreenFilter}
            />
          </div>
          <div className="md:col-span-2">
            <VortexButton
              variant="secondary"
              size="sm"
              className="w-full"
              icon={Search}
              loading={searching}
              onClick={() => void handleSearch()}
            >
              Consultar
            </VortexButton>
          </div>
        </div>
      </div>

      {searchResult && (
        <div
          className="border rounded-[6px] overflow-hidden"
          style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
        >
          <div
            className="px-4 py-2.5 border-b flex flex-wrap items-center justify-between gap-2 text-[11px] font-mono"
            style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault, color: tokens.textSecondary }}
          >
            <div className="flex items-center gap-2">
              <ShieldCheck className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
              <span>Consulta sanitizada: <strong>{searchResult.sanitizedQuery}</strong></span>
            </div>
            <div className="flex flex-wrap items-center gap-3">
              <span>Nivel: <strong>{searchResult.callerSensitivityLevel}</strong></span>
              <span>Candidatos: <strong>{searchResult.totalCandidateChunks}</strong></span>
              <span>Bloqueados seguridad: <strong>{searchResult.filteredOutBySecurityCount}</strong></span>
              <span>Redacciones PII: <strong>{searchResult.redactionCount}</strong></span>
            </div>
          </div>

          <div className="divide-y" style={{ borderColor: tokens.borderDefault }}>
            {searchResult.hits.map((hit) => (
              <div key={hit.chunkId} className="p-3.5 space-y-1.5" style={{ borderColor: tokens.borderDefault }}>
                <div className="flex flex-wrap items-center justify-between gap-2">
                  <div className="flex flex-wrap items-center gap-2">
                    <span className="text-xs font-bold" style={{ color: tokens.textPrimary }}>
                      {hit.titleEs}
                    </span>
                    <VortexStatusBadge status="ON_TIME" labelOverride={hit.sensitivityLevel} size="sm" />
                    <span className="text-[10px] font-mono" style={{ color: tokens.accentPrimary }}>
                      [{hit.citationLabel}]
                    </span>
                  </div>
                  <div className="text-[10px] font-mono" style={{ color: tokens.textMuted }}>
                    Score {hit.score.toFixed(3)} · Vec {hit.vectorScore.toFixed(2)} · Lex {hit.lexicalScore.toFixed(2)}
                  </div>
                </div>
                <p className="text-xs" style={{ color: tokens.textSecondary }}>
                  {hit.contentEs}
                </p>
                {hit.uiActionHint && (
                  <VortexButton
                    variant="ghost"
                    size="xs"
                    onClick={() => triggerHintAction(hit.uiActionHint!)}
                  >
                    Ejecutar acción sugerida ({hit.screenKey})
                  </VortexButton>
                )}
              </div>
            ))}
            {searchResult.hits.length === 0 && (
              <div className="p-6 text-center text-xs font-mono" style={{ color: tokens.textMuted }}>
                Sin fragmentos autorizados para la consulta especificada.
              </div>
            )}
          </div>
        </div>
      )}
    </div>
  );
};
