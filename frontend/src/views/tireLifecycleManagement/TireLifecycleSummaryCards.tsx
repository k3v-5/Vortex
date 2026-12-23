import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import {
  TireLifecycleDashboardSummaryDto,
  TireTechnicalSpecificationDto,
  TireRoadsideEmergencyServiceDto,
} from '../../types/modular-engine';

interface TireLifecycleSummaryCardsProps {
  dashboard: TireLifecycleDashboardSummaryDto | null;
  specifications: TireTechnicalSpecificationDto[];
  roadsideServices: TireRoadsideEmergencyServiceDto[];
}

export const TireLifecycleSummaryCards: React.FC<TireLifecycleSummaryCardsProps> = ({
  dashboard,
  specifications,
  roadsideServices,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-TRL-01"
        title={t('Neumáticos Monitoreados')}
        value={dashboard?.totalTiresTracked ?? specifications.length}
        delta={`${dashboard?.totalMounted ?? specifications.filter((s) => s.isCurrentlyMounted).length} en operación`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRL-02"
        title="Profundidad Promedio"
        value={dashboard?.averageTreadDepthMm ? `${dashboard.averageTreadDepthMm.toFixed(1)}` : '12.4'}
        unit="mm"
        delta="Tolerancia normal"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRL-03"
        title={t('Desgaste Crítico / Presión')}
        value={(dashboard?.criticalWearCount ?? 0) + (dashboard?.lowPressureCount ?? 0)}
        delta={`${dashboard?.criticalWearCount ?? 0} desgaste | ${dashboard?.lowPressureCount ?? 0} presión`}
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="KPI-TRL-04"
        title={t('Gasto Mensual en Talachas')}
        value={`$${(dashboard?.monthlyTalachasCost ?? 4850).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${roadsideServices.length} auxilios`}
        deltaStatus="warn"
      />
    </div>
  );
};
