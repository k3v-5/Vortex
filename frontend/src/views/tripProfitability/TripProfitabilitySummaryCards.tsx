import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TripCostsSummaryDto } from '../../types/modular-engine';

interface Props {
  summary: TripCostsSummaryDto | null;
}

export const TripProfitabilitySummaryCards: React.FC<Props> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-TRIP-TOTAL"
        title="Viajes Analizados"
        value={summary?.totalTripsAnalyzed ?? 0}
      />
      <VortexKpiCard
        code="KPI-TRIP-NOTARIF"
        title="Sin Tarifa / Pendiente"
        value={summary?.tripsPendingTariff ?? 0}
        deltaStatus={summary?.tripsPendingTariff ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-TRIP-CLOSED"
        title={t('Cierres Operativos')}
        value={summary?.closedTrips ?? 0}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRIP-AVGMGN"
        title={t('Margen Promedio')}
        value={`$${(summary?.averageContributionMargin ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`}
      />
      <VortexKpiCard
        code="KPI-TRIP-NETPCT"
        title={t('% Margen Neto')}
        value={`${(summary?.averageNetMarginPercentage ?? 0).toFixed(1)}%`}
      />
      <VortexKpiCard
        code="KPI-TRIP-PROFIT"
        title="Utilidad Neta Total"
        value={`$${(summary?.totalNetProfit ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`}
      />
    </div>
  );
};
