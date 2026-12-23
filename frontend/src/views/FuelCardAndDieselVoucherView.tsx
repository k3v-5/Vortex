import React, { useEffect } from 'react';
import { RefreshCw } from 'lucide-react';
import { VortexBlockShell, VortexButton, useVortexI18n } from '../components/vortex';
import {
  useFuelCardAndDieselVoucherState,
  useFuelCardAndDieselVoucherOperations,
  FuelCardAndDieselVoucherSummaryCards,
  FuelCardAndDieselVoucherTabs,
  FuelCardAndDieselVoucherModals,
  FuelCardAndDieselCardAndManeuverModals,
} from './fuelCardAndDieselVoucher';

interface FuelCardAndDieselVoucherViewProps {
  companyId?: number;
}

export const FuelCardAndDieselVoucherView: React.FC<FuelCardAndDieselVoucherViewProps> = ({ companyId }) => {
  const { t } = useVortexI18n();
  const state = useFuelCardAndDieselVoucherState(companyId);
  const ops = useFuelCardAndDieselVoucherOperations(state);

  useEffect(() => {
    ops.loadData();
  }, [ops.loadData]);

  return (
    <VortexBlockShell
      blockId="blk-fuel-card-and-diesel-voucher"
      code="FLT-11"
      title="Tarjetas Electrónicas de Combustible y Vales de Diésel"
      subtitle={t('Gestión de Monederos Electrónicos, Emisión de Vales de Diésel/Urea, Maniobras y Conciliación Fiscal')}
      businessRulesKey="Fuel.FuelCardAndDieselVoucher"
      showBusinessRules={true}
      headerExtra={
        <div className="flex items-center gap-2">
          <VortexButton
            onClick={ops.loadData}
            loading={state.loading}
            variant="secondary"
            size="sm"
            icon={RefreshCw}
          >
            
            {t('Actualizar')}
          </VortexButton>
        </div>
      }
    >
      <div className="p-4 space-y-4">
        {state.error && (
          <div className="p-3 rounded-lg text-xs font-semibold flex items-center justify-between shadow-sm bg-[var(--vtx-semanticCritBg)] border border-[var(--vtx-semanticCritBorder)] text-[var(--vtx-semanticCritText)]">
            <span>{state.error}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setError(null)}
            >
              ✕
            </VortexButton>
          </div>
        )}

        {state.successMessage && (
          <div className="p-3 rounded-lg text-xs font-semibold flex items-center justify-between shadow-sm bg-[var(--vtx-semanticOkBg)] border border-[var(--vtx-semanticOkBorder)] text-[var(--vtx-semanticOkText)]">
            <span>{state.successMessage}</span>
            <VortexButton
              variant="ghost"
              size="xs"
              onClick={() => state.setSuccessMessage(null)}
            >
              ✕
            </VortexButton>
          </div>
        )}

        <FuelCardAndDieselVoucherSummaryCards summary={state.summary} />

        <FuelCardAndDieselVoucherTabs state={state} ops={ops} />

        <FuelCardAndDieselVoucherModals state={state} ops={ops} />

        <FuelCardAndDieselCardAndManeuverModals state={state} ops={ops} />
      </div>
    </VortexBlockShell>
  );
};

export default FuelCardAndDieselVoucherView;
