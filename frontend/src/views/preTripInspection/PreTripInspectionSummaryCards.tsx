import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { PreTripInspectionDashboardSummaryDto } from '../../types/modular-engine';

interface PreTripInspectionSummaryCardsProps {
  summary: PreTripInspectionDashboardSummaryDto | null;
  inspectionsCount: number;
  approvedCount: number;
  blockedCount: number;
  ctpatCount: number;
  workOrdersCount: number;
}

export const PreTripInspectionSummaryCards: React.FC<PreTripInspectionSummaryCardsProps> = ({
  summary,
  inspectionsCount,
  approvedCount,
  blockedCount,
  ctpatCount,
  workOrdersCount,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 sm:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="INSP"
        title={t('Inspecciones Pre-Viaje')}
        value={summary?.totalInspectionsConducted ?? inspectionsCount}
        delta="Físico-Mecánica-SCT 360°"
      />

      <VortexKpiCard
        code="APPR"
        title={t('Despachos Liberados')}
        value={summary?.totalApprovedDispatches ?? approvedCount}
        delta="Aptas para Carretera"
        deltaStatus="ok"
      />

      <VortexKpiCard
        code="BLCK"
        title={t('Despachos Bloqueados')}
        value={summary?.totalBlockedDispatches ?? blockedCount}
        delta="Falla Crítica / Alerta"
        deltaStatus="crit"
      />

      <VortexKpiCard
        code="CPAT"
        title="Seguridad 17 Puntos"
        value={summary?.totalSecurity17PointInspections ?? ctpatCount}
        delta="Sello ISO 17712"
      />

      <VortexKpiCard
        code="WORK"
        title="Órdenes Taller"
        value={summary?.activeWorkOrdersGenerated ?? workOrdersCount}
        delta="Pase a Mtto Automático"
        deltaStatus="warn"
      />

      <VortexKpiCard
        code="COMP"
        title="Cumplimiento"
        value={summary?.averageInspectionComplianceRate ?? 100}
        unit="%"
        delta="Índice Operativo"
      />
    </div>
  );
};
