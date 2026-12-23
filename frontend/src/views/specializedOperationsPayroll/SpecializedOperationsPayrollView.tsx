import React, { useState, useEffect } from 'react';
import {
  GraduationCap,
  Anchor,
  Award,
  Gift,
  FileText,
  CheckCircle2,
  AlertTriangle,
  RefreshCw,
  X,
  Building,
} from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexTabs,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  SpecializedOperationsPayrollViewProps,
  SpecializedPayrollTabId,
} from './types';
import { SpecializedPayrollSummaryCards } from './SpecializedPayrollSummaryCards';
import { useSpecializedPayrollData } from './useSpecializedPayrollData';
import { useSpecializedPayrollOperations } from './useSpecializedPayrollOperations';
import {
  CadetPeriodModal,
  CadetCalcModal,
  LashingPeriodModal,
  LashingCalcModal,
} from './CadetAndLashingModals';
import {
  BonusModal,
  BenefitModal,
  DeductionModal,
} from './BonusBenefitDeductionModals';
import { ExtraordinaryReceiptModal } from './ExtraordinaryReceiptModal';
import { SpecializedPayrollTabsContent } from './SpecializedPayrollTabsContent';

export const SpecializedOperationsPayrollView: React.FC<SpecializedOperationsPayrollViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies, switchCompany } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(
    initialCompanyId || getActiveCompanyId()
  );
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
      user?.roles?.some(
        (r: string) =>
          r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN'
      )
  );

  const dynamicCompanyOptions =
    availableCompanies && availableCompanies.length > 0
      ? availableCompanies.map((c) => ({
          value: String(c.id),
          label: `${c.id} - ${c.name}`,
        }))
      : [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];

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
  }, [initialCompanyId, selectedCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<SpecializedPayrollTabId>('escuelita');

  const {
    loading,
    feedbackMessage,
    setFeedbackMessage,
    kpis,
    cadetPeriods,
    selectedCadetPeriodId,
    cadetTariffs,
    cadetReceipts,
    lashingPeriods,
    selectedLashingPeriodId,
    lashingTariffs,
    lashingReceipts,
    bonuses,
    benefitPackages,
    fleetDeductions,
    extraordinaryReceipts,
    loadAllData,
    handleCadetPeriodSelect,
    handleLashingPeriodSelect,
  } = useSpecializedPayrollData(selectedCompanyId);

  const {
    isCadetPeriodModalOpen,
    setIsCadetPeriodModalOpen,
    cadetPeriodForm,
    setCadetPeriodForm,
    isCadetCalcModalOpen,
    setIsCadetCalcModalOpen,
    cadetCalcForm,
    setCadetCalcForm,
    isLashingPeriodModalOpen,
    setIsLashingPeriodModalOpen,
    lashingPeriodForm,
    setLashingPeriodForm,
    isLashingCalcModalOpen,
    setIsLashingCalcModalOpen,
    lashingCalcForm,
    setLashingCalcForm,
    isBonusModalOpen,
    setIsBonusModalOpen,
    bonusForm,
    setBonusForm,
    isBenefitModalOpen,
    setIsBenefitModalOpen,
    benefitForm,
    setBenefitForm,
    isDeductionModalOpen,
    setIsDeductionModalOpen,
    deductionForm,
    setDeductionForm,
    isExtraordinaryModalOpen,
    setIsExtraordinaryModalOpen,
    extraordinaryForm,
    setExtraordinaryForm,
    handleCreateCadetPeriod,
    handleCalculateCadet,
    handleAuthorizeCadetPeriod,
    handleCreateLashingPeriod,
    handleCalculateLashing,
    handleAuthorizeLashingPeriod,
    handleSaveBonus,
    handleSaveBenefit,
    handleSaveDeduction,
    handleCreateExtraordinaryReceipt,
    handleAuthorizeExtraordinaryReceipt,
  } = useSpecializedPayrollOperations({
    selectedCompanyId,
    selectedCadetPeriodId,
    selectedLashingPeriodId,
    setFeedbackMessage,
    loadAllData,
    handleCadetPeriodSelect,
    handleLashingPeriodSelect,
  });

  const tabs = [
    { id: 'escuelita', label: 'Academia de Operadores', icon: GraduationCap },
    { id: 'amarradores', label: 'Cuadrillas de Trincado de Patio', icon: Anchor },
    { id: 'bonuses', label: 'Matriz de Bonos por Rendimiento', icon: Award },
    { id: 'benefits_deductions', label: 'Prestaciones y Descuentos', icon: Gift },
    { id: 'extraordinary', label: 'Recibos Extraordinarios', icon: FileText },
  ];

  return (
    <VortexBlockShell
      blockId="blk-specializedoperationspayroll"
      code="PAY-22"
      title="Nómina de Operaciones Especializadas"
      subtitle={t('Escuela de operadores, cuadrillas de trincado, matriz de bonos por rendimiento y recibos extraordinarios')}
      businessRulesKey="Payroll.SpecializedOperationsPayroll"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          {isPlatformOwner ? (
            <div className="w-80">
              <VortexSelect
                size="sm"
                value={String(selectedCompanyId)}
                options={dynamicCompanyOptions}
                onChange={(val) => handleCompanyChange(Number(val))}
              />
            </div>
          ) : (
            <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
              <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
              <span className="font-semibold text-[var(--vtx-textPrimary)]">
                {dynamicCompanyOptions.find(
                  (c) => c.value === String(selectedCompanyId)
                )?.label || `Empresa ${selectedCompanyId}`}
              </span>
            </div>
          )}

          <VortexButton
            variant="secondary"
            size="sm"
            icon={RefreshCw}
            onClick={loadAllData}
            loading={loading} disabled={loading}
          >
            {loading ? 'Cargando...' : 'Actualizar'}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {feedbackMessage && (
          <div
            className={`p-4 rounded-xl text-xs flex items-center justify-between border ${
              feedbackMessage.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            <div className="flex items-center gap-2">
              {feedbackMessage.type === 'success' ? (
                <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)] shrink-0" />
              ) : (
                <AlertTriangle className="w-4 h-4 text-[var(--vtx-semanticCritText)] shrink-0" />
              )}
              <span>{feedbackMessage.text}</span>
            </div>
            <VortexButton
              size="sm"
              variant="ghost"
              onClick={() => setFeedbackMessage(null)}
            >
              <X className="w-4 h-4" />
            </VortexButton>
          </div>
        )}

        <SpecializedPayrollSummaryCards kpis={kpis} />

        <VortexTabs
          activeTab={activeTab}
          onChange={(tabId) => setActiveTab(tabId as SpecializedPayrollTabId)}
          tabs={tabs}
        />

        <SpecializedPayrollTabsContent
          activeTab={activeTab}
          cadetPeriods={cadetPeriods}
          selectedCadetPeriodId={selectedCadetPeriodId}
          cadetTariffs={cadetTariffs}
          cadetReceipts={cadetReceipts}
          lashingPeriods={lashingPeriods}
          selectedLashingPeriodId={selectedLashingPeriodId}
          lashingTariffs={lashingTariffs}
          lashingReceipts={lashingReceipts}
          bonuses={bonuses}
          benefitPackages={benefitPackages}
          fleetDeductions={fleetDeductions}
          extraordinaryReceipts={extraordinaryReceipts}
          onCadetPeriodSelect={handleCadetPeriodSelect}
          onOpenCadetPeriodModal={() => setIsCadetPeriodModalOpen(true)}
          onOpenCadetCalcModal={() => {
            if (selectedCadetPeriodId) {
              setCadetCalcForm({ ...cadetCalcForm, periodId: selectedCadetPeriodId });
              setIsCadetCalcModalOpen(true);
            }
          }}
          onAuthorizeCadetPeriod={handleAuthorizeCadetPeriod}
          onLashingPeriodSelect={handleLashingPeriodSelect}
          onOpenLashingPeriodModal={() => setIsLashingPeriodModalOpen(true)}
          onOpenLashingCalcModal={() => {
            if (selectedLashingPeriodId) {
              setLashingCalcForm({ ...lashingCalcForm, periodId: selectedLashingPeriodId });
              setIsLashingCalcModalOpen(true);
            }
          }}
          onAuthorizeLashingPeriod={handleAuthorizeLashingPeriod}
          onOpenBonusModal={() => setIsBonusModalOpen(true)}
          onOpenBenefitModal={() => setIsBenefitModalOpen(true)}
          onOpenDeductionModal={() => setIsDeductionModalOpen(true)}
          onOpenExtraordinaryModal={() => setIsExtraordinaryModalOpen(true)}
          onAuthorizeExtraordinaryReceipt={handleAuthorizeExtraordinaryReceipt}
        />

        <CadetPeriodModal
          isOpen={isCadetPeriodModalOpen}
          onClose={() => setIsCadetPeriodModalOpen(false)}
          form={cadetPeriodForm}
          setForm={setCadetPeriodForm}
          onSubmit={handleCreateCadetPeriod}
        />

        <CadetCalcModal
          isOpen={isCadetCalcModalOpen}
          onClose={() => setIsCadetCalcModalOpen(false)}
          form={cadetCalcForm}
          setForm={setCadetCalcForm}
          onSubmit={handleCalculateCadet}
        />

        <LashingPeriodModal
          isOpen={isLashingPeriodModalOpen}
          onClose={() => setIsLashingPeriodModalOpen(false)}
          form={lashingPeriodForm}
          setForm={setLashingPeriodForm}
          onSubmit={handleCreateLashingPeriod}
        />

        <LashingCalcModal
          isOpen={isLashingCalcModalOpen}
          onClose={() => setIsLashingCalcModalOpen(false)}
          form={lashingCalcForm}
          setForm={setLashingCalcForm}
          onSubmit={handleCalculateLashing}
        />

        <BonusModal
          isOpen={isBonusModalOpen}
          onClose={() => setIsBonusModalOpen(false)}
          form={bonusForm}
          setForm={setBonusForm}
          onSubmit={handleSaveBonus}
        />

        <BenefitModal
          isOpen={isBenefitModalOpen}
          onClose={() => setIsBenefitModalOpen(false)}
          form={benefitForm}
          setForm={setBenefitForm}
          onSubmit={handleSaveBenefit}
        />

        <DeductionModal
          isOpen={isDeductionModalOpen}
          onClose={() => setIsDeductionModalOpen(false)}
          form={deductionForm}
          setForm={setDeductionForm}
          onSubmit={handleSaveDeduction}
        />

        <ExtraordinaryReceiptModal
          isOpen={isExtraordinaryModalOpen}
          onClose={() => setIsExtraordinaryModalOpen(false)}
          form={extraordinaryForm}
          setForm={setExtraordinaryForm}
          onSubmit={handleCreateExtraordinaryReceipt}
        />
      </div>
    </VortexBlockShell>
  );
};
