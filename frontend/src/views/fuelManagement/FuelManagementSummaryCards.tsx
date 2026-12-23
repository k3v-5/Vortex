import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { FuelManagementSummaryDto } from '../../types/modular-engine';

interface FuelManagementSummaryCardsProps {
  summary: FuelManagementSummaryDto | null;
}

export const FuelManagementSummaryCards: React.FC<FuelManagementSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="FUL-TNK-INV"
        title={t('Inventario en Tanques')}
        value={`${summary.totalStoredVolumeLiters.toLocaleString()} L`}
        delta={`de ${summary.totalStorageCapacityLiters.toLocaleString()} L (${((summary.totalStoredVolumeLiters / (summary.totalStorageCapacityLiters || 1)) * 100).toFixed(1)}% capacidad)`}
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="FUL-EFF-AVG"
        title="Rendimiento Promedio"
        value={`${summary.averageFleetEfficiencyKmpl} km/l`}
        delta="Auditoría telemática ECM CAN Bus"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="FUL-REF-MTH"
        title="Recepciones del Mes"
        value={`${summary.refillVolumeLiters.toLocaleString()} L`}
        delta={`${summary.refillsThisMonthCount} pipas descargadas`}
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="FUL-TNK-BLK"
        title="Tanques Bloqueados"
        value={summary.blockedTanksCount}
        delta={summary.blockedTanksCount > 0 ? 'Alerta agua en fondo' : 'Todos operativos'}
        deltaStatus={summary.blockedTanksCount > 0 ? 'crit' : 'ok'}
      />
    </div>
  );
};
