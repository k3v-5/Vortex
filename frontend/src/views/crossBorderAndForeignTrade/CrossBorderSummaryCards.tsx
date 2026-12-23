import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CrossBorderForeignTradeKpiDto } from '../../types/modular-engine';

interface CrossBorderSummaryCardsProps {
  kpis: CrossBorderForeignTradeKpiDto | null;
}

export const CrossBorderSummaryCards: React.FC<CrossBorderSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-6">
      <VortexKpiCard
        code="KPI-PED-01"
        title="Pedimentos Validados"
        value={kpis?.totalPedimentosValidated ?? 0}
        delta="100% SAT"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-PED-02"
        title="Valor Aduana USD"
        value={`$${(kpis?.totalPedimentosValueUsd ?? 0).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`}
        delta="Tránsito"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-PED-03"
        title={t('Fracciones Activas')}
        value={kpis?.activeTariffFractionsCount ?? 0}
        delta="TIGIE SAT"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-PED-04"
        title={t('Facturas CFDI 4.0 CCE')}
        value={kpis?.stampedInvoicesCount ?? 0}
        delta="Incoterms"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-PED-05"
        title="Saldo Cobranza USD"
        value={`$${(kpis?.totalReceivablesBalanceUsd ?? 0).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`}
        delta="Por Cobrar"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-PED-06"
        title="T.C. Oficial DOF"
        value={`$${(kpis?.currentUsdExchangeRate ?? 19.8540).toFixed(4)}`}
        delta="USD / MXN"
        deltaStatus="ok"
      />
    </div>
  );
};
