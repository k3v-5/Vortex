import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CommercialPricingSummaryDto } from '../../types/modular-engine';

interface CommercialPricingAgreementsSummaryCardsProps {
  summary: CommercialPricingSummaryDto | null;
}

export const CommercialPricingAgreementsSummaryCards: React.FC<CommercialPricingAgreementsSummaryCardsProps> = ({
  summary,
}) => {
  const { t } = useVortexI18n();
  const openIncidents = summary?.totalOpenIncidents ?? 0;
  const claimPending = summary?.totalClaimAmountPending ?? 0;

  return (
    <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-4">
      <VortexKpiCard
        code="PRC-01"
        title="Parámetros de Costeo"
        value={summary?.totalActiveParameters ?? 0}
        unit="registros activos"
        delta="+100%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PRC-02"
        title={t('Matrices Tarifarias')}
        value={summary?.totalRateMatrixEntries ?? 0}
        unit="modalidades / carga"
        delta="Vigente"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PRC-03"
        title={t('Convenios Vigentes')}
        value={summary?.totalActiveCustomerAgreements ?? 0}
        unit="clientes pactados"
        delta="Vigentes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PRC-04"
        title={t('Incidencias / Reclamos')}
        value={`$${claimPending.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`}
        unit={`${openIncidents} casos abiertos`}
        delta={openIncidents > 0 ? 'Atención' : 'Al corriente'}
        deltaStatus={openIncidents > 0 ? 'warn' : 'ok'}
      />
    </div>
  );
};
