import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { VehicleTireManagementSummaryDto } from '../../types/modular-engine';

export interface TireManagementSummaryCardsProps {
  summary: VehicleTireManagementSummaryDto | null;
}

export const TireManagementSummaryCards = ({ summary }: TireManagementSummaryCardsProps) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-3">
      <VortexKpiCard
        code="KPI-TRM-01"
        title="Total Flota"
        value={summary.totalActiveTiresCount}
        delta="activos auditados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRM-02"
        title="Montadas"
        value={summary.tiresMountedCount}
        delta="rodando en ruta"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRM-03"
        title="Stock Patio"
        value={summary.tiresInStockYardCount}
        delta="disponibles almacén"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRM-04"
        title={t('En Renovado')}
        value={summary.tiresInRetreadProcessCount}
        delta="plantas Bandag/MRT"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRM-05"
        title={t('Desgaste Crítico')}
        value={summary.criticalWearTiresCount}
        delta="≤ 4.0 mm retiro"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="KPI-TRM-06"
        title={t('Alerta Desgaste')}
        value={summary.warningWearTiresCount}
        delta="4.1 - 5.5 mm rotar"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-TRM-07"
        title="Profundidad Prom."
        value={summary.fleetAverageTreadDepthMm.toFixed(1)}
        unit="mm"
        delta="dibujo promedio"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRM-08"
        title={t('Costo x Km (CPK)')}
        value={`$${summary.fleetAverageCostPerKm.toFixed(4)}`}
        delta="MXN / kilómetro"
        deltaStatus="ok"
      />
    </div>
  );
};
