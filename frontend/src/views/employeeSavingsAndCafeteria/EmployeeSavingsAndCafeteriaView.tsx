import React, { useState, useMemo } from 'react';
import { getActiveCompanyId, api } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import {
  VortexSpinner,
  VortexBlockShell,
  VortexSelect,
  VortexButton,
  VortexTabs, useVortexI18n,
} from '../../components/vortex';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  Building,
  PiggyBank,
  CheckCircle,
  AlertTriangle,
  DollarSign,
  Utensils,
  FileCheck,
  TrendingUp,
} from 'lucide-react';

import { SavingsActiveTab, SavingsLoanApplicationDto } from './employeeSavingsAndCafeteriaTypes';
import { useEmployeeSavingsAndCafeteriaData } from './useEmployeeSavingsAndCafeteriaData';
import { useEmployeeSavingsAndCafeteriaOperations } from './useEmployeeSavingsAndCafeteriaOperations';
import { getContributionColumns, getLoanColumns, getRunColumns } from './employeeSavingsColumns';
import { getMealTicketColumns, getAnnualDeductionColumns } from './employeeCafeteriaAndImssColumns';
import { EmployeeSavingsSummaryCards } from './EmployeeSavingsSummaryCards';
import { EmployeeSavingsTabs } from './EmployeeSavingsTabs';
import { EmployeeSavingsModals } from './EmployeeSavingsModals';
import { EmployeeCafeteriaModals } from './EmployeeCafeteriaModals';

interface EmployeeSavingsAndCafeteriaViewProps {
  companyId?: number;
}

