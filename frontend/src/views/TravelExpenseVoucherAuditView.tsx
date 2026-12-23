import React, { useEffect } from 'react';
import { RefreshCw, Plus } from 'lucide-react';
import {
  VortexButton,
  VortexSpinner,
  VortexErrorState,
  VortexBlockShell, useVortexI18n,
} from '../components/vortex';
import { getActiveCompanyId } from '../api/client';
import { useAuth } from '../contexts/AuthContext';
import { useTravelExpenseVoucherAuditState } from './travelExpenseVoucherAudit/useTravelExpenseVoucherAuditState';
import { useTravelExpenseVoucherAuditOperations } from './travelExpenseVoucherAudit/useTravelExpenseVoucherAuditOperations';
import { TravelExpenseVoucherAuditSummaryCards } from './travelExpenseVoucherAudit/TravelExpenseVoucherAuditSummaryCards';
import { TravelExpenseVoucherAuditTabs } from './travelExpenseVoucherAudit/TravelExpenseVoucherAuditTabs';
import { TravelExpenseVoucherAuditModals } from './travelExpenseVoucherAudit/TravelExpenseVoucherAuditModals';
import { TravelExpenseVoucherAuditDetailModal } from './travelExpenseVoucherAudit/TravelExpenseVoucherAuditDetailModal';
import { TravelExpenseVoucherAuditBatchAndExtraModals } from './travelExpenseVoucherAudit/TravelExpenseVoucherAuditBatchAndExtraModals';
import {
  ExpenseVoucherAuditDetailDto,
  ExtraordinaryExpenseAuthorizationDto,
} from '../types/modular-engine';

export interface TravelExpenseVoucherAuditViewProps {
  companyId?: number;
}

export const TravelExpenseVoucherAuditView: React.FC<TravelExpenseVoucherAuditViewProps> = ({
  companyId = getActiveCompanyId(),
}) => {
  const { t } = useVortexI18n();
  const activeCompanyId = companyId || getActiveCompanyId() || 1;
  const { user } = useAuth();
  const actorId = user?.id || 0;
  const actorName = user?.fullName || user?.username || '';

  const state = useTravelExpenseVoucherAuditState();
  const operations = useTravelExpenseVoucherAuditOperations(state, actorId, actorName);

  useEffect(() => {
    operations.loadData();
  }, [activeCompanyId]);

  const handleOpenAuditDetail = (d: ExpenseVoucherAuditDetailDto) => {
    state.setSelectedDetailForAudit(d);
    state.setAuditDetailForm({
      isApprovedByImmediateBoss: true,
      isApprovedByAccounting: d.status === 'AUDITADO_CONTABILIDAD',
      authorizedAmount: d.authorizedAmount || d.netTotalAmount,
      auditorName: actorName,
      notes: d.notes || '',
    });
    state.setIsAuditDetailModalOpen(true);
  };

  const handleOpenAuthorizeExtraordinary = (ex: ExtraordinaryExpenseAuthorizationDto) => {
    state.setSelectedExtraordinaryForAuth(ex);
    state.setAuthExtraForm({
      isApproved: true,
      approvedAmount: ex.amountRequested,
      authorizedBy: actorName,
      notes: '',
    });
    state.setIsAuthorizeExtraModalOpen(true);
  };

  if (state.isLoading && state.headers.length === 0) {
    return (
      <div className="flex flex-col items-center justify-center p-12">
        <VortexSpinner size="lg" />
        <span className="mt-4 text-sm text-[var(--vtx-textSecondary)]">
          Cargando mesa de control de viáticos y auditoría contable...
        </span>
      </div>
    );
  }

  if (state.errorMessage && state.headers.length === 0) {
    return (
      <div className="p-6">
        <VortexErrorState
          title={t('Error en Auditoría de Viáticos')}
          message={state.errorMessage}
          onRetry={operations.loadData}
        />
      </div>
    );
  }

  return (
    <VortexBlockShell
      blockId="blk-travelexpensevoucheraudit"
      code="TRZ-09"
      title={t('Comprobación y Auditoría de Viáticos')}
      subtitle="Tesorería y Nómina · Anticipos de Viaje, Validación Fiscal CFDI SAT, Anexos Digitales y Reembolsos"
      businessRulesKey="Treasury.TravelExpenseVoucherAudit"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-3">
          <VortexButton
            variant="ghost"
            icon={RefreshCw}
            onClick={operations.loadData}
            loading={state.isLoading} disabled={state.isLoading}
          >
            {state.isLoading ? 'Actualizando...' : 'Actualizar'}
          </VortexButton>
          <VortexButton
            variant="primary"
            icon={Plus}
            onClick={() => state.setIsNewVoucherModalOpen(true)}
          >
            Nueva Solicitud Viáticos
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-6">
        {state.errorMessage && (
          <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg text-[var(--vtx-semanticCritText)] text-xs">
            {state.errorMessage}
          </div>
        )}

        <TravelExpenseVoucherAuditSummaryCards kpis={state.kpis} />

        <TravelExpenseVoucherAuditTabs
          state={state}
          onAuditDetail={handleOpenAuditDetail}
          onAuthorizeExtraordinary={handleOpenAuthorizeExtraordinary}
          onAuthorizeVoucher={operations.handleAuthorizeVoucher}
          onFinalizeVerification={operations.handleFinalizeVerification}
          onLoadAttachments={operations.loadAttachments}
        />

        <TravelExpenseVoucherAuditModals
          state={state}
          onCreateVoucher={operations.handleCreateVoucher}
          onAddDetail={operations.handleAddDetail}
        />

        <TravelExpenseVoucherAuditDetailModal
          state={state}
          onAuditDetailSubmit={operations.handleAuditDetailSubmit}
        />

        <TravelExpenseVoucherAuditBatchAndExtraModals
          state={state}
          onUploadAttachment={operations.handleUploadAttachment}
          onConsolidateBatch={operations.handleConsolidateBatch}
          onCreateExtraordinary={operations.handleCreateExtraordinary}
          onAuthorizeExtraordinarySubmit={operations.handleAuthorizeExtraordinarySubmit}
        />
      </div>
    </VortexBlockShell>
  );
};
export default TravelExpenseVoucherAuditView;
