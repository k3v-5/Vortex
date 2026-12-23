import React, { useState, useEffect } from 'react';
import { RefreshCw, Building, CheckCircle, XCircle } from 'lucide-react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexSelect,
  VortexButton,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import {
  EmployeeSavingsFundTab,
  EmployeeSavingsFundViewProps,
} from './employeeSavingsFundTypes';
import { useEmployeeSavingsFundData } from './useEmployeeSavingsFundData';
import { useEmployeeSavingsFundOperations } from './useEmployeeSavingsFundOperations';
import {
  getAccountColumns,
  getLoanColumns,
  contributionColumns,
} from './employeeSavingsFundColumns';
import { EmployeeSavingsFundSummaryCards } from './EmployeeSavingsFundSummaryCards';
import { EmployeeSavingsFundTabs } from './EmployeeSavingsFundTabs';
import { EmployeeSavingsFundCycleModals } from './EmployeeSavingsFundCycleModals';
import { EmployeeSavingsFundBeneficiaryModals } from './EmployeeSavingsFundBeneficiaryModals';
import { EmployeeSavingsFundLoanActionModals } from './EmployeeSavingsFundLoanActionModals';
import { EmployeeSavingsFundDisbursementAndPaymentModals } from './EmployeeSavingsFundDisbursementAndPaymentModals';

