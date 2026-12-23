import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { IntermodalDashboardSummaryDto } from './types';

interface IntermodalSummaryCardsProps {
  loading: boolean;
  summary: IntermodalDashboardSummaryDto | null;
  containersCount: number;
  foreignUnitsCount: number;
  movementsCount: number;
  teamCrewsCount: number;
}

export const IntermodalSummaryCards: React.FC<IntermodalSummaryCardsProps> = ({
  loading,
  summary,
  containersCount,
  foreignUnitsCount,
  movementsCount,
  teamCrewsCount,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-4">
      <VortexKpiCard
        code="INT-01"
        title={t('Contenedores en Patio')}
        value={loading ? '...' : (summary?.totalContainersInYard ?? containersCount).toString()}
        delta="En patios intermodales"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="INT-02"
        title={t('Cajas Extranjeras')}
        value={loading ? '...' : (summary?.totalForeignUnitsAuthorized ?? foreignUnitsCount).toString()}
        delta="Acreditación US/CAN activa"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="INT-03"
        title={t('Movimientos & Cruces')}
        value={loading ? '...' : (summary?.activeForeignBoxMovements ?? movementsCount).toString()}
        delta="Colocación / Recolección"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="INT-04"
        title={t('Cuadrillas Team Drivers')}
        value={loading ? '...' : (summary?.activeTeamDriverCrews ?? teamCrewsCount).toString()}
        delta="Doble operador 24/7 activo"
        deltaStatus="cryo"
      />
    </div>
  );
};
