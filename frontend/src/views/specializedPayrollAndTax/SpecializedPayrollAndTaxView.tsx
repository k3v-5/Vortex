import React, { useMemo } from 'react';
import {
  Building,
  RefreshCw,
  X,
  CheckCircle2,
  AlertTriangle
} from 'lucide-react';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexInput,
  VortexSelect,
  VortexTabs, useVortexI18n } from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { SpecializedPayrollProps } from './specializedPayrollTypes';
import { useSpecializedPayrollData } from './useSpecializedPayrollData';
import { useSpecializedPayrollForms } from './useSpecializedPayrollForms';
import { useSpecializedPayrollOperations } from './useSpecializedPayrollOperations';
import { SpecializedPayrollSummaryCards } from './SpecializedPayrollSummaryCards';
import { SpecializedPayrollTabs } from './SpecializedPayrollTabs';
import { SpecializedPayrollBonusModals } from './SpecializedPayrollBonusModals';
import { SpecializedPayrollPtuModals } from './SpecializedPayrollPtuModals';
import { SpecializedPayrollAlimonyAndFonacotModals } from './SpecializedPayrollAlimonyAndFonacotModals';
import { SpecializedPayrollProvisionsAndTaxModals } from './SpecializedPayrollProvisionsAndTaxModals';

