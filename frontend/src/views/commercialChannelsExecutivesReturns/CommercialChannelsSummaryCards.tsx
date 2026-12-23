import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { CommercialChannelsKpiSummaryDto } from '../../types/modular-engine';

interface CommercialChannelsSummaryCardsProps {
  kpis: CommercialChannelsKpiSummaryDto | null;
}

export const CommercialChannelsSummaryCards: React.FC<CommercialChannelsSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-CHN-ACTIVE"
        title={t('Canales Activos')}
        value={kpis?.activeSalesChannelsCount?.toString() || '0'}
        delta="Estratégicos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-CHN-EXECS"
        title={t('Ejecutivos Asignados')}
        value={kpis?.activeAccountExecutivesCount?.toString() || '0'}
        delta="Cuentas Clave"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-CHN-COMMISSIONS"
        title={t('Comisiones Acumuladas')}
        value={
          kpis?.totalAccruedAgentCommissionsMxn
            ? `$${Number(kpis.totalAccruedAgentCommissionsMxn).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`
            : '$0.00'
        }
        delta="Auditadas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-CHN-REMITTANCES"
        title="Remesas en Tránsito"
        value={
          kpis?.inTransitRemittancesAmountMxn
            ? `$${Number(kpis.inTransitRemittancesAmountMxn).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`
            : '$0.00'
        }
        delta="En Custodia"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-CHN-FUEL-CARDS"
        title="Tarjetas Combustible"
        value={kpis?.activeFuelCardsCount?.toString() || '0'}
        delta="Flota Activa"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-CHN-EFFICIENCY"
        title="Rendimiento Diésel"
        value={
          kpis?.averageFleetFuelEfficiencyKmPerLiter
            ? `${Number(kpis.averageFleetFuelEfficiencyKmPerLiter).toFixed(2)} km/L`
            : '0.00 km/L'
        }
        delta="Meta 2.50+"
        deltaStatus="ok"
      />
    </div>
  );
};
