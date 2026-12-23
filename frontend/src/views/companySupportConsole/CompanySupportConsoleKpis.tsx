import React from 'react';
import { useVortexTheme, VortexKpiCard, useVortexI18n } from '../../components/vortex';

interface CompanySupportConsoleKpisProps {
  pendingCount: number;
  activeCount: number;
  avgGrade: string;
  gradedSessionsCount: number;
  avgCsat: string;
  csatSessionsCount: number;
}

export const CompanySupportConsoleKpis: React.FC<CompanySupportConsoleKpisProps> = ({
  pendingCount,
  activeCount,
  avgGrade,
  gradedSessionsCount,
  avgCsat,
  csatSessionsCount,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="KPI-SUP-ESC"
        tokens={tokens}
        title="Pendientes de Escalamiento"
        value={pendingCount}
        delta="En Espera de Ejecutivo"
        deltaStatus={pendingCount > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="KPI-SUP-ACT"
        tokens={tokens}
        title={t('En Atención Ejecutiva')}
        value={activeCount}
        delta="Sesiones Activas"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="KPI-SUP-GRD"
        tokens={tokens}
        title={t('Calificación Técnica de IA')}
        value={avgGrade === 'N/A' ? 'N/A' : `${avgGrade} / 5.0`}
        delta={`${gradedSessionsCount} Auditadas`}
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-SUP-CSAT"
        tokens={tokens}
        title={t('Satisfacción del Usuario (CSAT)')}
        value={avgCsat === 'N/A' ? 'N/A' : `${avgCsat} ★`}
        delta={`${csatSessionsCount} Calificaciones`}
        deltaStatus="ok"
      />
    </div>
  );
};
