import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { CustomerPortalKpisDto } from '../../types/modular-engine';

interface CustomerPortalSummaryCardsProps {
  kpis: CustomerPortalKpisDto;
}

export const CustomerPortalSummaryCards: React.FC<CustomerPortalSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-PORTAL-USERS"
        title="Usuarios Extranet"
        value={kpis.totalActivePortalUsers}
        delta="+12 este mes"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-ACTIVE-FREIGHTS"
        title={t('Fletes en Tránsito')}
        value={kpis.activeShipmentsInTransit}
        delta="Monitoreo activo"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-ON-SCHEDULE"
        title={t('Cumplimiento SLA')}
        value={`${kpis.onTimeDeliveryPercentage}%`}
        delta="Objetivo >98%"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-EVIDENCE-POD"
        title={t('Evidencias POD')}
        value={kpis.verifiedPodEvidencesCount}
        delta="100% digitalizadas"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-SUAT-ALERTS"
        title={t('Alertas SUAT')}
        value={kpis.activeSuatSecurityAlerts}
        delta={kpis.activeSuatSecurityAlerts > 0 ? 'Atención requerida' : 'Sin desvíos'}
        deltaStatus={kpis.activeSuatSecurityAlerts > 0 ? 'warn' : 'ok'}
      />
    </div>
  );
};
