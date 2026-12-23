import React from 'react';
import { Plus, RotateCcw, Truck, Receipt } from 'lucide-react';
import {
  VortexButton,
  VortexBlockShell,
  VortexEnterpriseDataGrid,
  VortexInput,
  VortexSelect,
  useVortexTheme,
 useVortexI18n, } from '../../components/vortex';
import { DynamicBrowserGrid } from '../../components/modular/DynamicBrowserGrid';
import { LookupPicker } from '../../components/modular/LookupPicker';
import type { WarehousePartsTab } from './types';
import type { useWarehousePartsOperations } from './useWarehousePartsOperations';
import type { useWarehousePartsForms } from './useWarehousePartsForms';
import type { useWarehousePartsColumns } from './warehousePartsColumns';

interface WarehousePartsTabsProps {
  activeTab: WarehousePartsTab;
  companyId: number;
  ops: ReturnType<typeof useWarehousePartsOperations>;
  forms: ReturnType<typeof useWarehousePartsForms>;
  columns: ReturnType<typeof useWarehousePartsColumns>;
}

export const browserOptions = [
  { key: 'brw-general-historico-entradas-almacen', label: 'Histórico General de Entradas a Almacén' },
  { key: 'brw-historico-entradas-almacen', label: 'Histórico Detallado de Entradas y Recepciones' },
  { key: 'brw-reporte-entrada-almacen', label: 'Reporte Ejecutivo de Entradas a Almacén' },
  { key: 'brw-productos-almacenes-general', label: 'Catálogo Maestro de Productos y Refacciones' },
  { key: 'brw-requisicion-refacciones', label: 'Requisiciones de Refacciones por Taller' },
  { key: 'brw-requisicion-sin-articulo', label: 'Requisiciones Especiales Sin Artículo Codificado' },
  { key: 'brw-reporte-requisiciones-por-usuario', label: 'Auditoría de Requisiciones por Solicitante' },
  { key: 'brw-solicitud-almacen-a-orden', label: 'Solicitudes Vinculadas a Órdenes de Mantenimiento' },
  { key: 'brw-solicitud-almacen-a-orden-compra-reporte', label: 'Reporte Solicitudes vs Órdenes de Compra' },
  { key: 'brw-conciliar-salidas-almacen-consigna-factura', label: 'Conciliación de Salidas en Consignación vs Facturas' },
  { key: 'brw-entradas-almacen-sin-ordenes-compra', label: 'Entradas a Almacén Sin Orden de Compra' },
  { key: 'brw-existencia-almacen', label: 'Existencias y Balances Físicos por Almacén' },
  { key: 'brw-material-recuperado', label: 'Control de Material Recuperado y Cores' },
  { key: 'brw-recupera-articulo', label: 'Evaluación Técnica de Artículos en Recuperación' },
];

export const lookupOptions = [
  { key: 'pick-solicitud-almacen', label: 'Solicitudes de Almacén' },
  { key: 'pick-solicitud-almacen-v2', label: 'Solicitudes de Almacén v2' },
  { key: 'pick-salida-almacen', label: 'Salidas y Vales de Almacén' },
  { key: 'pick-salida-almacen-num-serie', label: 'Salidas con Número de Serie' },
  { key: 'pick-traspasos-entre-almacen', label: 'Traspasos Interalmacenes' },
  { key: 'pick-documentos-requisicion', label: 'Documentos y Requisiciones' },
  { key: 'pick-productos-almacenes-general', label: 'Productos y Refacciones' },
  { key: 'pick-material-recuperado', label: 'Material Recuperado' },
  { key: 'pick-recupera-articulo', label: 'Artículos para Recuperación' },
  { key: 'pick-existencias-almacen', label: 'Existencias y Stocks de Almacén' },
];

