import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CommercialPricingDashboardSummaryDto } from '../../types/modular-engine';

interface CommercialAgreementsSummaryCardsProps {
  summary: CommercialPricingDashboardSummaryDto | null;
}

export const CommercialAgreementsSummaryCards: React.FC<CommercialAgreementsSummaryCardsProps> = ({
  summary,
}) => {
  const { t } = useVortexI18n();
  const avgMargin = summary?.averageProfitMarginPercentage ?? 25;
  const marginOk = avgMargin >= 15;

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="BIL-01"
        title={t('Convenios Activos')}
        value={summary ? `${summary.activeAgreements} / ${summary.totalAgreements}` : '0'}
        unit="conv"
        delta="Vigencia Anual"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="BIL-02"
        title="Rutas en Tarifario"
        value={summary?.totalRoutes ?? 0}
        unit="rutas"
        delta="Punto a punto"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="BIL-03"
        title={t('Margen Promedio')}
        value={summary ? `${summary.averageProfitMarginPercentage}%` : '25.0%'}
        unit="%"
        delta="Meta: ≥ 15.0%"
        deltaStatus={marginOk ? 'ok' : 'warn'}
      />
      <VortexKpiCard
        code="BIL-04"
        title={t('Diésel Nacional CRE')}
        value={`$${summary?.currentNationalAverageDieselPrice.toFixed(2) ?? '25.20'}`}
        unit="MXN"
        delta="FSC Indexado"
        deltaStatus="cryo"
      />
    </div>
  );
};
