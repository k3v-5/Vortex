import React from 'react';
import {
  Building,
  RefreshCw,
  Compass,
  Clock,
  Plus,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { useCustomerPortalData } from './useCustomerPortalData';
import { useCustomerPortalOperations } from './useCustomerPortalOperations';
import { CustomerPortalSummaryCards } from './CustomerPortalSummaryCards';
import { CustomerPortalTabs } from './CustomerPortalTabs';
import { CustomerPortalModalsPart1 } from './CustomerPortalModalsPart1';
import { CustomerPortalModalsPart2 } from './CustomerPortalModalsPart2';

export interface CustomerPortalAndFreightTrackingViewProps {
  companyId?: number;
}

export const CustomerPortalAndFreightTrackingView: React.FC<CustomerPortalAndFreightTrackingViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { availableCompanies } = useAuth();
  const state = useCustomerPortalData(companyId);
  const operations = useCustomerPortalOperations(state);

  const {
    selectedCompanyId,
    handleCompanyChange,
    kpis,
    error,
    loadData,
    fetchKpis,
  } = state;

  const {
    setIsShipmentModalOpen,
    setIsGpsModalOpen,
    setIsCheckpointModalOpen,
  } = operations;

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    `Empresa ${selectedCompanyId}`;

  return (
    <PermissionGuard screenKey="Commercial.CustomerPortalAndFreightTrackingManagement">
      <VortexBlockShell
        blockId="blk-customer-portal"
        code="COM-09"
        title="Portal de Clientes y Extranet de Seguimiento de Fletes"
        subtitle={t('Comercial y Tráfico · Telemetría GPS en Tiempo Real, Bitácora Logística, Evidencias POD y Alertas SUAT')}
        businessRulesKey="Commercial.CustomerPortalFreightTracking"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-2">
            {companyOptions.length > 1 ? (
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
              onClick={() => {
                loadData();
                fetchKpis();
              }}
            >
              <RefreshCw className="w-3.5 h-3.5 mr-1" />
              
              {t('Actualizar')}
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Compass}
              onClick={() => setIsGpsModalOpen(true)}
            >
              Actualizar GPS
            </VortexButton>
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Clock}
              onClick={() => setIsCheckpointModalOpen(true)}
            >
              Hito Logístico
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => setIsShipmentModalOpen(true)}
            >
              Nuevo Embarque
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Portal de Clientes y Monitoreo')}
              message={error}
              onRetry={() => {
                loadData();
                fetchKpis();
              }}
            />
          )}
          <CustomerPortalSummaryCards kpis={kpis} />
          <CustomerPortalTabs state={state} operations={operations} />
          <CustomerPortalModalsPart1 operations={operations} />
          <CustomerPortalModalsPart2 operations={operations} />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default CustomerPortalAndFreightTrackingView;
