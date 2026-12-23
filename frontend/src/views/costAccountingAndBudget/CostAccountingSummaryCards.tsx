import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CostAccountingKpiDto } from '../../types/modular-engine';

interface CostAccountingSummaryCardsProps {
  kpis: CostAccountingKpiDto | null;
}

export const CostAccountingSummaryCards: React.FC<CostAccountingSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="ACTIVE_CENTERS"
        title={t('Centros de Costo Activos')}
        value={kpis?.totalActiveCostCenters ?? 0}
        delta="Estructura Operativa"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="ANNUAL_BUDGET"
        title="Presupuesto Anual Total"
        value={`$${(kpis?.totalAnnualBudgetMxn ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        delta="Ejercicio 2026"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="BUDGET_EXECUTION"
        title={t('Ejecución Presupuestal')}
        value={`${kpis?.budgetExecutionPercentage ?? 0}%`}
        delta={`$${(kpis?.totalExecutedBudgetMxn ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })} ejercidos`}
        deltaStatus={(kpis?.budgetExecutionPercentage ?? 0) > 95 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="NET_CASH_FLOW"
        title={t('Flujo Neto Proyectado')}
        value={`$${(kpis?.netCashFlowForecastMxn ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        delta="CxC vs CxP Tesorería"
        deltaStatus={(kpis?.netCashFlowForecastMxn ?? 0) >= 0 ? 'ok' : 'crit'}
      />
      <VortexKpiCard
        code="LIQUIDITY_RATIO"
        title="Razón Corriente"
        value={`${kpis?.averageLiquidityRatio ?? 1.5}x`}
        delta="Salud Financiera"
        deltaStatus={(kpis?.averageLiquidityRatio ?? 1.5) >= 1.2 ? 'ok' : 'warn'}
      />
    </div>
  );
};
