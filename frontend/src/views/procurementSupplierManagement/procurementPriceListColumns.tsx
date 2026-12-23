import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type { ProcurementSupplierPriceListDto } from '../../types/modular-engine';

interface PriceListColumnsOptions {
  tokens: any;
  onOpenItems: (row: ProcurementSupplierPriceListDto) => void;
}

export function getPriceListColumns({
  tokens,
  onOpenItems,
}: PriceListColumnsOptions): VortexDataTableColumn<ProcurementSupplierPriceListDto>[] {
  return [
    {
      id: 'listCode',
      header: 'Código Lista',
      accessor: 'listCode',
      sortable: true,
      render: (row) => (
        <span className="font-mono font-bold" style={{ color: tokens.accentPrimary }}>
          {row.listCode}
        </span>
      ),
    },
    {
      id: 'supplierName',
      header: 'Proveedor',
      accessor: 'supplierName',
      sortable: true,
      render: (row) => (
        <div>
          <div className="font-medium" style={{ color: tokens.textPrimary }}>
            {row.supplierName}
          </div>
          <div className="text-xs" style={{ color: tokens.textMuted }}>
            RFC: {row.supplierRfc}
          </div>
        </div>
      ),
    },
    {
      id: 'currency',
      header: 'Moneda',
      accessor: 'currency',
      align: 'center',
      render: (row) => (
        <span className="font-mono text-xs px-2 py-0.5 rounded border" style={{ borderColor: tokens.borderDefault }}>
          {row.currency}
        </span>
      ),
    },
    {
      id: 'validity',
      header: 'Vigencia',
      accessor: 'startDate',
      render: (row) => (
        <span className="text-xs" style={{ color: tokens.textMuted }}>
          {new Date(row.startDate).toLocaleDateString('es-MX')} al {new Date(row.endDate).toLocaleDateString('es-MX')}
        </span>
      ),
    },
    {
      id: 'defaultDiscountPercent',
      header: 'Desc. Base',
      accessor: 'defaultDiscountPercent',
      align: 'right',
      render: (row) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {row.defaultDiscountPercent.toFixed(1)}%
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
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (row) => (
        <VortexButton
          variant="secondary"
          size="xs"
          onClick={(e) => {
            e?.stopPropagation();
            onOpenItems(row);
          }}
        >
          Ver Artículos ({row.totalItemsCount})
        </VortexButton>
      ),
    },
  ];
}
