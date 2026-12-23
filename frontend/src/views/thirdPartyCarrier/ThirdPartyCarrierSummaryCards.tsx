import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { ThirdPartyCarrierDashboardSummaryDto } from '../../types/modular-engine';

export interface ThirdPartyCarrierSummaryCardsProps {
  summary: ThirdPartyCarrierDashboardSummaryDto | null;
}

export const ThirdPartyCarrierSummaryCards: React.FC<ThirdPartyCarrierSummaryCardsProps> = ({
  summary,
}) => {
  const { t } = useVortexI18n();
  if (!summary) return null;

  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-3 mb-6">
      <VortexKpiCard
        code="KPI-TPC-01"
        title="Permisionarios"
        value={summary.totalActiveCarriers}
        delta="Directorio Activo"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TPC-02"
        title="Tractores Disp."
        value={summary.availableEquipmentCount}
        delta="Listos para Asignar"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-TPC-03"
        title="Viajes en Ruta"
        value={summary.activeSubcontractedTrips}
        delta="Subcontratados"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-TPC-04"
        title="Por Liquidar"
        value={summary.pendingSettlementsCount}
        delta="Pólizas Pendientes"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-TPC-05"
        title={t('Flete Liquidado')}
        value={`$${summary.totalSettledAmountYtd.toLocaleString()}`}
        delta="Neto MXN"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TPC-06"
        title="Retención 4% LIVA"
        value={`$${summary.totalIvaWithheldYtd.toLocaleString()}`}
        delta="Art. 1-A SAT"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-TPC-07"
        title={t('Facturas CxP')}
        value={summary.reconciledInvoicesCount}
        delta="Conciliadas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-TPC-08"
        title="SAT 69-B"
        value={`${summary.blacklistCompliantPercentage}%`}
        delta="Sin Listas Negras"
        deltaStatus="ok"
      />
    </div>
  );
};
