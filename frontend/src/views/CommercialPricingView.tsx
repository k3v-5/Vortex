import React from 'react';
import {
  RefreshCw,
  Layers,
  Calculator,
  Compass,
  Lock,
  TrendingUp,
  FileSpreadsheet,
  CheckCircle,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import {
  VortexBlockShell,
  VortexButton,
  VortexErrorState,
  VortexTabs,
  useVortexTheme, useVortexI18n,
} from '../components/vortex';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  useCommercialPricingState,
  useCommercialPricingOperations,
  getQuotationsColumns,
  getAuthorizationsTableColumns,
  getRateConfigsColumns,
  getManeuverRatesColumns,
  CommercialPricingSummaryCards,
  CommercialPricingQuotationsTab,
  CommercialPricingCalculatorTab,
  CommercialPricingPipelineTab,
  CommercialPricingAuthorizationsTab,
  CommercialPricingRatesTab,
  CommercialPricingTemplatesTab,
  CommercialPricingWorkflowModals,
  CommercialPricingNewQuoteModal,
} from './commercialPricing';

interface CommercialPricingViewProps {
  companyId?: number;
}

export const CommercialPricingView: React.FC<CommercialPricingViewProps> = ({ companyId = getActiveCompanyId() }) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const state = useCommercialPricingState(companyId);
  const operations = useCommercialPricingOperations(state);

  const {
    activeTab,
    setActiveTab,
    loading,
    errorMessage,
    setErrorMessage,
    successMessage,
    setSuccessMessage,
    summary,
    quotations,
    rateConfigs,
    maneuverRates,
    clauses,
    searchFilter,
    setSearchFilter,
    statusFilter,
    setStatusFilter,
    selectedQuotation,
    setSelectedQuotation,
    showDetailModal,
    setShowDetailModal,
    showAuthModal,
    setShowAuthModal,
    showRejectModal,
    setShowRejectModal,
    showConvertModal,
    setShowConvertModal,
    showNewQuoteModal,
    setShowNewQuoteModal,
    authNotes,
    setAuthNotes,
    isSecondLevel,
    setIsSecondLevel,
    rejectReason,
    setRejectReason,
    calcForm,
    setCalcForm,
    calcResult,
    isCalculating,
    newQuoteForm,
    setNewQuoteForm,
    filteredQuotations,
  } = state;

  const columnHelpers = {
    tokens,
    onViewDetail: (q: any) => {
      setSelectedQuotation(q);
      setShowDetailModal(true);
    },
    onAuthorize: (q: any) => {
      setSelectedQuotation(q);
      setShowAuthModal(true);
    },
    onReject: (q: any) => {
      setSelectedQuotation(q);
      setShowRejectModal(true);
    },
    onConvertToAgreement: (q: any) => {
      setSelectedQuotation(q);
      setShowConvertModal(true);
    },
  };

  const quotationsColumns = getQuotationsColumns(columnHelpers);
  const authorizationsColumns = getAuthorizationsTableColumns(columnHelpers);
  const rateConfigsColumns = getRateConfigsColumns(tokens);
  const maneuverRatesColumns = getManeuverRatesColumns(tokens);

  const tabsConfig = [
    { id: 'quotations', label: `Bandeja de Pricing (${filteredQuotations.length})`, icon: Layers },
    { id: 'calculator', label: 'Cotizador Inteligente & Costeo', icon: Calculator },
    { id: 'pipeline', label: 'Monitor CRM Pipeline', icon: Compass },
    {
      id: 'authorizations',
      label: `Mesa de Autorización (${quotations.filter((q) => q.status === 'PendingMarginApproval').length})`,
      icon: Lock,
    },
    { id: 'rates_maneuvers', label: `Tarifas x KM & Maniobras (${rateConfigs.length})`, icon: TrendingUp },
    { id: 'templates', label: `Plantillas PDF & Cláusulas (${clauses.length})`, icon: FileSpreadsheet },
  ];

  return (
    <PermissionGuard screenKey="Commercial.CommercialmaneuverrateManagement">
      <VortexBlockShell
        blockId="blk-commercialpricing"
        code="COM-07"
        title={t('Cotizador Comercial de Pricing y Convenios de Ruta')}
        subtitle={t('Facturación y Comercial · Matrices de Tarifas por Kilómetro, Autorización de Márgenes y Maniobras de Ruta')}
        businessRulesKey="Billing.CommercialPricing"
        showBusinessRules={true}
        headerExtra={
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={operations.loadData}
            disabled={loading}
          >
            <RefreshCw className={`w-3.5 h-3.5 mr-1 ${loading ? 'animate-spin' : ''}`} />
            
            {t('Sincronizar')}
          </VortexButton>
        }
      >
        <div className="p-4 space-y-6">
          {errorMessage && (
            <VortexErrorState
              title={t('Error en Cotizador Comercial de Pricing')}
              message={errorMessage}
              onRetry={() => {
                setErrorMessage(null);
                operations.loadData();
              }}
            />
          )}

          {successMessage && (
            <div
              className="p-4 rounded-md border text-sm flex items-center justify-between"
              style={{
                backgroundColor: tokens.semanticOkBg,
                borderColor: tokens.semanticOkBorder,
                color: tokens.semanticOkText,
              }}
            >
              <div className="flex items-center space-x-2">
                <CheckCircle className="h-5 w-5 flex-shrink-0" />
                <span>{successMessage}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => setSuccessMessage(null)}>
                ✕
              </VortexButton>
            </div>
          )}

          <CommercialPricingSummaryCards summary={summary} />

          <div className="border-b" style={{ borderColor: tokens.borderDefault }}>
            <VortexTabs tabs={tabsConfig} activeTab={activeTab} onChangeTab={setActiveTab} />
          </div>

          {activeTab === 'quotations' && (
            <CommercialPricingQuotationsTab
              searchFilter={searchFilter}
              setSearchFilter={setSearchFilter}
              statusFilter={statusFilter}
              setStatusFilter={setStatusFilter}
              filteredQuotations={filteredQuotations}
              columns={quotationsColumns}
              onNewQuote={() => setShowNewQuoteModal(true)}
            />
          )}

          {activeTab === 'calculator' && (
            <CommercialPricingCalculatorTab
              tokens={tokens}
              calcForm={calcForm}
              setCalcForm={setCalcForm}
              calcResult={calcResult}
              isCalculating={isCalculating}
              onCalculate={operations.handleCalculateRouteQuote}
              onTransferToQuote={() => {
                if (!calcResult) return;
                setNewQuoteForm((prev) => ({
                  ...prev,
                  distanceKm: calcResult.distanceKm,
                  baseFreightPrice: calcResult.calculatedBaseFreight,
                  fuelSurchargeAmount: calcResult.fuelSurcharge,
                  tollEstimateAmount: calcResult.estimatedTolls,
                  maneuversAmount: calcResult.additionalManeuversCost,
                  estimatedTotalCost: calcResult.totalEstimatedCost,
                  originLocationName: calcForm.originState,
                  originState: calcForm.originState,
                  destinationLocationName: calcForm.destinationState,
                  destinationState: calcForm.destinationState,
                  vehicleConfigurationType: calcForm.vehicleConfig,
                }));
                setShowNewQuoteModal(true);
              }}
            />
          )}

          {activeTab === 'pipeline' && (
            <CommercialPricingPipelineTab
              tokens={tokens}
              quotations={quotations}
              onEvaluateApproval={(q) => {
                setSelectedQuotation(q);
                setShowAuthModal(true);
              }}
              onConvertToAgreement={(q) => {
                setSelectedQuotation(q);
                setShowConvertModal(true);
              }}
            />
          )}

          {activeTab === 'authorizations' && (
            <CommercialPricingAuthorizationsTab
              quotations={quotations}
              columns={authorizationsColumns}
            />
          )}

          {activeTab === 'rates_maneuvers' && (
            <CommercialPricingRatesTab
              tokens={tokens}
              rateConfigs={rateConfigs}
              maneuverRates={maneuverRates}
              rateConfigsColumns={rateConfigsColumns}
              maneuverRatesColumns={maneuverRatesColumns}
            />
          )}

          {activeTab === 'templates' && (
            <CommercialPricingTemplatesTab
              tokens={tokens}
              clauses={clauses}
            />
          )}

          <CommercialPricingWorkflowModals
            tokens={tokens}
            loading={loading}
            selectedQuotation={selectedQuotation}
            showDetailModal={showDetailModal}
            setShowDetailModal={setShowDetailModal}
            showAuthModal={showAuthModal}
            setShowAuthModal={setShowAuthModal}
            showRejectModal={showRejectModal}
            setShowRejectModal={setShowRejectModal}
            showConvertModal={showConvertModal}
            setShowConvertModal={setShowConvertModal}
            authNotes={authNotes}
            setAuthNotes={setAuthNotes}
            isSecondLevel={isSecondLevel}
            setIsSecondLevel={setIsSecondLevel}
            rejectReason={rejectReason}
            setRejectReason={setRejectReason}
            onAuthorize={operations.handleAuthorize}
            onReject={operations.handleReject}
            onConvertToAgreement={operations.handleConvertToAgreement}
          />

          <CommercialPricingNewQuoteModal
            tokens={tokens}
            loading={loading}
            isOpen={showNewQuoteModal}
            onClose={() => setShowNewQuoteModal(false)}
            onSubmit={operations.handleCreateQuotation}
            form={newQuoteForm}
            setForm={setNewQuoteForm}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
