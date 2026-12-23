import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { FuelDieselSummaryKpisDto } from '../../types/modular-engine';

interface FuelDieselDispatchSummaryCardsProps {
  kpis: FuelDieselSummaryKpisDto | null;
}

export const FuelDieselDispatchSummaryCards: React.FC<FuelDieselDispatchSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="DSL-01"
        title="Vales Activos"
        value={kpis?.activeVouchersCount ?? 0}
        delta="Emitidos / Autorizados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="DSL-02"
        title={t('Cargas x Conciliar')}
        value={kpis?.pendingConciliationLoadingsCount ?? 0}
        delta="Pendientes SAT/CXP"
        deltaStatus={kpis?.pendingConciliationLoadingsCount ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="DSL-03"
        title={t('Litros Mes')}
        value={`${(kpis?.totalLitersLoadedMonth ?? 0).toLocaleString()} L`}
        delta="Consumo Mensual"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="DSL-04"
        title={t('Gasto Diésel Mes')}
        value={`$${(kpis?.totalFuelExpenditureMonth ?? 0).toLocaleString(undefined, { minimumFractionDigits: 2 })}`}
        delta="Presupuesto Ejecutado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="DSL-05"
        title="Rendimiento Flota"
        value={`${kpis?.averageFleetEfficiencyKmL ?? 2.85} km/L`}
        delta={`${kpis?.ecmAnomaliesCount ?? 0} alertas ECM`}
        deltaStatus={kpis?.ecmAnomaliesCount ? 'crit' : 'ok'}
      />
    </div>
  );
};
