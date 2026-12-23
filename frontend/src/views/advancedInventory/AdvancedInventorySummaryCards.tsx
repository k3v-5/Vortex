import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { AdvancedInventoryDashboardKpis } from '../../types/modular-engine';

interface AdvancedInventorySummaryCardsProps {
  kpis: AdvancedInventoryDashboardKpis | null;
  isLoading: boolean;
}

export const AdvancedInventorySummaryCards: React.FC<AdvancedInventorySummaryCardsProps> = ({
  kpis,
  isLoading,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-6 gap-4">
      <VortexKpiCard
        code="AUD-TOT"
        title="Sesiones Auditoría"
        value={kpis?.totalPhysicalAuditsCount ?? 0}
        delta="Corte Activo"
        deltaStatus="ok"
        skeleton={isLoading}
      />
      <VortexKpiCard
        code="AUD-PRG"
        title={t('En Conciliación')}
        value={kpis?.auditsPendingReconciliationCount ?? 0}
        delta="Por Autorizar"
        deltaStatus="warn"
        skeleton={isLoading}
      />
      <VortexKpiCard
        code="TRP-ACT"
        title="Traspasos Tránsito"
        value={kpis?.activeTransfersInTransitCount ?? 0}
        delta="En Ruta"
        deltaStatus="ok"
        skeleton={isLoading}
      />
      <VortexKpiCard
        code="VAL-STK"
        title="Valuación Stock"
        value={`$${((kpis?.totalInventoryValuationMxn ?? 0) / 1000000).toFixed(2)}M`}
        delta="Costo Promedio"
        deltaStatus="ok"
        skeleton={isLoading}
      />
      <VortexKpiCard
        code="CRI-MIN"
        title={t('Críticos Bajo Mín.')}
        value={kpis?.criticalItemsBelowMinimumCount ?? 0}
        delta="Reorden Urgente"
        deltaStatus="warn"
        skeleton={isLoading}
      />
      <VortexKpiCard
        code="URE-LIT"
        title="Urea Despachada"
        value={`${((kpis?.monthlyUreaDispersedLiters ?? 0) / 1000).toFixed(1)}k L`}
        delta="ISO 22241 Euro 6"
        deltaStatus="ok"
        skeleton={isLoading}
      />
    </div>
  );
};
