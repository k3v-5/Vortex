import React, { useEffect, useMemo } from 'react';
import { RefreshCw, CheckCircle, X } from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexIconButton,
  VortexErrorState, useVortexI18n,
} from '../components/vortex';
import {
  useCommercialCrmState,
  useCommercialCrmOperations,
  getAccountColumns,
  getQuotationColumns,
  getAgreementColumns,
  CommercialCrmSummaryCards,
  CommercialCrmAccountsTab,
  CommercialCrmQuotationsTab,
  CommercialCrmPricingSimTab,
  CommercialCrmAgreementsTab,
  CommercialCrmActivitiesTab,
  CommercialCrmBrowsersTab,
  AccountModal,
  ContactModal,
  ExecutiveModal,
  QuotationModal,
  AgreementModal,
  AuthorizeQuoteModal,
  AuthorizeAgreeModal,
  ActivityModal,
} from './commercialCrm';
import {
  CrmCompanyAccountDto,
  CommercialFreightQuotationDto,
  CommercialSalesAgreementDto,
} from '../types/modular-engine';

interface CommercialCrmViewProps {
  companyId?: number;
}

export const CommercialCrmView: React.FC<CommercialCrmViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const state = useCommercialCrmState(
    propCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );
  const ops = useCommercialCrmOperations(state);

  const {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    kpis,
    accounts,
    quotations,
    agreements,
    activities,
    executives,
    selectedAccountContacts,
    selectedAccountForContacts,
    isLoadingKpis,
    isLoadingData,
    isSubmitting,
    errorMessage,
    setErrorMessage,
    successMessage,
    setSuccessMessage,
    isAccountModalOpen,
    setIsAccountModalOpen,
    isContactModalOpen,
    setIsContactModalOpen,
    isQuotationModalOpen,
    setIsQuotationModalOpen,
    isAgreementModalOpen,
    setIsAgreementModalOpen,
    isActivityModalOpen,
    setIsActivityModalOpen,
    isExecutiveModalOpen,
    setIsExecutiveModalOpen,
    isAuthorizeQuoteModalOpen,
    setIsAuthorizeQuoteModalOpen,
    isAuthorizeAgreeModalOpen,
    setIsAuthorizeAgreeModalOpen,
    selectedQuotationToAuthorize,
    setSelectedQuotationToAuthorize,
    selectedAgreementToAuthorize,
    setSelectedAgreementToAuthorize,
    activeBrowserKey,
    setActiveBrowserKey,
    simDistanceKm,
    setSimDistanceKm,
    simVehicleConfig,
    setSimVehicleConfig,
    simIsHazMat,
    setSimIsHazMat,
    simIsRefrigerated,
    setSimIsRefrigerated,
    simRequiresCofepris,
    setSimRequiresCofepris,
    simTargetMargin,
    setSimTargetMargin,
    simResult,
    accountForm,
    setAccountForm,
    contactForm,
    setContactForm,
    executiveForm,
    setExecutiveForm,
    quotationForm,
    setQuotationForm,
    agreementForm,
    setAgreementForm,
    activityForm,
    setActivityForm,
    authComment,
    setAuthComment,
  } = state;

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId, selectedCompanyId, setSelectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  useEffect(() => {
    ops.loadKpis();
    ops.loadData();
  }, [ops.loadKpis, ops.loadData]);

  const accountColumns = useMemo(
    () =>
      getAccountColumns((acc: CrmCompanyAccountDto) => {
        ops.handleSelectAccountForContacts(acc);
      }),
    [ops]
  );

  const quotationColumns = useMemo(
    () =>
      getQuotationColumns((q: CommercialFreightQuotationDto) => {
        setSelectedQuotationToAuthorize(q);
        setIsAuthorizeQuoteModalOpen(true);
      }),
    [setSelectedQuotationToAuthorize, setIsAuthorizeQuoteModalOpen]
  );

  const agreementColumns = useMemo(
    () =>
      getAgreementColumns((a: CommercialSalesAgreementDto) => {
        setSelectedAgreementToAuthorize(a);
        setIsAuthorizeAgreeModalOpen(true);
      }),
    [setSelectedAgreementToAuthorize, setIsAuthorizeAgreeModalOpen]
  );

  return (
    <PermissionGuard screenKey="Commercial.CustomerBrowser">
      <VortexBlockShell
        blockId="blk-commercialcrm"
        code="COM-04"
        title={t('CRM Comercial, Pricing & Convenios de Venta')}
        subtitle={t('Gestión de pipeline, oportunidades, cotizador de fletes con diésel/casetas/margen y convenios comerciales.')}
        businessRulesKey="Commercial.Crm"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2.5">
            <VortexButton
              variant="secondary"
              size="sm"
              onClick={() => {
                ops.loadKpis();
                ops.loadData();
              }}
              loading={isLoadingData || isLoadingKpis}
            >
              <RefreshCw className="w-3.5 h-3.5 mr-1" />
              
              {t('Refrescar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {errorMessage && (
            <VortexErrorState
              title={t('Error en Módulo Comercial & CRM')}
              message={errorMessage}
              onRetry={() => {
                ops.loadKpis();
                ops.loadData();
              }}
            />
          )}

          {successMessage && (
            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg text-xs text-[var(--vtx-semanticOkText)] flex items-center justify-between">
              <div className="flex items-center gap-2">
                <CheckCircle className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
                <span>{successMessage}</span>
              </div>
              <VortexIconButton
                icon={X}
                ariaLabel="Cerrar éxito"
                size="xs"
                variant="ghost"
                onClick={() => setSuccessMessage(null)}
              />
            </div>
          )}

          <CommercialCrmSummaryCards kpis={kpis} isLoading={isLoadingKpis} />

          <VortexTabs
            tabs={[
              { id: 'accounts', label: 'Cuentas & Contactos' },
              { id: 'quotations', label: 'Cotizaciones (Pricing)' },
              { id: 'pricing-sim', label: 'Simulador Tarifario' },
              { id: 'agreements', label: 'Convenios COFEPRIS' },
              { id: 'activities', label: 'Agenda & Seguimiento' },
              { id: 'browsers', label: 'Consultas & Catálogos' },
            ]}
            activeTab={activeTab}
            onChange={(tabId) => {
              setActiveTab(tabId);
              setErrorMessage(null);
              setSuccessMessage(null);
            }}
          />

          {activeTab === 'accounts' && (
            <CommercialCrmAccountsTab
              accounts={accounts}
              executives={executives}
              accountColumns={accountColumns}
              isLoadingData={isLoadingData}
              selectedAccountForContacts={selectedAccountForContacts}
              selectedAccountContacts={selectedAccountContacts}
              onOpenNewAccountModal={() => setIsAccountModalOpen(true)}
              onOpenNewExecutiveModal={() => setIsExecutiveModalOpen(true)}
              onOpenNewContactModal={() => setIsContactModalOpen(true)}
            />
          )}

          {activeTab === 'quotations' && (
            <CommercialCrmQuotationsTab
              quotations={quotations}
              quotationColumns={quotationColumns}
              isLoadingData={isLoadingData}
              onOpenNewQuotationModal={() => setIsQuotationModalOpen(true)}
            />
          )}

          {activeTab === 'pricing-sim' && (
            <CommercialCrmPricingSimTab
              simDistanceKm={simDistanceKm}
              setSimDistanceKm={setSimDistanceKm}
              simVehicleConfig={simVehicleConfig}
              setSimVehicleConfig={setSimVehicleConfig}
              simTargetMargin={simTargetMargin}
              setSimTargetMargin={setSimTargetMargin}
              simIsHazMat={simIsHazMat}
              setSimIsHazMat={setSimIsHazMat}
              simIsRefrigerated={simIsRefrigerated}
              setSimIsRefrigerated={setSimIsRefrigerated}
              simRequiresCofepris={simRequiresCofepris}
              setSimRequiresCofepris={setSimRequiresCofepris}
              simResult={simResult}
              isSubmitting={isSubmitting}
              onSimulatePricing={ops.handleSimulatePricing}
            />
          )}

          {activeTab === 'agreements' && (
            <CommercialCrmAgreementsTab
              agreements={agreements}
              agreementColumns={agreementColumns}
              isLoadingData={isLoadingData}
              onOpenNewAgreementModal={() => setIsAgreementModalOpen(true)}
            />
          )}

          {activeTab === 'activities' && (
            <CommercialCrmActivitiesTab
              activities={activities}
              isLoadingData={isLoadingData}
              onOpenNewActivityModal={() => setIsActivityModalOpen(true)}
            />
          )}

          {activeTab === 'browsers' && (
            <CommercialCrmBrowsersTab
              activeBrowserKey={activeBrowserKey}
              setActiveBrowserKey={setActiveBrowserKey}
            />
          )}

          <AccountModal
            isOpen={isAccountModalOpen}
            onClose={() => setIsAccountModalOpen(false)}
            form={accountForm}
            setForm={setAccountForm}
            isSubmitting={isSubmitting}
            onSubmit={ops.handleCreateAccount}
          />

          <ContactModal
            isOpen={isContactModalOpen}
            onClose={() => setIsContactModalOpen(false)}
            form={contactForm}
            setForm={setContactForm}
            isSubmitting={isSubmitting}
            onSubmit={ops.handleCreateContact}
          />

          <ExecutiveModal
            isOpen={isExecutiveModalOpen}
            onClose={() => setIsExecutiveModalOpen(false)}
            form={executiveForm}
            setForm={setExecutiveForm}
            isSubmitting={isSubmitting}
            onSubmit={ops.handleRegisterExecutive}
          />

          <QuotationModal
            isOpen={isQuotationModalOpen}
            onClose={() => setIsQuotationModalOpen(false)}
            form={quotationForm}
            setForm={setQuotationForm}
            isSubmitting={isSubmitting}
            onSubmit={ops.handleCreateQuotation}
          />

          <AgreementModal
            isOpen={isAgreementModalOpen}
            onClose={() => setIsAgreementModalOpen(false)}
            form={agreementForm}
            setForm={setAgreementForm}
            isSubmitting={isSubmitting}
            onSubmit={ops.handleCreateAgreement}
          />

          <AuthorizeQuoteModal
            isOpen={isAuthorizeQuoteModalOpen}
            onClose={() => setIsAuthorizeQuoteModalOpen(false)}
            quotation={selectedQuotationToAuthorize}
            authComment={authComment}
            setAuthComment={setAuthComment}
            isSubmitting={isSubmitting}
            onSubmit={ops.handleAuthorizeQuotation}
          />

          <AuthorizeAgreeModal
            isOpen={isAuthorizeAgreeModalOpen}
            onClose={() => setIsAuthorizeAgreeModalOpen(false)}
            agreement={selectedAgreementToAuthorize}
            authComment={authComment}
            setAuthComment={setAuthComment}
            isSubmitting={isSubmitting}
            onSubmit={ops.handleAuthorizeAgreement}
          />

          <ActivityModal
            isOpen={isActivityModalOpen}
            onClose={() => setIsActivityModalOpen(false)}
            form={activityForm}
            setForm={setActivityForm}
            isSubmitting={isSubmitting}
            onSubmit={ops.handleScheduleActivity}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
