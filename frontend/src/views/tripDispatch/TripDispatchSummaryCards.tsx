import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TripDispatchSummaryDto } from '../../types/modular-engine';

interface TripDispatchSummaryCardsProps {
  summary: TripDispatchSummaryDto | null;
}

export const TripDispatchSummaryCards: React.FC<TripDispatchSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-01"
        title="Total Despachos"
        value={summary?.totalDispatchesCount || 0}
        delta="En sistema"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-02"
        title="Pendiente Docs"
        value={summary?.pendingDocumentationCount || 0}
        delta="Esperando timbrado/sellos"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-03"
        title={t('Listo Despacho')}
        value={summary?.readyForDispatchCount || 0}
        delta="Con autorización"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-04"
        title={t('En Ruta Activa')}
        value={summary?.dispatchedInRouteCount || 0}
        delta="Tráfico en tiempo real"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-05"
        title="Salidas Express"
        value={summary?.expressDeparturesCount || 0}
        delta="Caseta rápida"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-06"
        title={t('Incidencias / Alert')}
        value={summary?.activeExceptionsCount || 0}
        delta="Demoras activas"
        deltaStatus="warn"
      />
    </div>
  );
};
