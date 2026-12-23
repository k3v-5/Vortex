import React from 'react';
import { PodDocumentSummaryDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface PodDocumentControlSummaryCardsProps {
  summary: PodDocumentSummaryDto | null;
}

export const PodDocumentControlSummaryCards: React.FC<PodDocumentControlSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="POD-01"
        title={t('Expedientes en Mesa')}
        value={summary ? summary.totalPackages.toLocaleString() : '0'}
        delta={`${summary?.releasedForBillingPackages || 0} liberados`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="POD-02"
        title="PODs Validados Hoy"
        value={summary ? summary.validatedProofsToday.toLocaleString() : '0'}
        delta={`${summary?.totalUploadedProofs || 0} evidencias`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="POD-03"
        title="Pendientes de Dictamen"
        value={summary ? summary.pendingValidationPackages.toLocaleString() : '0'}
        delta={`${summary?.rejectedPackages || 0} rechazados`}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="POD-04"
        title="Tasa Cumplimiento POD"
        value={summary ? `${summary.complianceRatePercentage}%` : '0%'}
        delta="Calidad documental"
        deltaStatus="ok"
      />
    </div>
  );
};
