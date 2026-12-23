import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { IsoQualityKpisDto } from '../../types/modular-engine';

interface IsoQualityDocumentSummaryCardsProps {
  kpis: IsoQualityKpisDto | null;
}

export const IsoQualityDocumentSummaryCards: React.FC<IsoQualityDocumentSummaryCardsProps> = ({
  kpis,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="DOC-ISO-01"
        title={t('Documentos SGC Vigentes')}
        value={String(kpis?.totalActiveDocuments ?? 0)}
        delta={`${kpis?.documentComplianceRatePercentage ?? 100}% Conforme ISO`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="DOC-ISO-02"
        title="Revisiones Próximas"
        value={String(kpis?.pendingReviewsCount ?? 0)}
        delta="Próximos 30 días"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="DOC-ISO-03"
        title={t('Copias No Controladas')}
        value={String(kpis?.uncontrolledCopiesIssued ?? 0)}
        delta="Firmadas con marca de agua"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="DOC-ISO-04"
        title={t('Auditoría Pre-Despacho')}
        value={`${kpis?.validatedTripDocumentsToday ?? 0} (${kpis?.blockedDispatchCount ?? 0} alertas)`}
        delta="Carta Porte & Seguridad"
        deltaStatus="ok"
      />
    </div>
  );
};