export const WarehousePartsTabs: React.FC<WarehousePartsTabsProps> = ({
  activeTab,
  companyId,
  ops,
  forms,
  columns,
}) => {
  const { t } = useVortexI18n();
  const { tokens } = useVortexTheme();

  return (
    <>
      {activeTab === 'parts-catalog' && (
        <VortexBlockShell
          blockId="blk-parts-catalog"
          title={t('Catálogo Maestro de Refacciones y Existencias')}
          code="ALM-PARTS"
          subtitle={t('Control de inventario, punto de reorden, ubicación en pasillo/anaquel y trazabilidad de series')}
          headerExtra={
            <div className="flex items-center gap-2">
              <div className="w-64">
                <VortexInput
                  type="text"
                  placeholder={t('Buscar por parte o descripción...')}
                  value={ops.searchCatalogTerm}
                  onChange={(val) => ops.setSearchCatalogTerm(val)}
                />
              </div>
              <VortexButton
                size="sm"
                variant="primary"
                onClick={() => forms.setIsNewPartModalOpen(true)}
                icon={Plus}
              >
                Nueva Refacción
              </VortexButton>
            </div>
          }
        >
          <VortexEnterpriseDataGrid
            data={ops.parts}
            columns={columns.partCatalogColumns}
            title="Refacciones en Almacén"
            subtitle={t('Listado consolidado de piezas, existencias y costos unitarios')}
            onDrillDownRow={(row) =>
              forms.setDetailModalItem({
                title: `Detalle de Refacción: ${row.partNumber}`,
                data: row,
              })
            }
          />
        </VortexBlockShell>
      )}

      {activeTab === 'requisitions' && (
        <VortexBlockShell
          blockId="blk-requisitions"
          title="Requisiciones de Refacciones a Órdenes de Mantenimiento"
          code="ALM-REQS"
          subtitle="Solicitudes de mecánicos y jefes de taller para unidades vehiculares"
          headerExtra={
            <div className="flex items-center gap-2">
              <div className="w-48">
                <VortexSelect
                  value={ops.requisitionStatusFilter}
                  onChange={(val) => ops.setRequisitionStatusFilter(val)}
                  options={[
                    { value: '', label: 'Todos los Estados' },
                    { value: 'PENDIENTE', label: 'PENDIENTE' },
                    { value: 'AUTORIZADA', label: 'AUTORIZADA' },
                    { value: 'DESPACHADA', label: 'DESPACHADA' },
                  ]}
                />
              </div>
              <VortexButton
                size="sm"
                variant="primary"
                onClick={() => forms.setIsNewRequisitionModalOpen(true)}
                icon={Plus}
              >
                
                {t('Nueva Requisición')}
              </VortexButton>
            </div>
          }
        >
          <VortexEnterpriseDataGrid
            data={ops.requisitions}
            columns={columns.requisitionColumns}
            title="Requisiciones Activas"
            subtitle={t('Flujo de aprobación y suministro directo para órdenes de trabajo')}
            onDrillDownRow={(row) =>
              forms.setDetailModalItem({
                title: `Requisición ${row.requisitionFolio}`,
                data: row,
              })
            }
          />
        </VortexBlockShell>
      )}

      {activeTab === 'movements' && (
        <VortexBlockShell
          blockId="blk-movements"
          title={t('Kardex de Movimientos: Entradas, Salidas y Ajustes')}
          code="ALM-MOV"
          subtitle="Trazabilidad con números de serie, documentos de referencia y receptores"
          headerExtra={
            <VortexButton
              size="sm"
              variant="primary"
              onClick={() => forms.setIsNewMovementModalOpen(true)}
              icon={Plus}
            >
              
              {t('Registrar Movimiento')}
            </VortexButton>
          }
        >
          <VortexEnterpriseDataGrid
            data={ops.movements}
            columns={columns.movementColumns}
            title={t('Kardex de Almacén')}
            subtitle={t('Bitácora de entradas por devolución, salidas a taller y traspasos')}
            onDrillDownRow={(row) =>
              forms.setDetailModalItem({
                title: `Movimiento ${row.movementFolio}`,
                data: row,
              })
            }
          />
        </VortexBlockShell>
      )}

      {activeTab === 'recoveries-transfers' && (
        <div className="space-y-6">
          <VortexBlockShell
            blockId="blk-material-recoveries"
            title={t('Material Recuperado y Cores Remanufacturables')}
            code="ALM-REC"
            subtitle={t('Inspección técnica, valuación asignada y reingreso al inventario de piezas usadas o a reconstrucción')}
            headerExtra={
              <VortexButton
                size="sm"
                variant="primary"
                onClick={() => forms.setIsNewRecoveryModalOpen(true)}
                icon={RotateCcw}
              >
                Registrar Recuperación
              </VortexButton>
            }
          >
            <VortexEnterpriseDataGrid
              data={ops.recoveries}
              columns={columns.recoveryColumns}
              title={t('Cores y Piezas Técnicamente Recuperadas')}
              subtitle={t('Evaluación de condición técnica y valor asignado de rescate')}
              onDrillDownRow={(row) =>
                forms.setDetailModalItem({
                  title: `Recuperación ${row.recoveryFolio}`,
                  data: row,
                })
              }
            />
          </VortexBlockShell>

          <VortexBlockShell
            blockId="blk-inter-transfers"
            title="Traspasos y Transferencias Inter-Almacén"
            code="ALM-TRF"
            subtitle={t('Balanceo de existencias entre sucursales, almacenes centrales y móviles')}
            headerExtra={
              <VortexButton
                size="sm"
                variant="primary"
                onClick={() => forms.setIsNewTransferModalOpen(true)}
                icon={Truck}
              >
                Nuevo Traspaso
              </VortexButton>
            }
          >
            <VortexEnterpriseDataGrid
              data={ops.transfers}
              columns={columns.transferColumns}
              title="Transferencias en Tránsito y Completadas"
              subtitle={t('Monitoreo de despacho, transportador y recepción en destino')}
              onDrillDownRow={(row) =>
                forms.setDetailModalItem({
                  title: `Traspaso ${row.transferFolio}`,
                  data: row,
                })
              }
            />
          </VortexBlockShell>
        </div>
      )}

      {activeTab === 'consignments' && (
        <VortexBlockShell
          blockId="blk-consignments"
          title={t('Control y Conciliación de Refacciones en Consignación')}
          code="ALM-CSG"
          subtitle={t('Cotejo de piezas consumidas en almacén contra facturas emitidas por proveedores')}
          headerExtra={
            <VortexButton
              size="sm"
              variant="primary"
              onClick={() => forms.setIsNewConsignmentModalOpen(true)}
              icon={Receipt}
            >
              Nueva Conciliación
            </VortexButton>
          }
        >
          <VortexEnterpriseDataGrid
            data={ops.consignments}
            columns={columns.consignmentColumns}
            title={t('Conciliaciones de Consignación')}
            subtitle={t('Monitoreo de consumos facturados vs existencias liquidadas')}
            onDrillDownRow={(row) =>
              forms.setDetailModalItem({
                title: `Conciliación ${row.reconciliationFolio}`,
                data: row,
              })
            }
          />
        </VortexBlockShell>
      )}

      {activeTab === 'browsers' && (
        <div className="space-y-4">
          <div
            className="p-4 rounded-lg border flex flex-col md:flex-row md:items-center justify-between gap-3"
            style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
          >
            <div>
              <h3 className="font-semibold text-sm">Motor Genérico de Consultas de Almacén</h3>
              <p className="text-xs opacity-75">Seleccione la vista tabular que desea ejecutar:</p>
            </div>
            <div className="w-80">
              <VortexSelect
                value={ops.selectedBrowserKey}
                onChange={(val) => ops.setSelectedBrowserKey(val)}
                options={browserOptions.map((opt) => ({
                  value: opt.key,
                  label: `${opt.label} (${opt.key})`,
                }))}
              />
            </div>
          </div>

          <DynamicBrowserGrid
            browserKey={ops.selectedBrowserKey}
            companyId={companyId}
          />
        </div>
      )}

      {activeTab === 'lookups' && (
        <div className="space-y-4">
          <div
            className="p-4 rounded-lg border flex flex-col md:flex-row md:items-center justify-between gap-3"
            style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
          >
            <div>
              <h3 className="font-semibold text-sm">Búsqueda Rápida de Refacciones y Almacén</h3>
              <p className="text-xs opacity-75">Selección ágil de artículos, vales y transferencias:</p>
            </div>
            <div className="w-80">
              <VortexSelect
                value={ops.selectedLookupKey}
                onChange={(val) => {
                  ops.setSelectedLookupKey(val);
                  ops.setSelectedLookupItem(null);
                }}
                options={lookupOptions.map((opt) => ({
                  value: opt.key,
                  label: opt.label,
                }))}
              />
            </div>
          </div>

          <div
            className="p-6 rounded-lg border flex flex-col gap-4"
            style={{ backgroundColor: tokens.bgSurface, borderColor: tokens.borderDefault }}
          >
            <div className="max-w-md">
              <label className="block text-xs font-medium mb-1.5 opacity-80">
                Búsqueda Interactiva en Catálogo
              </label>
              <LookupPicker
                lookupKey={ops.selectedLookupKey}
                value={ops.selectedLookupItem?.id}
                onSelect={(item) => ops.setSelectedLookupItem(item)}
                placeholder={t('Haga clic para buscar en el catálogo...')}
                companyId={companyId}
              />
            </div>

            {ops.selectedLookupItem && (
              <div
                className="p-4 rounded border text-xs font-mono space-y-1.5"
                style={{ backgroundColor: tokens.bgElevated, borderColor: tokens.borderDefault }}
              >
                <div className="font-bold text-sm" style={{ color: tokens.accentPrimary }}>
                  
                  {t('Elemento Seleccionado:')}
                </div>
                <div><strong>ID:</strong> {ops.selectedLookupItem.id}</div>
                <div><strong>{t('Código:')}</strong> {ops.selectedLookupItem.code}</div>
                <div><strong>{t('Descripción:')}</strong> {ops.selectedLookupItem.description}</div>
              </div>
            )}
          </div>
        </div>
      )}
    </>
  );
};
