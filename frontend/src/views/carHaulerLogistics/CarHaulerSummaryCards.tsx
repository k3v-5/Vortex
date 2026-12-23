import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { FinishedVehicleKpisDto } from '../../types/modular-engine';

interface CarHaulerSummaryCardsProps {
  kpis: FinishedVehicleKpisDto;
}

export const CarHaulerSummaryCards: React.FC<CarHaulerSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-3 mb-6">
      <VortexKpiCard
        code="CAR-01"
        title={t('Madrinas Activas')}
        value={kpis.activeCarHaulersCount}
        delta="En operación"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CAR-02"
        title="VINs en Tránsito"
        value={kpis.vinsInTransitCount}
        delta="Nodrizas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CAR-03"
        title="Pend. Facturar"
        value={kpis.vinsPendingInvoiceCount}
        delta="Sin CFDI"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="CAR-04"
        title={t('Daños AIAG')}
        value={kpis.openAiagDamageClaimsCount}
        delta="Abiertos"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="CAR-05"
        title="Índice Cero Daños"
        value={`${kpis.damageFreeDeliveryIndexPercentage.toFixed(2)}%`}
        delta="DFD mensual"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CAR-06"
        title="Ocupación Media"
        value={`${kpis.averageCarrierCapacityUtilizationPercentage.toFixed(1)}%`}
        delta="Capacidad"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CAR-07"
        title={t('Importe x Facturar')}
        value={`$${(kpis.totalPendingBillingAmountMxn / 1000).toFixed(1)}k`}
        delta="Fletes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="CAR-08"
        title={t('Altura Media')}
        value={`${kpis.averageStowageHeightMeters.toFixed(2)}m`}
        delta="Límite 4.25m"
        deltaStatus="ok"
      />
    </div>
  );
};
