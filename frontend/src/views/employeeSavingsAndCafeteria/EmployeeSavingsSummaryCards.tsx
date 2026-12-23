import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { SavingsMetrics } from './employeeSavingsAndCafeteriaTypes';

interface EmployeeSavingsSummaryCardsProps {
  metrics: SavingsMetrics;
}

export const EmployeeSavingsSummaryCards: React.FC<EmployeeSavingsSummaryCardsProps> = ({ metrics }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-ESC-01"
        title={t('Fondo Total Ahorrado')}
        value={`$${metrics.totalSavingsFund.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="Matching patronal"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ESC-02"
        title={t('Cartera de Préstamos')}
        value={`$${metrics.totalLoansOutstanding.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit={`${metrics.activeLoansCount} créditos`}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-ESC-03"
        title="Tickets Consumidos"
        value={metrics.totalMealTicketsUsed}
        unit="Validación QR"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ESC-04"
        title="Subsidio Comedor Empresa"
        value={`$${metrics.totalCafeteriaSubsidies.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="Exento SBC IMSS"
        deltaStatus="ok"
      />
    </div>
  );
};
