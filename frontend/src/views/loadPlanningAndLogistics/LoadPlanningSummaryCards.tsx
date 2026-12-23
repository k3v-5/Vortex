import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { LoadPlanningAndLogisticsKpiDto } from '../../types/modular-engine';

interface LoadPlanningSummaryCardsProps {
  kpis: LoadPlanningAndLogisticsKpiDto | null;
}

export const LoadPlanningSummaryCards: React.FC<LoadPlanningSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="ACTIVE_PLANS"
        title="Planes de Carga Activos"
        value={kpis?.activeLoadPlansCount ?? 0}
        delta="En ruta / carga"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="PENDING_ORDERS"
        title="Pedidos por Asignar"
        value={kpis?.pendingTransportOrdersCount ?? 0}
        delta="Pendientes de estiba"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="AVAILABLE_MADRINAS"
        title={t('Madrinas en Patio')}
        value={kpis?.availableCarHaulersCount ?? 0}
        delta="Disponibles para carga"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="VINS_IN_TRANSIT"
        title="VINs en Tránsito"
        value={kpis?.trackedVinsInTransitCount ?? 0}
        delta="Unidades rastreadas"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="REVENUE_MXN"
        title={t('Flete Programado ($)')}
        value={`$${(kpis?.activeFreightRevenueMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="MXN Cartera activa"
        deltaStatus="ok"
      />
    </div>
  );
};
