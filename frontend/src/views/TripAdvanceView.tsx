import React, { useEffect } from 'react';
import { Plus, RefreshCw, CheckCircle2, AlertCircle, X } from 'lucide-react';
import { VortexButton, VortexBlockShell, useVortexI18n } from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import { useTripAdvanceState } from './tripAdvance/useTripAdvanceState';
import { useTripAdvanceOperations } from './tripAdvance/useTripAdvanceOperations';
import { TripAdvanceSummaryCards } from './tripAdvance/TripAdvanceSummaryCards';
import { TripAdvanceTabs } from './tripAdvance/TripAdvanceTabs';
import { TripAdvanceRequestModals } from './tripAdvance/TripAdvanceRequestModals';
import { TripAdvanceVoucherModals } from './tripAdvance/TripAdvanceVoucherModals';
import { TripAdvanceRequestDto } from '../types/modular-engine';

export interface TripAdvanceViewProps {
  companyId?: number;
}

export const TripAdvanceView: React.FC<TripAdvanceViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const activeCompanyId = companyId || getActiveCompanyId() || 1;
  const { user } = useAuth();

  const state = useTripAdvanceState();
  const operations = useTripAdvanceOperations(activeCompanyId, state, user);

  useEffect(() => {
    operations.loadData();
  }, [activeCompanyId]);

  const handleAuthorizeModalOpen = (req: TripAdvanceRequestDto) => {
    state.setSelectedAdvance(req);
    state.setAuthForm({
      authorizedAmount: req.totalRequestedAmount,
      authorizedBy: user?.fullName || user?.username || '',
      comments: '',
    });
    state.setShowAuthModal(true);
  };

  const handleDisburseModalOpen = (req: TripAdvanceRequestDto) => {
    state.setSelectedAdvance(req);
    state.setDisburseForm({
      tripAdvanceRequestId: req.id,
      disbursementMethod: 'SPEI_TRANSFER',
      providerOrBankName: '',
      recipientClabeOrCard: '',
      disbursedAmount: req.totalAuthorizedAmount,
      currency: req.currency,
      transactionTrackingFolio: '',
      disbursedBy: user?.fullName || user?.username || '',
    });
    state.setShowDisburseModal(true);
  };

  const handleAddExpenseModalOpen = (req: TripAdvanceRequestDto) => {
    state.setSelectedAdvance(req);
    state.setVoucherForm((prev) => ({
      ...prev,
      tripAdvanceRequestId: req.id,
      currency: req.currency,
    }));
    state.setShowCreateVoucherModal(true);
  };

  return (
    <VortexBlockShell
      blockId="blk-tripadvance"
      code="FLT-24"
      title={t('Anticipos de Viaje, Viáticos y Comprobación Fiscal')}
      subtitle="Operaciones de Flota · Presupuesto de Ruta, Dispersión Electrónica SPEI/Tarjetas, Fiscalización CFDI 4.0 Art. 28 LISR y Liquidación"
      businessRulesKey="Fleet.TripAdvance"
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
            onClick={() => state.setShowCreateRequestModal(true)}
          >
            Nueva Solicitud
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {state.successMessage && (
          <div className="p-4 rounded-md bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)] flex items-center justify-between">
            <span className="flex items-center gap-2">
              <CheckCircle2 className="w-5 h-5 text-[var(--vtx-semanticOkText)]" />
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

        {state.error && (
          <div className="p-4 rounded-md bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)] flex items-center justify-between">
            <span className="flex items-center gap-2">
              <AlertCircle className="w-5 h-5 text-[var(--vtx-semanticCritText)]" />
              {state.error}
            </span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setError(null)}
              icon={X}
            />
          </div>
        )}

        <TripAdvanceSummaryCards summary={state.summary} />

        <TripAdvanceTabs
          state={state}
          onAuthorize={handleAuthorizeModalOpen}
          onDisburse={handleDisburseModalOpen}
          onAddExpense={handleAddExpenseModalOpen}
          onLiquidate={operations.handleSelectAdvanceForLiquidation}
          onReviewVoucher={(voucher) => {
            state.setSelectedVoucherForReview(voucher);
            state.setShowReviewVoucherModal(true);
          }}
          onExecuteLiquidation={operations.handleLiquidate}
        />

        <TripAdvanceRequestModals
          state={state}
          onCreateRequest={operations.handleCreateRequest}
          onAuthorize={operations.handleAuthorize}
          onDisburse={operations.handleDisburse}
        />

        <TripAdvanceVoucherModals
          state={state}
          onCreateVoucher={operations.handleCreateVoucher}
          onReviewVoucher={operations.handleReviewVoucher}
          onCreatePreset={operations.handleCreatePreset}
        />
      </div>
    </VortexBlockShell>
  );
};
