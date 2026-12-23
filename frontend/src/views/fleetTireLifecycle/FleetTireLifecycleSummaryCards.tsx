import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { FleetTireSummaryDto } from '../../types/modular-engine';

export interface FleetTireLifecycleSummaryCardsProps {
  summary: FleetTireSummaryDto | null;
}

export function FleetTireLifecycleSummaryCards({ summary }: FleetTireLifecycleSummaryCardsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="LL-01"
        title="Total en Inventario"
        value={summary?.totalTiresInInventory ?? 0}
        unit="neumáticos"
        delta="En almacén, nuevas o renovadas"
        deltaStatus="ok"
        spark={[12, 14, 15, 18, 16, 20, summary?.totalTiresInInventory ?? 0]}
      />
      <VortexKpiCard
        code="LL-02"
        title={t('Neumáticos en Rodado')}
        value={summary?.totalMountedOnUnits ?? 0}
        unit="montados"
        delta="Activos en tractocamiones y remolques"
        deltaStatus="ok"
        spark={[30, 32, 34, 34, 35, 36, summary?.totalMountedOnUnits ?? 0]}
      />
      <VortexKpiCard
        code="LL-03"
        title="Semáforo Físico-Mecánica"
        value={`${summary?.tiresInRedCritical ?? 0} Crít / ${summary?.tiresInYellowWarning ?? 0} Prev`}
        unit={`${summary?.averageFleetTreadDepthMm ?? 0} mm prom`}
        delta={
          summary && summary.tiresInRedCritical > 0
            ? 'Inspección urgente requerida'
            : 'Nivel de desgaste seguro'
        }
        deltaStatus={
          summary && summary.tiresInRedCritical > 0
            ? 'crit'
            : summary && summary.tiresInYellowWarning > 0
            ? 'warn'
            : 'ok'
        }
        spark={[5, 4, 3, 4, 3, 2, summary?.tiresInRedCritical ?? 0]}
      />
      <VortexKpiCard
        code="LL-04"
        title={t('En Proceso de Renovado')}
        value={summary?.totalInRetreadProcess ?? 0}
        unit="cascos"
        delta={`${summary?.totalScrappedLifetime ?? 0} cascos desechados históricamente`}
        deltaStatus="cryo"
        spark={[1, 2, 2, 3, 2, 1, summary?.totalInRetreadProcess ?? 0]}
      />
    </div>
  );
}
