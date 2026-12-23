import React, { useState } from 'react';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexTabs,
  useVortexI18n,
} from '../../components/vortex';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  Activity,
  AlertTriangle,
  Building,
  DollarSign,
  FileCheck,
  RefreshCw,
  ShieldAlert,
  Zap,
} from 'lucide-react';
import { ExecutiveBiViewProps, ExecutiveBiTabId } from './types';
import { useExecutiveBiData } from './useExecutiveBiData';
import { useExecutiveBiOperations } from './useExecutiveBiOperations';
import { ExecutiveBiSummaryCards } from './ExecutiveBiSummaryCards';
import { ExecutiveBiTabsContent } from './ExecutiveBiTabsContent';
import { ExecutiveBiModals } from './ExecutiveBiModals';

export const ExecutiveBiView: React.FC<ExecutiveBiViewProps> = ({ companyId: propCompanyId }) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [activeTab, setActiveTab] = useState<ExecutiveBiTabId>('control-tower');

  const {
    companyId,
    handleCompanyChange,
    loading,
    summary,
    error,
    setError,
    loadData,
    handleRecalculateSnapshots,
  } = useExecutiveBiData(propCompanyId);

  const {
    showCreateTargetModal,
    setShowCreateTargetModal,
    showResolveModal,
    setShowResolveModal,
    selectedAlert,
    targetForm,
    setTargetForm,
    resolveForm,
    setResolveForm,
    opLoading,
    handleCreateTarget,
    openResolveModal,
    handleResolveAlert,
  } = useExecutiveBiOperations({
    companyId,
    loadData,
    setError,
  });

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) =>
          r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const companySelectOptions = availableCompanies.map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  return (
    <PermissionGuard screenKey="Executive.ExecutivekpitargetBrowser">
      <VortexBlockShell
        blockId="blk-executivebi"
        code="EXE-02"
        title="Torre de Control, SLAs y BI Ejecutivo"
        subtitle={t('Inteligencia Ejecutiva y Analítica · Torre de Control en Tiempo Real, SLAs de Entrega OTD, Margen Operativo y Alertas Críticas')}
        businessRulesKey="Executive.ExecutiveBi"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-3">
            {isPlatformOwner && companySelectOptions.length > 0 ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(companyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companySelectOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {availableCompanies.find((c) => c.id === companyId)?.name ||
                    summary?.companyName ||
                    'Vortex Transportes'}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={handleRecalculateSnapshots}
              loading={loading} disabled={loading || opLoading}
            >
              <Zap className="w-3.5 h-3.5 mr-1 text-[color:var(--vtx-semanticWarnText)]" />
              {t('executiveBi.recalculate', 'Recalcular KPIs')}
            </VortexButton>

            <VortexButton
              variant="ghost"
              size="sm"
              onClick={loadData}
              disabled={loading || opLoading}
              title={t('common.refresh', 'Actualizar')}
            >
              <RefreshCw
                className={`w-4 h-4 ${
                  loading ? 'animate-spin text-[color:var(--vtx-semanticCryoText)]' : ''
                }`}
              />
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <div className="p-4 bg-[color:var(--vtx-semanticCritBg)] border border-[color:var(--vtx-semanticCritBorder)] rounded-xl text-[color:var(--vtx-semanticCritText)] text-sm flex items-center gap-2">
              <AlertTriangle className="w-4 h-4 flex-shrink-0" />
              <span>{error}</span>
            </div>
          )}

          {summary && <ExecutiveBiSummaryCards summary={summary} />}

          <VortexTabs
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as ExecutiveBiTabId)}
            tabs={[
              {
                id: 'control-tower',
                label: `${t('executiveBi.tab.controlTower', 'Torre de Control en Vivo')}${
                  summary && summary.activeAlerts.length > 0
                    ? ` (${summary.activeAlerts.length})`
                    : ''
                }`,
                icon: ShieldAlert,
              },
              {
                id: 'kpis',
                label: t('executiveBi.tab.kpis', 'Tablero de Métricas & Metas'),
                icon: Activity,
              },
              {
                id: 'financial',
                label: t('executiveBi.tab.financial', 'Salud Financiera & Ratios'),
                icon: DollarSign,
              },
              {
                id: 'policies',
                label: t('executiveBi.tab.policies', 'Gobernanza Corporativa & Políticas'),
                icon: FileCheck,
              },
            ]}
          />

          <ExecutiveBiTabsContent
            activeTab={activeTab}
            summary={summary}
            openResolveModal={openResolveModal}
            onOpenCreateTargetModal={() => setShowCreateTargetModal(true)}
          />

          <ExecutiveBiModals
            showCreateTargetModal={showCreateTargetModal}
            setShowCreateTargetModal={setShowCreateTargetModal}
            targetForm={targetForm}
            setTargetForm={setTargetForm}
            handleCreateTarget={handleCreateTarget}
            showResolveModal={showResolveModal}
            setShowResolveModal={setShowResolveModal}
            selectedAlert={selectedAlert}
            resolveForm={resolveForm}
            setResolveForm={setResolveForm}
            handleResolveAlert={handleResolveAlert}
            opLoading={opLoading}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default ExecutiveBiView;
