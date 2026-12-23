import React, { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  useVortexTheme,
  VortexButton,
  VortexTabs,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { RefreshCw, CheckCircle2, AlertTriangle, Building } from 'lucide-react';
import { AutomatedReportsAndBiViewProps } from './types';
import { AUTOMATED_REPORTS_BI_TABS } from './automatedReportsBiConstants';
import { AutomatedReportsBiSummaryCards } from './AutomatedReportsBiSummaryCards';
import { useAutomatedReportsBiData } from './useAutomatedReportsBiData';
import { useAutomatedReportsBiOperations } from './useAutomatedReportsBiOperations';
import { AutomatedReportsBiTabsContent } from './AutomatedReportsBiTabsContent';
import { AutomatedReportsBiModals } from './AutomatedReportsBiModals';

export const AutomatedReportsAndBiView: React.FC<AutomatedReportsAndBiViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { colorMode } = useVortexTheme();
  const isDark = colorMode === 'dark';
  const { user, availableCompanies, switchCompany, activeCompanyId } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(propCompanyId || activeCompanyId || 1);
  const [activeTab, setActiveTab] = useState<string>('schedules');

  const {
    loading,
    feedback,
    showNotification,
    clearNotification,
    kpis,
    schedules,
    asyncQueue,
    dashboardGroups,
    metrics,
    outboxMessages,
    biQueries,
    latestBiInsight,
    setLatestBiInsight,
    loadAllData,
  } = useAutomatedReportsBiData();

  const operations = useAutomatedReportsBiOperations({
    dashboardGroups,
    loadAllData,
    showNotification,
    setLatestBiInsight,
  });

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
      setActiveCompanyId(propCompanyId);
    }
  }, [propCompanyId, selectedCompanyId]);

  const handleCompanyChange = async (id: number) => {
    setSelectedCompanyId(id);
    setActiveCompanyId(id);
    if (switchCompany) {
      await switchCompany(id);
    }
    loadAllData();
  };

  const dynamicCompanyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    availableCompanies?.find((c) => c.id === selectedCompanyId)?.name ||
    `Empresa ${selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Executive.AutomatedReportsAndBiManagement">
      <div className={`p-6 space-y-6 min-h-screen ${isDark ? 'bg-[var(--vtx-bgCanvas)] text-[var(--vtx-textPrimary)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]'}`}>
        <div className="flex flex-col md:flex-row md:items-center md:justify-between gap-4">
          <div>
            <div className="flex items-center gap-2">
              <h1 className="text-2xl font-bold tracking-tight">Centro de Reportes Automatizados y Analítica de Negocio</h1>
              <span className="px-2 py-0.5 text-xs font-semibold rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]">
                BI ENTERPRISE
              </span>
            </div>
            <p className={`text-sm mt-1 ${isDark ? 'text-[var(--vtx-textMuted)]' : 'text-[var(--vtx-textSecondary)]'}`}>
              Distribución programada de reportes, tableros de mando ejecutivo, indicadores analíticos y monitoreo transaccional de notificaciones.
            </p>
          </div>
          <div className="flex items-center gap-3 flex-wrap">
            {isPlatformOwner && dynamicCompanyOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={dynamicCompanyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {activeCompanyName}
                </span>
              </div>
            )}

            <VortexButton variant="secondary" size="sm" onClick={loadAllData} disabled={loading}>
              <RefreshCw className={`w-4 h-4 mr-2 ${loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        </div>

        {feedback && (
          <div
            className={`p-3 rounded-lg flex items-center justify-between text-sm transition-all border ${
              feedback.type === 'ok'
                ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            <div className="flex items-center gap-2">
              {feedback.type === 'ok' ? (
                <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              ) : (
                <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              )}
              <span>{feedback.text}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={clearNotification}
              className="text-xs hover:underline opacity-80"
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <AutomatedReportsBiSummaryCards
          kpis={kpis}
          schedules={schedules}
          asyncQueue={asyncQueue}
          outboxMessages={outboxMessages}
          biQueries={biQueries}
        />

        <VortexTabs
          tabs={AUTOMATED_REPORTS_BI_TABS}
          activeTab={activeTab}
          onChange={(id: string) => setActiveTab(id)}
        />

        <AutomatedReportsBiTabsContent
          activeTab={activeTab}
          isDark={isDark}
          selectedCompanyId={selectedCompanyId}
          loading={loading}
          schedules={schedules}
          asyncQueue={asyncQueue}
          dashboardGroups={dashboardGroups}
          metrics={metrics}
          outboxMessages={outboxMessages}
          biQueries={biQueries}
          latestBiInsight={latestBiInsight}
          setLatestBiInsight={setLatestBiInsight}
          setShowScheduleModal={operations.setShowScheduleModal}
          setShowAsyncModal={operations.setShowAsyncModal}
          setShowGroupModal={operations.setShowGroupModal}
          setShowMetricModal={operations.setShowMetricModal}
          setShowBiQueryModal={operations.setShowBiQueryModal}
          setNewMetricCode={operations.setNewMetricCode}
          setNewMetricName={operations.setNewMetricName}
          handleTriggerSchedule={operations.handleTriggerSchedule}
          handleDeleteSchedule={operations.handleDeleteSchedule}
          handleCancelAsync={operations.handleCancelAsync}
          handleRetryOutbox={operations.handleRetryOutbox}
        />

        <AutomatedReportsBiModals operations={operations} />
      </div>
    </PermissionGuard>
  );
};
