import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { FleetWarrantiesAndDealersKpiDto } from '../../types/modular-engine';

interface FleetWarrantySummaryCardsProps {
  kpis: FleetWarrantiesAndDealersKpiDto | null;
}

export const FleetWarrantySummaryCards: React.FC<FleetWarrantySummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="KPI-GAR-01"
        title="Pólizas OEM Activas"
        value={kpis?.totalActivePolicies ?? 0}
        unit="PÓLIZAS"
      />
      <VortexKpiCard
        code="KPI-GAR-02"
        title="Reclamos en Trámite"
        value={kpis?.pendingClaimsCount ?? 0}
        unit="CASOS"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-GAR-03"
        title={t('Monto Reclamado')}
        value={`$${(kpis?.totalClaimedAmountMxn ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        unit="MXN"
      />
      <VortexKpiCard
        code="KPI-GAR-04"
        title={t('Monto Aprobado OEM')}
        value={`$${(kpis?.totalApprovedAmountMxn ?? 0).toLocaleString('es-MX', { maximumFractionDigits: 0 })}`}
        unit="MXN"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-GAR-05"
        title="Red de Distribuidores"
        value={kpis?.authorizedDealersCount ?? 0}
        unit="AGENCIAS"
      />
      <VortexKpiCard
        code="KPI-GAR-06"
        title={t('Cascos y Refacciones OK')}
        value={kpis?.recoveredPartsReadyCount ?? 0}
        unit="PIEZAS"
        deltaStatus="ok"
      />
    </div>
  );
};
