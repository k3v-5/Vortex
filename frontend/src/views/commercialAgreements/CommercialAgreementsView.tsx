import React, { useState } from 'react';
import {
  RefreshCw,
  Building,
  X,
  CheckCircle2,
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useCommercialAgreementsData } from './useCommercialAgreementsData';
import { useCommercialAgreementsOperations } from './useCommercialAgreementsOperations';
import {
  getAgreementsColumns,
  getRoutesColumns,
} from './commercialAgreementsColumns';
import { CommercialAgreementsSummaryCards } from './CommercialAgreementsSummaryCards';
import { CommercialAgreementsAgreementsTab } from './CommercialAgreementsAgreementsTab';
import { CommercialAgreementsRoutesTab } from './CommercialAgreementsRoutesTab';
import { CommercialAgreementsQuotationsTab } from './CommercialAgreementsQuotationsTab';
import { CommercialAgreementsModals } from './CommercialAgreementsModals';
import type { CommercialAgreementsViewProps, CommercialAgreementTab } from './types';

export const CommercialAgreementsView: React.FC<CommercialAgreementsViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { user, availableCompanies } = useAuth();
  const [activeTab, setActiveTab] = useState<CommercialAgreementTab>('agreements');

  const {
    selectedCompanyId,
    handleCompanyChange,
    loading,
    setLoading,
    errorMsg,
    setErrorMsg,
    successMsg,
    setSuccessMsg,
    summary,
    agreements,
    routes,
    loadData,
  } = useCommercialAgreementsData(companyId);

  const operations = useCommercialAgreementsOperations({
    selectedCompanyId,
    loadData,
    setLoading,
    setErrorMsg,
    setSuccessMsg,
    activeTab,
  });

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const agreementsColumns = getAgreementsColumns(tokens);
  const routesColumns = getRoutesColumns(tokens, operations.handleAuthorizeRoute);

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  return (
    <PermissionGuard screenKey="Commercial.CommercialagreementManagement">
      <VortexBlockShell
        blockId="blk-commercialagreements"
        code="COM-02"
        title={t('Convenios y Tarifario Comercial')}
        subtitle={t('Gestión de convenios de venta, matriz de peajes/estadías, fuel surcharge (FSC) dinámico y cotizador de fletes.')}
        businessRulesKey="Commercial.Agreements"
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
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {availableCompanies?.find((c) => c.id === selectedCompanyId)?.name || 'Vortex Transportes'}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={loadData}
            >
              <RefreshCw className={`w-3.5 h-3.5 mr-1 ${loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="space-y-6">
          {errorMsg && (
            <VortexErrorState
              title={t('Error en Tarifario y Convenios Comerciales')}
              message={errorMsg}
              onRetry={loadData}
            />
          )}

          {successMsg && (
            <div
              className="p-4 rounded-xl flex items-center justify-between text-sm"
              style={{
                background: tokens.semanticOkBg,
                border: `1px solid ${tokens.semanticOkBorder}`,
                color: tokens.semanticOkText,
              }}
            >
              <div className="flex items-center gap-2">
                <CheckCircle2 className="w-4 h-4 flex-shrink-0" />
                <span>{successMsg}</span>
              </div>
              <VortexButton size="xs" variant="ghost" onClick={() => setSuccessMsg(null)}>
                <X className="w-3.5 h-3.5" />
              </VortexButton>
            </div>
          )}

          <CommercialAgreementsSummaryCards summary={summary} />

          <VortexTabs
            activeTab={activeTab}
            onChangeTab={(k) => setActiveTab(k as CommercialAgreementTab)}
            tabs={[
              { id: 'agreements', label: `Convenios Marco (${agreements.length})` },
              { id: 'routes', label: `Tarifario por Ruta (${routes.length})` },
              { id: 'quotations', label: 'Cotizador Interactivo & FSC' },
            ]}
          />

          {activeTab === 'agreements' && (
            <CommercialAgreementsAgreementsTab
              tokens={tokens}
              agreements={agreements}
              columns={agreementsColumns}
              onOpenNewAgreementModal={() => operations.setIsAgreementModalOpen(true)}
            />
          )}

          {activeTab === 'routes' && (
            <CommercialAgreementsRoutesTab
              tokens={tokens}
              routes={routes}
              columns={routesColumns}
              onOpenNewRouteModal={() => operations.setIsRouteModalOpen(true)}
            />
          )}

          {activeTab === 'quotations' && (
            <CommercialAgreementsQuotationsTab
              tokens={tokens}
              quoteInput={operations.quoteInput}
              setQuoteInput={operations.setQuoteInput}
              quoteResult={operations.quoteResult}
              calculatingQuote={operations.calculatingQuote}
            />
          )}

          <CommercialAgreementsModals
            tokens={tokens}
            loading={loading}
            isAgreementModalOpen={operations.isAgreementModalOpen}
            setIsAgreementModalOpen={operations.setIsAgreementModalOpen}
            newAgreement={operations.newAgreement}
            setNewAgreement={operations.setNewAgreement}
            handleCreateAgreement={operations.handleCreateAgreement}
            isRouteModalOpen={operations.isRouteModalOpen}
            setIsRouteModalOpen={operations.setIsRouteModalOpen}
            newRoute={operations.newRoute}
            setNewRoute={operations.setNewRoute}
            agreements={agreements}
            handleCreateRoute={operations.handleCreateRoute}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
