import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { AdvancedFreightOrdersKpiDto } from '../../types/modular-engine';

interface AdvancedFreightOrderSummaryCardsProps {
  kpis: AdvancedFreightOrdersKpiDto | null;
}

export const AdvancedFreightOrderSummaryCards: React.FC<AdvancedFreightOrderSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="ORD-01"
        title={t('Lotes EDI / SOIS Ingeridos')}
        value={kpis?.totalEdiBatchesReceived ?? 0}
        delta="+4 hoy"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="ORD-02"
        title="Planes de Carga en Proceso"
        value={kpis?.totalPendingLoadPlans ?? 0}
        delta="Activos"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="ORD-03"
        title={t('Cargos Accesorios Solicitados')}
        value={kpis?.pendingAdditionalChargesCount ?? 0}
        delta="Pendientes"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="ORD-04"
        title={t('Monto Cargos por Autorizar')}
        value={`$${(kpis?.totalAdditionalChargesAmount ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Impacto CxC"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="ORD-05"
        title={t('Despachos en Riesgo sin PO')}
        value={kpis?.highRiskUnbilledDispatchesCount ?? 0}
        delta="Riesgo Alto"
        deltaStatus="crit"
      />
    </div>
  );
};
