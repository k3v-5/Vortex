import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TrailerMaintenanceKpisDto } from '../../types/modular-engine';

interface TrailerMaintenanceSummaryCardsProps {
  kpis: TrailerMaintenanceKpisDto;
}

export const TrailerMaintenanceSummaryCards: React.FC<TrailerMaintenanceSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-3">
      <VortexKpiCard code="KPI-01" title="Total Equipos" value={kpis.totalTrailersAndDollys} />
      <VortexKpiCard code="KPI-02" title="Disponibles" value={kpis.availableForDispatchCount} deltaStatus="ok" />
      <VortexKpiCard code="KPI-03" title={t('En Taller')} value={kpis.inWorkshopCount} deltaStatus="warn" />
      <VortexKpiCard code="KPI-04" title="Preventivos" value={kpis.scheduledPreventiveCount} deltaStatus="cryo" />
      <VortexKpiCard code="KPI-05" title={t('Acoples Full')} value={kpis.activeFullCouplingsCount} />
      <VortexKpiCard code="KPI-06" title="Refrigerados" value={kpis.reeferUnitsCount} deltaStatus="cryo" />
      <VortexKpiCard
        code="KPI-07"
        title={t('Alarmas Frío')}
        value={kpis.activeTemperatureAlarmsCount}
        deltaStatus={kpis.activeTemperatureAlarmsCount > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-08"
        title="Cumplimiento"
        value={`${kpis.maintenanceCompliancePercentage}%`}
        deltaStatus="ok"
      />
    </div>
  );
};
