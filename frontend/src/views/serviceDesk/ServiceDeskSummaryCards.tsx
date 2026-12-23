import React from 'react';
import { ServiceDeskDashboardKpisDto } from '../../types/modular-engine';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface ServiceDeskSummaryCardsProps {
  kpis: ServiceDeskDashboardKpisDto | null;
}

export const ServiceDeskSummaryCards: React.FC<ServiceDeskSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="TCK-ACT"
        title="Tickets Activos"
        value={String(kpis?.totalActiveTickets ?? 0)}
        delta={`${kpis?.newTicketsCount ?? 0} nuevos`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TCK-PRG"
        title={t('En Atención')}
        value={String(kpis?.inProgressTicketsCount ?? 0)}
        delta="En proceso / QA"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="SLA-CMP"
        title={t('Cumplimiento SLA')}
        value={`${kpis?.slaCompliancePercentage ?? 100}%`}
        delta={`${kpis?.slaBreachedCount ?? 0} vencidos`}
        deltaStatus={(kpis?.slaCompliancePercentage ?? 100) >= 95 ? 'ok' : 'crit'}
      />
      <VortexKpiCard
        code="MTTR-HRS"
        title="Tiempo Resolución"
        value={`${kpis?.averageResolutionHours ?? 0}h`}
        delta="Promedio laboral"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="HALT-CRIT"
        title="Paros Críticos"
        value={String(kpis?.criticalHaltsCount ?? 0)}
        delta="Atención Inmediata SLA"
        deltaStatus={(kpis?.criticalHaltsCount ?? 0) > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="CSAT-SCR"
        title="Satisfacción"
        value={`${kpis?.averageUserSatisfactionScore ?? 5.0} / 5`}
        delta="Evaluación usuario"
        deltaStatus="ok"
      />
    </div>
  );
};
