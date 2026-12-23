import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { FixedAssetsSummaryDto } from '../../types/modular-engine';

interface FixedAssetsTrackingSummaryCardsProps {
  summary: FixedAssetsSummaryDto | null;
}

export function FixedAssetsTrackingSummaryCards({
  summary,
}: FixedAssetsTrackingSummaryCardsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="AST-01"
        title={t('Activos Capitalizados')}
        value={String(summary?.totalAssets ?? 0)}
        delta="+6%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="AST-02"
        title={t('Flota Motriz Activa')}
        value={String(summary?.activeMotorizedUnits ?? 0)}
        delta="+4%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="AST-03"
        title="Telemetría GPS Activa"
        value={String(summary?.inServiceTelematicsGps ?? 0)}
        delta="99.2%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="AST-04"
        title="Valor Capitalizado Total"
        value={
          summary
            ? `$${(summary.totalCapitalizedValueMxn / 1000000).toFixed(1)}M`
            : '$0'
        }
        delta="+11%"
        deltaStatus="ok"
      />
    </div>
  );
}
