import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { DriverSettlementSummaryKpiDto } from '../../types/modular-engine';

interface DriverSettlementPayrollSummaryCardsProps {
  summary: DriverSettlementSummaryKpiDto | null;
}

export const DriverSettlementPayrollSummaryCards: React.FC<DriverSettlementPayrollSummaryCardsProps> = ({
  summary
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-DSP-01"
        title={t('Liquidaciones Totales')}
        value={summary?.totalSettlementsCount || 0}
        unit="registradas"
      />

      <VortexKpiCard
        code="KPI-DSP-02"
        title="Percepciones Brutas"
        value={`$${(summary?.totalAmountPerceptions || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="salarios+bonos"
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="KPI-DSP-03"
        title={t('Deducciones & Retenciones')}
        value={`$${(summary?.totalAmountDeductions || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="retenciones"
        deltaStatus="warn"
      />

      <VortexKpiCard
        code="KPI-DSP-04"
        title={t('Neto Dispersado')}
        value={`$${(summary?.totalNetDisbursed || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="pagado SPEI"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-DSP-05"
        title={t('Listas para SPEI')}
        value={summary?.authorizedReadyForSpeiCount || 0}
        unit="autorizadas"
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="KPI-DSP-06"
        title="PODs Pendientes"
        value={summary?.pendingPodDocumentsCount || 0}
        unit="pendientes"
        deltaStatus="warn"
      />
    </div>
  );
};