export const EmployeeSavingsAndCafeteriaView: React.FC<EmployeeSavingsAndCafeteriaViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [activeTab, setActiveTab] = useState<SavingsActiveTab>('savings');
  const [filterSearch, setFilterSearch] = useState<string>('');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const {
    selectedCompanyId,
    handleCompanyChange,
    selectedCycleId,
    setSelectedCycleId,
    loading,
    feedback,
    setFeedback,
    contributions,
    cycles,
    loans,
    runs,
    menuItems,
    mealTickets,
    annualDeductions,
    metrics,
    loadData,
  } = useEmployeeSavingsAndCafeteriaData(companyId);

  const ops = useEmployeeSavingsAndCafeteriaOperations(
    selectedCompanyId,
    setFeedback,
    loadData
  );

  const companyOptions = useMemo(() => {
    if (availableCompanies && availableCompanies.length > 0) {
      return availableCompanies.map((c) => ({
        value: String(c.id),
        label: `${c.id} - ${c.name || 'Empresa ' + c.id}`,
      }));
    }
    return [
      { value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` },
    ];
  }, [availableCompanies, selectedCompanyId]);

  const currentCompanyName = useMemo(() => {
    const found = companyOptions.find((c) => c.value === String(selectedCompanyId));
    return found ? found.label : `Empresa ${selectedCompanyId}`;
  }, [companyOptions, selectedCompanyId]);

  const tabs = [
    { id: 'savings', code: 'SAV', label: 'Fondo y Aportaciones', icon: PiggyBank },
    { id: 'loans', code: 'LOA', label: 'Préstamos y Amortizaciones', icon: DollarSign },
    { id: 'runs', code: 'RUN', label: 'Corridas Financieras', icon: TrendingUp },
    { id: 'cafeteria', code: 'CAF', label: 'Comedor y Boletos', icon: Utensils },
    { id: 'imss', code: 'IMS', label: 'Conciliación Anual IMSS', icon: FileCheck },
  ];

  const filteredContributions = useMemo(() => {
    if (!filterSearch) return contributions;
    const q = filterSearch.toLowerCase();
    return contributions.filter(
      (c) =>
        c.contributionFolio.toLowerCase().includes(q) ||
        c.employeeFullName.toLowerCase().includes(q)
    );
  }, [contributions, filterSearch]);

  const filteredLoans = useMemo(() => {
    if (!filterSearch) return loans;
    const q = filterSearch.toLowerCase();
    return loans.filter(
      (l) =>
        l.loanFolio.toLowerCase().includes(q) ||
        l.employeeFullName.toLowerCase().includes(q)
    );
  }, [loans, filterSearch]);

  const contributionColumns = useMemo(() => getContributionColumns(), []);

  const loanColumns = useMemo(
    () =>
      getLoanColumns(
        (l: SavingsLoanApplicationDto) => {
          ops.setSelectedLoan(l);
          ops.setApproveLoanForm({ ...ops.approveLoanForm, loanId: l.id });
          ops.setShowApproveLoanModal(true);
        },
        (l: SavingsLoanApplicationDto) => {
          ops.setSelectedLoan(l);
          ops.setPaymentForm({ ...ops.paymentForm, loanId: l.id, paymentAmount: l.installmentAmount });
          ops.setShowPaymentModal(true);
        }
      ),
    [ops]
  );

  const runColumns = useMemo(() => getRunColumns(), []);
  const mealTicketColumns = useMemo(() => getMealTicketColumns(), []);
  const annualDeductionColumns = useMemo(() => getAnnualDeductionColumns(), []);

  return (
    <PermissionGuard screenKey="Payroll.EmployeeSavingsAndCafeteriaManagement">
      <VortexBlockShell
        blockId="blk-employeesavingsandcafeteria"
        code="PAY-04"
        title={t('Fondo de Ahorro, Préstamos y Comedor')}
        subtitle="Previsión Social y Nómina · Caja y Fondo de Ahorro, Préstamos a Trabajadores y Subsidio de Comedor Industrial"
        businessRulesKey="Payroll.EmployeeSavingsAndCafeteria"
        showBusinessRules={true}
        headerExtra={
          <div className="flex items-center gap-3">
            {isPlatformOwner ? (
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
            <VortexButton size="sm" variant="secondary" onClick={loadData}>
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {feedback && (
            <div
              className={`p-4 rounded-lg flex items-center justify-between ${
                feedback.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
                  : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
              }`}
            >
              <div className="flex items-center space-x-2">
                {feedback.type === 'success' ? (
                  <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                ) : (
                  <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
                )}
                <span className="text-sm font-medium">{feedback.message}</span>
              </div>
              <VortexButton size="sm" variant="ghost" onClick={() => setFeedback(null)}>
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <EmployeeSavingsSummaryCards metrics={metrics} />

          <VortexTabs
            tabs={tabs}
            activeTab={activeTab}
            onChange={(tabId) => setActiveTab(tabId as SavingsActiveTab)}
          />

          <div className="bg-[var(--vtx-bgSurface)] p-6 rounded-b-xl border border-[var(--vtx-borderDefault)] border-t-0 shadow-sm">
            {loading ? (
              <div className="flex items-center justify-center p-12">
                <VortexSpinner size="sm" />
                <span className="ml-3 text-[var(--vtx-textSecondary)] font-medium">Cargando registros...</span>
              </div>
            ) : (
              <EmployeeSavingsTabs
                activeTab={activeTab}
                filterSearch={filterSearch}
                setFilterSearch={setFilterSearch}
                selectedCycleId={selectedCycleId}
                setSelectedCycleId={setSelectedCycleId}
                cycles={cycles}
                menuItems={menuItems}
                filteredContributions={filteredContributions}
                contributionColumns={contributionColumns}
                filteredLoans={filteredLoans}
                loanColumns={loanColumns}
                runs={runs}
                runColumns={runColumns}
                mealTickets={mealTickets}
                mealTicketColumns={mealTicketColumns}
                annualDeductions={annualDeductions}
                annualDeductionColumns={annualDeductionColumns}
                onOpenContributionModal={() => ops.setShowContributionModal(true)}
                onOpenCycleModal={() => ops.setShowCycleModal(true)}
                onOpenEnrollAllModal={() => ops.setShowEnrollAllModal(true)}
                onOpenLoanModal={() => ops.setShowLoanModal(true)}
                onOpenMenuModal={() => ops.setShowMenuModal(true)}
                onOpenTicketModal={() => ops.setShowTicketModal(true)}
                onOpenConfirmTicketModal={() => ops.setShowConfirmTicketModal(true)}
                onOpenImssCalcModal={() => ops.setShowImssCalcModal(true)}
                onCalculateFinancialRun={async () => {
                  await api.savingsAndCafeteria.generateFinancialRun(selectedCycleId, selectedCompanyId);
                  setFeedback({ message: 'Corrida financiera proyectada exitosamente.', type: 'success' });
                  await loadData();
                }}
              />
            )}
          </div>

          <EmployeeSavingsModals
            showContributionModal={ops.showContributionModal}
            setShowContributionModal={ops.setShowContributionModal}
            contributionForm={ops.contributionForm}
            setContributionForm={ops.setContributionForm}
            handleCreateContribution={ops.handleCreateContribution}
            showCycleModal={ops.showCycleModal}
            setShowCycleModal={ops.setShowCycleModal}
            cycleForm={ops.cycleForm}
            setCycleForm={ops.setCycleForm}
            handleCreateCycle={ops.handleCreateCycle}
            showEnrollAllModal={ops.showEnrollAllModal}
            setShowEnrollAllModal={ops.setShowEnrollAllModal}
            enrollForm={ops.enrollForm}
            setEnrollForm={ops.setEnrollForm}
            handleEnrollAll={ops.handleEnrollAll}
            showLoanModal={ops.showLoanModal}
            setShowLoanModal={ops.setShowLoanModal}
            loanForm={ops.loanForm}
            setLoanForm={ops.setLoanForm}
            handleRequestLoan={ops.handleRequestLoan}
            showApproveLoanModal={ops.showApproveLoanModal}
            setShowApproveLoanModal={ops.setShowApproveLoanModal}
            selectedLoan={ops.selectedLoan}
            approveLoanForm={ops.approveLoanForm}
            setApproveLoanForm={ops.setApproveLoanForm}
            handleApproveLoan={ops.handleApproveLoan}
            showPaymentModal={ops.showPaymentModal}
            setShowPaymentModal={ops.setShowPaymentModal}
            paymentForm={ops.paymentForm}
            setPaymentForm={ops.setPaymentForm}
            handleRecordPayment={ops.handleRecordPayment}
          />

          <EmployeeCafeteriaModals
            showMenuModal={ops.showMenuModal}
            setShowMenuModal={ops.setShowMenuModal}
            menuForm={ops.menuForm}
            setMenuForm={ops.setMenuForm}
            handleCreateMenu={ops.handleCreateMenu}
            showTicketModal={ops.showTicketModal}
            setShowTicketModal={ops.setShowTicketModal}
            menuItems={menuItems}
            ticketForm={ops.ticketForm}
            setTicketForm={ops.setTicketForm}
            handleIssueTicket={ops.handleIssueTicket}
            showConfirmTicketModal={ops.showConfirmTicketModal}
            setShowConfirmTicketModal={ops.setShowConfirmTicketModal}
            confirmTicketToken={ops.confirmTicketToken}
            setConfirmTicketToken={ops.setConfirmTicketToken}
            handleConfirmTicket={ops.handleConfirmTicket}
            showImssCalcModal={ops.showImssCalcModal}
            setShowImssCalcModal={ops.setShowImssCalcModal}
            imssCalcForm={ops.imssCalcForm}
            setImssCalcForm={ops.setImssCalcForm}
            handleCalculateImss={ops.handleCalculateImss}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};
