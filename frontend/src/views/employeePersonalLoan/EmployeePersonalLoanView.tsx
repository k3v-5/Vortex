import React, { useState, useEffect, useMemo } from 'react';
import { getActiveCompanyId, setActiveCompanyId } from '../../api/client';
import { useAuth } from '../../contexts/AuthContext';
import { PermissionGuard } from '../../components/auth/PermissionGuard';
import {
  VortexBlockShell,
  VortexButton,
  VortexSelect, useVortexI18n,
} from '../../components/vortex';
import {
  EmployeePersonalLoanTabId,
  EmployeePersonalLoanViewProps,
} from './employeePersonalLoanTypes';
import { useEmployeePersonalLoanData } from './useEmployeePersonalLoanData';
import { useEmployeePersonalLoanOperations } from './useEmployeePersonalLoanOperations';
import { EmployeePersonalLoanSummaryCards } from './EmployeePersonalLoanSummaryCards';
import { EmployeePersonalLoanTabs } from './EmployeePersonalLoanTabs';
import { EmployeePersonalLoanRequestAndDetailModals } from './EmployeePersonalLoanRequestAndDetailModals';
import { EmployeePersonalLoanActionModals } from './EmployeePersonalLoanActionModals';
import { RefreshCw, CheckCircle2, AlertTriangle, Building, X } from 'lucide-react';

