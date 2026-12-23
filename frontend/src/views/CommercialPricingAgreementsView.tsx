import React, { useEffect, useMemo } from 'react';
import {
  DollarSign,
  Layers,
  ShieldCheck,
  AlertTriangle,
  Calculator,
  Sliders,
  RefreshCw,
  FileText,
  CheckCircle2,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import { PermissionGuard } from '../components/auth/PermissionGuard';
import {
  VortexButton,
  VortexSpinner,
  VortexBlockShell,
  VortexTabs,
  VortexErrorState,
  useVortexTheme, useVortexI18n,
} from '../components/vortex';
import {
  useCommercialPricingAgreementsState,
  useCommercialPricingAgreementsOperations,
  getAgreementsColumns,
  getParametersColumns,
  getRateMatricesColumns,
  getIncidentsColumns,
  getAuthorizationsColumns,
  CommercialPricingAgreementsSummaryCards,
  CommercialPricingAgreementsListTab,
  CommercialPricingAgreementsParametersTab,
  CommercialPricingAgreementsMatricesTab,
  CommercialPricingAgreementsIncidentsTab,
  CommercialPricingAgreementsAuthorizationsTab,
  CommercialPricingAgreementsCalculatorTab,
  CommercialPricingAgreementsBrowsersTab,
  CommercialAgreementModal,
  CommercialVehicleRateModal,
  CommercialParameterModal,
  CommercialRateMatrixModal,
  CommercialIncidentModal,
  CommercialResolveIncidentModal,
  CommercialAuthorizationModal,
} from './commercialPricingAgreements';
import {
  CommercialCustomerAgreementDto,
  CommercialCustomerIncidentDto,
} from '../types/modular-engine';

interface CommercialPricingAgreementsViewProps {
  companyId?: number;
}

export const CommercialPricingAgreementsView: React.FC<CommercialPricingAgreementsViewProps> = ({
  companyId: propCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();
  const { user } = useAuth();
  const state = useCommercialPricingAgreementsState(
    propCompanyId || user?.activeCompanyId || getActiveCompanyId() || 1
  );
  const ops = useCommercialPricingAgreementsOperations(state);

  const {
    selectedCompanyId,
    setSelectedCompanyId,
    activeTab,
    setActiveTab,
    loading,
    error,
    summary,
    filteredAgreements,
    filteredParameters,
    filteredRateMatrices,
    filteredIncidents,
    authorizations,
    agreementSearch,
    setAgreementSearch,
    agreementStatusFilter,
    setAgreementStatusFilter,
    paramSearch,
    setParamSearch,
    rateTravelFilter,
    setRateTravelFilter,
    rateCargoFilter,
    setRateCargoFilter,
    incidentStatusFilter,
    setIncidentStatusFilter,
    browserSelection,
    setBrowserSelection,
    showAgreementModal,
    setShowAgreementModal,
    showParamModal,
    setShowParamModal,
    showRateMatrixModal,
    setShowRateMatrixModal,
    showVehicleRateModal,
    setShowVehicleRateModal,
    showIncidentModal,
    setShowIncidentModal,
    showResolveIncidentModal,
    setShowResolveIncidentModal,
    showAuthModal,
    setShowAuthModal,
    selectedAgreement,
    setSelectedAgreement,
    selectedIncident,
    setSelectedIncident,
    agreementForm,
    setAgreementForm,
    paramForm,
    setParamForm,
    rateMatrixForm,
    setRateMatrixForm,
    vehicleRateForm,
    setVehicleRateForm,
    incidentForm,
    setIncidentForm,
    resolveForm,
    setResolveForm,
    authForm,
    setAuthForm,
    quotePayload,
    setQuotePayload,
    quoteResult,
    calculatingQuote,
  } = state;

  useEffect(() => {
    if (propCompanyId && propCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(propCompanyId);
    }
  }, [propCompanyId, selectedCompanyId, setSelectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
    ops.loadData();
  }, [selectedCompanyId]);

  const agreementsColumns = useMemo(
    () =>
      getAgreementsColumns(tokens, (agr: CommercialCustomerAgreementDto) => {
        setSelectedAgreement(agr);
        setVehicleRateForm({
          customerAgreementId: agr.id,
          vehicleCategory: 'TRACTOCAMION_SENCILLO',
          modelYearMin: 2018,
          modelYearMax: 2026,
          surchargePerKm: 0,
          guaranteedPerformanceKmL: 2.45,
          emptyReturnDiscountPercentage: 15.0,
          requiresGpsTracking: true,
        });
        setShowVehicleRateModal(true);
      }),
    [tokens, setSelectedAgreement, setVehicleRateForm, setShowVehicleRateModal]
  );

  const parametersColumns = useMemo(() => getParametersColumns(tokens), [tokens]);
  const rateMatricesColumns = useMemo(() => getRateMatricesColumns(tokens), [tokens]);

  const incidentsColumns = useMemo(
    () =>
      getIncidentsColumns(tokens, (inc: CommercialCustomerIncidentDto) => {
        setSelectedIncident(inc);
        setResolveForm({
          incidentId: inc.id,
          indemnificationAgreedAmount: inc.claimAmount,
          resolutionNotes: '',
          status: 'CONCILIADO',
        });
        setShowResolveIncidentModal(true);
      }),
    [tokens, setSelectedIncident, setResolveForm, setShowResolveIncidentModal]
  );

  const authorizationsColumns = useMemo(() => getAuthorizationsColumns(tokens), [tokens]);

  const mainTabs = [
    { id: 'agreements', label: 'Convenios de Venta por Categoría', icon: FileText },
    { id: 'parameters', label: 'Parámetros de Costeo Operativo', icon: Sliders },
    { id: 'rate-matrices', label: 'Matriz Tarifaria y Salarios', icon: DollarSign },
    { id: 'incidents', label: 'Incidencias y Reclamaciones', icon: AlertTriangle },
    { id: 'authorizations', label: 'Gobernanza y Permisos', icon: ShieldCheck },
    { id: 'quote-calculator', label: 'Simulador de Cotizaciones', icon: Calculator },
    { id: 'browsers', label: 'Consultas y Reportes', icon: Layers },
  ];

  if (loading && !summary) {
    return (
      <div className="flex items-center justify-center p-12">
        <VortexSpinner size="lg" label="Cargando matriz de cotizaciones y convenios comerciales..." />
      </div>
    );
  }

  return (
    <PermissionGuard screenKey="Commercial.CommercialpricingratematrixManagement">
      <VortexBlockShell
        blockId="blk-commercialpricingagreements"
        code="COM-06"
        title={t('Matriz Tarifaria, Convenios Comerciales y Cotizaciones')}
        subtitle={t('Facturación y Comercial · Matrices de Costeo Operativo, Convenios de Venta por Categoría, Gobernanza de Márgenes y Cotizaciones')}
        businessRulesKey="Billing.CommercialPricingAgreements"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2.5">
            <VortexButton variant="secondary" size="sm" onClick={ops.loadData}>
              <RefreshCw className="w-4 h-4 mr-1.5" />  {t('Sincronizar')}
            </VortexButton>
            <VortexButton
              variant="primary"
              size="sm"
              onClick={() => setActiveTab('quote-calculator')}
            >
              <Calculator className="w-4 h-4 mr-1.5" /> Simulador de Cotizaciones
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {(error || state.actionError) && (
            <VortexErrorState
              title={t('Error en Matriz Tarifaria y Convenios')}
              message={error || state.actionError || ''}
              onRetry={error ? ops.loadData : undefined}
            />
          )}
          {state.actionSuccess && (
            <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg flex items-center justify-between text-[var(--vtx-semanticOkText)] text-sm">
              <div className="flex items-center gap-2">
                <CheckCircle2 className="w-4 h-4 shrink-0" />
                <span>{state.actionSuccess}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                onClick={() => state.setActionSuccess(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <CommercialPricingAgreementsSummaryCards summary={summary} />

          <div className="border-b" style={{ borderColor: tokens.borderDefault }}>
            <VortexTabs tabs={mainTabs} activeTab={activeTab} onChangeTab={setActiveTab} />
          </div>

          {activeTab === 'agreements' && (
            <CommercialPricingAgreementsListTab
              agreements={filteredAgreements}
              columns={agreementsColumns}
              agreementSearch={agreementSearch}
              setAgreementSearch={setAgreementSearch}
              agreementStatusFilter={agreementStatusFilter}
              setAgreementStatusFilter={setAgreementStatusFilter}
              setAgreementForm={setAgreementForm}
              setShowAgreementModal={setShowAgreementModal}
              userFullName={user?.fullName || user?.username}
            />
          )}

          {activeTab === 'parameters' && (
            <CommercialPricingAgreementsParametersTab
              parameters={filteredParameters}
              columns={parametersColumns}
              paramSearch={paramSearch}
              setParamSearch={setParamSearch}
              setParamForm={setParamForm}
              setShowParamModal={setShowParamModal}
            />
          )}

          {activeTab === 'rate-matrices' && (
            <CommercialPricingAgreementsMatricesTab
              rateMatrices={filteredRateMatrices}
              columns={rateMatricesColumns}
              rateTravelFilter={rateTravelFilter}
              setRateTravelFilter={setRateTravelFilter}
              rateCargoFilter={rateCargoFilter}
              setRateCargoFilter={setRateCargoFilter}
              setRateMatrixForm={setRateMatrixForm}
              setShowRateMatrixModal={setShowRateMatrixModal}
            />
          )}

          {activeTab === 'incidents' && (
            <CommercialPricingAgreementsIncidentsTab
              incidents={filteredIncidents}
              columns={incidentsColumns}
              incidentStatusFilter={incidentStatusFilter}
              setIncidentStatusFilter={setIncidentStatusFilter}
              setIncidentForm={setIncidentForm}
              setShowIncidentModal={setShowIncidentModal}
            />
          )}

          {activeTab === 'authorizations' && (
            <CommercialPricingAgreementsAuthorizationsTab
              authorizations={authorizations}
              columns={authorizationsColumns}
              setAuthForm={setAuthForm}
              setShowAuthModal={setShowAuthModal}
              userId={user?.id}
              userFullName={user?.fullName}
              username={user?.username}
            />
          )}

          {activeTab === 'quote-calculator' && (
            <CommercialPricingAgreementsCalculatorTab
              quotePayload={quotePayload}
              setQuotePayload={setQuotePayload}
              quoteResult={quoteResult}
              calculatingQuote={calculatingQuote}
              onCalculateQuote={ops.handleCalculateQuote}
            />
          )}

          {activeTab === 'browsers' && (
            <CommercialPricingAgreementsBrowsersTab
              browserSelection={browserSelection}
              setBrowserSelection={setBrowserSelection}
            />
          )}

          <CommercialAgreementModal
            isOpen={showAgreementModal}
            onClose={() => setShowAgreementModal(false)}
            form={agreementForm}
            setForm={setAgreementForm}
            onSubmit={ops.handleSaveAgreement}
          />

          <CommercialVehicleRateModal
            isOpen={showVehicleRateModal}
            onClose={() => setShowVehicleRateModal(false)}
            selectedAgreement={selectedAgreement}
            form={vehicleRateForm}
            setForm={setVehicleRateForm}
            onSubmit={ops.handleAddVehicleRate}
          />

          <CommercialParameterModal
            isOpen={showParamModal}
            onClose={() => setShowParamModal(false)}
            form={paramForm}
            setForm={setParamForm}
            onSubmit={ops.handleSaveParameter}
          />

          <CommercialRateMatrixModal
            isOpen={showRateMatrixModal}
            onClose={() => setShowRateMatrixModal(false)}
            form={rateMatrixForm}
            setForm={setRateMatrixForm}
            onSubmit={ops.handleSaveRateMatrix}
          />

          <CommercialIncidentModal
            isOpen={showIncidentModal}
            onClose={() => setShowIncidentModal(false)}
            form={incidentForm}
            setForm={setIncidentForm}
            onSubmit={ops.handleRegisterIncident}
          />

          <CommercialResolveIncidentModal
            isOpen={showResolveIncidentModal}
            onClose={() => setShowResolveIncidentModal(false)}
            selectedIncident={selectedIncident}
            form={resolveForm}
            setForm={setResolveForm}
            onSubmit={ops.handleResolveIncident}
          />

          <CommercialAuthorizationModal
            isOpen={showAuthModal}
            onClose={() => setShowAuthModal(false)}
            form={authForm}
            setForm={setAuthForm}
            onSubmit={ops.handleSaveAuth}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
