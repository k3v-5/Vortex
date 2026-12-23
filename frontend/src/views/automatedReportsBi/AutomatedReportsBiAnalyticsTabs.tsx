import React from 'react';
import { Plus, Sparkles } from 'lucide-react';
import {
  VortexBlockShell,
  VortexButton,
  VortexStatusBadge,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import {
  AnalyticsMetricDefinitionDto,
  NotificationOutboxMessageDto,
  BusinessIntelligenceInsightQueryDto,
} from '../../types/modular-engine';

interface AnalyticsTabsProps {
  activeTab: string;
  isDark: boolean;
  selectedCompanyId: number;
  metrics: AnalyticsMetricDefinitionDto[];
  outboxMessages: NotificationOutboxMessageDto[];
  biQueries: BusinessIntelligenceInsightQueryDto[];
  latestBiInsight: BusinessIntelligenceInsightQueryDto | null;
  setLatestBiInsight: (insight: BusinessIntelligenceInsightQueryDto | null) => void;
  setNewMetricCode: (code: string) => void;
  setNewMetricName: (name: string) => void;
  setShowMetricModal: (show: boolean) => void;
  setShowBiQueryModal: (show: boolean) => void;
  handleRetryOutbox: (id: number) => Promise<void>;
}

export const AutomatedReportsBiAnalyticsTabs: React.FC<AnalyticsTabsProps> = ({
  activeTab,
  isDark,
  selectedCompanyId,
  metrics,
  outboxMessages,
  biQueries,
  latestBiInsight,
  setLatestBiInsight,
  setNewMetricCode,
  setNewMetricName,
  setShowMetricModal,
  setShowBiQueryModal,
  handleRetryOutbox,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'metrics') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          code="BI-MET-01"
          title={t('Catálogo Maestro de Fórmulas e Indicadores Analíticos')}
          subtitle={t('Métricas operativas, financieras y de mantenimiento con umbrales de advertencia y valores de referencia.')}
          headerExtra={
            <VortexButton variant="primary" size="sm" onClick={() => setShowMetricModal(true)}>
              <Plus className="w-4 h-4 mr-2" />
              Nueva Métrica Analítica
            </VortexButton>
          }
        >
          <div className="mb-4 max-w-sm">
            <LookupPicker
              lookupKey="pick-conceptos-metricas"
              label="Selector Rápido de Métricas Registradas"
              placeholder={t('Buscar métrica...')}
              onSelect={(item) => {
                if (item) {
                  setNewMetricCode(item.code || item.id);
                  setNewMetricName(item.description);
                }
              }}
            />
          </div>

          {metrics.length === 0 ? (
            <div className="p-8 text-center text-[var(--vtx-textMuted)]">No hay métricas analíticas registradas.</div>
          ) : (
            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              {metrics.map((m) => (
                <div
                  key={m.id}
                  className={`p-4 rounded-lg border ${isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'}`}
                >
                  <div className="flex items-center justify-between">
                    <span className="text-xs font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{m.metricCode}</span>
                    <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] font-medium">{m.businessCategory}</span>
                  </div>
                  <h4 className="font-semibold text-sm mt-1">{m.name}</h4>
                  <p className="text-xs font-mono text-[var(--vtx-textMuted)] mt-2 bg-[var(--vtx-bgCanvas)] p-2 rounded border border-[var(--vtx-borderDefault)]">
                    {m.formulaExpression}
                  </p>
                  <div className="grid grid-cols-3 gap-2 mt-3 text-center text-xs">
                    <div className="p-1.5 rounded bg-[var(--vtx-bgElevated)]">
                      <span className="block text-[10px] text-[var(--vtx-textMuted)]">Meta</span>
                      <span className="font-semibold text-[var(--vtx-semanticOkText)]">{m.targetBenchmarkValue} {m.unitOfMeasure}</span>
                    </div>
                    <div className="p-1.5 rounded bg-[var(--vtx-bgElevated)]">
                      <span className="block text-[10px] text-[var(--vtx-textMuted)]">Alerta</span>
                      <span className="font-semibold text-[var(--vtx-semanticWarnText)]">{m.warningThresholdValue}</span>
                    </div>
                    <div className="p-1.5 rounded bg-[var(--vtx-bgElevated)]">
                      <span className="block text-[10px] text-[var(--vtx-textMuted)]">{t('Crítico')}</span>
                      <span className="font-semibold text-[var(--vtx-semanticCritText)]">{m.criticalThresholdValue}</span>
                    </div>
                  </div>
                </div>
              ))}
            </div>
          )}
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'outbox') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          code="BI-NTF-01"
          title={t('Bandeja de Salida de Notificaciones y Correos Transaccionales')}
          subtitle="Supervisión en tiempo real del ciclo de entrega de correos con adjuntos de reportes y política de reintentos."
        >
          {outboxMessages.length === 0 ? (
            <div className="p-8 text-center text-[var(--vtx-textMuted)]">No hay mensajes en la bandeja de salida.</div>
          ) : (
            <div className="space-y-3">
              {outboxMessages.map((msg) => (
                <div
                  key={msg.id}
                  className={`p-4 rounded-lg border flex flex-col md:flex-row md:items-center justify-between gap-4 ${
                    isDark ? 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]' : 'bg-[var(--vtx-bgSurface)] border-[var(--vtx-borderDefault)]'
                  }`}
                >
                  <div>
                    <div className="flex items-center gap-2">
                      <span className="text-xs font-mono font-semibold text-[var(--vtx-textMuted)]">{msg.messageTrackingId.substring(0, 8)}</span>
                      <h4 className="font-semibold text-sm">{msg.subject}</h4>
                      <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">{msg.priority}</span>
                    </div>
                    <p className="text-xs text-[var(--vtx-textMuted)] mt-1">
                      Destinatario: <span className="text-[var(--vtx-textSecondary)] font-medium">{msg.recipientsTo}</span> • Reintentos:{' '}
                      <span className="text-[var(--vtx-textSecondary)] font-medium">{msg.attemptCount}</span> • Adjuntos:{' '}
                      <span className="text-[var(--vtx-textSecondary)] font-medium">{msg.hasAttachments ? 'Sí' : 'No'}</span>
                    </p>
                  </div>
                  <div className="flex items-center gap-3">
                    <VortexStatusBadge
                      status={msg.status === 'ENVIADO' ? 'ON_TIME' : msg.status === 'PENDIENTE' ? 'CRYO_LOCK' : 'SLA_WARN'}
                      labelOverride={msg.status}
                    />
                    {(msg.status === 'ERROR_REINTENTO' || msg.status === 'FALLIDO_DEFINITIVO') && (
                      <VortexButton variant="ghost" size="sm" onClick={() => handleRetryOutbox(msg.id)}>
                        Reintentar
                      </VortexButton>
                    )}
                  </div>
                </div>
              ))}
            </div>
          )}
        </VortexBlockShell>

        <VortexBlockShell
          code="BI-NTF-02"
          title={t('Bitácora de Salida de Notificaciones')}
          subtitle={t('Historial consolidado de correos transaccionales generados por reportes.')}
        >
          <DynamicBrowserGrid browserKey="bandeja-correo-grid" companyId={selectedCompanyId} customTitle="Bandeja de Correo Electrónico" />
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'insights') {
    return (
      <div className="space-y-6">
        <VortexBlockShell
          code="BI-INS-01"
          title={t('Asistente de Análisis de Negocio y Métricas Ejecutivas')}
          subtitle={t('Consultas directas en lenguaje analítico con resúmenes ejecutivos e indicadores sintetizados.')}
          headerExtra={
            <VortexButton variant="primary" size="sm" onClick={() => setShowBiQueryModal(true)}>
              <Sparkles className="w-4 h-4 mr-2 text-[var(--vtx-accentPrimaryFg)]" />
              Nueva Consulta Analítica
            </VortexButton>
          }
        >
          {latestBiInsight && (
            <div
              className={`p-5 rounded-xl border mb-6 ${
                'bg-[var(--vtx-semanticCryoBg)] border-[var(--vtx-semanticCryoBorder)]'
              }`}
            >
              <div className="flex items-center justify-between mb-3">
                <div className="flex items-center gap-2">
                  <Sparkles className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
                  <span className="text-xs font-mono font-semibold text-[var(--vtx-semanticCryoText)]">{latestBiInsight.queryCode}</span>
                  <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] font-medium">
                    {latestBiInsight.analysisCategory}
                  </span>
                </div>
                <span className="text-xs text-[var(--vtx-textMuted)]">Procesado en {latestBiInsight.processingDurationMs}ms</span>
              </div>
              <h3 className="font-semibold text-base mb-1">“{latestBiInsight.userPrompt}”</h3>
              <p className="text-sm mt-2 leading-relaxed text-[var(--vtx-textSecondary)] bg-[var(--vtx-bgSubtle)] p-3 rounded-lg border border-[var(--vtx-borderDefault)]">
                {latestBiInsight.generatedExecutiveSummary}
              </p>
            </div>
          )}

          <div className="space-y-2">
            <h4 className="text-xs font-semibold uppercase tracking-wider text-[var(--vtx-textMuted)] mb-2">Consultas Analíticas Recientes</h4>
            {biQueries.map((q) => (
              <div
                key={q.id}
                onClick={() => setLatestBiInsight(q)}
                className={`p-3 rounded-lg border cursor-pointer transition-all flex items-center justify-between ${
                  latestBiInsight?.id === q.id
                    ? 'border-[var(--vtx-semanticCryoBorder)] bg-[var(--vtx-semanticCryoBg)]'
                    : isDark
                    ? 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] hover:border-[var(--vtx-borderStrong)]'
                    : 'border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] hover:border-[var(--vtx-borderDefault)]'
                }`}
              >
                <div>
                  <span className="text-xs font-mono text-[var(--vtx-semanticCryoText)]">{q.queryCode}</span>
                  <p className="text-sm font-medium mt-0.5 line-clamp-1">{q.userPrompt}</p>
                </div>
                <span className="text-xs text-[var(--vtx-textMuted)]">{q.analysisCategory}</span>
              </div>
            ))}
          </div>
        </VortexBlockShell>

        <VortexBlockShell
          code="BI-CAT-01"
          title={t('Catálogo Maestro de Reportes Operativos y Financieros')}
          subtitle={t('Inventario global de formatos y reportes disponibles en el ERP.')}
        >
          <DynamicBrowserGrid browserKey="reportes-genericos-grid" companyId={selectedCompanyId} customTitle="Catálogo General de Reportes" />
        </VortexBlockShell>
      </div>
    );
  }

  return null;
};
