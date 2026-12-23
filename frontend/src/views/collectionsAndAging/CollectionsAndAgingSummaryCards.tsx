import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CollectionsDashboardSummaryDto } from '../../types/modular-engine';

interface CollectionsAndAgingSummaryCardsProps {
  dashboard: CollectionsDashboardSummaryDto | null;
}

export const CollectionsAndAgingSummaryCards: React.FC<CollectionsAndAgingSummaryCardsProps> = ({
  dashboard,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
      <VortexKpiCard
        code="TRZ-01"
        title={t('Cartera Total Insoluta')}
        value={`$${(dashboard?.totalPortfolioBalance || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="MXN"
        delta={`${dashboard?.totalActiveInvoicesCount || 0} facturas activas`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TRZ-02"
        title={t('Cartera Vencida (Overdue)')}
        value={`$${(dashboard?.totalOverdueBalance || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="MXN"
        delta={`${dashboard?.overdueRatioPercentage || 0}% de la cartera`}
        deltaStatus={(dashboard?.overdueRatioPercentage || 0) > 15 ? 'crit' : 'warn'}
      />
      <VortexKpiCard
        code="TRZ-03"
        title="Pronóstico Cobrado"
        value={`$${(dashboard?.totalForecastCollectedAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="MXN"
        delta={`Cumplimiento: ${dashboard?.forecastComplianceRatePercentage || 0}%`}
        deltaStatus={(dashboard?.forecastComplianceRatePercentage || 0) >= 80 ? 'ok' : 'warn'}
      />
      <VortexKpiCard
        code="TRZ-04"
        title={t('Addendas Retail Activas')}
        value={dashboard?.totalInvoicesWithRetailAddenda || 0}
        unit="act"
        delta={`${dashboard?.activeBillingRulesCount || 0} reglas de consolidación`}
        deltaStatus="ok"
      />
    </div>
  );
};
