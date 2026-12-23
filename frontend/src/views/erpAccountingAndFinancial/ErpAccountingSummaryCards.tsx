import React from 'react';
import { ErpAccountingKpisDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface ErpAccountingSummaryCardsProps {
  kpis: ErpAccountingKpisDto | null;
}

export const ErpAccountingSummaryCards: React.FC<ErpAccountingSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-SAP"
        title={t('Conceptos SAP Activos')}
        value={kpis?.totalSapConceptsCount ?? 0}
        delta="Cuentas Mayores S4HANA"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-PER"
        title="Períodos Abiertos"
        value={kpis?.openPeriodsCount ?? 0}
        delta={kpis?.openPeriodsCount ? 'Ejercicio Vigente' : 'Período Cerrado'}
        deltaStatus={kpis?.openPeriodsCount ? 'ok' : 'crit'}
      />
      <VortexKpiCard
        code="KPI-VCH"
        title="Pólizas en Proceso"
        value={kpis?.inProcessVouchersCount ?? 0}
        delta={`$${(kpis?.totalVoucherDebitMxn ?? 0).toLocaleString()} MXN`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-TRF"
        title="Transferencias Realizadas"
        value={`$${(kpis?.totalTransferredAmountMxn ?? 0).toLocaleString()}`}
        delta={`${kpis?.closedCutoffsCount ?? 0} Cortes Cerrados`}
        deltaStatus="ok"
      />
    </div>
  );
};
