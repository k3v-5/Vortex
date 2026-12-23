import React, { useState, useEffect } from 'react';
import { RefreshCw, Building } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { COMMERCIAL_CHANNELS_TABS } from './commercialChannelsConstants';
import { CommercialChannelsSummaryCards } from './CommercialChannelsSummaryCards';
import { CommercialChannelsTabsContent } from './CommercialChannelsTabsContent';
import { CommercialChannelsModals } from './CommercialChannelsModals';
import { useCommercialChannelsData } from './useCommercialChannelsData';
import { useCommercialChannelsOperations } from './useCommercialChannelsOperations';

interface CommercialChannelsExecutivesReturnsViewProps {
  companyId?: number;
}

export const CommercialChannelsExecutivesReturnsView: React.FC<CommercialChannelsExecutivesReturnsViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || user?.activeCompanyId || 1);
  const [activeTab, setActiveTab] = useState<string>('canales_venta');

  const { kpis, loading, error, setError, loadData } = useCommercialChannelsData(selectedCompanyId);
  const ops = useCommercialChannelsOperations(loadData, setError);

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  useEffect(() => {
    if (companyId && companyId !== selectedCompanyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    `Empresa ${selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Commercial.CommercialsaleschannelManagement">
      <VortexBlockShell
        blockId="blk-commercialchannelsexecutivesreturns"
        code="COM-03"
        title={t('Canales Comerciales, Ejecutivos, Devoluciones y Flota')}
        subtitle={t('Control corporativo de canales de venta, comisiones de ejecutivos, tarjetas electrónicas de combustible, remesas y academia operativa.')}
        businessRulesKey="Commercial.ChannelsAndReturns"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2.5">
            {isPlatformOwner && companyOptions.length > 0 ? (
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
                <Building className="w-4 h-4 text-[var(--vtx-accentSecondary)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{activeCompanyName}</span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
              loading={loading} disabled={loading}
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
              title={t('Error en Canales Comerciales')}
              message={error}
              onRetry={loadData}
            />
          )}

          <CommercialChannelsSummaryCards kpis={kpis} />

          <VortexTabs
            tabs={COMMERCIAL_CHANNELS_TABS}
            activeTab={activeTab}
            onChange={setActiveTab}
          />

          <CommercialChannelsTabsContent activeTab={activeTab} ops={ops} />
        </div>

        <CommercialChannelsModals selectedCompanyId={selectedCompanyId} ops={ops} />
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default CommercialChannelsExecutivesReturnsView;
