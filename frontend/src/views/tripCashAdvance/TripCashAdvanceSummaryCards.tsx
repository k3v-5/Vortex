import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TripCashAdvanceKpisDto } from '../../types/modular-engine';

interface TripCashAdvanceSummaryCardsProps {
  kpis: TripCashAdvanceKpisDto | null;
}

export const TripCashAdvanceSummaryCards: React.FC<TripCashAdvanceSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="CAD-01"
        title="Por Autorizar (Op)"
        value={kpis?.pendingOperatorAdvancesCount ?? 0}
        delta={`$${(kpis?.pendingOperatorAdvancesAmount ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        deltaStatus={(kpis?.pendingOperatorAdvancesCount ?? 0) > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="CAD-02"
        title={t('Lotes Dispersados')}
        value={kpis?.disbursedBatchesThisMonthCount ?? 0}
        delta="En bancos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CAD-03"
        title={t('Monto Dispersado')}
        value={`$${(kpis?.disbursedBatchesThisMonthAmount ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        delta="Mes corriente"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CAD-04"
        title="Permisionarios"
        value={kpis?.pendingVendorAdvancesCount ?? 0}
        delta={`$${(kpis?.pendingVendorAdvancesAmount ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        deltaStatus={(kpis?.pendingVendorAdvancesCount ?? 0) > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="CAD-05"
        title={t('Liquidaciones Team')}
        value={kpis?.teamDriverSettlementsPendingCount ?? 0}
        delta={`$${(kpis?.teamDriverSettlementsPendingAmount ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CAD-06"
        title="Tabuladores Fijos"
        value={kpis?.activeFixedPoliciesCount ?? 0}
        delta="Rutas tarifadas"
        deltaStatus="ok"
      />
    </div>
  );
};
