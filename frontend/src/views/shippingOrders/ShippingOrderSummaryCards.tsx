import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { ShippingOrderKpiSummaryDto } from '../../types/modular-engine';

export interface ShippingOrderSummaryCardsProps {
  kpis: ShippingOrderKpiSummaryDto | null;
}

export const ShippingOrderSummaryCards: React.FC<ShippingOrderSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-ORD-01"
        title="Total Pedidos"
        value={kpis?.totalOrders ?? 0}
        unit="pedidos"
      />
      <VortexKpiCard
        code="KPI-ORD-02"
        title="Por Asignar Tráfico"
        value={kpis?.pendingAssignmentOrders ?? 0}
        deltaStatus="warn"
        unit="pendientes"
      />
      <VortexKpiCard
        code="KPI-ORD-03"
        title={t('Asignados en Ruta')}
        value={kpis?.assignedInTransitOrders ?? 0}
        deltaStatus="ok"
        unit="en ruta"
      />
      <VortexKpiCard
        code="KPI-ORD-04"
        title={t('Integración EDI 204/990')}
        value={kpis?.ediIntegratedOrders ?? 0}
        deltaStatus="cryo"
        unit="enlaces"
      />
      <VortexKpiCard
        code="KPI-ORD-05"
        title={t('Factura USA / Frontera')}
        value={kpis?.usaCommercialInvoiceOrders ?? 0}
        unit="facturas"
      />
      <VortexKpiCard
        code="KPI-ORD-06"
        title={t('Ingresos Estimados')}
        value={`$${((kpis?.totalFreightRevenueMxn ?? 0) / 1000).toFixed(1)}k`}
        deltaStatus="ok"
        unit="MXN"
      />
    </div>
  );
};
