import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { RoutePlanningKpisDto } from '../../types/modular-engine';

interface RoutePlanningSummaryCardsProps {
  kpis: RoutePlanningKpisDto | null;
  routesCount: number;
  legsCount: number;
  commercialCount: number;
  criticalCount: number;
}

export const RoutePlanningSummaryCards: React.FC<RoutePlanningSummaryCardsProps> = ({
  kpis,
  routesCount,
  legsCount,
  commercialCount,
  criticalCount,
}) => {
  const { t } = useVortexI18n();
  const totalRoutes = kpis?.totalRoutes || routesCount;
  const totalLegs = kpis?.totalLegs || legsCount;
  const activeAgreements = kpis?.activeClientAgreements || commercialCount;
  const criticalRoutes = kpis?.criticalRoutesCount || criticalCount;

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="RUT-01"
        title="Rutas Maestras"
        value={totalRoutes}
        delta="Troncales y Shuttles"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="RUT-02"
        title="Tramos Viales"
        value={totalLegs}
        delta="Cuota y Libres"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="RUT-03"
        title={t('Convenios Clientes')}
        value={activeAgreements}
        delta="Tarifas Acordadas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="RUT-04"
        title="Rutas Críticas Seguridad"
        value={criticalRoutes}
        delta="Alta Vigilancia"
        deltaStatus={criticalRoutes > 0 ? 'warn' : 'ok'}
      />
    </div>
  );
};
