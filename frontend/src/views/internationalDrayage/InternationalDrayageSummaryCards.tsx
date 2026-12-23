import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { InternationalDrayageDashboardDto } from '../../types/modular-engine';

interface InternationalDrayageSummaryCardsProps {
  loading: boolean;
  dashboard: InternationalDrayageDashboardDto | null;
  tripsCount: number;
  bridgeTollsCount: number;
}

export const InternationalDrayageSummaryCards: React.FC<InternationalDrayageSummaryCardsProps> = ({
  loading,
  dashboard,
  tripsCount,
  bridgeTollsCount,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="DRY-01"
        title={t('Cruces Transfer Activos')}
        value={loading ? '...' : (dashboard?.activeTripsCount ?? tripsCount).toString()}
        delta="Movimientos transfronterizos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="DRY-02"
        title={t('En Módulo / Despacho')}
        value={loading ? '...' : (dashboard?.tripsInBridgeOrCustomsCount ?? 0).toString()}
        delta="Monitoreo aduanal en vivo"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="DRY-03"
        title="Peajes de Puente (USD)"
        value={loading ? '...' : `$${(dashboard?.totalTollsPaidUsd ?? 0).toLocaleString('en-US', { minimumFractionDigits: 2 })}`}
        delta={`${bridgeTollsCount} transponders activos`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="DRY-04"
        title={t('Facturado Internacional (USD)')}
        value={loading ? '...' : `$${(dashboard?.invoicedInternationalTotalUsd ?? 0).toLocaleString('en-US', { minimumFractionDigits: 2 })}`}
        delta="Tasa 0% IVA Art. 29 LIVA"
        deltaStatus="ok"
      />
    </div>
  );
};
