import React, { useMemo } from 'react';
import {
  VortexTabs,
  VortexButton,
  VortexDataTable,
  VortexDataTableColumn,
  VortexSelect,
  VortexInput, useVortexI18n,
} from '../../components/vortex';
import {
  WarehouseStoreDto,
  WarehouseStockItemDto,
  WarehouseInboundReceiptDto,
  WarehouseOutboundDispatchDto,
  PhysicalInventoryAuditDto,
  InventoryKardexMovementDto,
  WarehouseMovementSummaryDto,
  WarehouseCyclicAuditSummaryDto,
} from '../../types/modular-engine';
import { WarehouseInventoryTab, WarehouseInventoryState } from './useWarehouseInventoryState';
import {
  Zap,
  Repeat,
  FileSpreadsheet,
  Warehouse,
  Package,
  ArrowDownLeft,
  ArrowUpRight,
  ClipboardCheck,
  History,
  Plus,
} from 'lucide-react';

interface WarehouseInventoryTabsProps {
  state: WarehouseInventoryState;
  expressColumns: VortexDataTableColumn<WarehouseMovementSummaryDto>[];
  transferColumns: VortexDataTableColumn<WarehouseMovementSummaryDto>[];
  cyclicColumns: VortexDataTableColumn<WarehouseCyclicAuditSummaryDto>[];
  storeColumns: VortexDataTableColumn<WarehouseStoreDto>[];
  stockColumns: VortexDataTableColumn<WarehouseStockItemDto>[];
  inboundColumns: VortexDataTableColumn<WarehouseInboundReceiptDto>[];
  outboundColumns: VortexDataTableColumn<WarehouseOutboundDispatchDto>[];
  auditColumns: VortexDataTableColumn<PhysicalInventoryAuditDto>[];
  kardexColumns: VortexDataTableColumn<InventoryKardexMovementDto>[];
}

