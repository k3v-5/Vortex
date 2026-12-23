import React from 'react';
import { TripInTransitSummaryDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

export interface TripInTransitSummaryCardsProps {
  summary: TripInTransitSummaryDto | null;
}

export const TripInTransitSummaryCards: React.FC<TripInTransitSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-3">
      <VortexKpiCard
        code="TRI"
        title="Viajes en Tránsito"
        value={summary?.totalTripsInTransit ?? 0}
        delta="Activos en Ruta"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PEN"
        title={t('Modif. Pendientes')}
        value={summary?.pendingModificationsCount ?? 0}
        delta="Requieren Firma"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="AUT"
        title={t('Modif. Aplicadas')}
        value={summary?.authorizedModificationsCount ?? 0}
        delta="Sincronizadas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="AJU"
        title={t('Ajustes Horario')}
        value={summary?.scheduleAdjustmentsCount ?? 0}
        delta="Citas & Arribos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="DEM"
        title={t('Demoras > 4 hrs')}
        value={summary?.delaysOver4HoursCount ?? 0}
        delta="Críticas / SLA"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="SEL"
        title="Sellos Dispersados"
        value={summary?.activeSealsDispersedCount ?? 0}
        delta="Series ISO 17712"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="UNI"
        title="Unidades sin Viaje"
        value={summary?.unassignedUnitsCount ?? 0}
        delta="Disponibles Patio"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TOL"
        title="Tolerancia Límite"
        value={`${summary?.maxScheduleDeviationTolerated ?? 4}h`}
        delta="Política Empresarial"
        deltaStatus="warn"
      />
    </div>
  );
};
