import React, { useState, useEffect, useMemo } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexButton,
  VortexBlockShell,
  VortexSelect,
  VortexErrorState, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import { Building, RotateCw } from 'lucide-react';
import { useSavingsAndLoansData } from './useSavingsAndLoansData';
import { useSavingsAndLoansForms } from './useSavingsAndLoansForms';
import { useSavingsAndLoansOperations } from './useSavingsAndLoansOperations';
import { getAccountColumns, getContributionColumns, getPaymentColumns, getRateColumns } from './savingsAndLoansAccountColumns';
import { getLoanColumns, getSupportColumns, getAgreementColumns } from './savingsAndLoansLoanColumns';
import { SavingsAndLoansSummaryCards } from './SavingsAndLoansSummaryCards';
import { SavingsAndLoansTabs } from './SavingsAndLoansTabs';
import { SavingsAndLoansAccountModals } from './SavingsAndLoansAccountModals';
import { SavingsAndLoansLoanModals } from './SavingsAndLoansLoanModals';
import { SavingsAndLoansSupportAgreementModals } from './SavingsAndLoansSupportAgreementModals';
import { SavingsAndLoansRateModal } from './SavingsAndLoansRateModal';
import { useVortexTheme } from '../../components/vortex';
import type {
  SavingsAndLoansManagementViewProps,
  SavingsAndLoansTab,
  SavingsAndLoansLoanDto,
} from './savingsAndLoansTypes';

