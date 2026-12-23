import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CustomerAgreementDashboardSummaryDto } from '../../types/modular-engine';

interface CustomerAgreementSummaryCardsProps {
  summary: CustomerAgreementDashboardSummaryDto | null;
}

export const CustomerAgreementSummaryCards: React.FC<CustomerAgreementSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-3">
      <VortexKpiCard
        code="KPI-AGR-01"
        title={t('Convenios Activos')}
        value={summary?.activeAgreementsCount ?? 0}
        delta={`De ${summary?.totalAgreements ?? 0} totales`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-AGR-02"
        title="Por Autorizar"
        value={summary?.pendingApprovalCount ?? 0}
        delta="Requieren visto bueno"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-AGR-03"
        title="Tarifas de Ruta"
        value={summary?.totalRouteTariffsCount ?? 0}
        delta="Tramos tabulados"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-AGR-04"
        title={t('Aliados B1')}
        value={summary?.activePartnersB1Count ?? 0}
        delta="Permisionarios activos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-AGR-05"
        title={t('Liquidado B1')}
        value={`$${(summary?.totalB1SettledMxn ?? 0).toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        delta="Total fletes netos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-AGR-06"
        title={t('Margen Promedio')}
        value={`${summary?.averageMarginPercent ?? 0}%`}
        delta="Rentabilidad global"
        deltaStatus="ok"
      />
    </div>
  );
};
