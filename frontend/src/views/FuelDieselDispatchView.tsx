import React, { useEffect } from 'react';
import { RefreshCw, Plus } from 'lucide-react';
import { useAuth } from '../contexts/AuthContext';
import {
  VortexBlockShell,
  VortexButton,
  VortexSpinner,
  VortexErrorState,
 useVortexI18n, } from '../components/vortex';
import {
  useFuelDieselDispatchState,
  useFuelDieselDispatchOperations,
  FuelDieselDispatchSummaryCards,
  FuelDieselDispatchTabs,
  FuelDieselDispatchVoucherModals,
  FuelDieselDispatchLoadingModal,
  FuelDieselDispatchStationAndAgreementModals,
  FuelDieselDispatchConciliationAndEcmModals,
} from './fuelDieselDispatch';

export interface FuelDieselDispatchViewProps {
  companyId?: number;
}

export const FuelDieselDispatchView: React.FC<FuelDieselDispatchViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const { user } = useAuth();
  const state = useFuelDieselDispatchState(companyId);
  const ops = useFuelDieselDispatchOperations(state, user?.fullName || user?.username);

  useEffect(() => {
    ops.loadData();
  }, [ops.loadData]);

  if (state.isLoading && state.vouchers.length === 0) {
    return (
      <div className="flex flex-col items-center justify-center p-12">
        <VortexSpinner size="lg" />
        <span className="mt-4 text-sm text-[var(--vtx-textSecondary)]">
          Cargando gestión integral de combustible y telemetría ECM...
        </span>
      </div>
    );
  }

  if (state.errorMessage && state.vouchers.length === 0) {
    return (
      <div className="p-6">
        <VortexErrorState
          title={t('Error en Combustible Diésel')}
          message={state.errorMessage}
          onRetry={ops.loadData}
        />
      </div>
    );
  }

  return (
    <VortexBlockShell
      blockId="blk-fueldieseldispatch"
      code="FLT-12"
      title={t('Despacho de Diésel y Telemetría en Ruta')}
      subtitle="Operaciones de Flota · Emisión de Vales de Diésel, Paradores con Convenio, Conciliación Fiscal CFDI 4.0 y Discrepancias de Telemetría ECM"
      businessRulesKey="Fleet.FuelDieselDispatch"
      showBusinessRules={true}
      headerExtra={
        <div className="flex flex-wrap items-center gap-2">
          <VortexButton
            variant="secondary"
            size="sm"
            icon={RefreshCw}
            onClick={ops.loadData}
            loading={state.isLoading}
          >
            
            {t('Actualizar')}
          </VortexButton>
          <VortexButton
            variant="primary"
            size="sm"
            icon={Plus}
            onClick={() => state.setIsNewVoucherModalOpen(true)}
          >
            Emitir Vale Diésel
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-4">
        {state.errorMessage && (
          <div className="p-3 bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] rounded-lg text-[var(--vtx-semanticCritText)] text-xs flex justify-between items-center">
            <span>{state.errorMessage}</span>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setErrorMessage(null)}>
              ✕
            </VortexButton>
          </div>
        )}

        {state.successMessage && (
          <div className="p-3 bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] rounded-lg text-[var(--vtx-semanticOkText)] text-xs flex justify-between items-center">
            <span>{state.successMessage}</span>
            <VortexButton variant="ghost" size="xs" onClick={() => state.setSuccessMessage(null)}>
              ✕
            </VortexButton>
          </div>
        )}

        <FuelDieselDispatchSummaryCards kpis={state.kpis} />

        <FuelDieselDispatchTabs
          state={state}
          onAuthorizeVoucher={(v) => {
            state.setSelectedVoucherForAuth(v);
            state.setAuthVoucherForm({
              voucherId: v.id,
              approvedLiters: v.requestedLiters,
              authorizedBy: user?.fullName || user?.username || '',
              notes: '',
            });
            state.setIsAuthVoucherModalOpen(true);
          }}
          onCancelVoucher={ops.handleCancelVoucher}
          onConciliateLoading={(l) => {
            state.setSelectedLoadingForConciliation(l);
            state.setConciliationForm({
              fuelLoadingEventId: l.id,
              supplierInvoiceFolio: '',
              fiscalUuid: '',
              supplierRfc: '',
              invoiceDateUtc: new Date().toISOString(),
              invoicedLiters: l.litersLoaded,
              invoicedAmount: l.totalCost,
              conciliatedBy: user?.fullName || user?.username || '',
              observations: '',
            });
            state.setIsConciliateModalOpen(true);
          }}
          onPassToCxp={ops.handlePassToCxp}
        />

        <FuelDieselDispatchVoucherModals state={state} ops={ops} />
        <FuelDieselDispatchLoadingModal state={state} ops={ops} />
        <FuelDieselDispatchStationAndAgreementModals state={state} ops={ops} />
        <FuelDieselDispatchConciliationAndEcmModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};

export default FuelDieselDispatchView;