export const WarehouseInventoryTabs: React.FC<WarehouseInventoryTabsProps> = ({
  state,
  expressColumns,
  transferColumns,
  cyclicColumns,
  storeColumns,
  stockColumns,
  inboundColumns,
  outboundColumns,
  auditColumns,
  kardexColumns,
}) => {
  const { t } = useVortexI18n();
  const {
    activeTab,
    setActiveTab,
    expressIssues,
    transfers,
    cyclicAudits106,
    stores,
    stockItems,
    inbounds,
    outbounds,
    audits,
    kardexMovements,
    selectedStoreId,
    setSelectedStoreId,
    searchTerm,
    setSearchTerm,
    statusFilter,
    setStatusFilter,
    setShowExpressIssueModal,
    setShowTransferModal,
    setShowScheduleCyclicModal,
    setShowCreateStoreModal,
    setShowCreateStockModal,
    setShowCreateInboundModal,
    setShowCreateOutboundModal,
    setShowCreateAuditModal,
  } = state;

  const tabItems = useMemo(
    () => [
      { id: 'salidas-express', label: `Vales Express Taller (${expressIssues.length})`, icon: Zap },
      { id: 'traspasos', label: `Traspasos Inter-Bodegas (${transfers.length})`, icon: Repeat },
      { id: 'ciclicos-abc', label: `Conteos Cíclicos ABC (${cyclicAudits106.length})`, icon: FileSpreadsheet },
      { id: 'almacenes', label: `Almacenes & Bodegas (${stores.length})`, icon: Warehouse },
      { id: 'existencias', label: `Existencias & Ubicaciones (${stockItems.length})`, icon: Package },
      { id: 'entradas', label: `Entradas de Proveedor (${inbounds.length})`, icon: ArrowDownLeft },
      { id: 'salidas', label: `Salidas & Despachos OT (${outbounds.length})`, icon: ArrowUpRight },
      { id: 'auditorias', label: `Auditorías Cíclicas (${audits.length})`, icon: ClipboardCheck },
      { id: 'kardex', label: `Kardex Multidimensional (${kardexMovements.length})`, icon: History },
    ],
    [
      expressIssues.length,
      transfers.length,
      cyclicAudits106.length,
      stores.length,
      stockItems.length,
      inbounds.length,
      outbounds.length,
      audits.length,
      kardexMovements.length,
    ]
  );

  return (
    <div className="space-y-4">
      <VortexTabs
        tabs={tabItems}
        activeTab={activeTab}
        onChange={(tabId) => setActiveTab(tabId as WarehouseInventoryTab)}
      />

      {/* Barra de Filtros y Acciones */}
      <div className="flex flex-wrap items-center justify-between gap-3 p-3 bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)]">
        <div className="flex flex-wrap items-center gap-3">
          <div className="w-56">
            <VortexSelect
              label="Filtrar por Almacén"
              value={selectedStoreId ? String(selectedStoreId) : ''}
              onChange={(val) => setSelectedStoreId(val ? Number(val) : undefined)}
              options={[
                { value: '', label: 'Todos los Almacenes' },
                ...stores.map((s) => ({ value: String(s.id), label: `${s.code} - ${s.name}` })),
              ]}
            />
          </div>

          <div className="w-64">
            <VortexInput
              label="Búsqueda rápida"
              value={searchTerm}
              onChange={(val) => setSearchTerm(val)}
              placeholder="SKU, producto, folio..."
            />
          </div>

          {(activeTab === 'entradas' || activeTab === 'salidas' || activeTab === 'auditorias') && (
            <div className="w-48">
              <VortexSelect
                label={t('Estatus')}
                value={statusFilter}
                onChange={(val) => setStatusFilter(val)}
                options={[
                  { value: '', label: 'Todos los Estatus' },
                  { value: 'ReceivedAndStocked', label: 'Ingresado a Stock' },
                  { value: 'PendingInspection', label: 'Pendiente Inspección' },
                  { value: 'Draft', label: 'Borrador / Pendiente' },
                  { value: 'DeliveredAndClosed', label: 'Entregado y Cerrado' },
                  { value: 'ReconciledAndAdjusted', label: 'Conciliado y Ajustado' },
                ]}
              />
            </div>
          )}
        </div>

        <div className="flex items-center gap-2">
          {activeTab === 'salidas-express' && (
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowExpressIssueModal(true)}
            >
              Nuevo Vale Express Taller
            </VortexButton>
          )}

          {activeTab === 'traspasos' && (
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowTransferModal(true)}
            >
              Nuevo Traspaso Inter-Bodegas
            </VortexButton>
          )}

          {activeTab === 'ciclicos-abc' && (
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowScheduleCyclicModal(true)}
            >
              Programar Auditoría ABC
            </VortexButton>
          )}

          {activeTab === 'almacenes' && (
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateStoreModal(true)}
            >
              Nuevo Almacén
            </VortexButton>
          )}

          {activeTab === 'existencias' && (
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateStockModal(true)}
            >
              Registrar / Ajustar SKU
            </VortexButton>
          )}

          {activeTab === 'entradas' && (
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateInboundModal(true)}
            >
              Registrar Entrada
            </VortexButton>
          )}

          {activeTab === 'salidas' && (
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateOutboundModal(true)}
            >
              Nuevo Despacho OT
            </VortexButton>
          )}

          {activeTab === 'auditorias' && (
            <VortexButton
              variant="primary"
              icon={Plus}
              onClick={() => setShowCreateAuditModal(true)}
            >
              Programar Conteo Físico
            </VortexButton>
          )}
        </div>
      </div>

      {/* Tab Content */}
      <div className="bg-[var(--vtx-bgSurface)] rounded-lg border border-[var(--vtx-borderDefault)] overflow-hidden">
        {activeTab === 'salidas-express' && (
          <VortexDataTable
            columns={expressColumns}
            data={expressIssues}
            emptyMessage="No hay vales de salida express registrados para los filtros seleccionados."
          />
        )}

        {activeTab === 'traspasos' && (
          <VortexDataTable
            columns={transferColumns}
            data={transfers}
            emptyMessage="No hay traspasos inter-bodegas registrados."
          />
        )}

        {activeTab === 'ciclicos-abc' && (
          <VortexDataTable
            columns={cyclicColumns}
            data={cyclicAudits106}
            emptyMessage="No hay auditorías cíclicas ABC programadas."
          />
        )}

        {activeTab === 'almacenes' && (
          <VortexDataTable
            columns={storeColumns}
            data={stores}
            emptyMessage="No se encontraron almacenes registrados."
          />
        )}

        {activeTab === 'existencias' && (
          <VortexDataTable
            columns={stockColumns}
            data={stockItems}
            emptyMessage="No hay existencias registradas para este almacén."
          />
        )}

        {activeTab === 'entradas' && (
          <VortexDataTable
            columns={inboundColumns}
            data={inbounds}
            emptyMessage="No hay entradas de almacén registradas."
          />
        )}

        {activeTab === 'salidas' && (
          <VortexDataTable
            columns={outboundColumns}
            data={outbounds}
            emptyMessage="No hay salidas registradas."
          />
        )}

        {activeTab === 'auditorias' && (
          <VortexDataTable
            columns={auditColumns}
            data={audits}
            emptyMessage="No hay auditorías físicas programadas."
          />
        )}

        {activeTab === 'kardex' && (
          <VortexDataTable
            columns={kardexColumns}
            data={kardexMovements}
            emptyMessage="No hay movimientos en el Kardex para los criterios seleccionados."
          />
        )}
      </div>
    </div>
  );
};
