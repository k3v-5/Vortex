import { VortexStatusBadge } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type { OperationalSupplyItemDto } from '../../types/modular-engine';

interface SupplyColumnsOptions {
  tokens: any;
}

export function getSupplyItemColumns({
  tokens,
}: SupplyColumnsOptions): VortexDataTableColumn<OperationalSupplyItemDto>[] {
  return [
    {
      id: 'itemCode',
      header: 'Código',
      accessor: 'itemCode',
      sortable: true,
      render: (row) => (
        <span className="font-mono font-medium" style={{ color: tokens.accentPrimary }}>
          {row.itemCode}
        </span>
      ),
    },
    {
      id: 'name',
      header: 'Descripción',
      accessor: 'name',
      sortable: true,
      render: (row) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {row.name}
        </span>
      ),
    },
    {
      id: 'category',
      header: 'Categoría',
      accessor: 'category',
      sortable: true,
      render: (row) => <span style={{ color: tokens.textMuted }}>{row.category}</span>,
    },
    {
      id: 'unitOfMeasure',
      header: 'U.M.',
      accessor: 'unitOfMeasure',
      align: 'center',
      render: (row) => (
        <span className="font-mono text-xs" style={{ color: tokens.textMuted }}>
          {row.unitOfMeasure}
        </span>
      ),
    },
    {
      id: 'currentStock',
      header: 'Stock Actual',
      accessor: 'currentStock',
      align: 'right',
      sortable: true,
      render: (row) => (
        <span
          className="font-bold"
          style={{ color: row.currentStock <= row.minStock ? tokens.semanticCritText : tokens.textPrimary }}
        >
          {row.currentStock}
        </span>
      ),
    },
    {
      id: 'minMax',
      header: 'Mín / Máx',
      accessor: 'minStock',
      align: 'right',
      render: (row) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {row.minStock} / {row.maxStock}
        </span>
      ),
    },
    {
      id: 'averageCost',
      header: 'Costo Promedio',
      accessor: 'averageCost',
      align: 'right',
      render: (row) => (
        <span className="font-mono" style={{ color: tokens.textPrimary }}>
          ${row.averageCost.toLocaleString('es-MX', { minimumFractionDigits: 2, maximumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'warranty',
      header: 'Garantía',
      align: 'center',
      render: (row) => (
        <span className="text-xs">
          {row.hasWarrantyCoverage ? (
            <span className="text-[var(--vtx-semanticOkText)] font-semibold">{row.warrantyDays} días</span>
          ) : (
            <span style={{ color: tokens.textMuted }}>Sin cobertura</span>
          )}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      accessor: 'status',
      align: 'center',
      render: (row) => <VortexStatusBadge status={row.status} />,
    },
  ];
}
