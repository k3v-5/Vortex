import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { ShippingOrderPricingKpiSummaryData } from '../../types/modular-engine';

export interface ShippingOrderSpecializedSummaryCardsProps {
  kpiSummary: ShippingOrderPricingKpiSummaryData | null;
}

export const ShippingOrderSpecializedSummaryCards: React.FC<ShippingOrderSpecializedSummaryCardsProps> = ({
  kpiSummary,
}) => {
  const { t } = useVortexI18n();
  return (
    <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(240px, 1fr))', gap: 16 }}>
      <VortexKpiCard
        code="ORD-01"
        title="Total Pendiente Facturar"
        value={`$${(kpiSummary?.totalPendingInvoicingAmount || 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="MXN"
        delta="+4.2%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="ORD-02"
        title="Pedidos en Espera"
        value={kpiSummary?.totalPendingOrdersCount || 0}
        unit="Pedidos"
        delta="Activos"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="ORD-03"
        title={t('Cargas COFEPRIS')}
        value={kpiSummary?.specializedCofeprisOrdersCount || 0}
        unit="Sanitarias"
        delta="Cadena Frío"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="ORD-04"
        title="Tránsitos Internacionales"
        value={kpiSummary?.internationalBondedOrdersCount || 0}
        unit="Aduanales"
        delta="IMMEX"
        deltaStatus="warn"
      />
    </div>
  );
};
