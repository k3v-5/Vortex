import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { ProcurementKpiSummaryDto } from '../../types/modular-engine';

interface ProcurementSummaryCardsProps {
  kpis: ProcurementKpiSummaryDto;
}

export const ProcurementSummaryCards: React.FC<ProcurementSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="COM-01"
        title={t('Gasto Total en Órdenes')}
        value={`$${kpis.totalPurchaseOrdersAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 }) || '0.00'}`}
        unit="MXN"
        delta="Emisiones acumuladas"
        deltaStatus="ok"
        spark={[30, 45, 60, 55, 70, 85, 90]}
      />
      <VortexKpiCard
        code="COM-02"
        title="Órdenes por Autorizar"
        value={kpis.pendingApprovalOrdersCount}
        unit="órdenes"
        delta={kpis.pendingApprovalOrdersCount > 0 ? 'Pendientes de firma' : 'Al día'}
        deltaStatus={kpis.pendingApprovalOrdersCount > 0 ? 'warn' : 'ok'}
        spark={[2, 4, 3, 5, 2, 4, kpis.pendingApprovalOrdersCount]}
      />
      <VortexKpiCard
        code="COM-03"
        title={t('Facturas SAT Recibidas')}
        value={kpis.registeredInvoicesCount}
        unit="facturas"
        delta="Cotejo de partidas"
        deltaStatus="ok"
        spark={[10, 15, 12, 18, 22, 25, kpis.registeredInvoicesCount]}
      />
      <VortexKpiCard
        code="COM-04"
        title="Pagos Programados"
        value={`$${kpis.scheduledPaymentsTotalAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 }) || '0.00'}`}
        unit="MXN"
        delta="Por dispersar en Tesorería"
        deltaStatus="ok"
        spark={[15, 25, 20, 35, 40, 50, 48]}
      />
    </div>
  );
};
