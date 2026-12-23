import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TollAndTagDashboardSummaryDto } from '../../types/modular-engine';

interface TollBoothsAndTagsSummaryCardsProps {
  dashboard: TollAndTagDashboardSummaryDto;
}

export const TollBoothsAndTagsSummaryCards: React.FC<TollBoothsAndTagsSummaryCardsProps> = ({ dashboard }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-TBT-01"
        title={t('Casetas Activas')}
        value={dashboard.totalActiveBooths}
        unit="plazas"
        delta="Plazas de cobro en red"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TBT-02"
        title="Tags Activos"
        value={dashboard.totalActiveTags}
        unit="tags"
        delta="IAVE / TeleVía asignados"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TBT-03"
        title={t('Cruces Hoy')}
        value={dashboard.totalCrossesToday}
        unit="cruces"
        delta="Lecturas en carriles"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TBT-04"
        title="Peaje Hoy ($)"
        value={`$${dashboard.totalTollAmountToday.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Monto debitado acumulado"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-TBT-05"
        title="Por Conciliar"
        value={dashboard.pendingReconciliationCount}
        unit="cruces"
        delta="Sin match a orden de viaje"
        deltaStatus={dashboard.pendingReconciliationCount > 0 ? 'warn' : 'ok'}
      />

      <VortexKpiCard
        code="KPI-TBT-06"
        title={t('En Disputa')}
        value={dashboard.offRouteOrDisputedCount}
        unit="alertas"
        delta={`$${dashboard.totalDisputedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        deltaStatus={dashboard.offRouteOrDisputedCount > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
};
