import React from 'react';
import { VortexKpiCard, useVortexTheme, useVortexI18n } from '../../components/vortex';
import { SupportGovernanceDashboard } from '../../types/support-copilot';

interface SupportGovernanceKpiCardsProps {
  dashboard: SupportGovernanceDashboard;
}

export const SupportGovernanceKpiCards: React.FC<SupportGovernanceKpiCardsProps> = ({
  dashboard,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-GOV-T1"
        tokens={tokens}
        title={t('Nivel 1: Validaciones Contenidas')}
        value={`${dashboard.tier1ContainmentRate}%`}
        delta={`${dashboard.tier1ContainedCount} de ${dashboard.totalScreenIssuesDetected} incidencias`}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-GOV-T2"
        tokens={tokens}
        title={t('Nivel 2: Asistencia IA Resuelta')}
        value={`${dashboard.tier2ResolutionRate}%`}
        delta={`${dashboard.tier2AiHandledCount} sesiones`}
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-GOV-T3"
        tokens={tokens}
        title={t('Nivel 3: Escalado a Soporte Humano')}
        value={`${dashboard.tier3EscalationRate}%`}
        delta={`${dashboard.tier3ExecutiveEscalatedCount} sesiones`}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-GOV-DUAL"
        tokens={tokens}
        title="Índice Dual de Satisfacción"
        value={`${dashboard.averageUserCsatRating} ★ / ${dashboard.averageCompanyLlmGrade}`}
        delta={`${dashboard.totalCsatResponses} CSAT · ${dashboard.totalCompanyLlmAudits} auditorías`}
        deltaStatus="ok"
      />
    </div>
  );
};
