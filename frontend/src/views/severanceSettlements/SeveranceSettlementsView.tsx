import React, { useState, useEffect } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth, formatSessionAuthorizer } from '../../contexts/AuthContext';
import {
  useVortexTheme,
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import { SeveranceSettlementsViewProps } from './types';
import { SeveranceSettlementsSummaryCards } from './SeveranceSettlementsSummaryCards';
import { useSeveranceSettlementsData } from './useSeveranceSettlementsData';
import { useSeveranceSettlementsOperations } from './useSeveranceSettlementsOperations';
import { SeveranceSettlementsTabsContent } from './SeveranceSettlementsTabsContent';
import { CalculateSettlementModal } from './SeveranceSettlementsCalcModal';
import {
  CreateTerminationRequestModal,
  CreateTerminationCauseModal,
} from './SeveranceSettlementsFormModals';
import {
  AuthorizeSettlementModal,
  TreasuryDisbursementModal,
  SettlementDetailModal,
} from './SeveranceSettlementsActionModals';
import {
  Award,
  Users,
  DollarSign,
  FileText,
  CheckCircle,
  AlertTriangle,
  RefreshCw,
  Building,
  Briefcase,
} from 'lucide-react';

export const SeveranceSettlementsView: React.FC<SeveranceSettlementsViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t: vt } = useVortexI18n();
  const { user, availableCompanies, switchCompany, activeCompanyId } = useAuth();
  const { tokens } = useVortexTheme();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || activeCompanyId || getActiveCompanyId()
  );

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companySelectOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const activeCompanyName =
    availableCompanies?.find((c) => c.id === selectedCompanyId)?.name || 'Vortex Transportes';

  const handleCompanyChange = async (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
    if (switchCompany) {
      await switchCompany(newCompanyId);
    }
  };

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<'settlements' | 'requests' | 'causes' | 'treasury' | 'reports'>('settlements');

  const {
    loading,
    feedback,
    setFeedback,
    kpis,
    settlements,
    requests,
    causes,
    disbursements,
    deptSummaries,
    payrollList,
    filterSearch,
    setFilterSearch,
    filterStatus,
    setFilterStatus,
    filteredSettlements,
    loadData,
  } = useSeveranceSettlementsData(selectedCompanyId);

  const {
    showCalcModal,
    setShowCalcModal,
    showRequestModal,
    setShowRequestModal,
    showCauseModal,
    setShowCauseModal,
    showDisburseModal,
    setShowDisburseModal,
    showAuthModal,
    setShowAuthModal,
    showDetailModal,
    setShowDetailModal,
    selectedSettlement,
    obligations,
    calcForm,
    setCalcForm,
    requestForm,
    setRequestForm,
    causeForm,
    setCauseForm,
    authForm,
    setAuthForm,
    disburseForm,
    setDisburseForm,
    handleAuthorizeRequest,
    handleCalculateSettlement,
    handleCreateRequest,
    handleCreateCause,
    openAuthModal,
    handleAuthorizeSettlement,
    openDisburseModal,
    handleExecuteDisbursement,
    handleStampCfdi,
    handleViewDetail,
  } = useSeveranceSettlementsOperations({
    selectedCompanyId,
    userName: formatSessionAuthorizer(user),
    setFeedback,
    loadData,
  });

  const tabsConfig = [
    { id: 'settlements', label: `Finiquitos y Liquidaciones (${settlements.length})`, icon: Award },
    { id: 'requests', label: `Solicitudes de Baja (${requests.length})`, icon: Users },
    { id: 'causes', label: `Causas de Baja LFT (${causes.length})`, icon: Briefcase },
    { id: 'treasury', label: `Tesorería & Dispersión (${disbursements.length})`, icon: DollarSign },
    { id: 'reports', label: 'Lista de Raya & Obligaciones', icon: FileText },
  ];

  return (
    <VortexBlockShell
      blockId="blk-severancesettlements"
      code="PAY-21"
      title={vt('Finiquitos, Liquidaciones y Separaciones Laborales LFT')}
      subtitle={vt('Cálculo de finiquitos ordinarios e indemnizaciones Art. 48/50 LFT, causas de baja, dispersión y timbrado CFDI')}
      businessRulesKey="Payroll.SeveranceSettlements"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          {isPlatformOwner && companySelectOptions.length > 0 ? (
            <div className="w-80">
              <VortexSelect
                size="sm"
                value={String(selectedCompanyId)}
                options={companySelectOptions}
                onChange={(val) => handleCompanyChange(Number(val))}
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
          <VortexButton
            variant="secondary"
            size="sm"
            onClick={loadData}
            disabled={loading}
            className="flex items-center gap-1.5"
          >
            <RefreshCw className={`w-3.5 h-3.5 ${loading ? 'animate-spin' : ''}`} />
            
            {vt('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-6">
        {feedback && (
          <div
            className="p-3.5 rounded-[6px] border flex items-center justify-between text-xs"
            style={{
              backgroundColor: feedback.type === 'error' ? tokens.semanticCritBg : tokens.semanticOkBg,
              borderColor: feedback.type === 'error' ? tokens.semanticCritBorder : tokens.semanticOkBorder,
              color: feedback.type === 'error' ? tokens.semanticCritText : tokens.semanticOkText,
            }}
          >
            <div className="flex items-center gap-2">
              {feedback.type === 'error' ? <AlertTriangle className="w-4 h-4 shrink-0" /> : <CheckCircle className="w-4 h-4 shrink-0" />}
              <span className="font-semibold">{feedback.message}</span>
            </div>
            <VortexButton variant="ghost" size="xs" onClick={() => setFeedback(null)}>
              
              {vt('Cerrar')}
            </VortexButton>
          </div>
        )}

        <SeveranceSettlementsSummaryCards kpis={kpis} />

        <VortexTabs
          tabs={tabsConfig}
          activeTab={activeTab}
          onChangeTab={(t) => setActiveTab(t as any)}
        />

        <SeveranceSettlementsTabsContent
          activeTab={activeTab}
          tokens={tokens}
          filterSearch={filterSearch}
          setFilterSearch={setFilterSearch}
          filterStatus={filterStatus}
          setFilterStatus={setFilterStatus}
          filteredSettlements={filteredSettlements}
          requests={requests}
          causes={causes}
          disbursements={disbursements}
          deptSummaries={deptSummaries}
          payrollList={payrollList}
          onOpenCalcModal={() => setShowCalcModal(true)}
          onOpenRequestModal={() => setShowRequestModal(true)}
          onOpenCauseModal={() => setShowCauseModal(true)}
          onViewDetail={handleViewDetail}
          onOpenAuthModal={openAuthModal}
          onOpenDisburseModal={openDisburseModal}
          onStampCfdi={handleStampCfdi}
          onAuthorizeRequest={handleAuthorizeRequest}
        />

        <CalculateSettlementModal
          isOpen={showCalcModal}
          onClose={() => setShowCalcModal(false)}
          calcForm={calcForm}
          setCalcForm={setCalcForm}
          causes={causes}
          onSubmit={handleCalculateSettlement}
          tokens={tokens}
        />

        <CreateTerminationRequestModal
          isOpen={showRequestModal}
          onClose={() => setShowRequestModal(false)}
          requestForm={requestForm}
          setRequestForm={setRequestForm}
          causes={causes}
          onSubmit={handleCreateRequest}
          tokens={tokens}
        />

        <CreateTerminationCauseModal
          isOpen={showCauseModal}
          onClose={() => setShowCauseModal(false)}
          causeForm={causeForm}
          setCauseForm={setCauseForm}
          onSubmit={handleCreateCause}
          tokens={tokens}
        />

        <AuthorizeSettlementModal
          isOpen={showAuthModal}
          onClose={() => setShowAuthModal(false)}
          selectedSettlement={selectedSettlement}
          authForm={authForm}
          setAuthForm={setAuthForm}
          onSubmit={handleAuthorizeSettlement}
          tokens={tokens}
        />

        <TreasuryDisbursementModal
          isOpen={showDisburseModal}
          onClose={() => setShowDisburseModal(false)}
          selectedSettlement={selectedSettlement}
          disburseForm={disburseForm}
          setDisburseForm={setDisburseForm}
          onSubmit={handleExecuteDisbursement}
          tokens={tokens}
        />

        <SettlementDetailModal
          isOpen={showDetailModal}
          onClose={() => setShowDetailModal(false)}
          selectedSettlement={selectedSettlement}
          obligations={obligations}
          tokens={tokens}
        />
      </div>
    </VortexBlockShell>
  );
};

export default SeveranceSettlementsView;
