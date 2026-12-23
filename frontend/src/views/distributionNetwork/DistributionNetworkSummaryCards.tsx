import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { DistributionSummaryDto } from '../../types/modular-engine';

interface DistributionNetworkSummaryCardsProps {
  summary: DistributionSummaryDto | null;
}

export const DistributionNetworkSummaryCards: React.FC<DistributionNetworkSummaryCardsProps> = ({
  summary,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="DST-01"
        title={t('Centros & CEDIS Totales')}
        value={String(summary?.totalFacilities ?? 0)}
        delta="+12%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="DST-02"
        title={t('Distribuidores Activos')}
        value={String(summary?.activeDealers ?? 0)}
        delta="+8%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="DST-03"
        title="Puertos y Fronteras"
        value={String(summary?.seaportsAndBorderCrossings ?? 0)}
        delta="0%"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="DST-04"
        title={t('Acuerdos SLA Activos')}
        value={String(summary?.slaAgreementsConfigured ?? 0)}
        delta="+15%"
        deltaStatus="ok"
      />
    </div>
  );
};
