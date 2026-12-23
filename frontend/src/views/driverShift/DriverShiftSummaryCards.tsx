import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { DriverAvailabilityKpis } from '../../types/modular-engine';

interface DriverShiftSummaryCardsProps {
  kpis: DriverAvailabilityKpis;
}

export const DriverShiftSummaryCards: React.FC<DriverShiftSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-3 mb-6">
      <VortexKpiCard
        code="KPI-DSA-01"
        title="Disponibles"
        value={kpis.totalDriversAvailable}
        unit="listos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-DSA-02"
        title={t('En Tránsito')}
        value={kpis.driversInTransit}
        unit="en ruta"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-DSA-03"
        title={t('En Descanso')}
        value={kpis.driversInRest}
        unit="recuperación"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-DSA-04"
        title={t('Ausencias / Médicas')}
        value={kpis.driversWithAbsence}
        unit="incapacidades"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="KPI-DSA-05"
        title={t('Células Activas')}
        value={kpis.activeWorkCells}
        unit="despacho"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-DSA-06"
        title={t('Infracciones Fatiga')}
        value={kpis.nom087ViolationsCount}
        unit="Horas de Servicio"
        deltaStatus={kpis.nom087ViolationsCount > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-DSA-07"
        title="Retén de Guardia"
        value={kpis.onCallGuardsAvailable}
        unit="postureros"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-DSA-08"
        title={t('% Cumplimiento')}
        value={kpis.complianceRatePercentage}
        unit="%"
        deltaStatus="ok"
      />
    </div>
  );
};
