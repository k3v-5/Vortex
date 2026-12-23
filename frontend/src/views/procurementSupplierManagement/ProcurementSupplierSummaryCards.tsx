import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { ProcurementSummaryDto } from '../../types/modular-engine';

interface ProcurementSupplierSummaryCardsProps {
  summary: ProcurementSummaryDto | null;
}

export const ProcurementSupplierSummaryCards: React.FC<ProcurementSupplierSummaryCardsProps> = ({
  summary,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-PL-01"
        title={t('Listas de Precios Activas')}
        value={summary?.activePriceListsCount ?? 0}
        delta="Catálogo Vigente"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-IT-02"
        title={t('Insumos y Refacciones')}
        value={summary?.totalSupplyItemsCount ?? 0}
        delta="Stock Operativo"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-RQ-03"
        title="Requisiciones Pendientes"
        value={summary?.pendingRequisitionsCount ?? 0}
        delta={summary?.urgentRequisitionsCount ? `${summary.urgentRequisitionsCount} Urgentes` : 'Normal'}
        deltaStatus={summary?.urgentRequisitionsCount ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-RC-04"
        title={t('Entradas Directas Mes')}
        value={`$${(summary?.totalDirectReceiptsMonth ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`}
        delta={`${summary?.directReceiptsCountMonth ?? 0} Recepciones`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-INV-05"
        title={t('Facturas por Liquidar')}
        value={`$${(summary?.totalInvoicesPendingPayment ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}`}
        delta={`${summary?.pendingInvoicesToPayCount ?? 0} Pendientes`}
        deltaStatus="warn"
      />
    </div>
  );
};