export const SavingsAndLoansManagementView: React.FC<SavingsAndLoansManagementViewProps> = ({
  companyId: initialCompanyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const { tokens } = useVortexTheme();

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(initialCompanyId || getActiveCompanyId());

  useEffect(() => {
    if (initialCompanyId && initialCompanyId !== selectedCompanyId) {
      setSelectedCompanyId(initialCompanyId);
    }
  }, [initialCompanyId]);

  useEffect(() => {
    setActiveCompanyId(selectedCompanyId);
  }, [selectedCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map(c => ({
        value: String(c.id),
        label: `${c.id} - ${c.name}`,
      }));
    }
    return [
      { value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` },
    ];
  }, [availableCompanies, selectedCompanyId]);

  const [activeTab, setActiveTab] = useState<SavingsAndLoansTab>('accounts');
  const [accountSearch, setAccountSearch] = useState<string>('');
  const [loanSearch, setLoanSearch] = useState<string>('');
  const [supportSearch, setSupportSearch] = useState<string>('');
  const [agreementSearch, setAgreementSearch] = useState<string>('');

  const data = useSavingsAndLoansData(selectedCompanyId);
  const forms = useSavingsAndLoansForms();
  const ops = useSavingsAndLoansOperations({
    selectedCompanyId,
    forms,
    data,
  });

  const filteredAccounts = useMemo(() => {
    return data.workerAccounts.filter(a =>
      a.workerFullName.toLowerCase().includes(accountSearch.toLowerCase()) ||
      a.workerNumber.toLowerCase().includes(accountSearch.toLowerCase())
    );
  }, [data.workerAccounts, accountSearch]);

  const filteredLoans = useMemo(() => {
    return data.loans.filter(l =>
      l.workerFullName.toLowerCase().includes(loanSearch.toLowerCase()) ||
      l.loanFolio.toLowerCase().includes(loanSearch.toLowerCase())
    );
  }, [data.loans, loanSearch]);

  const filteredSupports = useMemo(() => {
    return data.economicSupports.filter(s =>
      s.workerFullName.toLowerCase().includes(supportSearch.toLowerCase()) ||
      s.supportCode.toLowerCase().includes(supportSearch.toLowerCase()) ||
      s.supportType.toLowerCase().includes(supportSearch.toLowerCase())
    );
  }, [data.economicSupports, supportSearch]);

  const filteredAgreements = useMemo(() => {
    return data.agreements.filter(ag =>
      ag.supplierName.toLowerCase().includes(agreementSearch.toLowerCase()) ||
      ag.agreementCode.toLowerCase().includes(agreementSearch.toLowerCase()) ||
      ag.category.toLowerCase().includes(agreementSearch.toLowerCase())
    );
  }, [data.agreements, agreementSearch]);

  const accountColumns = useMemo(() => getAccountColumns(tokens), [tokens]);
  const contributionColumns = useMemo(() => getContributionColumns(tokens), [tokens]);
  const paymentColumns = useMemo(() => getPaymentColumns(tokens), [tokens]);
  const rateColumns = useMemo(() => getRateColumns(tokens), [tokens]);

  const loanColumns = useMemo(() => {
    return getLoanColumns(tokens, {
      onAuthorize: (loan: SavingsAndLoansLoanDto) => {
        forms.setLoanAuthForm({
          loanId: loan.id,
          approve: true,
          authorizedBy: user?.fullName || user?.username || '',
          notes: '',
        });
        ops.setIsLoanAuthModalOpen(true);
      },
      onOpenPayments: (loan: SavingsAndLoansLoanDto) => {
        ops.handleOpenLoanPayments(loan);
      },
      onOpenRegisterPayment: (loan: SavingsAndLoansLoanDto) => {
        data.setSelectedLoanId(loan.id);
        forms.setLoanPaymentForm(prev => ({
          ...prev,
          loanId: loan.id,
          workerId: loan.workerId,
          amountPaid: loan.biweeklyDeductionAmount,
        }));
        ops.setIsLoanPaymentModalOpen(true);
      },
    });
  }, [tokens, user, forms, ops, data]);

  const supportColumns = useMemo(() => getSupportColumns(tokens), [tokens]);
  const agreementColumns = useMemo(() => {
    return getAgreementColumns(tokens, ops.handleOpenAgreementRates);
  }, [tokens, ops.handleOpenAgreementRates]);

  return (
    <PermissionGuard screenKey="Master.AgreementvehiclerateManagement">
      <VortexBlockShell
        blockId="blk-savingsandloansmanagement"
        code="TRS-07"
        title={t('Caja de Ahorro y Préstamos a Trabajadores')}
        subtitle={t('Aportaciones voluntarias, rendimientos, préstamos vía nómina y convenios comerciales')}
        businessRulesKey="Treasury.SavingsAndLoans"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
              <div className="w-80">
                <VortexSelect
                  size="sm"
                  value={String(selectedCompanyId)}
                  options={companyOptions}
                  onChange={(val) => handleCompanyChange(Number(val))}
                />
              </div>
            ) : (
              <div className="flex items-center gap-2 px-3 py-1.5 rounded-xl border text-xs bg-[var(--vtx-bgElevated)] border-[var(--vtx-borderStrong)]">
                <Building className="w-4 h-4 text-[var(--vtx-semanticCryoText)]" />
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => Number(c.value) === selectedCompanyId)?.label || `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}

            <VortexButton
              variant="secondary"
              size="sm"
              onClick={data.loadData}
              disabled={data.loading}
              className="flex items-center gap-1.5"
            >
              <RotateCw className={`w-3.5 h-3.5 ${data.loading ? 'animate-spin' : ''}`} />
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {data.error && (
            <VortexErrorState
              title={t('Error en Caja de Ahorro y Préstamos')}
              message={data.error}
              onRetry={data.loadData}
            />
          )}
          <SavingsAndLoansSummaryCards summary={data.summary} />

          <SavingsAndLoansTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            periods={data.periods}
            selectedPeriodId={data.selectedPeriodId}
            setSelectedPeriodId={data.setSelectedPeriodId}
            accountSearch={accountSearch}
            setAccountSearch={setAccountSearch}
            filteredAccounts={filteredAccounts}
            accountColumns={accountColumns}
            onOpenPeriodModal={() => ops.setIsPeriodModalOpen(true)}
            onOpenEnrollModal={() => {
              if (data.periods.length > 0) {
                forms.setEnrollForm(prev => ({
                  ...prev,
                  savingsPeriodId: data.selectedPeriodId || data.periods[0].id,
                }));
              }
              ops.setIsEnrollModalOpen(true);
            }}
            contributions={data.contributions}
            contributionColumns={contributionColumns}
            onOpenContributionModal={() => ops.setIsContributionModalOpen(true)}
            loanSearch={loanSearch}
            setLoanSearch={setLoanSearch}
            filteredLoans={filteredLoans}
            loanColumns={loanColumns}
            onOpenLoanApplyModal={() => ops.setIsLoanApplyModalOpen(true)}
            supportSearch={supportSearch}
            setSupportSearch={setSupportSearch}
            filteredSupports={filteredSupports}
            supportColumns={supportColumns}
            onOpenSupportModal={() => ops.setIsSupportModalOpen(true)}
            agreementSearch={agreementSearch}
            setAgreementSearch={setAgreementSearch}
            filteredAgreements={filteredAgreements}
            agreementColumns={agreementColumns}
            onOpenAgreementModal={() => ops.setIsAgreementModalOpen(true)}
            workerAccountsCount={data.workerAccounts.length}
            contributionsCount={data.contributions.length}
            loansCount={data.loans.length}
            supportsCount={data.economicSupports.length}
            agreementsCount={data.agreements.length}
          />
        </div>

        <SavingsAndLoansAccountModals
          periods={data.periods}
          actionLoading={ops.actionLoading}
          isPeriodModalOpen={ops.isPeriodModalOpen}
          setIsPeriodModalOpen={ops.setIsPeriodModalOpen}
          periodForm={forms.periodForm}
          setPeriodForm={forms.setPeriodForm}
          onSavePeriod={ops.handleSavePeriod}
          isEnrollModalOpen={ops.isEnrollModalOpen}
          setIsEnrollModalOpen={ops.setIsEnrollModalOpen}
          enrollForm={forms.enrollForm}
          setEnrollForm={forms.setEnrollForm}
          onEnrollWorker={ops.handleEnrollWorker}
          isContributionModalOpen={ops.isContributionModalOpen}
          setIsContributionModalOpen={ops.setIsContributionModalOpen}
          contributionForm={forms.contributionForm}
          setContributionForm={forms.setContributionForm}
          onRegisterContribution={ops.handleRegisterContribution}
        />

        <SavingsAndLoansLoanModals
          periods={data.periods}
          actionLoading={ops.actionLoading}
          isLoanApplyModalOpen={ops.isLoanApplyModalOpen}
          setIsLoanApplyModalOpen={ops.setIsLoanApplyModalOpen}
          loanApplyForm={forms.loanApplyForm}
          setLoanApplyForm={forms.setLoanApplyForm}
          onApplyLoan={ops.handleApplyLoan}
          isLoanAuthModalOpen={ops.isLoanAuthModalOpen}
          setIsLoanAuthModalOpen={ops.setIsLoanAuthModalOpen}
          loanAuthForm={forms.loanAuthForm}
          setLoanAuthForm={forms.setLoanAuthForm}
          onAuthorizeLoan={ops.handleAuthorizeLoan}
          isLoanPaymentModalOpen={ops.isLoanPaymentModalOpen}
          setIsLoanPaymentModalOpen={ops.setIsLoanPaymentModalOpen}
          loanPaymentForm={forms.loanPaymentForm}
          setLoanPaymentForm={forms.setLoanPaymentForm}
          onRegisterLoanPayment={ops.handleRegisterLoanPayment}
          isPaymentHistoryModalOpen={ops.isPaymentHistoryModalOpen}
          setIsPaymentHistoryModalOpen={ops.setIsPaymentHistoryModalOpen}
          loanPayments={data.loanPayments}
          paymentColumns={paymentColumns}
        />

        <SavingsAndLoansSupportAgreementModals
          actionLoading={ops.actionLoading}
          isSupportModalOpen={ops.isSupportModalOpen}
          setIsSupportModalOpen={ops.setIsSupportModalOpen}
          supportForm={forms.supportForm}
          setSupportForm={forms.setSupportForm}
          onSaveSupport={ops.handleSaveSupport}
          isAgreementModalOpen={ops.isAgreementModalOpen}
          setIsAgreementModalOpen={ops.setIsAgreementModalOpen}
          agreementForm={forms.agreementForm}
          setAgreementForm={forms.setAgreementForm}
          onSaveAgreement={ops.handleSaveAgreement}
        />

        <SavingsAndLoansRateModal
          actionLoading={ops.actionLoading}
          isRateModalOpen={ops.isRateModalOpen}
          setIsRateModalOpen={ops.setIsRateModalOpen}
          rateForm={forms.rateForm}
          setRateForm={forms.setRateForm}
          onSaveRate={ops.handleSaveRate}
          selectedAgreementRates={data.selectedAgreementRates}
          rateColumns={rateColumns}
        />
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default SavingsAndLoansManagementView;
