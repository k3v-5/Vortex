import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { BillingKpisSummaryDto } from '../../types/modular-engine';

interface BillingAndCfdiSummaryCardsProps {
  kpis: BillingKpisSummaryDto | null;
}

export const BillingAndCfdiSummaryCards: React.FC<BillingAndCfdiSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4 mt-6">
      <VortexKpiCard
        code="CFDI-01"
        title={t('CFDIs Emitidos (Mes)')}
        value={kpis?.totalCfdisCurrentMonth ?? 0}
        delta={`Monto: $${(kpis?.totalInvoicedCurrentMonthMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CP-31"
        title={t('Cartas Porte 3.1')}
        value={kpis?.timbradasCartaPorteCount ?? 0}
        delta="Con IdCCP telemático"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="CAN-SAT"
        title={t('Cancelaciones en Proceso')}
        value={kpis?.activeCancellationRequestsCount ?? 0}
        delta="Plazo 72 hrs SAT"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="RET-04"
        title="Retenciones Fiscales"
        value={kpis?.retencionesTimbradasCount ?? 0}
        delta={`Retenido: $${(kpis?.totalRetainedTaxCurrentMonthMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN`}
        deltaStatus="ok"
      />
    </div>
  );
};
