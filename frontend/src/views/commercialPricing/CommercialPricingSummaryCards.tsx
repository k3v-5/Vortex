import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CommercialPricingSummaryKpiDto } from '../../types/modular-engine';

interface CommercialPricingSummaryCardsProps {
  summary: CommercialPricingSummaryKpiDto | null;
}

export const CommercialPricingSummaryCards: React.FC<CommercialPricingSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="PRC-01"
        title={t('Cotizaciones Totales')}
        value={summary?.totalQuotationsCount ?? 0}
        unit="pipeline comercial"
        delta="Total"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PRC-02"
        title={t('Aprobadas / Vigentes')}
        value={summary?.approvedQuotationsCount ?? 0}
        unit="listas para envío"
        delta="Activas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PRC-03"
        title="Pendientes Margen"
        value={summary?.pendingMarginApprovalCount ?? 0}
        unit="requieren dictamen"
        delta={(summary?.pendingMarginApprovalCount ?? 0) > 0 ? 'Revisión' : 'Al día'}
        deltaStatus={(summary?.pendingMarginApprovalCount ?? 0) > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="PRC-04"
        title={t('Convertidas a Convenio')}
        value={summary?.convertedToAgreementsCount ?? 0}
        unit="tarifas contractuales"
        delta="Formalizadas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PRC-05"
        title={t('Margen Ponderado')}
        value={`${summary?.averageQuotedMarginPercent?.toFixed(1) ?? '0.0'}%`}
        unit="Objetivo Ponderado"
        delta="Ponderado"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PRC-06"
        title="Valor Ofertado"
        value={`$${summary?.totalOfferedFreightValue?.toLocaleString('es-MX', { minimumFractionDigits: 0, maximumFractionDigits: 0 }) ?? '0'}`}
        unit="Total Acumulado"
        delta="Cartera"
        deltaStatus="ok"
      />
    </div>
  );
};
