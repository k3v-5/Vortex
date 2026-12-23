import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { RouteAuditSummaryDto } from '../../types/modular-engine';

export interface RouteOperationsSummaryCardsProps {
  kpis: RouteAuditSummaryDto | null;
}

export const RouteOperationsSummaryCards: React.FC<RouteOperationsSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-5 gap-4">
      <VortexKpiCard
        code="RUT-01"
        title="Total Rutas"
        value={kpis ? String(kpis.totalRoutes) : '0'}
        delta="Troncales y Fronterizas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="RUT-02"
        title={t('Corredores Seguros')}
        value={kpis ? String(kpis.securityCorridorsCount) : '0'}
        delta="Certificación Seguridad"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="RUT-03"
        title={t('Geocercas GPS')}
        value={kpis ? String(kpis.activeGeofencesCount) : '0'}
        delta="Polígonos Monitoreados"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="RUT-04"
        title={t('Checkpoints / Casetas')}
        value={kpis ? String(kpis.totalCheckpointsCount) : '0'}
        delta="Lectura TAG IAVE"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="RUT-05"
        title="Paraderos Blindados"
        value={kpis ? String(kpis.certifiedRestStopsCount) : '0'}
        delta="Guardia Armada + CCTV"
        deltaStatus="cryo"
      />
    </div>
  );
};
