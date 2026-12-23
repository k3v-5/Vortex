import React, { useState, useMemo } from 'react';
import { Building, RefreshCw } from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexTabs,
  VortexSpinner,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { SupportAndAiGovernanceDashboardViewProps, SupportGovernanceTabId } from './types';
import { useSupportGovernanceData } from './useSupportGovernanceData';
import { SupportGovernanceKpiCards } from './SupportGovernanceKpiCards';
import { DefenseFunnelCard } from './DefenseFunnelCard';
import { ScreenErrorHeatmapTable } from './ScreenErrorHeatmapTable';
import { AiCopilotSettingsForm } from './AiCopilotSettingsForm';

export const SupportAndAiGovernanceDashboardView: React.FC<SupportAndAiGovernanceDashboardViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<SupportGovernanceTabId>('funnel');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) =>
          r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [{ value: String(selectedCompanyId), label: `Empresa #${selectedCompanyId}` }];
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  const {
    dashboard,
    settings,
    setSettings,
    isLoading,
    isSavingSettings,
    saveSettingsSuccess,
    error,
    loadData,
    handleSaveSettings,
  } = useSupportGovernanceData(selectedCompanyId);

  const tabs = [
    { id: 'funnel', label: 'Embudo de Contención en 3 Niveles y CSAT' },
    { id: 'heatmap', label: 'Mapa de Calor de Errores por Pantalla y Campo' },
    { id: 'settings', label: 'Políticas de IA y Escalamiento' },
  ];

  if (isLoading && !dashboard) {
    return (
      <div className="p-12 flex justify-center items-center">
        <VortexSpinner size="lg" label="Cargando Tablero de Gobernanza de IA y Soporte..." />
      </div>
    );
  }

  return (
    <VortexBlockShell
      blockId="blk-supportgovernance"
      code="MST-20"
      title={t('Gobernanza de Inteligencia Artificial y Mesa de Soporte TI')}
      subtitle={t('Gobernanza TI · Métricas de Contención Operativa en 3 Niveles, Mapa de Calor de Errores y Políticas LLM')}
      businessRulesKey="Master.SupportAndAiGovernance"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          {isPlatformOwner ? (
            <div className="w-80">
              <VortexSelect
                size="sm"
                value={String(selectedCompanyId)}
                onChange={(val) => handleCompanyChange(Number(val))}
                options={companyOptions}
              />
            </div>
          ) : (
            <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
              <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span className="font-semibold text-[var(--vtx-textPrimary)]">
                {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
                  `Empresa #${selectedCompanyId}`}
              </span>
            </div>
          )}
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={loadData}
            loading={isLoading}
            icon={RefreshCw}
          >
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {error && (
          <VortexErrorState
            title={t('Error en Gobernanza de IA y Mesa de Soporte')}
            message={error}
            onRetry={loadData}
          />
        )}

        <VortexTabs
          tabs={tabs}
          activeTab={activeTab}
          onChange={(tabId) => setActiveTab(tabId as SupportGovernanceTabId)}
        />

        {activeTab === 'funnel' && dashboard && (
          <div className="space-y-6">
            <SupportGovernanceKpiCards dashboard={dashboard} />
            <DefenseFunnelCard dashboard={dashboard} />
          </div>
        )}

        {activeTab === 'heatmap' && dashboard && (
          <ScreenErrorHeatmapTable heatmapData={dashboard.screenErrorHeatmap} />
        )}

        {activeTab === 'settings' && settings && (
          <AiCopilotSettingsForm
            settings={settings}
            setSettings={setSettings}
            onSaveSettings={handleSaveSettings}
            isSaving={isSavingSettings}
            saveSuccess={saveSettingsSuccess}
          />
        )}
      </div>
    </VortexBlockShell>
  );
};

export default SupportAndAiGovernanceDashboardView;
