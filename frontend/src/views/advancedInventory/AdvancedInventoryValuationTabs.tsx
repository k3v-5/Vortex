import React from 'react';
import {
  TrendingDown,
  RefreshCw,
  Boxes,
  Plus,
} from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexStatusBadge,
  VortexValidatedInput,
  VortexEnterpriseDataGrid,
  VortexSpinner,
  VortexDataGridColumn, useVortexI18n,
} from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import {
  InventoryValuationBatchDto,
  InventoryValuationItemDto,
  WarehouseProductKitDto,
  StockReorderSimulationResult,
} from '../../types/modular-engine';
import { AdvancedInventoryTabId } from './types';

interface AdvancedInventoryValuationTabsProps {
  activeTab: AdvancedInventoryTabId;
  selectedCompanyId: number;
  isLoadingData: boolean;
  isSubmitting: boolean;
  // Valuation
  valuations: InventoryValuationBatchDto[];
  criticalItems: InventoryValuationItemDto[];
  criticalItemsColumns: VortexDataGridColumn<InventoryValuationItemDto>[];
  onOpenValuationModal: () => void;
  // Kits
  kits: WarehouseProductKitDto[];
  kitColumns: VortexDataGridColumn<WarehouseProductKitDto>[];
  onOpenKitModal: () => void;
  // Reorder Simulation
  simCurrentStock: number;
  setSimCurrentStock: (val: number) => void;
  simMinStock: number;
  setSimMinStock: (val: number) => void;
  simMaxStock: number;
  setSimMaxStock: (val: number) => void;
  simDailyConsumption: number;
  setSimDailyConsumption: (val: number) => void;
  simLeadTimeDays: number;
  setSimLeadTimeDays: (val: number) => void;
  simResult: StockReorderSimulationResult | null;
  handleSimulateReorder: () => Promise<void>;
  // Browsers
  activeBrowserKey: string | null;
  setActiveBrowserKey: (key: string) => void;
}

const BROWSER_OPTIONS = [
  { key: 'brw-valuacion-inventario', label: 'Valuación de Inventario' },
  { key: 'brw-criticos-almacen', label: 'Artículos Críticos y Mínimos' },
  { key: 'brw-traspasos-entre-almacen', label: 'Traspasos entre Almacenes' },
  { key: 'brw-confirmar-traspaso-almacen', label: 'Confirmación de Traspasos' },
  { key: 'brw-traspaso-almacen-urea', label: 'Traspasos de Urea / AdBlue' },
  { key: 'brw-ajustes-almacen', label: 'Ajustes de Inventario' },
  { key: 'brw-devoluciones-almacen', label: 'Devoluciones a Almacén' },
  { key: 'brw-recepcion-refacciones', label: 'Recepción de Refacciones' },
  { key: 'brw-salida-almacen-master', label: 'Salidas Maestras de Almacén' },
];

