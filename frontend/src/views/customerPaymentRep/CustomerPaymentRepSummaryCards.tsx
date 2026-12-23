import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CustomerPaymentKpisDto } from '../../types/modular-engine';

interface CustomerPaymentRepSummaryCardsProps {
  kpis: CustomerPaymentKpisDto | null;
}

export const CustomerPaymentRepSummaryCards: React.FC<CustomerPaymentRepSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-REP-01"
        title={t('Depósitos Recaudados')}
        value={`$${(kpis?.montoTotalDepositos || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${kpis?.totalDepositosMes || 0} depósitos en el mes`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-REP-02"
        title="Saldo por Aplicar"
        value={`$${(kpis?.saldoPendientePorAplicar || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Pendiente de cruzar con facturas"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-REP-03"
        title="Pagos Aplicados"
        value={`$${(kpis?.montoTotalAplicado || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${kpis?.totalAplicaciones || 0} aplicaciones contables`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-REP-04"
        title="REP 2.0 Timbrados SAT"
        value={kpis?.complementosRepTimbrados || 0}
        delta={`Eficacia Cobranza: ${kpis?.indiceEficaciaCobranza || 100}%`}
        deltaStatus="ok"
      />
    </div>
  );
};
