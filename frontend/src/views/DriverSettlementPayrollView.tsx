import React, { useEffect } from 'react';
import {
  Plus,
  RefreshCw,
  AlertTriangle,
  CheckCircle,
} from 'lucide-react';
import { getActiveCompanyId } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  useVortexI18n,
} from '../components/vortex';
import { useDriverSettlementPayrollState } from './driverSettlementPayroll/useDriverSettlementPayrollState';
import { useDriverSettlementPayrollOperations } from './driverSettlementPayroll/useDriverSettlementPayrollOperations';
import { DriverSettlementPayrollSummaryCards } from './driverSettlementPayroll/DriverSettlementPayrollSummaryCards';
import { DriverSettlementPayrollTabs } from './driverSettlementPayroll/DriverSettlementPayrollTabs';
import { DriverSettlementPayrollCreateModal } from './driverSettlementPayroll/DriverSettlementPayrollCreateModal';
import { DriverSettlementPayrollWorkflowModals } from './driverSettlementPayroll/DriverSettlementPayrollWorkflowModals';
import { DriverSettlementPayrollDetailModals } from './driverSettlementPayroll/DriverSettlementPayrollDetailModals';

interface DriverSettlementPayrollViewProps {
  companyId?: number;
}

export const DriverSettlementPayrollView: React.FC<DriverSettlementPayrollViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const activeCompanyId = companyId || getActiveCompanyId() || 1;
  const userFullName = user?.fullName || user?.username || '';

  const state = useDriverSettlementPayrollState(activeCompanyId, userFullName);
  const operations = useDriverSettlementPayrollOperations(activeCompanyId, userFullName, state);

  useEffect(() => {
    operations.loadData();
    state.setCreateForm((prev) => ({ ...prev, companyId: activeCompanyId }));
    state.setBonusForm((prev) => ({ ...prev, companyId: activeCompanyId }));
    state.setExpenseForm((prev) => ({ ...prev, companyId: activeCompanyId }));
    state.setAuditDocForm((prev) => ({ ...prev, companyId: activeCompanyId }));
    state.setBankBatchForm((prev) => ({ ...prev, companyId: activeCompanyId }));
  }, [activeCompanyId]);

  return (
    <VortexBlockShell
      blockId="blk-driversettlementpayroll"
      code="PAY-05"
      title={t('Liquidación de Operadores y Nómina de Viaje')}
      subtitle={t('Operaciones de Flota · Rendimiento Diésel, Bonos de Seguridad, Gastos Comprobados, Auditoría POD, Dispersión SPEI y CFDI')}
      businessRulesKey="Fleet.DriverSettlementPayroll"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="ghost"
            size="sm"
            onClick={operations.loadData}
            loading={state.loading} disabled={state.loading}
            icon={RefreshCw}
          >
            {state.loading ? 'Actualizando...' : 'Actualizar'}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            onClick={() => state.setShowCreateModal(true)}
            icon={Plus}
          >
            Nueva Liquidación
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {state.feedback && (
          <div
            className={`p-4 rounded-xl text-sm font-medium flex items-center justify-between border ${
              state.feedback.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            <div className="flex items-center gap-2">
              {state.feedback.type === 'success' ? (
                <CheckCircle className="w-5 h-5 text-[var(--vtx-semanticOkText)] flex-shrink-0" />
              ) : (
                <AlertTriangle className="w-5 h-5 text-[var(--vtx-semanticCritText)] flex-shrink-0" />
              )}
              <span>{state.feedback.text}</span>
            </div>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setFeedback(null)}
              className="font-bold hover:underline"
            >
              
              {t('Cerrar')}
            </VortexButton>
          </div>
        )}

        <DriverSettlementPayrollSummaryCards summary={state.summary} />

        <DriverSettlementPayrollTabs
          activeTab={state.activeTab}
          setActiveTab={state.setActiveTab}
          summary={state.summary}
          settlements={state.settlements}
          filteredSettlements={state.filteredSettlements}
          activeSettlement={state.activeSettlement}
          allBonuses={state.allBonuses}
          allExpenses={state.allExpenses}
          allAudits={state.allAudits}
          bankBatches={state.bankBatches}
          searchTerm={state.searchTerm}
          setSearchTerm={state.setSearchTerm}
          statusFilter={state.statusFilter}
          setStatusFilter={state.setStatusFilter}
          onOpenBankBatch={() => state.setShowBankBatchModal(true)}
          onOpenAddBonus={() => state.setShowAddBonusModal(true)}
          onOpenAddExpense={() => state.setShowAddExpenseModal(true)}
          onOpenAuditDoc={() => state.setShowAuditDocModal(true)}
          onOpenAuthorize={() => state.setShowAuthorizeModal(true)}
          onOpenRevoke={() => state.setShowRevokeModal(true)}
          onOpenCancel={() => state.setShowCancelModal(true)}
          onStampCfdi={operations.handleStampCfdi}
        />

        <DriverSettlementPayrollCreateModal
          isOpen={state.showCreateModal}
          onClose={() => state.setShowCreateModal(false)}
          onSubmit={operations.handleCreateSettlement}
          form={state.createForm}
          onChange={state.setCreateForm}
          loading={state.loading}
        />

        <DriverSettlementPayrollWorkflowModals
          showAuthorizeModal={state.showAuthorizeModal}
          setShowAuthorizeModal={state.setShowAuthorizeModal}
          onAuthorize={operations.handleAuthorize}
          authForm={state.authForm}
          setAuthForm={state.setAuthForm}
          showRevokeModal={state.showRevokeModal}
          setShowRevokeModal={state.setShowRevokeModal}
          onRevoke={operations.handleRevoke}
          revokeForm={state.revokeForm}
          setRevokeForm={state.setRevokeForm}
          showCancelModal={state.showCancelModal}
          setShowCancelModal={state.setShowCancelModal}
          onCancel={operations.handleCancel}
          cancelForm={state.cancelForm}
          setCancelForm={state.setCancelForm}
          showBankBatchModal={state.showBankBatchModal}
          setShowBankBatchModal={state.setShowBankBatchModal}
          onGenerateBankBatch={operations.handleGenerateBankBatch}
          bankBatchForm={state.bankBatchForm}
          setBankBatchForm={state.setBankBatchForm}
          loading={state.loading}
        />

        <DriverSettlementPayrollDetailModals
          activeSettlement={state.activeSettlement}
          showAddBonusModal={state.showAddBonusModal}
          setShowAddBonusModal={state.setShowAddBonusModal}
          onAddBonus={operations.handleAddBonus}
          bonusForm={state.bonusForm}
          setBonusForm={state.setBonusForm}
          showAddExpenseModal={state.showAddExpenseModal}
          setShowAddExpenseModal={state.setShowAddExpenseModal}
          onAddExpense={operations.handleAddExpense}
          expenseForm={state.expenseForm}
          setExpenseForm={state.setExpenseForm}
          showAuditDocModal={state.showAuditDocModal}
          setShowAuditDocModal={state.setShowAuditDocModal}
          onAuditDocument={operations.handleAuditDocument}
          auditDocForm={state.auditDocForm}
          setAuditDocForm={state.setAuditDocForm}
          loading={state.loading}
        />
      </div>
    </VortexBlockShell>
  );
};
