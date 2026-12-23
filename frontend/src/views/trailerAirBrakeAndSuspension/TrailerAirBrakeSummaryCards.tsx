import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { TrailerAirBrakeKpisSummaryDto } from '../../types/modular-engine';

interface TrailerAirBrakeSummaryCardsProps {
  kpis: TrailerAirBrakeKpisSummaryDto | null;
}

export function TrailerAirBrakeSummaryCards({ kpis }: TrailerAirBrakeSummaryCardsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-TAB-01"
        title="Remolques en Flota"
        value={kpis?.totalActiveTrailers ?? 0}
        delta="Cajas secas, dollys y plataformas"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-TAB-02"
        title="Órdenes en Taller"
        value={kpis?.ordersInProgress ?? 0}
        delta="Servicios preventivos y correctivos"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-TAB-03"
        title={t('Cumplimiento Físico-Mecánica')}
        value={`${kpis?.nom068CompliantPercentage ?? 0}%`}
        delta="Dictamen semestral aprobado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TAB-04"
        title={t('Fugas Críticas Circuito')}
        value={kpis?.criticalAirLeaksDetected ?? 0}
        delta="Caída > 3.0 psi/min detectada"
        deltaStatus="crit"
      />
    </div>
  );
}