export const SpecializedPayrollAndTaxView: React.FC<SpecializedPayrollProps> = ({
  companyId: initialCompanyId
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const actorName = user?.fullName || user?.username || '';
  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    return (availableCompanies || []).map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name || `Empresa ${c.id}`}`
    }));
  }, [availableCompanies]);

  const data = useSpecializedPayrollData(initialCompanyId);
  const forms = useSpecializedPayrollForms();
  const ops = useSpecializedPayrollOperations({
    selectedCompanyId: data.selectedCompanyId,
    fiscalYearFilter: data.fiscalYearFilter,
    actorName,
    bonusRecords: data.bonusRecords,
    ptuRecords: data.ptuRecords,
    forms,
    loadData: data.loadData,
    setFeedbackMessage: data.setFeedbackMessage
  });

  const filteredBonusRecords = useMemo(() => {
    return data.bonusRecords.filter((b) =>
      b.employeeFullName.toLowerCase().includes(data.searchTerm.toLowerCase()) ||
      b.employeeNumber.toLowerCase().includes(data.searchTerm.toLowerCase()) ||
      b.department.toLowerCase().includes(data.searchTerm.toLowerCase())
    );
  }, [data.bonusRecords, data.searchTerm]);

  const filteredPtuRecords = useMemo(() => {
    return data.ptuRecords.filter((p) =>
      p.employeeFullName.toLowerCase().includes(data.searchTerm.toLowerCase()) ||
      p.employeeNumber.toLowerCase().includes(data.searchTerm.toLowerCase()) ||
      p.department.toLowerCase().includes(data.searchTerm.toLowerCase())
    );
  }, [data.ptuRecords, data.searchTerm]);

  const filteredAlimonies = useMemo(() => {
    return data.alimonyRecords.filter((a) =>
      a.employeeFullName.toLowerCase().includes(data.searchTerm.toLowerCase()) ||
      a.employeeNumber.toLowerCase().includes(data.searchTerm.toLowerCase()) ||
      a.beneficiaryName.toLowerCase().includes(data.searchTerm.toLowerCase())
    );
  }, [data.alimonyRecords, data.searchTerm]);

  const filteredFonacot = useMemo(() => {
    return data.fonacotCredits.filter((f) =>
      f.employeeFullName.toLowerCase().includes(data.searchTerm.toLowerCase()) ||
      f.employeeNumber.toLowerCase().includes(data.searchTerm.toLowerCase()) ||
      f.creditNumber.toLowerCase().includes(data.searchTerm.toLowerCase())
    );
  }, [data.fonacotCredits, data.searchTerm]);

  return (
    <PermissionGuard screenKey="Payroll.SpecializedPayrollAndTaxManagement">
      <VortexBlockShell
        blockId="blk-specializedpayrollandtax"
        code="PAY-23"
        title="Nómina Especializada, Aguinaldo, PTU y Prestaciones SAT"
        subtitle="Nómina y Gobernanza de Personal · Aguinaldo Art. 87 LFT, Reparto de Utilidades PTU, Pensiones Alimenticias, FONACOT e Impuestos Estatales ISN"
        businessRulesKey="Payroll.SpecializedPayrollAndTax"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(data.selectedCompanyId)}
                  onChange={(val) => data.handleCompanyChange(Number(val))}
                  options={companyOptions}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(data.selectedCompanyId))?.label || 'Empresa Activa'}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={data.loadData}
              loading={data.isLoading} disabled={data.isLoading}
              icon={RefreshCw}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {data.feedbackMessage && (
            <div
              className={`flex items-center justify-between p-4 rounded-xl border text-xs font-semibold animate-in slide-in-from-top-2 ${
                data.feedbackMessage.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                  : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
              }`}
            >
              <div className="flex items-center gap-2">
                {data.feedbackMessage.type === 'success' ? (
                  <CheckCircle2 className="w-4 h-4 text-[var(--vtx-semanticOkText)]" />
                ) : (
                  <AlertTriangle className="w-4 h-4 text-[var(--vtx-semanticCritText)]" />
                )}
                <span>{data.feedbackMessage.text}</span>
              </div>
              <VortexButton
                size="xs"
                variant="ghost"
                onClick={() => data.setFeedbackMessage(null)}
                icon={X}
              />
            </div>
          )}

          <SpecializedPayrollSummaryCards kpis={data.kpis} />

          <div className="space-y-3">
            <VortexTabs
              activeTab={data.activeTab}
              onChange={(tabId) => data.setActiveTab(tabId as any)}
              tabs={[
                { id: 'bonus', label: 'Aguinaldo Anual (Art. 87 LFT)' },
                { id: 'ptu', label: 'Reparto de Utilidades (PTU)' },
                { id: 'alimony', label: `Pensiones Alimenticias (${data.alimonyRecords.length})` },
                { id: 'fonacot', label: 'FONACOT & Cédula de Confronta' },
                { id: 'provisions_tax', label: 'Provisiones & ISN Estatal' },
              ]}
            />

            <div className="flex items-center justify-end gap-3">
              <div className="w-32">
                <VortexSelect
                  value={data.fiscalYearFilter}
                  onChange={(val) => data.setFiscalYearFilter(Number(val))}
                  options={[
                    { value: 2026, label: '2026' },
                    { value: 2025, label: '2025' },
                    { value: 2024, label: '2024' },
                  ]}
                />
              </div>

              <div className="w-64">
                <VortexInput
                  placeholder={t('Buscar trabajador o folio...')}
                  value={data.searchTerm}
                  onChange={(val) => data.setSearchTerm(val)}
                />
              </div>
            </div>
          </div>

          <SpecializedPayrollTabs
            activeTab={data.activeTab}
            fiscalYearFilter={data.fiscalYearFilter}
            bonusRecords={filteredBonusRecords}
            ptuRecords={filteredPtuRecords}
            alimonyRecords={filteredAlimonies}
            fonacotCredits={filteredFonacot}
            fonacotLayouts={data.fonacotLayouts}
            provisionRules={data.provisionRules}
            stateTaxRates={data.stateTaxRates}
            onOpenCalculateBonus={() => forms.setShowCalculateBonusModal(true)}
            onOpenAdjustBonus={forms.openAdjustBonus}
            onOpenDisburseBonus={() => forms.setShowDisburseBonusModal(true)}
            onOpenCalculatePtu={() => forms.setShowCalculatePtuModal(true)}
            onOpenAdjustPtu={forms.openAdjustPtu}
            onOpenDisbursePtu={() => forms.setShowDisbursePtuModal(true)}
            onOpenAlimonyModal={() => forms.setShowAlimonyModal(true)}
            onOpenFonacotCreditModal={() => forms.setShowFonacotCreditModal(true)}
            onOpenFonacotImportModal={() => forms.setShowFonacotImportModal(true)}
            onOpenProvisionModal={() => forms.setShowProvisionModal(true)}
            onOpenStateTaxModal={() => forms.setShowStateTaxModal(true)}
          />

          <SpecializedPayrollBonusModals
            forms={forms}
            bonusRecords={data.bonusRecords}
            onCalculateBonus={ops.handleCalculateBonusBatch}
            onAdjustBonus={ops.handleAdjustBonusSubmit}
            onDisburseBonus={ops.handleDisburseBonusSubmit}
          />

          <SpecializedPayrollPtuModals
            forms={forms}
            ptuRecords={data.ptuRecords}
            onCalculatePtu={ops.handleCalculatePtuSubmit}
            onAdjustPtu={ops.handleAdjustPtuSubmit}
            onDisbursePtu={ops.handleDisbursePtuSubmit}
          />

          <SpecializedPayrollAlimonyAndFonacotModals
            forms={forms}
            onRegisterAlimony={ops.handleRegisterAlimonySubmit}
            onRegisterFonacotCredit={ops.handleRegisterFonacotCreditSubmit}
            onImportFonacotLayout={ops.handleImportFonacotLayoutSubmit}
          />

          <SpecializedPayrollProvisionsAndTaxModals
            forms={forms}
            onCreateProvision={ops.handleCreateProvisionSubmit}
            onUpsertStateTax={ops.handleUpsertStateTaxSubmit}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
