import React, { useState } from 'react';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { LegalDebtCollectionTabId, LegalDebtCollectionViewProps } from './types';
import { useLegalDebtCollectionData } from './useLegalDebtCollectionData';
import { useLegalDebtCollectionOperations } from './useLegalDebtCollectionOperations';
import { useLegalDebtCollectionColumns } from './LegalDebtCollectionColumns';
import { LegalDebtCollectionSummaryCards } from './LegalDebtCollectionSummaryCards';
import { LegalDebtCollectionTabs } from './LegalDebtCollectionTabs';
import { LegalDebtCollectionModals } from './LegalDebtCollectionModals';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect,
 useVortexI18n, } from '../../components/vortex';
import { Building, RefreshCw, Plus } from 'lucide-react';

export const LegalDebtCollectionView: React.FC<LegalDebtCollectionViewProps> = ({ companyId: initialCompanyId }) => {
  const { t } = useVortexI18n();
  const [activeTab, setActiveTab] = useState<LegalDebtCollectionTabId>('litigations');

  const {
    companyId,
    isPlatformOwner,
    companyOptions,
    activeCompanyName,
    handleCompanyChange,
    kpis,
    litigationCases,
    embargoes,
    agreements,
    selectedAgreement,
    installments,
    writeOffs,
    feedbackMsg,
    setFeedbackMsg,
    loading,
    loadData,
    selectAgreement,
  } = useLegalDebtCollectionData(initialCompanyId);

  const operations = useLegalDebtCollectionOperations({
    companyId,
    litigationCases,
    selectedAgreement,
    loadData,
    selectAgreement,
    setFeedbackMsg,
  });

  const columns = useLegalDebtCollectionColumns({
    setSelectedCaseForAction: operations.setSelectedCaseForAction,
    setShowEmbargoModal: operations.setShowEmbargoModal,
    setSelectedEmbargoForAction: operations.setSelectedEmbargoForAction,
    setShowReleaseEmbargoModal: operations.setShowReleaseEmbargoModal,
    setSelectedAgreementForAction: operations.setSelectedAgreementForAction,
    setShowSuspendModal: operations.setShowSuspendModal,
    setSelectedInstallmentForAction: operations.setSelectedInstallmentForAction,
    setPaymentForm: operations.setPaymentForm,
    setShowPaymentModal: operations.setShowPaymentModal,
  });

  return (
    <PermissionGuard screenKey="Treasury.LegalDebtCollectionManagement">
      <VortexBlockShell
        blockId="blk-legaldebtcollection"
        code="BIL-07"
        title={t('Cobranza Judicial, Demandas Mercantiles y Embargos')}
        subtitle="Tesorería y Crédito · Juicios Ejecutivos Mercantiles, Medidas Cautelares, Convenios y Quebrantos Fiscales LISR"
        businessRulesKey="Treasury.LegalDebtCollection"
        showBusinessRules={true}
        headerExtra={
          <div className="flex flex-wrap items-center gap-2">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(companyId)}
                  onChange={(val) => handleCompanyChange(Number(val))}
                  options={companyOptions}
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
              loading={loading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>

            {activeTab === 'litigations' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => operations.setShowCaseModal(true)}
              >
                Nueva Demanda
              </VortexButton>
            )}
            {activeTab === 'embargoes' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => operations.setShowEmbargoModal(true)}
              >
                Registrar Embargo
              </VortexButton>
            )}
            {activeTab === 'agreements' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => operations.setShowAgreementModal(true)}
              >
                
                {t('Nuevo Convenio')}
              </VortexButton>
            )}
            {activeTab === 'writeoffs' && (
              <VortexButton
                variant="primary"
                size="sm"
                icon={Plus}
                onClick={() => operations.setShowWriteOffModal(true)}
              >
                Registrar Quebranto
              </VortexButton>
            )}
          </div>
        }
      >
        <div className="space-y-6">
          {feedbackMsg && (
            <div
              className={`p-4 rounded-lg flex items-center justify-between border ${
                feedbackMsg.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                  : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
              }`}
            >
              <div className="flex items-center gap-2 text-sm font-medium">
                <span>{feedbackMsg.type === 'success' ? '✅' : '⚠️'}</span>
                <span>{feedbackMsg.text}</span>
              </div>
              <VortexButton variant="ghost" size="xs" onClick={() => setFeedbackMsg(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <LegalDebtCollectionSummaryCards kpis={kpis} />

          <VortexTabs
            tabs={[
              { id: 'litigations', label: 'Demandas Mercantiles', badge: litigationCases.length },
              { id: 'embargoes', label: 'Embargos Precautorios', badge: embargoes.length },
              { id: 'agreements', label: 'Convenios de Reestructuración', badge: agreements.length },
              { id: 'installments', label: 'Pagarés y Calendario', badge: installments.length },
              { id: 'writeoffs', label: 'Quebrantos Fiscales LISR', badge: writeOffs.length },
              { id: 'browsers', label: 'Reportes y Consultas de Cobranza' },
            ]}
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as LegalDebtCollectionTabId)}
          />

          <LegalDebtCollectionTabs
            activeTab={activeTab}
            companyId={companyId}
            filteredCases={operations.filteredCases}
            litigationColumns={columns.litigationColumns}
            embargoes={embargoes}
            embargoColumns={columns.embargoColumns}
            agreements={agreements}
            agreementColumns={columns.agreementColumns}
            selectedAgreement={selectedAgreement}
            installments={installments}
            installmentColumns={columns.installmentColumns}
            writeOffs={writeOffs}
            writeOffColumns={columns.writeOffColumns}
            searchTerm={operations.searchTerm}
            setSearchTerm={operations.setSearchTerm}
            stageFilter={operations.stageFilter}
            setStageFilter={operations.setStageFilter}
            activeBrowserKey={operations.activeBrowserKey}
            setActiveBrowserKey={operations.setActiveBrowserKey}
            setShowCaseModal={operations.setShowCaseModal}
            setShowAgreementModal={operations.setShowAgreementModal}
            setShowWriteOffModal={operations.setShowWriteOffModal}
            selectAgreement={selectAgreement}
          />

          <LegalDebtCollectionModals
            showCaseModal={operations.showCaseModal}
            setShowCaseModal={operations.setShowCaseModal}
            newCaseForm={operations.newCaseForm}
            setNewCaseForm={operations.setNewCaseForm}
            handleCreateCase={operations.handleCreateCase}
            showEmbargoModal={operations.showEmbargoModal}
            setShowEmbargoModal={operations.setShowEmbargoModal}
            selectedCaseForAction={operations.selectedCaseForAction}
            newEmbargoForm={operations.newEmbargoForm}
            setNewEmbargoForm={operations.setNewEmbargoForm}
            handleRegisterEmbargo={operations.handleRegisterEmbargo}
            showReleaseEmbargoModal={operations.showReleaseEmbargoModal}
            setShowReleaseEmbargoModal={operations.setShowReleaseEmbargoModal}
            selectedEmbargoForAction={operations.selectedEmbargoForAction}
            releaseEmbargoForm={operations.releaseEmbargoForm}
            setReleaseEmbargoForm={operations.setReleaseEmbargoForm}
            handleReleaseEmbargo={operations.handleReleaseEmbargo}
            showAgreementModal={operations.showAgreementModal}
            setShowAgreementModal={operations.setShowAgreementModal}
            newAgreementForm={operations.newAgreementForm}
            setNewAgreementForm={operations.setNewAgreementForm}
            handleCreateAgreement={operations.handleCreateAgreement}
            showSuspendModal={operations.showSuspendModal}
            setShowSuspendModal={operations.setShowSuspendModal}
            selectedAgreementForAction={operations.selectedAgreementForAction}
            suspendForm={operations.suspendForm}
            setSuspendForm={operations.setSuspendForm}
            handleSuspendAgreement={operations.handleSuspendAgreement}
            showPaymentModal={operations.showPaymentModal}
            setShowPaymentModal={operations.setShowPaymentModal}
            selectedInstallmentForAction={operations.selectedInstallmentForAction}
            paymentForm={operations.paymentForm}
            setPaymentForm={operations.setPaymentForm}
            handleRecordPayment={operations.handleRecordPayment}
            showWriteOffModal={operations.showWriteOffModal}
            setShowWriteOffModal={operations.setShowWriteOffModal}
            writeOffForm={operations.writeOffForm}
            setWriteOffForm={operations.setWriteOffForm}
            handleAuthorizeWriteOff={operations.handleAuthorizeWriteOff}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default LegalDebtCollectionView;
