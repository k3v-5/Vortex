import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import type { IndustrialMachineryKpiSummaryDto } from '../../types/modular-engine';

interface IndustrialMachinerySummaryCardsProps {
  kpis: IndustrialMachineryKpiSummaryDto | null;
}

export const IndustrialMachinerySummaryCards: React.FC<IndustrialMachinerySummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-MAC-TONS"
        title="Toneladas Pesadas Hoy"
        value={`${kpis?.totalWeighingNetTonsToday?.toFixed(1) ?? '0.0'} Ton`}
        delta="+14.2% vs ayer"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-MAC-COLLECTIONS"
        title="Recolecciones Activas"
        value={kpis?.activeCollectionOrdersCount ?? 0}
        delta="3 en ruta activa"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-MAC-MACHINERY"
        title={t('Maquinaria Disponible')}
        value={kpis?.availableMachineryUnitsCount ?? 0}
        delta="Grúas & Excavadoras"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-MAC-FERRY"
        title={t('Cruces Ferri Reservados')}
        value={kpis?.ferryCrossingsBookedCount ?? 0}
        delta="Topolobampo - La Paz"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-MAC-COFEPRIS"
        title="Perfiles Sanitarios COFEPRIS"
        value={kpis?.validatedCofeprisProfilesCount ?? 0}
        delta="100% Auditados"
        deltaStatus="cryo"
      />
    </div>
  );
};
