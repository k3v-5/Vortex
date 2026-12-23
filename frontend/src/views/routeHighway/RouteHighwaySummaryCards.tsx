import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { RoutePlanningSummaryDto } from '../../types/modular-engine';

interface RouteHighwaySummaryCardsProps {
  summary: RoutePlanningSummaryDto | null;
  segmentsCount: number;
  localitiesCount: number;
  criticalCount: number;
}

export const RouteHighwaySummaryCards: React.FC<RouteHighwaySummaryCardsProps> = ({
  summary,
  segmentsCount,
  localitiesCount,
  criticalCount,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="RUT-01"
        title="Tramos Carreteros"
        value={summary ? summary.totalHighwaySegments.toString() : segmentsCount.toString()}
        delta="Catálogo activo"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="RUT-02"
        title={t('Localidades / Hubs')}
        value={summary ? summary.totalGeographicLocalities.toString() : localitiesCount.toString()}
        delta="Georreferenciados"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="RUT-03"
        title="Rutas Críticas"
        value={summary ? summary.criticalRoutesCount.toString() : criticalCount.toString()}
        delta="Alta vigilancia"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="RUT-04"
        title={t('Distancia Promedio')}
        value={summary ? `${summary.averageDistanceKm} km` : '185.0 km'}
        delta="Rendimiento diesel"
        deltaStatus="ok"
      />
    </div>
  );
};
