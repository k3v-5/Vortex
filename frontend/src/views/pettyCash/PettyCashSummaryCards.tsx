import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { PettyCashDashboardSummaryDto } from '../../types/modular-engine';
import { formatCurrency } from './pettyCashColumns';

interface PettyCashSummaryCardsProps {
  summary: PettyCashDashboardSummaryDto | null;
}

export const PettyCashSummaryCards: React.FC<PettyCashSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4 mb-6">
      <VortexKpiCard
        code="PC-01"
        title={t('Fondos Activos')}
        value={summary?.totalActiveFunds || 0}
        unit="fondos"
      />
      <VortexKpiCard
        code="PC-02"
        title={t('Límite Asignado Total')}
        value={formatCurrency(summary?.totalAssignedLimitFunds || 0)}
      />
      <VortexKpiCard
        code="PC-03"
        title="Saldo Físico Disponible"
        value={formatCurrency(summary?.totalCurrentPhysicalCash || 0)}
      />
      <VortexKpiCard
        code="PC-04"
        title={t('En Reposición')}
        value={formatCurrency(summary?.totalPendingReplenishments || 0)}
      />
      <VortexKpiCard
        code="PC-05"
        title={t('Gastos del Mes')}
        value={formatCurrency(summary?.totalMonthlyExpensesAmount || 0)}
      />
      <VortexKpiCard
        code="PC-06"
        title="Salud de Fondos"
        value={summary?.fundHealthIndexPercentage || 100}
        unit="%"
      />
    </div>
  );
};