export const EmployeeSavingsFundView: React.FC<EmployeeSavingsFundViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(() => companyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<EmployeeSavingsFundTab>('accounts');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = (availableCompanies || []).map((c) => ({
    value: String(c.id),
    label: `${c.id} - ${c.name}`,
  }));

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (companyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  const data = useEmployeeSavingsFundData(selectedCompanyId);
  const operations = useEmployeeSavingsFundOperations({
    selectedCompanyId,
    currentUser: user?.username,
    loadData: data.loadData,
    setLoading: data.setLoading,
    setErrorMsg: data.setErrorMsg,
    setSuccessMsg: data.setSuccessMsg,
    setBeneficiaries: data.setBeneficiaries,
    selectedAccountForBeneficiaries: data.selectedAccountForBeneficiaries,
    setSelectedAccountForBeneficiaries: data.setSelectedAccountForBeneficiaries,
    selectedLoan: data.selectedLoan,
    setSelectedLoan: data.setSelectedLoan,
    setSelectedLoanForPayments: data.setSelectedLoanForPayments,
    setLoanPayments: data.setLoanPayments,
  });

  const accountColumns = getAccountColumns(operations.handleOpenBeneficiaries);
  const loanColumns = getLoanColumns(
    operations.handleOpenAuthorizeLoan,
    operations.handleOpenDisburseLoan,
    operations.handleOpenRecordPayment,
    operations.handleOpenLoanPayments
  );

  const currentCompanyName =
    companyOptions.find((c) => c.value === String(selectedCompanyId))?.label ||
    availableCompanies?.find((c) => c.id === selectedCompanyId)?.name ||
    'Vortex Transportes';

  return (
    <PermissionGuard screenKey="Payroll.EmployeeSavingsFundManagement">
      <VortexBlockShell
        blockId="blk-employeesavingsfund"
        code="PAY-15"
        title={t('Caja y Fondo de Ahorro de Trabajadores')}
        subtitle="Previsión Social y Nómina · Ciclos de Ahorro, Retenciones Programadas, Simulador de Préstamos y Comité Tripartito"
        businessRulesKey="Payroll.EmployeeSavingsFund"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner && companyOptions.length > 1 ? (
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
                <span className="font-semibold text-[var(--vtx-textPrimary)]">{currentCompanyName}</span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={data.loadData}
              loading={data.loading} disabled={data.loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {data.errorMsg && (
            <VortexErrorState
              title={t('Error en Caja y Fondo de Ahorro')}
              message={data.errorMsg}
              onRetry={data.loadData}
            />
          )}

          {data.successMsg && (
            <div className="p-4 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-xl text-[var(--vtx-semanticOkText)] text-sm flex items-center justify-between">
              <div className="flex items-center gap-2">
                <CheckCircle className="w-5 h-5 flex-shrink-0" />
                <span>{data.successMsg}</span>
              </div>
              <VortexButton variant="ghost" size="sm" onClick={() => data.setSuccessMsg(null)} icon={XCircle}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <EmployeeSavingsFundSummaryCards summary={data.summary} />

          <EmployeeSavingsFundTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            filterText={data.filterText}
            setFilterText={data.setFilterText}
            accounts={data.accounts}
            loans={data.loans}
            contributions={data.contributions}
            cycles={data.cycles}
            summary={data.summary}
            accountColumns={accountColumns}
            loanColumns={loanColumns}
            contributionColumns={contributionColumns}
            setShowEnrollAccountModal={operations.setShowEnrollAccountModal}
            setShowRequestLoanModal={operations.setShowRequestLoanModal}
            setShowAddContributionModal={operations.setShowAddContributionModal}
            setShowCreateCycleModal={operations.setShowCreateCycleModal}
            handleOpenAuthorizeLoan={operations.handleOpenAuthorizeLoan}
          />

          <EmployeeSavingsFundCycleModals
            loading={data.loading}
            cycles={data.cycles}
            showCreateCycleModal={operations.showCreateCycleModal}
            setShowCreateCycleModal={operations.setShowCreateCycleModal}
            cycleForm={operations.cycleForm}
            setCycleForm={operations.setCycleForm}
            handleCreateCycle={operations.handleCreateCycle}
            showEnrollAccountModal={operations.showEnrollAccountModal}
            setShowEnrollAccountModal={operations.setShowEnrollAccountModal}
            accountForm={operations.accountForm}
            setAccountForm={operations.setAccountForm}
            handleEnrollAccount={operations.handleEnrollAccount}
          />

          <EmployeeSavingsFundBeneficiaryModals
            loading={data.loading}
            accounts={data.accounts}
            beneficiaries={data.beneficiaries}
            selectedAccountForBeneficiaries={data.selectedAccountForBeneficiaries}
            showBeneficiariesModal={operations.showBeneficiariesModal}
            setShowBeneficiariesModal={operations.setShowBeneficiariesModal}
            showAddBeneficiaryModal={operations.showAddBeneficiaryModal}
            setShowAddBeneficiaryModal={operations.setShowAddBeneficiaryModal}
            beneficiaryForm={operations.beneficiaryForm}
            setBeneficiaryForm={operations.setBeneficiaryForm}
            handleAddBeneficiary={operations.handleAddBeneficiary}
            handleRemoveBeneficiary={operations.handleRemoveBeneficiary}
            showAddContributionModal={operations.showAddContributionModal}
            setShowAddContributionModal={operations.setShowAddContributionModal}
            contributionForm={operations.contributionForm}
            setContributionForm={operations.setContributionForm}
            handleAddContribution={operations.handleAddContribution}
          />

          <EmployeeSavingsFundLoanActionModals
            loading={data.loading}
            accounts={data.accounts}
            cycles={data.cycles}
            selectedLoan={data.selectedLoan}
            showRequestLoanModal={operations.showRequestLoanModal}
            setShowRequestLoanModal={operations.setShowRequestLoanModal}
            loanForm={operations.loanForm}
            setLoanForm={operations.setLoanForm}
            handleRequestLoan={operations.handleRequestLoan}
            showAuthorizeLoanModal={operations.showAuthorizeLoanModal}
            setShowAuthorizeLoanModal={operations.setShowAuthorizeLoanModal}
            authForm={operations.authForm}
            setAuthForm={operations.setAuthForm}
            handleAuthorizeLoan={operations.handleAuthorizeLoan}
          />

          <EmployeeSavingsFundDisbursementAndPaymentModals
            loading={data.loading}
            selectedLoan={data.selectedLoan}
            selectedLoanForPayments={data.selectedLoanForPayments}
            loanPayments={data.loanPayments}
            showDisburseLoanModal={operations.showDisburseLoanModal}
            setShowDisburseLoanModal={operations.setShowDisburseLoanModal}
            disburseForm={operations.disburseForm}
            setDisburseForm={operations.setDisburseForm}
            handleDisburseLoan={operations.handleDisburseLoan}
            showRecordPaymentModal={operations.showRecordPaymentModal}
            setShowRecordPaymentModal={operations.setShowRecordPaymentModal}
            paymentForm={operations.paymentForm}
            setPaymentForm={operations.setPaymentForm}
            handleRecordPayment={operations.handleRecordPayment}
            showLoanPaymentsModal={operations.showLoanPaymentsModal}
            setShowLoanPaymentsModal={operations.setShowLoanPaymentsModal}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
