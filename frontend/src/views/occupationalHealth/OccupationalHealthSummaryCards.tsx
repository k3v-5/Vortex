import React from 'react';
import { VortexKpiCard } from '../../components/vortex';
import type { OccupationalHealthSummaryDto } from '../../types/modular-engine';

interface OccupationalHealthSummaryCardsProps {
  summary: OccupationalHealthSummaryDto | null;
}

export const OccupationalHealthSummaryCards: React.FC<
  OccupationalHealthSummaryCardsProps
> = ({ summary }) => (
  <div className="grid grid-cols-2 md:grid-cols-6 gap-4">
    <VortexKpiCard
      code="EXAMS"
      title="Exámenes Médicos"
      value={summary?.totalMedicalExams ?? 0}
      unit="registros"
    />
    <VortexKpiCard
      code="FIT"
      title="Operadores Aptos"
      value={summary?.totalFitDrivers ?? 0}
      deltaStatus="ok"
      unit="aptos"
    />
    <VortexKpiCard
      code="SUSP"
      title="Suspendidos"
      value={summary?.totalSuspendedDrivers ?? 0}
      deltaStatus="crit"
      unit="casos"
    />
    <VortexKpiCard
      code="DISAB"
      title="Incapacidades Activas"
      value={summary?.activeDisabilitiesCount ?? 0}
      deltaStatus="warn"
      unit="ST-7/9"
    />
    <VortexKpiCard
      code="DRUGS"
      title="Antidoping"
      value={summary?.totalDrugAlcoholTests ?? 0}
      unit="paneles"
    />
    <VortexKpiCard
      code="NOM087"
      title="Pases Horas de Servicio"
      value={summary?.nom087GatePassesCount ?? 0}
      deltaStatus="ok"
      unit="despachos"
    />
  </div>
);
