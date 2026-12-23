import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { IndustrialFormulasWarehouseKpisDto } from '../../types/modular-engine';

interface IndustrialFormulasWarehouseSummaryCardsProps {
  tokens: any;
  loading: boolean;
  kpis: IndustrialFormulasWarehouseKpisDto;
}

export const IndustrialFormulasWarehouseSummaryCards: React.FC<IndustrialFormulasWarehouseSummaryCardsProps> = ({
  tokens,
  loading,
  kpis,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-5 gap-4">
      <VortexKpiCard
        code="KPI-FORM-ACTIVE"
        tokens={tokens}
        title={t('Fórmulas Activas')}
        value={loading ? '...' : kpis.activeFormulasCount.toString()}
        unit="BOM"
        delta="En operación"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-MIX-PENDING"
        tokens={tokens}
        title={t('Lotes en Preparación')}
        value={loading ? '...' : kpis.pendingProductionMixBatches.toString()}
        unit="Lotes"
        delta="Programadas"
        deltaStatus="warn"
      />
      <VortexKpiCard
        code="KPI-KITS-AVAIL"
        tokens={tokens}
        title={t('Kits de Ensamble')}
        value={loading ? '...' : kpis.activeAssemblyKitsCount.toString()}
        unit="Kits"
        delta="Catálogo activo"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="KPI-REORDER-CRIT"
        tokens={tokens}
        title="Puntos de Reorden"
        value={loading ? '...' : kpis.criticalReorderItemsCount.toString()}
        unit="Artículos"
        delta="Reabastecer"
        deltaStatus="crit"
      />
      <VortexKpiCard
        code="KPI-CGI-ACTIVE"
        tokens={tokens}
        title={t('Certificados CGI')}
        value={loading ? '...' : kpis.activeCgiWarrantyCardsCount.toString()}
        unit="Tarjetas"
        delta="Vigentes"
        deltaStatus="ok"
      />
    </div>
  );
};
