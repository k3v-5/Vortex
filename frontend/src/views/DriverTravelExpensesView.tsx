import React, { useEffect } from 'react';
import {
  Plus,
  RefreshCw,
  CheckCircle2,
  AlertCircle,
  X,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell, useVortexI18n,
} from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import { useDriverTravelExpensesState } from './driverTravelExpenses/useDriverTravelExpensesState';
import { useDriverTravelExpensesOperations } from './driverTravelExpenses/useDriverTravelExpensesOperations';
import { DriverTravelExpensesSummaryCards } from './driverTravelExpenses/DriverTravelExpensesSummaryCards';
import { DriverTravelExpensesTabs } from './driverTravelExpenses/DriverTravelExpensesTabs';
import { DriverTravelExpensesModals } from './driverTravelExpenses/DriverTravelExpensesModals';
import { DriverTravelExpensesProofModals } from './driverTravelExpenses/DriverTravelExpensesProofModals';

interface DriverTravelExpensesViewProps {
  companyId?: number;
}

export const DriverTravelExpensesView: React.FC<DriverTravelExpensesViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const activeCompanyId = companyId || getActiveCompanyId() || 1;

  const state = useDriverTravelExpensesState();
  const operations = useDriverTravelExpensesOperations(activeCompanyId, state);

  useEffect(() => {
    operations.loadData();
  }, [activeCompanyId, state.statusFilter]);

  return (
    <VortexBlockShell
      blockId="blk-driver-travel-expenses-root"
      code="TRZ-06"
      title={t('Gestión Integral de Viáticos y Gastos de Ruta')}
      subtitle={t('Control de anticipos, dispersión bancaria, comprobación fiscal de gastos (CFDI / tickets) y conciliación contable de saldos')}
      businessRulesKey="Treasury.DriverTravelExpenses"
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="ghost"
            icon={RefreshCw}
            onClick={operations.loadData}
            loading={state.loading} disabled={state.loading}
          >
            {state.loading ? 'Actualizando...' : 'Actualizar'}
          </VortexButton>
          <VortexButton
            variant="primary"
            icon={Plus}
            onClick={() => state.setIsCreateModalOpen(true)}
          >
            Nueva Solicitud de Viático
          </VortexButton>
        </div>
      }
    >
      <div className="space-y-6">
        {state.successMessage && (
          <div className="p-4 rounded-md bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] flex items-center justify-between">
            <span className="flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5" />
              {state.successMessage}
            </span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setSuccessMessage(null)}
              icon={X}
            />
          </div>
        )}
        {state.errorMessage && (
          <div className="p-4 rounded-md bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] flex items-center justify-between">
            <span className="flex items-center gap-2">
              <AlertCircle className="w-5 h-5" />
              {state.errorMessage}
            </span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setErrorMessage(null)}
              icon={X}
            />
          </div>
        )}

        <DriverTravelExpensesSummaryCards summary={state.summary} />

        <DriverTravelExpensesTabs
          activeTab={state.activeTab}
          setActiveTab={state.setActiveTab}
          statusFilter={state.statusFilter}
          setStatusFilter={state.setStatusFilter}
          loading={state.loading}
          advances={state.advances}
          pendingProofs={state.pendingProofs}
          companyId={activeCompanyId}
          onOpenCreateAdvance={() => state.setIsCreateModalOpen(true)}
          onOpenConsolidate={() => state.setIsConsolidateModalOpen(true)}
          onViewAdvanceDetail={operations.viewAdvanceDetail}
          onOpenAuthorize={(adv) => {
            state.setTargetAdvanceId(adv.id);
            state.setAuthForm({ authorizedAmount: adv.requestedAmount, user: 'jefe.trafico' });
            state.setIsAuthorizeModalOpen(true);
          }}
          onOpenDisburse={(adv) => {
            state.setTargetAdvanceId(adv.id);
            state.setDisburseForm({
              disbursedAmount: adv.authorizedAmount,
              bankDepositReference: '',
              disbursementBankLayoutId: 'LAYOUT-01',
              user: 'tesoreria.operativa',
            });
            state.setIsDisburseModalOpen(true);
          }}
          onOpenAddProof={(advId) => {
            state.setTargetAdvanceId(advId);
            state.setIsAddProofModalOpen(true);
          }}
          onOpenLiquidate={(advId) => {
            state.setTargetAdvanceId(advId);
            state.setIsLiquidateModalOpen(true);
          }}
          onOpenAuditProof={(prf) => {
            state.setTargetProofId(prf.id);
            state.setAuditForm({
              authorizedAmount: prf.totalAmount,
              approveAccounting: true,
              rejectionReason: '',
              user: 'auditor.fiscal',
            });
            state.setIsAuditProofModalOpen(true);
          }}
          targetAdvanceId={state.targetAdvanceId}
          setTargetAdvanceId={state.setTargetAdvanceId}
          deductionForm={state.deductionForm}
          setDeductionForm={state.setDeductionForm}
          onCreateDeduction={operations.handleCreateDeduction}
          selectedBrowserKey={state.selectedBrowserKey}
          setSelectedBrowserKey={state.setSelectedBrowserKey}
          selectedLookupKey={state.selectedLookupKey}
          setSelectedLookupKey={state.setSelectedLookupKey}
          lookupResult={state.lookupResult}
          setLookupResult={state.setLookupResult}
        />

        <DriverTravelExpensesModals
          isCreateModalOpen={state.isCreateModalOpen}
          setIsCreateModalOpen={state.setIsCreateModalOpen}
          onCreateAdvance={operations.handleCreateAdvance}
          createForm={state.createForm}
          setCreateForm={state.setCreateForm}
          isAuthorizeModalOpen={state.isAuthorizeModalOpen}
          setIsAuthorizeModalOpen={state.setIsAuthorizeModalOpen}
          onAuthorizeAdvance={operations.handleAuthorizeAdvance}
          authForm={state.authForm}
          setAuthForm={state.setAuthForm}
          isDisburseModalOpen={state.isDisburseModalOpen}
          setIsDisburseModalOpen={state.setIsDisburseModalOpen}
          onDisburseAdvance={operations.handleDisburseAdvance}
          disburseForm={state.disburseForm}
          setDisburseForm={state.setDisburseForm}
          isLiquidateModalOpen={state.isLiquidateModalOpen}
          setIsLiquidateModalOpen={state.setIsLiquidateModalOpen}
          onLiquidateAdvance={operations.handleLiquidateAdvance}
          liquidateForm={state.liquidateForm}
          setLiquidateForm={state.setLiquidateForm}
          isConsolidateModalOpen={state.isConsolidateModalOpen}
          setIsConsolidateModalOpen={state.setIsConsolidateModalOpen}
          onConsolidateAdvances={operations.handleConsolidateAdvances}
          consolidateForm={state.consolidateForm}
          setConsolidateForm={state.setConsolidateForm}
        />

        <DriverTravelExpensesProofModals
          isAddProofModalOpen={state.isAddProofModalOpen}
          setIsAddProofModalOpen={state.setIsAddProofModalOpen}
          onRegisterProof={operations.handleRegisterProof}
          proofForm={state.proofForm}
          setProofForm={state.setProofForm}
          isAuditProofModalOpen={state.isAuditProofModalOpen}
          setIsAuditProofModalOpen={state.setIsAuditProofModalOpen}
          onAuditProof={operations.handleAuditProof}
          auditForm={state.auditForm}
          setAuditForm={state.setAuditForm}
          isDetailModalOpen={state.isDetailModalOpen}
          setIsDetailModalOpen={state.setIsDetailModalOpen}
          loadingDetail={state.loadingDetail}
          selectedDetail={state.selectedDetail}
        />
      </div>
    </VortexBlockShell>
  );
};

export default DriverTravelExpensesView;
