import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { FleetTeamSummaryDto } from '../../types/modular-engine';

interface FleetTeamCrewSummaryCardsProps {
  summary: FleetTeamSummaryDto | null;
}

export const FleetTeamCrewSummaryCards: React.FC<FleetTeamCrewSummaryCardsProps> = ({ summary }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="TEAM-01"
        title="Tripulaciones Activas"
        value={summary?.activeTeams ?? 0}
        unit="equipos"
        delta={summary ? `${summary.totalTeams} registradas` : '0'}
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TEAM-02"
        title="Tripulaciones en Ruta"
        value={summary?.inRouteTeams ?? 0}
        unit="en tránsito"
        delta="En Servicio Activo"
        deltaStatus="cryo"
      />
      <VortexKpiCard
        code="TEAM-03"
        title={t('Estatus de Flota')}
        value={summary?.activeOperationalStatuses ?? 0}
        unit="estados"
        delta="Configurados"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TEAM-04"
        title="Unidades Transfer"
        value={summary?.totalForeignUnits ?? 0}
        unit="unidades US-MX"
        delta="Permiso SCT / DOT"
        deltaStatus="cryo"
      />
    </div>
  );
};
