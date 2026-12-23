import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { YardTireDashboardSummaryDto } from '../../types/modular-engine';

interface YardTireSummaryCardsProps {
  summary: YardTireDashboardSummaryDto | null;
}

export const YardTireSummaryCards: React.FC<YardTireSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="TR-01"
        title={t('En Patio (Stock)')}
        value={summary?.totalTiresInYard ?? 0}
        delta="Racks y almacén"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TR-02"
        title={t('Montadas Activas')}
        value={summary?.totalActiveMountedTires ?? 0}
        delta="En flota rodando"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TR-03"
        title={t('Límite Desgaste')}
        value={summary?.tiresPendingDismountWarningCount ?? 0}
        delta="Alerta desmonte"
        deltaStatus={(summary?.tiresPendingDismountWarningCount ?? 0) > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="TR-04"
        title={t('En Renovado')}
        value={summary?.tiresInRetreadProcessCount ?? 0}
        delta="Cascos en planta"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="TR-05"
        title="Scrap del Mes"
        value={summary?.monthlyScrappedCount ?? 0}
        delta="Bajas definitivas"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="TR-06"
        title="Torque Cumplido"
        value={`${summary?.torqueCompliancePercentage ?? 100}%`}
        delta="Rango normativo"
        deltaStatus={(summary?.torqueCompliancePercentage ?? 100) >= 95 ? 'ok' : 'warn'}
      />
    </div>
  );
};
