import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { YardOperationsDashboardSummaryDto } from '../../types/modular-engine';

interface YardBaySummaryCardsProps {
  summary: YardOperationsDashboardSummaryDto | null;
}

export const YardBaySummaryCards: React.FC<YardBaySummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="YRD-TOT"
        title="Total Patios"
        value={summary?.totalYards ?? 0}
        delta="Terminales logísticas"
      />

      <VortexKpiCard
        code="YRD-CAP"
        title={t('Capacidad Total')}
        value={summary?.totalBaysAndSlots ?? 0}
        delta="Bahías y cajones físicos"
      />

      <VortexKpiCard
        code="YRD-OCC"
        title="Ocupación"
        value={`${summary?.overallOccupancyRatePercentage?.toFixed(1) ?? '0.0'}%`}
        delta={`${summary?.occupiedSlots ?? 0} ocupados / ${summary?.availableSlots ?? 0} disp.`}
      />

      <VortexKpiCard
        code="YRD-DWL"
        title="Sobre-Estadía"
        value={summary?.slotsWithExceededDwellTime ?? 0}
        delta="Bahías con dwell excedido"
        deltaStatus={(summary?.slotsWithExceededDwellTime ?? 0) > 0 ? 'crit' : 'ok'}
      />

      <VortexKpiCard
        code="YRD-MOV"
        title={t('Maniobras Activas')}
        value={summary?.activeMovementsCount ?? 0}
        delta={`${summary?.completedMovementsToday ?? 0} concluidas hoy`}
      />

      <VortexKpiCard
        code="YRD-GAT"
        title={t('Caseta Accesos')}
        value={summary?.gateAccessesToday ?? 0}
        delta="Check-in / Check-out hoy"
      />
    </div>
  );
};
