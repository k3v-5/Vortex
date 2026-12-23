import React from 'react';
import { DealerNetworkKpisDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface DealerNetworkSummaryCardsProps {
  kpis: DealerNetworkKpisDto | null;
}

export const DealerNetworkSummaryCards: React.FC<DealerNetworkSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-DLR"
        title="Concesionarios"
        value={kpis?.totalDealersCount ?? 0}
        delta="+2 este mes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TRN"
        title="Unidades en Tránsito"
        value={kpis?.inTransitUnitsCount ?? 0}
        delta="En ruta activa"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-CNV"
        title={t('Convenios Vigentes')}
        value={kpis?.activeAgreementsCount ?? 0}
        delta="Tarifas pactadas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-PRJ"
        title="Proyectos Activos"
        value={kpis?.activeProjectsCount ?? 0}
        delta="Cuentas clave"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-PLC"
        title="Órdenes Colocadas"
        value={kpis?.placedOrdersCount ?? 0}
        delta="Nodrizas en patio"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-VOL"
        title="Volumen Prefacturado"
        value={`$${((kpis?.totalPricedOrdersVolumeMxn ?? 0) / 1000).toFixed(1)}k MXN`}
        delta="Importe auditado"
        deltaStatus="ok"
      />
    </div>
  );
};
