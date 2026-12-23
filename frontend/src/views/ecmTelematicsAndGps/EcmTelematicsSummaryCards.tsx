import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { EcmTelematicsDashboardDto } from '../../types/modular-engine';

interface EcmTelematicsSummaryCardsProps {
  dashboard: EcmTelematicsDashboardDto | null;
  downloadsCount: number;
  replacementsCount: number;
  hardwaresCount: number;
}

export function EcmTelematicsSummaryCards({
  dashboard,
  downloadsCount,
  replacementsCount,
  hardwaresCount,
}: EcmTelematicsSummaryCardsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-7 gap-4">
      <VortexKpiCard
        code="KPI-ECM-01"
        title={t('Descargas ECM')}
        value={dashboard?.totalDownloadsThisMonth ?? downloadsCount}
        unit="mensual"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ECM-02"
        title={t('En Disputa')}
        value={dashboard?.disputedAuditsCount ?? 0}
        unit="disputas"
        deltaStatus={(dashboard?.disputedAuditsCount ?? 0) > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-ECM-03"
        title={t('Deducciones')}
        value={`$${(dashboard?.totalDeductionsApplied ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 0 })}`}
        unit="combustible"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="KPI-ECM-04"
        title={t('Frenadas Bruscas')}
        value={dashboard?.hardBrakingEventsCount ?? 0}
        unit="eventos"
        deltaStatus={(dashboard?.hardBrakingEventsCount ?? 0) > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-ECM-05"
        title={t('Exceso Velocidad')}
        value={dashboard?.speedingAlertsCount ?? 0}
        unit="alertas"
        deltaStatus={(dashboard?.speedingAlertsCount ?? 0) > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-ECM-06"
        title="Reposición Hardware"
        value={dashboard?.pendingReplacementsCount ?? replacementsCount}
        unit="pendientes"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-ECM-07"
        title={t('Módems Activos')}
        value={dashboard?.activeGpsUnitsCount ?? hardwaresCount}
        unit="enlazados"
        deltaStatus="ok"
      />
    </div>
  );
}
