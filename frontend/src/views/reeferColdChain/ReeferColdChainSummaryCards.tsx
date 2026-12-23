import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { ReeferColdChainDashboardSummaryDto } from '../../types/modular-engine';

interface ReeferColdChainSummaryCardsProps {
  summary: ReeferColdChainDashboardSummaryDto | null;
}

export const ReeferColdChainSummaryCards: React.FC<ReeferColdChainSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-7 gap-4">
      <VortexKpiCard
        code="TRIP"
        title="Viajes en Frío"
        value={summary?.activeReeferTripsCount ?? 0}
        delta="Activos en tránsito"
      />
      <VortexKpiCard
        code="REFR"
        title="Termógrafos"
        value={summary?.monitoredReefersCount ?? 0}
        delta="Transmitiendo AVL"
      />
      <VortexKpiCard
        code="EXCR"
        title="Excursiones"
        value={summary?.activeThermalExcursionsCount ?? 0}
        delta="Fuera de consigna"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="TEMP"
        title="Temp Media"
        value={summary?.averageFleetTemperatureCelsius ?? 0}
        unit="°C"
        delta="Sonda de retorno"
      />
      <VortexKpiCard
        code="DIES"
        title={t('Diésel Thermo')}
        value={summary?.totalReeferFuelLoadedMonthLiters ?? 0}
        unit="L"
        delta="Cargados en el mes"
      />
      <VortexKpiCard
        code="LOSS"
        title="Penalizaciones"
        value={`$${summary?.totalFuelEfficiencyLossPenaltyAmount ?? 0}`}
        delta="Sobreconsumo diésel"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="PREC"
        title="Pre-Enfriados"
        value={summary?.certifiedPreCoolingsTodayCount ?? 0}
        delta="Certificados patio"
      />
    </div>
  );
};
