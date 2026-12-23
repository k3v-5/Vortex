import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { FirstMilePickupDashboardSummaryDto } from '../../types/modular-engine';

export interface FirstMilePickupSummaryCardsProps {
  dashboard: FirstMilePickupDashboardSummaryDto | null;
}

export const FirstMilePickupSummaryCards: React.FC<FirstMilePickupSummaryCardsProps> = ({ dashboard }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-REC-01"
        title="Recolecciones Hoy"
        value={dashboard?.totalScheduledPickupsToday ?? 0}
        delta={`${dashboard?.totalActivePickupsInProgress ?? 0} en proceso / carga`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-REC-02"
        title="Peso Facturable"
        value={Number(dashboard?.totalBillableWeightHandledKg ?? 0).toLocaleString()}
        unit="kg"
        delta={`${dashboard?.totalCompletedPickupsThisMonth ?? 0} completadas`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-REC-03"
        title={t('Hubs & Manifiestos')}
        value={dashboard?.totalConsolidatedHubManifests ?? 0}
        delta="Consolidados troncales LTL"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-REC-04"
        title={t('Ingresos & Demoras')}
        value={`$${Number(dashboard?.totalPickupRevenueAmount ?? 0).toLocaleString()}`}
        delta={`$${Number(dashboard?.totalDetentionFeeAssessedAmount ?? 0).toLocaleString()} en demoras`}
        deltaStatus="warn"
      />
    </div>
  );
};