export const EmployeePersonalLoanView: React.FC<EmployeePersonalLoanViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user, availableCompanies } = useAuth();
  const [selectedCompanyId, setSelectedCompanyId] = useState<number>(companyId || getActiveCompanyId());
  const [activeTab, setActiveTab] = useState<EmployeePersonalLoanTabId>('autoriza');
  const [statusFilter, setStatusFilter] = useState<string>('Todos');
  const [searchTerm, setSearchTerm] = useState<string>('');

  const isPlatformOwner = Boolean(
    user?.isSuperAdmin ||
    user?.roles?.some((r: string) => r === 'SUPER_ADMIN' || r === 'PLATFORM_OWNER' || r === 'GLOBAL_ADMIN')
  );

  const companyOptions = useMemo(() => {
    if (!availableCompanies || availableCompanies.length === 0) {
      return [{ value: String(selectedCompanyId), label: `Empresa ${selectedCompanyId}` }];
    }
    return availableCompanies.map((c) => ({
      value: String(c.id),
      label: `${c.id} - ${c.name || `Empresa ${c.id}`}`,
    }));
  }, [availableCompanies, selectedCompanyId]);

  const handleCompanyChange = (newCompanyId: number) => {
    setSelectedCompanyId(newCompanyId);
    setActiveCompanyId(newCompanyId);
  };

  useEffect(() => {
    if (companyId) {
      setSelectedCompanyId(companyId);
    }
  }, [companyId]);

  const {
    loading,
    message,
    setMessage,
    showMessage,
    loans,
    agreements,
    advances,
    settlements,
    loadData,
    totalPrincipalActive,
    pendingApprovalsCount,
    totalRepaidAmount,
    totalOutstandingBalance,
    pendingAdvancesCount,
    settledLoansCount,
  } = useEmployeePersonalLoanData(selectedCompanyId);

  const operations = useEmployeePersonalLoanOperations({
    selectedCompanyId,
    agreements,
    loadData,
    showMessage,
  });

  const columnActions = useMemo(
    () => ({
      setTargetLoanId: operations.setTargetLoanId,
      setApprovalStage: operations.setApprovalStage,
      setShowApproveModal: operations.setShowApproveModal,
      setShowRejectModal: operations.setShowRejectModal,
      handleOpenDetail: operations.handleOpenDetail,
      setSelectedInstallmentId: operations.setSelectedInstallmentId,
      setPaymentAmount: operations.setPaymentAmount,
    }),
    [operations]
  );

  const advanceColumnActions = useMemo(
    () => ({
      handleApproveAdvance: operations.handleApproveAdvance,
      handleRejectAdvance: operations.handleRejectAdvance,
    }),
    [operations]
  );

  return (
    <PermissionGuard screenKey="Payroll.EmployeePersonalLoanBrowser">
      <VortexBlockShell
        blockId="blk-employeepersonalloan"
        code="PAY-02"
        title="Préstamos al Personal y Anticipos de Nómina"
        subtitle="Nómina y Relaciones Laborales · Pagarés Mercantiles, Descuentos vía Nómina (LFT Art. 110) y Finiquitos"
        businessRulesKey="Payroll.EmployeePersonalLoan"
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
                <span className="font-semibold text-[var(--vtx-textPrimary)]">
                  {companyOptions.find((c) => c.value === String(selectedCompanyId))?.label || `Empresa ${selectedCompanyId}`}
                </span>
              </div>
            )}
            <VortexButton
              variant="secondary"
              size="sm"
              icon={RefreshCw}
              onClick={loadData}
              loading={loading}
            >
              
              {t('Actualizar')}
            </VortexButton>
          </div>
        }
      >
        <div className="p-4 space-y-6">
          {message && (
            <div
              className={`p-4 rounded-xl flex items-center justify-between text-sm font-medium border ${
                message.type === 'success'
                  ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border-[var(--vtx-semanticOkBorder)]'
                  : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border-[var(--vtx-semanticCritBorder)]'
              }`}
            >
              <div className="flex items-center gap-3">
                {message.type === 'success' ? (
                  <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
                ) : (
                  <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
                )}
                <span>{message.text}</span>
              </div>
              <VortexButton
                variant="ghost"
                size="xs"
                icon={X}
                onClick={() => setMessage(null)}
              >
                
                {t('Cerrar')}
              </VortexButton>
            </div>
          )}

          <EmployeePersonalLoanSummaryCards
            totalPrincipalActive={totalPrincipalActive}
            pendingApprovalsCount={pendingApprovalsCount}
            totalRepaidAmount={totalRepaidAmount}
            totalOutstandingBalance={totalOutstandingBalance}
            pendingAdvancesCount={pendingAdvancesCount}
            settledLoansCount={settledLoansCount}
          />

          <EmployeePersonalLoanTabs
            activeTab={activeTab}
            setActiveTab={setActiveTab}
            loans={loans}
            agreements={agreements}
            advances={advances}
            settlements={settlements}
            pendingApprovalsCount={pendingApprovalsCount}
            statusFilter={statusFilter}
            setStatusFilter={setStatusFilter}
            searchTerm={searchTerm}
            setSearchTerm={setSearchTerm}
            setShowNewLoanModal={operations.setShowNewLoanModal}
            setShowNewAgreementModal={operations.setShowNewAgreementModal}
            setShowNewAdvanceModal={operations.setShowNewAdvanceModal}
            setShowSettlementModal={operations.setShowSettlementModal}
            columnActions={columnActions}
            advanceColumnActions={advanceColumnActions}
          />

          <EmployeePersonalLoanRequestAndDetailModals
            showNewLoanModal={operations.showNewLoanModal}
            setShowNewLoanModal={operations.setShowNewLoanModal}
            newLoanForm={operations.newLoanForm}
            setNewLoanForm={operations.setNewLoanForm}
            agreements={agreements}
            handleSimulate={operations.handleSimulate}
            simulationResult={operations.simulationResult}
            handleCreateLoan={operations.handleCreateLoan}
            showDetailModal={operations.showDetailModal}
            setShowDetailModal={operations.setShowDetailModal}
            selectedLoan={operations.selectedLoan}
            selectedInstallments={operations.selectedInstallments}
            columnActions={columnActions}
            selectedInstallmentId={operations.selectedInstallmentId}
            setSelectedInstallmentId={operations.setSelectedInstallmentId}
            paymentAmount={operations.paymentAmount}
            setPaymentAmount={operations.setPaymentAmount}
            payrollFolio={operations.payrollFolio}
            setPayrollFolio={operations.setPayrollFolio}
            handleRecordPayment={operations.handleRecordPayment}
          />

          <EmployeePersonalLoanActionModals
            showApproveModal={operations.showApproveModal}
            setShowApproveModal={operations.setShowApproveModal}
            approvalStage={operations.approvalStage}
            approverUser={operations.approverUser}
            setApproverUser={operations.setApproverUser}
            approverRole={operations.approverRole}
            setApproverRole={operations.setApproverRole}
            handleApproveLoan={operations.handleApproveLoan}
            showRejectModal={operations.showRejectModal}
            setShowRejectModal={operations.setShowRejectModal}
            rejectionReason={operations.rejectionReason}
            setRejectionReason={operations.setRejectionReason}
            handleRejectLoan={operations.handleRejectLoan}
            showNewAgreementModal={operations.showNewAgreementModal}
            setShowNewAgreementModal={operations.setShowNewAgreementModal}
            newAgreementForm={operations.newAgreementForm}
            setNewAgreementForm={operations.setNewAgreementForm}
            handleCreateAgreement={operations.handleCreateAgreement}
            showNewAdvanceModal={operations.showNewAdvanceModal}
            setShowNewAdvanceModal={operations.setShowNewAdvanceModal}
            newAdvanceForm={operations.newAdvanceForm}
            setNewAdvanceForm={operations.setNewAdvanceForm}
            handleCreateAdvance={operations.handleCreateAdvance}
            showSettlementModal={operations.showSettlementModal}
            setShowSettlementModal={operations.setShowSettlementModal}
            settlementForm={operations.settlementForm}
            setSettlementForm={operations.setSettlementForm}
            loans={loans}
            handleExecuteSettlement={operations.handleExecuteSettlement}
          />
        </div>
      </VortexBlockShell>
    </PermissionGuard>
  );
};

export default EmployeePersonalLoanView;
