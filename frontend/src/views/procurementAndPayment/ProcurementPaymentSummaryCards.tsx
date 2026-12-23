import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { ProcurementPaymentKpisDto } from './procurementPaymentTypes';

interface ProcurementPaymentSummaryCardsProps {
  kpis: ProcurementPaymentKpisDto | null;
}

export const ProcurementPaymentSummaryCards: React.FC<ProcurementPaymentSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-AUT"
        title={t('Autorizaciones Pendientes')}
        value={kpis?.pendingAuthorizationsCount ?? 0}
        delta="OCs por dictaminar"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-LNK"
        title={t('Facturas Vinculadas')}
        value={kpis?.linkedInvoicesCount ?? 0}
        delta="Soportadas con OC y UUID"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SCH"
        title={t('Monto Programado')}
        value={`$${(kpis?.totalScheduledAmountMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${kpis?.scheduledBatchesCount ?? 0} lotes activos`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-DIS"
        title={t('Dispersión Ejecutada')}
        value={`$${(kpis?.totalDisbursedAmountMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta={`${kpis?.completedGoodsReceiptsCount ?? 0} recepciones liberadas`}
        deltaStatus="ok"
      />
    </div>
  );
};
