import React, { useEffect } from 'react';
import { Plus, RefreshCw, CheckCircle2, AlertCircle, X } from 'lucide-react';
import { VortexButton, VortexBlockShell, useVortexI18n } from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import { useAuth, formatSessionAuthorizer } from '../contexts/AuthContext';
import { useTravelExpensesState } from './travelExpenses/useTravelExpensesState';
import { useTravelExpensesOperations } from './travelExpenses/useTravelExpensesOperations';
import { TravelExpensesSummaryCards } from './travelExpenses/TravelExpensesSummaryCards';
import { TravelExpensesTabs } from './travelExpenses/TravelExpensesTabs';
import { TravelExpensesModals } from './travelExpenses/TravelExpensesModals';
import { TravelExpensesVoucherModals } from './travelExpenses/TravelExpensesVoucherModals';
import {
  TravelExpensesColumnHandlers,
} from './travelExpenses/travelExpensesColumns';
import {
  TravelExpenseAdvanceDto,
  TravelExpenseCategory,
  ExpenseDocumentType,
  DisbursementMethod,
} from '../types/modular-engine';

export interface TravelExpensesViewProps {
  companyId?: number;
}

export const TravelExpensesView: React.FC<TravelExpensesViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const activeCompanyId = companyId || getActiveCompanyId() || 1;
  const { user } = useAuth();
  const actorName = formatSessionAuthorizer(user);

  const state = useTravelExpensesState(activeCompanyId);
  const operations = useTravelExpensesOperations(activeCompanyId, state, actorName);

  useEffect(() => {
    operations.loadData();
  }, [activeCompanyId, state.filterStatus]);

  const handlers: TravelExpensesColumnHandlers = {
    onOpenAuthorizeModal: (adv: TravelExpenseAdvanceDto) => {
      state.setSelectedAdvance(adv);
      state.setAuthForm({
        authorizedAmount: adv.requestedAmount,
        firstAuthorizer: actorName,
        secondAuthorizer: '',
        notes: '',
      });
      state.setIsAuthorizeModalOpen(true);
    },
    onOpenDisburseModal: (adv: TravelExpenseAdvanceDto) => {
      state.setSelectedAdvance(adv);
      state.setDisburseForm({
        paymentMethod: DisbursementMethod.SpeiTransfer,
        bankKey: '',
        bankAccountNumber: '',
        disbursedAmount: adv.authorizedAmount || adv.requestedAmount,
        transactionReference: '',
        disbursedBy: actorName,
        notes: '',
      });
      state.setIsDisburseModalOpen(true);
    },
    onOpenVoucherModal: (adv: TravelExpenseAdvanceDto) => {
      state.setSelectedAdvance(adv);
      state.setVoucherForm({
        expenseConceptCode: '',
        expenseConceptName: '',
        category: TravelExpenseCategory.Combustible,
        documentType: ExpenseDocumentType.CfdiFactura,
        documentFolio: '',
        vendorRfc: '',
        vendorName: '',
        expenseDateUtc: new Date().toISOString().split('T')[0],
        subtotalAmount: 0,
        taxAmount: 0,
        totalAmount: 0,
        isDeductible: true,
        nonDeductibleReason: '',
        fiscalUuid: '',
        notes: '',
      });
      state.setIsVoucherModalOpen(true);
    },
    onOpenLiquidateModal: (adv: TravelExpenseAdvanceDto) => {
      state.setSelectedAdvance(adv);
      state.setLiquidateForm({
        actualReturnDateUtc: new Date().toISOString().split('T')[0],
        liquidatedBy: actorName || 'TESORERIA',
        notes: '',
      });
      state.setIsLiquidateModalOpen(true);
    },
  };

  return (
    <VortexBlockShell
      blockId="blk-travelexpenses"
      code="TRZ-10"
      title={t('Gastos de Viaje y Viáticos en Ruta')}
      subtitle={t('Gestión operativa de anticipos, dispersión bancaria, comprobación fiscal y liquidación')}
      businessRulesKey="Fleet.TravelExpenses"
      showBusinessRules={true}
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
            onClick={() => state.setIsNewAdvanceModalOpen(true)}
          >
            Nuevo Anticipo
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {state.feedback && (
          <div
            className={`p-4 rounded-md flex items-center justify-between border ${
              state.feedback.type === 'success'
                ? 'bg-[var(--vtx-semanticOkBg)] border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]'
                : 'bg-[var(--vtx-semanticCritBg)] border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]'
            }`}
          >
            <span className="flex items-center gap-2">
              {state.feedback.type === 'success' ? (
                <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
              ) : (
                <AlertCircle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              )}
              {state.feedback.message}
            </span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setFeedback(null)}
              icon={X}
            />
          </div>
        )}

        <TravelExpensesSummaryCards summary={state.dashboardSummary} />

        <TravelExpensesTabs
          state={state}
          handlers={handlers}
          onReviewOperational={operations.handleReviewOperational}
          onReviewAccounting={operations.handleReviewAccounting}
          onReloadData={operations.loadData}
        />

        <TravelExpensesModals
          state={state}
          onCreateAdvance={operations.handleCreateAdvance}
          onAuthorizeAdvance={operations.handleAuthorizeAdvance}
          onDisburseAdvance={operations.handleDisburseAdvance}
        />

        <TravelExpensesVoucherModals
          state={state}
          onRegisterVoucher={operations.handleRegisterVoucher}
          onLiquidateAdvance={operations.handleLiquidateAdvance}
        />
      </div>
    </VortexBlockShell>
  );
};
export default TravelExpensesView;
