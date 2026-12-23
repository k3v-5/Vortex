import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TripAdvanceDashboardSummaryDto } from '../../types/modular-engine';

interface TripAdvanceSummaryCardsProps {
  summary: TripAdvanceDashboardSummaryDto | null;
}

export const TripAdvanceSummaryCards: React.FC<TripAdvanceSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="ANT-01"
        title={t('Anticipos Activos')}
        value={summary?.activeAdvancesCount ?? 0}
        delta="En curso / despacho"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="ANT-02"
        title="Total Dispersado"
        value={`$${(summary?.totalDisbursedMonthAmount ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        delta="Mes corriente"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="ANT-03"
        title="Total Comprobado"
        value={`$${(summary?.totalVouchedMonthAmount ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        delta="CFDI + Notas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="ANT-04"
        title="Por Comprobar"
        value={`$${(summary?.pendingVouchersAmount ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        delta="Saldo en tránsito"
        deltaStatus={summary?.pendingVouchersAmount ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="ANT-05"
        title={t('Comprobación Vencida')}
        value={summary?.overdueVouchersCount ?? 0}
        delta="> 7 días sin comprobar"
        deltaStatus={(summary?.overdueVouchersCount ?? 0) > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="ANT-06"
        title={t('Doble Autorización')}
        value={summary?.dualAuthorizationsPendingCount ?? 0}
        delta="Pendiente 2do nivel"
        deltaStatus={(summary?.dualAuthorizationsPendingCount ?? 0) > 0 ? 'warn' : 'ok'}
      />
    </div>
  );
};
