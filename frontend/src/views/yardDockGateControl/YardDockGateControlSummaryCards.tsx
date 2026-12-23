import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { YardControlSummaryDto } from '../../types/modular-engine';

interface Props {
  summary: YardControlSummaryDto | null;
}

export const YardDockGateControlSummaryCards: React.FC<Props> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="YRD-01"
        title="Unidades en Patio"
        value={summary ? summary.totalUnitsInYard.toString() : '0'}
        delta={`${summary ? summary.todayGateMovementsCount : 0} movs hoy`}
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="YRD-02"
        title={t('Andenes Ocupados')}
        value={summary ? `${summary.activeDocksOccupied} / ${summary.totalActiveDocks}` : '0 / 0'}
        delta={`${summary ? summary.averageDockStayMinutes : 0}m promedio`}
        deltaStatus={summary && summary.activeDocksOccupied > summary.totalActiveDocks * 0.8 ? 'warn' : 'ok'}
      />

      <VortexKpiCard
        code="YRD-03"
        title={t('Demoras Críticas')}
        value={summary ? summary.demurrageAlertsCount.toString() : '0'}
        delta="Semáforo rojo"
        deltaStatus={summary && summary.demurrageAlertsCount > 0 ? 'crit' : 'ok'}
      />

      <VortexKpiCard
        code="YRD-04"
        title="Sellos por Auditar"
        value={summary ? summary.pendingSealAuditsCount.toString() : '0'}
        delta="Auditoría SAT/CBP"
        deltaStatus={summary && summary.pendingSealAuditsCount > 0 ? 'warn' : 'ok'}
      />
    </div>
  );
};
