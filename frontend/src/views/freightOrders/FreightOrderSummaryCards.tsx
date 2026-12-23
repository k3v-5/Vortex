import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { FreightOrderSummaryDto } from '../../types/modular-engine';

export interface FreightOrderSummaryCardsProps {
  summary: FreightOrderSummaryDto | null;
}

export const FreightOrderSummaryCards: React.FC<FreightOrderSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-3">
      <VortexKpiCard
        code="KPI-ORD-01"
        title="Total Pedidos"
        value={summary.totalOrders}
        delta="Registrados"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-ORD-02"
        title="Borradores"
        value={summary.draftOrders}
        delta="En captura"
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="KPI-ORD-03"
        title="Por Asignar"
        value={summary.pendingAssignmentOrders}
        delta="Confirmados"
        deltaStatus="warn"
      />

      <VortexKpiCard
        code="KPI-ORD-04"
        title={t('En Despacho')}
        value={summary.assignedInDispatchOrders}
        delta="En patio"
        deltaStatus="cryo"
      />

      <VortexKpiCard
        code="KPI-ORD-05"
        title={t('En Tránsito')}
        value={summary.inTransitOrders}
        delta="En carretera"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-ORD-06"
        title="Por Facturar"
        value={summary.deliveredPendingInvoicingOrders}
        delta="Entregados"
        deltaStatus="warn"
      />

      <VortexKpiCard
        code="KPI-ORD-07"
        title="Facturados"
        value={summary.invoicedOrders}
        delta="CFDI emitido"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="KPI-ORD-08"
        title="Por Cobrar CFDI"
        value={`$${summary.totalPendingInvoicingAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="MXN"
        delta="Facturación pendiente"
        deltaStatus="warn"
      />
    </div>
  );
};
