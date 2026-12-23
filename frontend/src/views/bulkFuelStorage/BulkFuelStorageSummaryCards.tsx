import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { BulkFuelStorageKpisDto } from '../../types/modular-engine';

interface BulkFuelStorageSummaryCardsProps {
  kpis: BulkFuelStorageKpisDto;
}

export const BulkFuelStorageSummaryCards: React.FC<BulkFuelStorageSummaryCardsProps> = ({ kpis }) => {
  const { t } = useVortexI18n();
  return (
    <div className="grid grid-cols-2 md:grid-cols-4 lg:grid-cols-8 gap-3">
      <VortexKpiCard
        code="TNK-01"
        title="Tanques Patio"
        value={kpis.totalTanksCount}
        unit="tanques"
        delta="Almacenamiento propio"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TNK-02"
        title={t('Capacidad Total')}
        value={`${(kpis.totalStorageCapacityLiters / 1000).toFixed(0)}k`}
        unit="L"
        delta="Capacidad nominal"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TNK-03"
        title={t('Inventario Actual')}
        value={`${(kpis.totalCurrentVolumeLiters / 1000).toFixed(0)}k`}
        unit="L"
        delta={`${kpis.storageOccupancyPercentage}% ocupación`}
        deltaStatus={kpis.storageOccupancyPercentage > 85 ? 'warn' : 'ok'}
      />
      <VortexKpiCard
        code="TNK-04"
        title="Dispensarios"
        value={kpis.activePumpsCount}
        unit="bombas"
        delta="NOM-005 Vigente"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TNK-05"
        title={t('Despacho Mes')}
        value={`${(kpis.totalDispensedMonthLiters / 1000).toFixed(0)}k`}
        unit="L"
        delta="Autoconsumo flota"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TNK-06"
        title="Recepciones Mes"
        value={`${(kpis.totalReceivedMonthLiters / 1000).toFixed(0)}k`}
        unit="L"
        delta="Descargas pipa"
        deltaStatus="ok"
      />
      <VortexKpiCard
        code="TNK-07"
        title={t('Nivel Crítico')}
        value={kpis.criticalLowLevelTanksCount}
        unit="tanques"
        delta="Bajo límite"
        deltaStatus={kpis.criticalLowLevelTanksCount > 0 ? 'crit' : 'ok'}
      />
      <VortexKpiCard
        code="TNK-08"
        title="Varianza SAT"
        value={`${kpis.averageInventoryVariancePercentage.toFixed(2)}%`}
        delta="Tolerancia operativa"
        deltaStatus={Math.abs(kpis.averageInventoryVariancePercentage) > 0.2 ? 'warn' : 'ok'}
      />
    </div>
  );
};
