import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { ItAssetsKpisDto } from '../../types/modular-engine';

interface ItAssetsSummaryCardsProps {
  kpis: ItAssetsKpisDto | null;
}

export const ItAssetsSummaryCards: React.FC<ItAssetsSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-IT-01"
        title={t('Equipos de Cómputo')}
        value={kpis?.totalComputerAssets ?? 0}
        delta="En inventario"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-IT-02"
        title={t('Asignaciones Activas')}
        value={kpis?.totalActiveAssignments ?? 0}
        delta="En resguardo"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-IT-03"
        title="Periféricos en Stock"
        value={kpis?.totalAccessoriesInStock ?? 0}
        delta="Disponibles"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-IT-04"
        title="Telemetría en Flota"
        value={kpis?.totalVehicleTechInstalled ?? 0}
        delta="Sensores GPS / Cam"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-IT-05"
        title="Valor Activos TI"
        value={`$${((kpis?.totalAssetsCommercialValueMxn ?? 0) / 1000).toFixed(1)}k`}
        delta="Inversión total"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-IT-06"
        title="Tokens Activos"
        value={kpis?.totalActiveSecurityTokens ?? 0}
        delta="HMAC Auditoría"
        deltaStatus="cryo"
      />
    </div>
  );
};
