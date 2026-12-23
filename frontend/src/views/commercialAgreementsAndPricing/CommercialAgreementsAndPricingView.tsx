import React, { useState, useEffect } from 'react';
import {
  Calculator,
  Plus,
  Building,
  RefreshCw,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSelect,
  VortexErrorState,
 useVortexI18n, } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { useAuth } from '../../contexts/AuthContext';
import { PRICING_TABS_CONFIG } from './commercialPricingConstants';
import { CommercialPricingSummaryCards } from './CommercialPricingSummaryCards';
import { CommercialPricingTabsContent } from './CommercialPricingTabsContent';
import { CommercialPricingModals } from './CommercialPricingModals';
import { useCommercialPricingData } from './useCommercialPricingData';
import { useCommercialPricingOperations } from './useCommercialPricingOperations';
import { CommercialAgreementsAndPricingViewProps } from './types';

export const CommercialAgreementsAndPricingView: React.FC<CommercialAgreementsAndPricingViewProps> = ({
  companyId,
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, activeCompanyId, switchCompany } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const effectiveCompanyId = companyId || activeCompanyId || 1;
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(effectiveCompanyId);
  const [activeTab, setActiveTab] = useState<string>('cotizador_simulador');

  useEffect(() => {
    if (companyId && companyId !== selectedCompanyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId, selectedCompanyId]);

  useEffect(() => {
    if (activeCompanyId && activeCompanyId !== selectedCompanyId && !companyId) {
      setSelectedCompanyId(activeCompanyId);
    }
  }, [activeCompanyId, companyId, selectedCompanyId]);

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  const dynamicCompanyOptions = availableCompanies && availableCompanies.length > 0
    ? availableCompanies.map((c) => ({ value: String(c.id), label: `${c.id} - ${c.name}` }))
    : [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];

  const currentCompanyName = availableCompanies?.find((c) => c.id === selectedCompanyId)?.name
    || `Empresa ${selectedCompanyId}`;

  const {
    kpis,
    agreements,
    quotes,
    manuevers,
    error,
    setError,
    loadData,
  } = useCommercialPricingData(selectedCompanyId);

  const ops = useCommercialPricingOperations(actorName, loadData, setError);

  return (
    <PermissionGuard screenKey="Commercial.CommercialpricingquotationManagement">
      <VortexBlockShell
        blockId="blk-commercialagreementsandpricing"
        code="COM-01"
        title={t('Convenios Comerciales, Pricing Dinámico y Tarifas')}
        subtitle={t('Motor integral de costeo, simulación de márgenes operativos, cotización de fletes y administración de acuerdos comerciales con clientes.')}
        businessRulesKey="Commercial.AgreementsAndPricing"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2.5">
            {isPlatformOwner ? (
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
                  {currentCompanyName}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              icon={Calculator}
              onClick={() => ops.setIsSimulationModalOpen(true)}
            >
              Simulador de Margen
            </VortexButton>

            <VortexButton
              variant="primary"
              size="sm"
              icon={Plus}
              onClick={() => ops.setIsQuoteModalOpen(true)}
            >
              Nueva Cotización
            </VortexButton>

            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={loadData}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {error && (
            <VortexErrorState
              title={t('Error en Convenios Comerciales y Pricing')}
              message={error}
              onRetry={loadData}
            />
          )}

          <CommercialPricingSummaryCards kpis={kpis} />

          <VortexTabs
            tabs={PRICING_TABS_CONFIG}
            activeTab={activeTab}
            onChange={(tabId: string) => setActiveTab(tabId)}
          />

          <CommercialPricingTabsContent
            activeTab={activeTab}
            simulationForm={ops.simulationForm}
            setSimulationForm={ops.setSimulationForm}
            handleRunSimulation={ops.handleRunSimulation}
            simulationResult={ops.simulationResult}
            setQuoteForm={ops.setQuoteForm}
            setIsQuoteModalOpen={ops.setIsQuoteModalOpen}
            quotes={quotes}
            agreements={agreements}
            setIsAgreementModalOpen={ops.setIsAgreementModalOpen}
            setSelectedQuoteId={ops.setSelectedQuoteId}
            setEmailForm={ops.setEmailForm}
            setIsEmailModalOpen={ops.setIsEmailModalOpen}
            handleAcceptQuote={ops.handleAcceptQuote}
            handleRejectQuote={ops.handleRejectQuote}
            setSelectedAgreementId={ops.setSelectedAgreementId}
            setIsRouteModalOpen={ops.setIsRouteModalOpen}
            setIsApprovalModalOpen={ops.setIsApprovalModalOpen}
            manuevers={manuevers}
          />

          <CommercialPricingModals
            isQuoteModalOpen={ops.isQuoteModalOpen}
            setIsQuoteModalOpen={ops.setIsQuoteModalOpen}
            quoteForm={ops.quoteForm}
            setQuoteForm={ops.setQuoteForm}
            handleCreateQuote={ops.handleCreateQuote}
            isSimulationModalOpen={ops.isSimulationModalOpen}
            setIsSimulationModalOpen={ops.setIsSimulationModalOpen}
            simulationForm={ops.simulationForm}
            setSimulationForm={ops.setSimulationForm}
            handleRunSimulation={ops.handleRunSimulation}
            isEmailModalOpen={ops.isEmailModalOpen}
            setIsEmailModalOpen={ops.setIsEmailModalOpen}
            emailForm={ops.emailForm}
            setEmailForm={ops.setEmailForm}
            handleSendEmail={ops.handleSendEmail}
            isAgreementModalOpen={ops.isAgreementModalOpen}
            setIsAgreementModalOpen={ops.setIsAgreementModalOpen}
            agreementForm={ops.agreementForm}
            setAgreementForm={ops.setAgreementForm}
            handleCreateAgreement={ops.handleCreateAgreement}
            isRouteModalOpen={ops.isRouteModalOpen}
            setIsRouteModalOpen={ops.setIsRouteModalOpen}
            routeForm={ops.routeForm}
            setRouteForm={ops.setRouteForm}
            handleAddRoute={ops.handleAddRoute}
            isApprovalModalOpen={ops.isApprovalModalOpen}
            setIsApprovalModalOpen={ops.setIsApprovalModalOpen}
            approvalForm={ops.approvalForm}
            setApprovalForm={ops.setApprovalForm}
            handleProcessApproval={ops.handleProcessApproval}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
