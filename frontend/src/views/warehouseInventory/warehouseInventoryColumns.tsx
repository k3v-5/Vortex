import { VortexDataTableColumn, VortexStatusBadge } from '../../components/vortex';
import {
  WarehouseStoreDto,
  WarehouseStockItemDto,
  InventoryKardexMovementDto,
} from '../../types/modular-engine';

export const getStoreColumns = (): VortexDataTableColumn<WarehouseStoreDto>[] => [
  {
    header: 'Código / Nombre Almacén',
    render: (s) => (
      <div className="font-medium text-[var(--vtx-textPrimary)]">
        <span className="font-bold text-[var(--vtx-semanticCryoText)]">{s.code}</span> - {s.name}
        {s.isDefault && (
          <span className="ml-2 inline-flex items-center px-2 py-0.5 rounded text-xs font-medium bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]">
            Principal
          </span>
        )}
      </div>
    ),
  },
  {
    header: 'Tipo Almacén',
    render: (s) => <span className="text-[var(--vtx-textSecondary)]">{s.warehouseType}</span>,
  },
  {
    header: 'Ubicación / Ciudad',
    render: (s) => <span className="text-[var(--vtx-textSecondary)]">{s.city}, {s.state}</span>,
  },
  {
    header: 'Responsable',
    render: (s) => <span className="text-[var(--vtx-textSecondary)]">{s.managerName}</span>,
  },
  {
    header: 'Capacidad (m³)',
    align: 'right',
    render: (s) => <span className="font-mono text-[var(--vtx-textSecondary)]">{s.storageCapacityM3.toLocaleString()} m³</span>,
  },
  {
    header: 'SKUs Activos',
    align: 'right',
    render: (s) => <span className="font-semibold text-[var(--vtx-semanticCryoText)]">{s.totalActiveSkusCount}</span>,
  },
  {
    header: 'Valuación Total',
    align: 'right',
    render: (s) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">
        ${s.totalValuationAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: () => <VortexStatusBadge status="ACTIVE" labelOverride="Activo" />,
  },
];

export const getStockColumns = (): VortexDataTableColumn<WarehouseStockItemDto>[] => [
  {
    header: 'Almacén',
    render: (item) => <span className="font-semibold text-[var(--vtx-textSecondary)]">{item.warehouseCode}</span>,
  },
  {
    header: 'SKU / Descripción',
    render: (item) => (
      <div>
        <span className="font-bold text-[var(--vtx-textPrimary)]">{item.productCode}</span>
        <div className="text-xs text-[var(--vtx-textMuted)]">{item.description}</div>
      </div>
    ),
  },
  {
    header: 'Categoría / UDM',
    render: (item) => <span className="text-[var(--vtx-textSecondary)]">{item.productCategory} ({item.unitOfMeasure})</span>,
  },
  {
    header: 'Ubicación (Rack/Bin)',
    render: (item) => (
      <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)] bg-[var(--vtx-semanticCryoBg)] px-1 py-0.5 rounded">
        {item.binLocation || `${item.aisle}-${item.rack}-${item.shelf}`}
      </span>
    ),
  },
  {
    header: 'Existencia Física',
    align: 'right',
    render: (item) => <span className="font-bold text-[var(--vtx-textPrimary)]">{item.currentPhysicalStock.toLocaleString()}</span>,
  },
  {
    header: 'Disponible',
    align: 'right',
    render: (item) => <span className="font-medium text-[var(--vtx-semanticOkText)]">{item.availableStock.toLocaleString()}</span>,
  },
  {
    header: 'Punto Reorden',
    align: 'right',
    render: (item) => {
      const isLowStock = item.currentPhysicalStock <= item.reorderPoint;
      return (
        <span
          className={`inline-flex items-center px-2 py-0.5 rounded text-xs font-semibold ${
            isLowStock ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]'
          }`}
        >
          {item.reorderPoint} (Mín: {item.minimumStock})
        </span>
      );
    },
  },
  {
    header: 'Costo Promedio (NIF C-4)',
    align: 'right',
    render: (item) => (
      <span className="font-mono text-[var(--vtx-textPrimary)]">
        ${item.averageUnitCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Valor Inventario',
    align: 'right',
    render: (item) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)]">
        ${item.totalInventoryValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
];

export const getKardexColumns = (): VortexDataTableColumn<InventoryKardexMovementDto>[] => [
  {
    header: 'Fecha / Movimiento',
    render: (kx) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{kx.movementFolio}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">
          {new Date(kx.movementDateUtc).toLocaleDateString()}
        </div>
      </div>
    ),
  },
  {
    header: 'Almacén',
    render: (kx) => <span className="text-[var(--vtx-textSecondary)]">{kx.warehouseName}</span>,
  },
  {
    header: 'Tipo Transacción',
    render: (kx) => <span className="font-medium text-[var(--vtx-textPrimary)]">{kx.movementType}</span>,
  },
  {
    header: 'SKU / Producto',
    render: (kx) => (
      <div>
        <span className="font-bold text-[var(--vtx-textPrimary)]">{kx.productCode}</span>
        <div className="text-xs text-[var(--vtx-textMuted)]">{kx.description}</div>
      </div>
    ),
  },
  {
    header: 'Movimiento',
    align: 'right',
    render: (kx) => (
      <span
        className={`font-bold ${
          kx.quantityChange > 0
            ? 'text-[var(--vtx-semanticOkText)]'
            : kx.quantityChange < 0
            ? 'text-[var(--vtx-semanticCritText)]'
            : 'text-[var(--vtx-textSecondary)]'
        }`}
      >
        {kx.quantityChange > 0 ? `+${kx.quantityChange}` : kx.quantityChange}
      </span>
    ),
  },
  {
    header: 'Saldo Final',
    align: 'right',
    render: (kx) => <span className="font-bold text-[var(--vtx-textPrimary)]">{kx.balanceQuantity}</span>,
  },
  {
    header: 'Costo Unitario',
    align: 'right',
    render: (kx) => (
      <span className="font-mono text-[var(--vtx-textSecondary)]">
        ${kx.unitCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Importe Transacción',
    align: 'right',
    render: (kx) => (
      <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
        ${kx.totalTransactionValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Valor Saldo',
    align: 'right',
    render: (kx) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
        ${kx.balanceTotalValue.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Referencia',
    render: (kx) => <span className="text-xs text-[var(--vtx-textSecondary)]">{kx.referenceDocument}</span>,
  },
];
