import { Plus, Navigation, Calculator } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexTabs,
  VortexSpinner,
  VortexDataTable,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import {
  CapitalizableAssetDto,
  LookupItem,
} from '../../types/modular-engine';
import { FixedAssetsTrackingTab } from './useFixedAssetsTrackingState';
import { createFixedAssetsColumns } from './fixedAssetsTrackingColumns';

interface FixedAssetsTrackingTabsProps {
  activeTab: FixedAssetsTrackingTab;
  setActiveTab: (tab: FixedAssetsTrackingTab) => void;
  loading: boolean;
  assets: CapitalizableAssetDto[];
  onOpenDetail: (assetId: number) => void;
  onOpenCategoryModal: () => void;
  onOpenTelemetryModal: () => void;
  onOpenDepreciationModal: () => void;
  onOpenInvoiceModal: () => void;
  selectedLookupItem: LookupItem | null;
  setSelectedLookupItem: (item: LookupItem | null) => void;
}

export function FixedAssetsTrackingTabs({
  activeTab,
  setActiveTab,
  loading,
  assets,
  onOpenDetail,
  onOpenCategoryModal,
  onOpenTelemetryModal,
  onOpenDepreciationModal,
  onOpenInvoiceModal,
  selectedLookupItem,
  setSelectedLookupItem,
}: FixedAssetsTrackingTabsProps) {
  const { t } = useVortexI18n();
  const columns = createFixedAssetsColumns(onOpenDetail);

  return (
    <>
      <VortexTabs
        tabs={[
          { id: 'fleet-assets', label: 'Flota Capitalizable & Activos' },
          { id: 'telemetry-map', label: 'Rastreo Satelital & Telemetría' },
          { id: 'depreciation', label: 'Depreciación Fiscal & Contable' },
          { id: 'invoicing', label: 'Facturación de Activos & USA' },
          { id: 'lookups', label: 'Selectores Pick de Activos' },
        ]}
        activeTab={activeTab}
        onChange={(tab) => setActiveTab(tab as FixedAssetsTrackingTab)}
      />

      {activeTab === 'fleet-assets' && (
        <VortexBlockShell
          businessRulesKey="fleet"
          title="Padrón de Activos Capitalizables de Flota"
          subtitle="Tractocamiones, semirremolques, plataformas y activos fijos con trazabilidad de costos"
          headerExtra={
            <VortexButton
              variant="secondary"
              size="sm"
              icon={Plus}
              onClick={onOpenCategoryModal}
            >
              Nueva Categoría
            </VortexButton>
          }
        >
          {loading ? (
            <div className="py-12 flex justify-center">
              <VortexSpinner size="lg" />
            </div>
          ) : (
            <VortexDataTable<CapitalizableAssetDto>
              data={assets}
              rowKey="id"
              emptyText="No hay activos fijos registrados. Haga clic en 'Nuevo Activo Vehicular' para dar de alta el primer activo de la flota."
              columns={columns}
            />
          )}
        </VortexBlockShell>
      )}

      {activeTab === 'telemetry-map' && (
        <div className="space-y-6">
          <div className="flex justify-end gap-3">
            <VortexButton
              variant="secondary"
              icon={Navigation}
              onClick={onOpenTelemetryModal}
            >
              Simular Ingesta Telemática GPS
            </VortexButton>
          </div>

          <VortexBlockShell
            title={t('Monitoreo en Tiempo Real de Posición de Activos')}
            subtitle={t('Explorador dinámico sincronizado con proveedores telemáticos TTK, Samsara y Orbcomm')}
          >
            <DynamicBrowserGrid browserKey="brw-posicion-de-activos" />
          </VortexBlockShell>

          <VortexBlockShell
            title="Telemetría Satelital y Odómetros Acumulados"
            subtitle={t('Auditoría de velocidades de crucero, geocercas y bitácora de posiciones')}
          >
            <DynamicBrowserGrid browserKey="brw-rastreo-activos" />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'depreciation' && (
        <div className="space-y-6">
          <div className="flex justify-end gap-3">
            <VortexButton
              variant="primary"
              icon={Calculator}
              onClick={onOpenDepreciationModal}
            >
              
              {t('Calcular Depreciación Mensual')}
            </VortexButton>
          </div>

          <VortexBlockShell
            title={t('Cédula Fiscal y Contable de Depreciación')}
            subtitle={t('Cálculo mensualizado por línea recta y tasas SAT oficiales por categoría de activo')}
          >
            <DynamicBrowserGrid browserKey="brw-reporte-depreciacion-unidad" />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'invoicing' && (
        <div className="space-y-6">
          <div className="flex justify-end gap-3">
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={onOpenInvoiceModal}
            >
              Registrar Factura de Activo
            </VortexButton>
          </div>

          <VortexBlockShell
            title={t('Facturación y Enajenación de Activos Capitalizables')}
            subtitle={t('Comprobantes fiscales CFDI y facturas transfronterizas de exportación / USA')}
          >
            <DynamicBrowserGrid browserKey="brw-reporte-facturacion-activos" />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'lookups' && (
        <VortexBlockShell
          title={t('Consola de Selectores de Activos Fijos & Flota')}
          subtitle="Verificación interactiva de los selectores Pick registrados en el motor universal"
        >
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            <div className="space-y-2">
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
                Selector de Posición de Activos
              </label>
              <LookupPicker
                lookupKey="pick-posicion-activos"
                value={selectedLookupItem?.id}
                onSelect={(item) => setSelectedLookupItem(item)}
                placeholder={t('Buscar activo móvil...')}
              />
            </div>

            <div className="space-y-2">
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
                Selección de Activos Capitalizables
              </label>
              <LookupPicker
                lookupKey="pick-seleccion-activos"
                value={selectedLookupItem?.id}
                onSelect={(item) => setSelectedLookupItem(item)}
                placeholder="Seleccionar activo..."
              />
            </div>

            <div className="space-y-2">
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
                Activos Motrices y Flota Pesada
              </label>
              <LookupPicker
                lookupKey="pick-activo-motriz"
                value={selectedLookupItem?.id}
                onSelect={(item) => setSelectedLookupItem(item)}
                placeholder={t('Buscar unidad motriz...')}
              />
            </div>

            <div className="space-y-2">
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
                Tipos de Activos por Unidad
              </label>
              <LookupPicker
                lookupKey="pick-tipo-activo-unidad"
                value={selectedLookupItem?.id}
                onSelect={(item) => setSelectedLookupItem(item)}
                placeholder="Seleccionar tipo de activo..."
              />
            </div>

            <div className="space-y-2">
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
                Facturas de Activos - Pedidos Asignados
              </label>
              <LookupPicker
                lookupKey="pick-factura-activo-pedidos-asignados"
                value={selectedLookupItem?.id}
                onSelect={(item) => setSelectedLookupItem(item)}
                placeholder={t('Consultar factura de activo...')}
              />
            </div>

            <div className="space-y-2">
              <label className="text-xs font-semibold text-[var(--vtx-textSecondary)]">
                Conceptos de Facturación de Activos
              </label>
              <LookupPicker
                lookupKey="pick-factura-activos-conceptos"
                value={selectedLookupItem?.id}
                onSelect={(item) => setSelectedLookupItem(item)}
                placeholder={t('Buscar concepto SAT...')}
              />
            </div>
          </div>

          {selectedLookupItem && (
            <div className="mt-6 p-4 bg-[var(--vtx-bgElevated)] border border-[var(--vtx-semanticCryoBorder)] rounded-lg">
              <div className="text-xs text-[var(--vtx-semanticCryoText)] font-semibold mb-1">
                Registro Seleccionado:
              </div>
              <div className="text-sm text-[var(--vtx-textPrimary)] font-mono">
                ID: {selectedLookupItem.id} | Descripción:{' '}
                {selectedLookupItem.description}
              </div>
            </div>
          )}
        </VortexBlockShell>
      )}
    </>
  );
}
