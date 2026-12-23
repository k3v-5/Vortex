import React, { useEffect } from 'react';
import { Plus, RefreshCw, CheckCircle2, AlertCircle, X } from 'lucide-react';
import { VortexButton, VortexBlockShell, useVortexI18n } from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import { useAuth, formatSessionAuthorizer } from '../contexts/AuthContext';
import { useTripCashAdvanceState } from './tripCashAdvance/useTripCashAdvanceState';
import { useTripCashAdvanceOperations } from './tripCashAdvance/useTripCashAdvanceOperations';
import { TripCashAdvanceSummaryCards } from './tripCashAdvance/TripCashAdvanceSummaryCards';
import { TripCashAdvanceTabs } from './tripCashAdvance/TripCashAdvanceTabs';
import { TripCashAdvanceModals } from './tripCashAdvance/TripCashAdvanceModals';
import { TripCashAdvanceBatchAndVendorModals } from './tripCashAdvance/TripCashAdvanceBatchAndVendorModals';
import { TripCashAdvanceTeamAndPolicyModals } from './tripCashAdvance/TripCashAdvanceTeamAndPolicyModals';
import {
  TripCashAdvanceDisbursementDto,
  TreasuryDisbursementBatchDto,
} from '../types/modular-engine';

export interface TripCashAdvanceViewProps {
  companyId?: number;
}

export const TripCashAdvanceView: React.FC<TripCashAdvanceViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const activeCompanyId = companyId || getActiveCompanyId() || 1;
  const { user } = useAuth();
  const actorName = formatSessionAuthorizer(user);

  const state = useTripCashAdvanceState(activeCompanyId);
  const operations = useTripCashAdvanceOperations(activeCompanyId, state, actorName);

  useEffect(() => {
    operations.loadData();
  }, [activeCompanyId]);

  const handleAuthorizeAdvanceModalOpen = (adv: TripCashAdvanceDisbursementDto) => {
    state.setSelectedAdvanceForAuth(adv);
    state.setIsAuthorizeAdvanceModalOpen(true);
  };

  const handleConfirmBankModalOpen = (batch: TreasuryDisbursementBatchDto) => {
    state.setSelectedBatchForConfirm(batch);
    state.setIsConfirmBankModalOpen(true);
  };

  const handleViewLayoutModalOpen = (payload: string) => {
    state.setActivePayload(payload);
    state.setIsPayloadModalOpen(true);
  };

  return (
    <VortexBlockShell
      blockId="blk-tripcashadvance"
      code="TRS-14"
      title={t('Control de Anticipos en Efectivo y Dispersión Bancaria de Viaje')}
      subtitle="Tesorería y Tráfico · Solicitudes, Topes Presupuestales, Lotes SPEI Masivos y Deducciones Team Driver"
      businessRulesKey="Treasury.TripCashAdvance"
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

        <TripCashAdvanceSummaryCards kpis={state.kpis} />

        <TripCashAdvanceTabs
          state={state}
          handlers={{
            onAuthorizeAdvance: handleAuthorizeAdvanceModalOpen,
            onViewVoucher: operations.handleViewVoucher,
            onViewLayout: handleViewLayoutModalOpen,
            onConfirmBank: handleConfirmBankModalOpen,
            onAuthorizeVendor: operations.handleAuthorizeVendorAdvance,
            onApplyTeamSettlement: operations.handleApplyTeamSettlement,
          }}
        />

        <TripCashAdvanceModals
          state={state}
          onRequestAdvance={operations.handleRequestAdvance}
          onAuthorizeAdvance={operations.handleAuthorizeAdvance}
        />

        <TripCashAdvanceBatchAndVendorModals
          state={state}
          onGenerateBatch={operations.handleGenerateBatch}
          onConfirmBank={operations.handleConfirmBankDisbursement}
          onRequestVendorAdvance={operations.handleRequestVendorAdvance}
        />

        <TripCashAdvanceTeamAndPolicyModals
          state={state}
          onCreateTeamSettlement={operations.handleCreateTeamSettlement}
          onUpsertFixedPolicy={operations.handleUpsertFixedPolicy}
        />
      </div>
    </VortexBlockShell>
  );
};
