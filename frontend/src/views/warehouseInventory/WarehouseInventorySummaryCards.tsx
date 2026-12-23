import React from 'react';
import { VortexKpiCard, useVortexI18n } from '../../components/vortex';
import { WarehouseDashboardSummaryDto, WarehouseKpiSummaryDto } from '../../types/modular-engine';

interface WarehouseInventorySummaryCardsProps {
  dashboard: WarehouseDashboardSummaryDto | null;
  kpi106: WarehouseKpiSummaryDto | null;
}

export const WarehouseInventorySummaryCards: React.FC<WarehouseInventorySummaryCardsProps> = ({
  dashboard,
  kpi106,
}) => {
  const { t } = useVortexI18n();
  return (
    <div className="space-y-3">
      {dashboard && (
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-3">
          <VortexKpiCard
            code="ALM-SKU"
            title={t('Almacenes & SKUs')}
            value={`${dashboard.totalWarehousesCount} Almacenes / ${dashboard.totalSkusTracked} SKUs`}
          />
          <VortexKpiCard
            code="VAL-NIF"
            title="Valuación de Inventario (NIF C-4)"
            value={`$${dashboard.totalInventoryValuation.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN`}
            deltaStatus="ok"
          />
          <VortexKpiCard
            code="ALT-STK"
            title={t('Alertas de Reorden')}
            value={`${dashboard.totalActiveStockAlerts} SKUs`}
            deltaStatus={dashboard.totalActiveStockAlerts > 0 ? 'warn' : 'ok'}
          />
        </div>
      )}

      {kpi106 && (
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-3">
          <VortexKpiCard
            code="EXP-ISS"
            title="Vales Express (Mes)"
            value={`${kpi106.expressIssuesCurrentMonth} Salidas`}
            deltaStatus="cryo"
          />
          <VortexKpiCard
            code="TRF-TRN"
            title="Traspasos en Tránsito"
            value={`${kpi106.inTransitTransfers} En Ruta`}
            deltaStatus={kpi106.inTransitTransfers > 0 ? 'warn' : 'ok'}
          />
          <VortexKpiCard
            code="AUD-PND"
            title={t('Auditorías Cíclicas')}
            value={`${kpi106.pendingAuditsCount} Pendientes`}
            deltaStatus={kpi106.pendingAuditsCount > 0 ? 'warn' : 'ok'}
          />
          <VortexKpiCard
            code="VAR-STK"
            title={t('Discrepancia Neta Mes')}
            value={`$${kpi106.totalStockVarianceCurrentMonthMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN`}
            deltaStatus={kpi106.totalStockVarianceCurrentMonthMxn !== 0 ? 'crit' : 'ok'}
          />
        </div>
      )}
    </div>
  );
};