export const AdvancedInventoryValuationTabs: React.FC<AdvancedInventoryValuationTabsProps> = ({
  activeTab,
  selectedCompanyId,
  isLoadingData,
  isSubmitting,
  valuations,
  criticalItems,
  criticalItemsColumns,
  onOpenValuationModal,
  kits,
  kitColumns,
  onOpenKitModal,
  simCurrentStock,
  setSimCurrentStock,
  simMinStock,
  setSimMinStock,
  simMaxStock,
  setSimMaxStock,
  simDailyConsumption,
  setSimDailyConsumption,
  simLeadTimeDays,
  setSimLeadTimeDays,
  simResult,
  handleSimulateReorder,
  activeBrowserKey,
  setActiveBrowserKey,
}) => {
  const { t } = useVortexI18n();
  if (activeTab === 'valuation') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-bold flex items-center gap-2">
            <TrendingDown className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
            Valuación de Stock y Matriz de Artículos Críticos
          </h2>
          <VortexButton variant="primary" size="sm" onClick={onOpenValuationModal}>
            <RefreshCw className="w-4 h-4 mr-1.5" /> Ejecutar Valuación de Cierre
          </VortexButton>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div className="lg:col-span-1 space-y-4">
            <VortexBlockShell
              code="WMS-VAL-01"
              title={t('Historial de Valuaciones Certificadas')}
              subtitle={t('Auditoría de valuación fiscal bajo método de Costo Promedio Ponderado (CPP)')}
            >
              <div className="space-y-3">
                {valuations.map((val) => (
                  <div
                    key={val.id}
                    className="p-3 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)] hover:border-[var(--vtx-accentPrimary)] transition-colors"
                  >
                    <div className="flex items-center justify-between">
                      <span className="font-mono text-xs font-bold text-[var(--vtx-semanticCryoText)]">{val.batchFolio}</span>
                      <VortexStatusBadge status="success" labelOverride={val.valuationStatus} />
                    </div>
                    <div className="mt-2 text-sm font-bold text-[var(--vtx-textPrimary)]">
                      ${val.totalInventoryCostValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })} MXN
                    </div>
                    <div className="text-xs text-[var(--vtx-textMuted)] mt-1 flex justify-between">
                      <span>Método: {val.valuationMethod}</span>
                      <span>{val.totalProductsValuated} SKUs</span>
                    </div>
                    <div className="mt-2 text-[11px] text-[var(--vtx-semanticCritText)] font-semibold">
                      ⚠️ {val.criticalItemsBelowMinimum} artículos bajo nivel mínimo
                    </div>
                  </div>
                ))}
              </div>
            </VortexBlockShell>
          </div>

          <div className="lg:col-span-2">
            <VortexBlockShell
              code="WMS-VAL-02"
              title="Semáforo de Artículos Críticos Bajo Mínimo (Punto de Reorden)"
              subtitle="Refacciones y consumibles críticos con existencia inferior al umbral de seguridad"
            >
              <VortexEnterpriseDataGrid
                columns={criticalItemsColumns}
                data={criticalItems}
                title={t('Articulos Criticos Bajo Minimo')}
                exportFileName="Articulos_Criticos_Almacen"
              />
            </VortexBlockShell>
          </div>
        </div>
      </div>
    );
  }

  if (activeTab === 'kits') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-bold flex items-center gap-2">
            <Boxes className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
            Kits y Paquetes de Refacciones para Mantenimiento
          </h2>
          <VortexButton variant="primary" size="sm" onClick={onOpenKitModal}>
            <Plus className="w-4 h-4 mr-1.5" /> Crear Nuevo Kit
          </VortexButton>
        </div>

        <VortexBlockShell
          code="WMS-KIT-01"
          title={t('Catálogo de Ensambles y Kits Preventivos')}
          subtitle={t('Kits de refacciones para servicios preventivos y correctivos estandarizados')}
        >
          {isLoadingData ? (
            <div className="p-8 flex justify-center"><VortexSpinner /></div>
          ) : (
            <VortexEnterpriseDataGrid
              columns={kitColumns}
              data={kits}
              title={t('Kits de Refacciones')}
              exportFileName="Kits_Refacciones_Mantenimiento"
            />
          )}
        </VortexBlockShell>
      </div>
    );
  }

  if (activeTab === 'reorder-sim') {
    return (
      <div className="space-y-6">
        <div className="flex items-center justify-between">
          <h2 className="text-lg font-bold flex items-center gap-2">
            <TrendingDown className="w-5 h-5 text-[var(--vtx-semanticCryoText)]" />
            Simulador Predictivo de Reorden y Punto de Pedido
          </h2>
        </div>

        <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
          <div className="lg:col-span-1">
            <VortexBlockShell
              code="WMS-SIM-01"
              title="Parámetros de Simulación"
              subtitle={t('Modelo determinístico de punto de reorden y tiempo de entrega de proveedores')}
            >
              <div className="space-y-4">
                <VortexValidatedInput
                  label="Stock Físico Actual"
                  ruleType="DECIMAL"
                  value={String(simCurrentStock)}
                  onChange={(val) => setSimCurrentStock(Number(val) || 0)}
                />
                <VortexValidatedInput
                  label="Stock Mínimo de Seguridad"
                  ruleType="DECIMAL"
                  value={String(simMinStock)}
                  onChange={(val) => setSimMinStock(Number(val) || 0)}
                />
                <VortexValidatedInput
                  label="Stock Máximo de Capacidad"
                  ruleType="DECIMAL"
                  value={String(simMaxStock)}
                  onChange={(val) => setSimMaxStock(Number(val) || 0)}
                />
                <VortexValidatedInput
                  label="Consumo Promedio Diario (Pzas/día)"
                  ruleType="DECIMAL"
                  value={String(simDailyConsumption)}
                  onChange={(val) => setSimDailyConsumption(Number(val) || 0)}
                />
                <VortexValidatedInput
                  label="Lead Time Proveedor (Días)"
                  ruleType="DECIMAL"
                  value={String(simLeadTimeDays)}
                  onChange={(val) => setSimLeadTimeDays(Number(val) || 0)}
                />

                <VortexButton
                  variant="primary"
                  className="w-full mt-2"
                  onClick={handleSimulateReorder}
                  loading={isSubmitting}
                >
                  Simular Punto de Reorden
                </VortexButton>
              </div>
            </VortexBlockShell>
          </div>

          <div className="lg:col-span-2">
            <VortexBlockShell
              code="WMS-SIM-02"
              title={t('Dictamen Predictivo de Abastecimiento')}
              subtitle="Recomendación automatizada de compra y días de cobertura operativa"
            >
              {simResult ? (
                <div className="space-y-6">
                  <div className="grid grid-cols-2 sm:grid-cols-3 gap-4">
                    <div className="p-4 rounded-lg bg-[var(--vtx-bgElevated)] text-center">
                      <span className="text-xs text-[var(--vtx-textMuted)]">Cantidad Sugerida</span>
                      <div className="text-2xl font-bold font-mono text-[var(--vtx-semanticCryoText)] mt-1">
                        {simResult.suggestedReorderQuantity} pzas
                      </div>
                    </div>
                    <div className="p-4 rounded-lg bg-[var(--vtx-bgElevated)] text-center">
                      <span className="text-xs text-[var(--vtx-textMuted)]">Días de Cobertura</span>
                      <div className="text-2xl font-bold font-mono text-[var(--vtx-textPrimary)] mt-1">
                        {simResult.estimatedDaysUntilStockout} días
                      </div>
                    </div>
                    <div className="p-4 rounded-lg bg-[var(--vtx-bgElevated)] text-center">
                      <span className="text-xs text-[var(--vtx-textMuted)]">Nivel de Urgencia</span>
                      <div className="mt-1">
                        <VortexStatusBadge
                          status={simResult.urgencyLevel === 'CRITICAL' ? 'warning' : 'info'}
                          labelOverride={simResult.urgencyLevel}
                        />
                      </div>
                    </div>
                  </div>

                  <div className="p-4 rounded-lg border border-[var(--vtx-borderDefault)] bg-[var(--vtx-bgSurface)]">
                    <h4 className="text-xs font-bold text-[var(--vtx-textMuted)] uppercase tracking-wider">
                      Detalles del Cálculo y Tiempo de Entrega
                    </h4>
                    <p className="text-sm font-mono text-[var(--vtx-textSecondary)] mt-2">
                      {simResult.policyEvaluationDetails}
                    </p>
                  </div>
                </div>
              ) : (
                <div className="p-12 text-center text-[var(--vtx-textMuted)] text-sm">
                  Configure los parámetros y presione "Simular Punto de Reorden" para obtener el cálculo.
                </div>
              )}
            </VortexBlockShell>
          </div>
        </div>
      </div>
    );
  }

  if (activeTab === 'browsers') {
    return (
      <div className="space-y-6">
        <div className="flex flex-wrap gap-2 border-b border-[var(--vtx-borderDefault)] pb-3">
          {BROWSER_OPTIONS.map((b) => (
            <VortexButton
              key={b.key}
              variant={activeBrowserKey === b.key ? 'primary' : 'secondary'}
              size="xs"
              onClick={() => setActiveBrowserKey(b.key)}
            >
              {b.label}
            </VortexButton>
          ))}
        </div>

        {activeBrowserKey ? (
          <VortexBlockShell
            code="WMS-BRW-01"
            title={t('Consulta Tabular de Almacén')}
            subtitle="Vista tabular de movimientos de existencias y kardex general"
          >
            <DynamicBrowserGrid browserKey={activeBrowserKey} companyId={selectedCompanyId} />
          </VortexBlockShell>
        ) : (
          <div className="p-8 text-center text-[var(--vtx-textMuted)] text-sm">
            Seleccione una consulta arriba para desplegar el reporte correspondiente.
          </div>
        )}
      </div>
    );
  }

  return null;
};
