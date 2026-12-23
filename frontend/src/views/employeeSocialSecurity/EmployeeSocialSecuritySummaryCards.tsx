import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { SocialSecurityMetricsSummaryDto } from './employeeSocialSecurityTypes';

interface SummaryCardsProps {
  metrics: SocialSecurityMetricsSummaryDto;
}

export const EmployeeSocialSecuritySummaryCards: React.FC<SummaryCardsProps> = ({ metrics }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="KPI-SS-01"
        title="Padrón IMSS"
        value={metrics.totalAffiliatedWorkers}
        unit="colaboradores"
        delta="Activos"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SS-02"
        title={t('Lotes IDSE')}
        value={metrics.pendingIdseMovementsCount}
        unit="movimientos"
        delta={metrics.pendingIdseMovementsCount > 0 ? 'Por transmitir' : 'Al corriente'}
        deltaStatus={metrics.pendingIdseMovementsCount > 0 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-SS-03"
        title="Incapacidades"
        value={metrics.activeMedicalDisabilitiesCount}
        unit="certificados"
        delta="Vigentes"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="KPI-SS-04"
        title={t('Créditos INFONAVIT')}
        value={metrics.activeInfonavitCreditsCount}
        unit="retenciones"
        delta="Activas"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-SS-05"
        title={t('Créditos FONACOT')}
        value={metrics.activeFonacotCreditsCount}
        unit="amortizaciones"
        delta="Nómina"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-SS-06"
        title={t('Cédula Mensual')}
        value={`$${metrics.totalMonthlyImssEstimatedQuota.toLocaleString('es-MX', { minimumFractionDigits: 2 })}`}
        unit="SIPARE"
        delta="Estimado"
        deltaStatus="ok"
      />
    </div>
  );
};
