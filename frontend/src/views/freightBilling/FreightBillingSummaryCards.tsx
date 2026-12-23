import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { FreightBillingStats } from '../../types/modular-engine';

interface FreightBillingSummaryCardsProps {
  stats: FreightBillingStats | null;
}

export const FreightBillingSummaryCards: React.FC<FreightBillingSummaryCardsProps> = ({ stats }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-6 gap-3 mt-4">
      <VortexKpiCard
        code="KPI-FAC-01"
        title="Total Facturado"
        value={`$${(stats?.totalBilledAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="MXN"
        delta="CFDI 4.0 timbrados"
      />
      <VortexKpiCard
        code="KPI-FAC-02"
        title="Timbradas PAC"
        value={stats?.stampedCount || 0}
        unit="UUID SAT"
        deltaStatus="ok"
        delta="UUID SAT Asignado"
      />
      <VortexKpiCard
        code="KPI-FAC-03"
        title="Por Timbrar"
        value={stats?.pendingPacCount || 0}
        unit="BORRADORES"
        deltaStatus="warn"
        delta="Borradores en cola"
      />
      <VortexKpiCard
        code="KPI-FAC-04"
        title={t('Addendas Clientes')}
        value={stats?.addendasCount || 0}
        unit="ADDENDAS"
        delta="Walmart / Nissan / GM"
      />
      <VortexKpiCard
        code="KPI-FAC-05"
        title={t('Canceladas SAT')}
        value={stats?.cancelledCount || 0}
        unit="FOLIOS"
        deltaStatus="crit"
        delta="Motivos 01 - 04"
      />
      <VortexKpiCard
        code="KPI-FAC-06"
        title="Latencia PAC"
        value={`${(stats?.averagePacResponseMs || 850).toFixed(0)} ms`}
        unit="LATENCIA"
        deltaStatus="ok"
        delta="Conexión PAC activa"
      />
    </div>
  );
};
