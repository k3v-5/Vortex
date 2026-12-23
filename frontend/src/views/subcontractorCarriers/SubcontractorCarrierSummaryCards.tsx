import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { SubcontractorDashboardKpisDto } from '../../types/modular-engine';
import { formatCurrency } from './types';

interface SubcontractorCarrierSummaryCardsProps {
  kpis: SubcontractorDashboardKpisDto | null;
}

export const SubcontractorCarrierSummaryCards: React.FC<SubcontractorCarrierSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-SUB-01"
        title="Total Permisionarios"
        value={kpis?.totalCarriers ?? 0}
        unit="expedientes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SUB-02"
        title="Permisionarios Activos"
        value={kpis?.activeCarriers ?? 0}
        unit="validados SCT"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SUB-03"
        title={t('Convenios de Flete')}
        value={kpis?.activeAgreements ?? 0}
        unit="en tránsito"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SUB-04"
        title={t('Flete Convenido')}
        value={formatCurrency(kpis?.totalAgreedFreight)}
        unit="ret. 4% IVA"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SUB-05"
        title={t('Anticipos en Ruta')}
        value={formatCurrency(kpis?.totalAdvancesDispersed)}
        unit="dispersión SPEI"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SUB-06"
        title="Saldo Pendiente"
        value={formatCurrency(kpis?.totalPendingBalance)}
        unit="por liquidar"
        deltaStatus="crit"
      />
    </div>
  );
};
