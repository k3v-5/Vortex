import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { AdvancedBillingKpisDto } from '../../types/modular-engine';

interface BillingReconciliationSummaryCardsProps {
  kpis: AdvancedBillingKpisDto;
}

export const BillingReconciliationSummaryCards: React.FC<BillingReconciliationSummaryCardsProps> = ({
  kpis,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-BIL-MASTER"
        title={t('Facturación Master Total')}
        value={`$${Number(kpis.totalMasterBillingAmount).toLocaleString('es-MX', {
          minimumFractionDigits: 2,
          maximumFractionDigits: 2,
        })}`}
        delta={`Total Facturas: ${kpis.totalMasterInvoicesCount}`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-BIL-PENDING"
        title={t('Alertas Doctos Pendientes')}
        value={kpis.pendingDocumentsAlertCount}
        delta="Auditoría R2 Críticos"
        deltaStatus={kpis.pendingDocumentsAlertCount > 10 ? 'crit' : 'warn'}
      />
      <VortexKpiCard
        code="KPI-BIL-XML-BATCH"
        title={t('Lotes XML Ingeridos')}
        value={kpis.totalXmlBatchesProcessed}
        delta="Ingresos / Egresos SAT"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-BIL-RECONCILED"
        title={t('Cobranza Conciliada')}
        value={`$${Number(kpis.reconciledPaymentsAmount).toLocaleString('es-MX', {
          minimumFractionDigits: 2,
          maximumFractionDigits: 2,
        })}`}
        delta="Complementos REP Aplicados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-BIL-DEBIT-NOTES"
        title="Notas de Cargo Activas"
        value={`$${Number(kpis.pendingDebitNotesAmount).toLocaleString('es-MX', {
          minimumFractionDigits: 2,
          maximumFractionDigits: 2,
        })}`}
        delta="Demoras y Maniobras"
        deltaStatus="warn"
      />
    </div>
  );
};
