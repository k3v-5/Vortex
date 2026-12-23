import React, { useState, useEffect, useCallback } from 'react';
import {
  VortexKpiCard,
  VortexButton,
  VortexDataTable,
  VortexFormField,
  VortexInput,
  VortexStatusBadge,
  VortexErrorState,
  VortexSpinner,
  useVortexTheme,
 useVortexI18n, } from '../../../components/vortex';
import { api } from '../../../api/client';
import type {
  McpToolDescriptorDto,
  McpToolInvocationAuditDto,
  TenantCopilotQuotaDto,
} from '../../../types/screen-control';
import { Activity, Save, Terminal } from 'lucide-react';

interface McpAndQuotasGovernanceTabProps {
  companyId: number;
}

export const McpAndQuotasGovernanceTab: React.FC<McpAndQuotasGovernanceTabProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const [quota, setQuota] = useState<TenantCopilotQuotaDto | null>(null);
  const [audits, setAudits] = useState<McpToolInvocationAuditDto[]>([]);
  const [tools, setTools] = useState<McpToolDescriptorDto[]>([]);
  const [monthlyLimit, setMonthlyLimit] = useState('500000');
  const [dailyLimit, setDailyLimit] = useState('1000');
  const [alertPct, setAlertPct] = useState('80');
  const [blockOnExceed, setBlockOnExceed] = useState(true);
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const loadAll = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const [qData, aData, tData] = await Promise.all([
        api.screenControl.getQuota(companyId),
        api.screenControl.listMcpAudits(companyId, 40),
        api.screenControl.listMcpTools(),
      ]);
      setQuota(qData);
      setAudits(aData);
      setTools(tData);
      setMonthlyLimit(String(qData.monthlyTokenLimit));
      setDailyLimit(String(qData.dailyRequestLimit));
      setAlertPct(String(qData.alertThresholdPercent));
      setBlockOnExceed(qData.blockOnQuotaExceeded);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'No se pudieron cargar cuotas ni auditoría MCP.');
    } finally {
      setLoading(false);
    }
  }, [companyId]);

  useEffect(() => {
    void loadAll();
  }, [loadAll]);

  const handleSaveQuota = async () => {
    setSaving(true);
    setError(null);
    try {
      const updated = await api.screenControl.saveQuota(
        {
          monthlyTokenLimit: Math.max(1000, Number(monthlyLimit) || 500000),
          dailyRequestLimit: Math.max(10, Number(dailyLimit) || 1000),
          alertThresholdPercent: Math.min(100, Math.max(10, Number(alertPct) || 80)),
          blockOnQuotaExceeded: blockOnExceed,
        },
        companyId
      );
      setQuota(updated);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al actualizar límites de cuota.');
    } finally {
      setSaving(false);
    }
  };

  return (
    <div className="space-y-4">
      {error && (
        <VortexErrorState title={t('Error en MCP y Cuotas')} message={error} onRetry={loadAll} />
      )}

      <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
        <VortexKpiCard
          code="TOK-MES"
          title="Tokens Consumidos (Mes)"
          value={quota ? `${quota.monthlyTokensUsed.toLocaleString()} / ${quota.monthlyTokenLimit.toLocaleString()}` : '0'}
          deltaStatus={quota?.isExceeded ? 'crit' : quota?.isNearLimit ? 'warn' : 'ok'}
        />
        <VortexKpiCard
          code="REQ-DIA"
          title="Solicitudes Hoy"
          value={quota ? `${quota.dailyRequestsUsed} / ${quota.dailyRequestLimit}` : '0'}
          deltaStatus="ok"
        />
        <VortexKpiCard code="MCP-TLS" title={t('Herramientas MCP')} value={tools.length} deltaStatus="cryo" />
        <VortexKpiCard code="MCP-AUD" title={t('Invocaciones Auditadas')} value={audits.length} deltaStatus="ok" />
      </div>

      <div
        className="p-4 rounded-[6px] border space-y-3"
        style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
      >
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2">
            <Activity className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
            <span className="text-xs font-mono font-bold" style={{ color: tokens.textPrimary }}>
              Límites de Consumo de Tokens y Peticiones (Company #{companyId})
            </span>
          </div>
          {loading && <VortexSpinner size="sm" />}
        </div>

        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3 items-end">
          <VortexFormField label="Límite Mensual de Tokens">
            <VortexInput type="number" value={monthlyLimit} onChange={setMonthlyLimit} />
          </VortexFormField>
          <VortexFormField label="Límite Diario de Peticiones">
            <VortexInput type="number" value={dailyLimit} onChange={setDailyLimit} />
          </VortexFormField>
          <VortexFormField label="Umbral Alerta (%)">
            <VortexInput type="number" value={alertPct} onChange={setAlertPct} />
          </VortexFormField>
          <div className="flex items-center gap-2">
            <VortexButton
              size="xs"
              variant={blockOnExceed ? 'secondary' : 'ghost'}
              onClick={() => setBlockOnExceed(!blockOnExceed)}
            >
              {blockOnExceed ? 'BLOQUEO ACTIVO' : 'SOLO ALERTA'}
            </VortexButton>
            <VortexButton size="sm" variant="primary" icon={Save} loading={saving} onClick={() => void handleSaveQuota()}>
              
              {t('Guardar')}
            </VortexButton>
          </div>
        </div>
      </div>

      <div
        className="border rounded-[6px] overflow-x-auto"
        style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
      >
        <div
          className="px-4 py-2.5 border-b flex items-center gap-2"
          style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
        >
          <Terminal className="w-4 h-4" style={{ color: tokens.accentPrimary }} />
          <span className="text-xs font-mono font-bold" style={{ color: tokens.textPrimary }}>
            Bitácora de Invocaciones MCP (Sin PII)
          </span>
        </div>

        <VortexDataTable className="border-0 rounded-none">
          <thead>
            <tr
              className="border-b font-mono uppercase text-[10px]"
              style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault, color: tokens.textMuted }}
            >
              <th className="py-2 px-3 text-left">Herramienta</th>
              <th className="py-2 px-3 text-left">Usuario / Nivel</th>
              <th className="py-2 px-3 text-left">Pantalla</th>
              <th className="py-2 px-3 text-left">{t('Estatus')}</th>
              <th className="py-2 px-3 text-right">Tokens</th>
              <th className="py-2 px-3 text-right">PII Redactado</th>
              <th className="py-2 px-3 text-right">Latencia</th>
            </tr>
          </thead>
          <tbody className="divide-y" style={{ borderColor: tokens.borderDefault }}>
            {audits.map((a) => (
              <tr key={a.id} style={{ borderColor: tokens.borderDefault }}>
                <td className="py-2 px-3 font-mono font-bold" style={{ color: tokens.accentPrimary }}>
                  {a.toolName}
                </td>
                <td className="py-2 px-3 font-mono" style={{ color: tokens.textPrimary }}>
                  {a.username} ({a.callerSensitivityLevel})
                </td>
                <td className="py-2 px-3 font-mono text-[11px]" style={{ color: tokens.textSecondary }}>
                  {a.screenKey || '-'}
                </td>
                <td className="py-2 px-3">
                  <VortexStatusBadge
                    status={a.succeeded ? 'ON_TIME' : 'DELAYED'}
                    labelOverride={a.succeeded ? 'OK' : a.errorCode || 'DENIED'}
                    size="sm"
                  />
                </td>
                <td className="py-2 px-3 text-right font-mono">{a.estimatedTokens}</td>
                <td className="py-2 px-3 text-right font-mono">{a.redactionCount}</td>
                <td className="py-2 px-3 text-right font-mono" style={{ color: tokens.textMuted }}>
                  {a.latencyMs} ms
                </td>
              </tr>
            ))}
            {audits.length === 0 && !loading && (
              <tr>
                <td colSpan={7} className="py-6 text-center text-xs font-mono" style={{ color: tokens.textMuted }}>
                  Sin invocaciones MCP registradas para esta empresa todavía.
                </td>
              </tr>
            )}
          </tbody>
        </VortexDataTable>
      </div>
    </div>
  );
};
