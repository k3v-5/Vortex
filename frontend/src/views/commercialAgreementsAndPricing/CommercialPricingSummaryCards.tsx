import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { PricingAgreementKpisDto } from '../../types/modular-engine';

interface CommercialPricingSummaryCardsProps {
  kpis: PricingAgreementKpisDto;
}

export const CommercialPricingSummaryCards: React.FC<CommercialPricingSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-PRC-AGREEMENTS"
        title={t('Convenios Activos')}
        value={kpis.activeCommercialAgreementsCount}
        delta="+4 este mes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-PRC-PENDING-QUOTES"
        title={t('Cotizaciones Pendientes')}
        value={kpis.pendingQuotesCount}
        delta="En revisión"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-PRC-ACCEPTED-MONTH"
        title={t('Cotizaciones Aceptadas')}
        value={kpis.acceptedQuotesThisMonthCount}
        delta="Cierre mensual"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-PRC-AVG-MARGIN"
        title={t('Margen Promedio')}
        value={`${kpis.averageProfitMarginPercent}%`}
        delta="Objetivo >= 20%"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-PRC-PIPELINE"
        title="Pipeline Convenios"
        value={`$${(kpis.totalAgreedPipelineAmount / 1000000).toFixed(1)}M`}
        delta="Facturación anual"
        deltaStatus="ok"
      />
    </div>
  );
};
