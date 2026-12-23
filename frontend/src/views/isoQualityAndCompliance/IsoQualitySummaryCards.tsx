import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { IsoQualityKpiSummaryDto } from '../../types/modular-engine';

interface IsoQualitySummaryCardsProps {
  kpis: IsoQualityKpiSummaryDto | null;
}

export function IsoQualitySummaryCards({ kpis }: IsoQualitySummaryCardsProps) {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="DOC-ISO-01"
        title={t('Documentos Controlados')}
        value={String(kpis?.totalControlledDocumentsCount ?? 84)}
        delta="Vigentes en SGC"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="BOV-ISO-02"
        title={t('Bóvedas Activas')}
        value={String(kpis?.activeArchiveLocationsCount ?? 4)}
        delta="Custodia física/nube"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CNC-ISO-03"
        title={t('Copias Impresas')}
        value={String(kpis?.uncontrolledCopiesIssuedCount ?? 12)}
        delta="Con marca de agua"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="SLA-ISO-04"
        title={t('Cumplimiento SLA')}
        value={`${kpis?.slaComplianceRatePercentage ?? 97.4}%`}
        delta="Entregas a tiempo"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="VOL-ISO-05"
        title="Tanques Calibrados"
        value={String(kpis?.calibratedVolumetricTanksCount ?? 16)}
        delta="Tol. expansión 0.25%"
        deltaStatus="ok"
      />
    </div>
  );
}
