import { useMemo } from 'react';
import {
  useVortexTheme,
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';
import type { VortexGridColumnConfig } from '../../components/vortex/VortexEnterpriseDataGrid';
import {
  ProcurementPurchaseOrderDto,
  ProcurementVendorInvoiceDto,
} from '../../types/modular-engine';
import { FileText } from 'lucide-react';

interface OrderColumnsProps {
  onOpenApproval: (order: ProcurementPurchaseOrderDto) => void;
}

export const useProcurementOrderColumns = ({
  onOpenApproval,
}: OrderColumnsProps) => {
  const { tokens } = useVortexTheme();

  const orderColumns: VortexGridColumnConfig<ProcurementPurchaseOrderDto>[] = useMemo(
    () => [
      {
        key: 'orderFolio',
        label: 'Folio OC',
        width: 140,
        render: (row) => (
          <span className="font-semibold text-xs font-mono" style={{ color: tokens.accentPrimary }}>
            {row.orderFolio}
          </span>
        ),
      },
      {
        key: 'vendorName',
        label: 'Proveedor',
        width: 240,
        render: (row) => (
          <div>
            <div className="font-medium text-xs">{row.vendorName}</div>
            <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{row.vendorRfc}</div>
          </div>
        ),
      },
      {
        key: 'destinationName',
        label: 'Destino / Almacén',
        width: 180,
        render: (row) => (
          <span className="text-xs text-[var(--vtx-textSecondary)]">
            {row.destinationName || row.destinationType}
          </span>
        ),
      },
      {
        key: 'subtotal',
        label: 'Subtotal',
        width: 120,
        align: 'right',
        render: (row) => (
          <span className="text-xs font-mono">
            ${row.subtotal?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
        ),
      },
      {
        key: 'taxAmount',
        label: 'IVA',
        width: 100,
        align: 'right',
        render: (row) => (
          <span className="text-xs text-[var(--vtx-textMuted)] font-mono">
            ${row.taxAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
        ),
      },
      {
        key: 'totalAmount',
        label: 'Total',
        width: 130,
        align: 'right',
        render: (row) => (
          <span className="font-bold text-xs font-mono" style={{ color: tokens.accentPrimary }}>
            ${row.totalAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {row.currency}
          </span>
        ),
      },
      {
        key: 'approvalStatus',
        label: 'Estatus Firma',
        width: 140,
        align: 'center',
        render: (row) => {
          const status =
            row.approvalStatus === 'AUTHORIZED'
              ? 'OK'
              : row.approvalStatus === 'REJECTED'
              ? 'ERROR'
              : row.approvalStatus === 'IN_REVIEW'
              ? 'WARNING'
              : 'INFO';

          const label =
            row.approvalStatus === 'AUTHORIZED'
              ? 'AUTORIZADA'
              : row.approvalStatus === 'REJECTED'
              ? 'RECHAZADA'
              : row.approvalStatus === 'IN_REVIEW'
              ? `NIVEL ${row.currentApprovalLevel}/${row.requiredApprovalLevels}`
              : 'PENDIENTE';

          return <VortexStatusBadge status={status} labelOverride={label} />;
        },
      },
      {
        key: 'id',
        label: 'Acciones',
        width: 140,
        align: 'center',
        render: (row) => (
          <div className="flex items-center justify-center space-x-1">
            {row.approvalStatus !== 'AUTHORIZED' && row.approvalStatus !== 'REJECTED' ? (
              <VortexButton
                variant="secondary"
                size="sm"
                onClick={() => onOpenApproval(row)}
              >
                Firma
              </VortexButton>
            ) : (
              <span className="text-[10px] text-[var(--vtx-textMuted)] font-medium">Completada</span>
            )}
          </div>
        ),
      },
    ],
    [tokens, onOpenApproval]
  );

  const invoiceColumns: VortexGridColumnConfig<ProcurementVendorInvoiceDto>[] = useMemo(
    () => [
      {
        key: 'invoiceFolio',
        label: 'Serie / Folio',
        width: 130,
        render: (row) => (
          <span className="font-semibold text-xs font-mono" style={{ color: tokens.accentPrimary }}>
            {row.invoiceSeries ? `${row.invoiceSeries}-${row.invoiceFolio}` : row.invoiceFolio}
          </span>
        ),
      },
      {
        key: 'vendorName',
        label: 'Proveedor',
        width: 220,
        render: (row) => (
          <div>
            <div className="font-medium text-xs">{row.vendorName}</div>
            <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono">{row.vendorRfc}</div>
          </div>
        ),
      },
      {
        key: 'fiscalUuid',
        label: 'UUID Fiscal SAT',
        width: 220,
        render: (row) => (
          <span className="font-mono text-[10px] text-[var(--vtx-textMuted)] truncate block max-w-[210px]" title={row.fiscalUuid}>
            {row.fiscalUuid || 'SIN TIMBRE'}
          </span>
        ),
      },
      {
        key: 'dueDateUtc',
        label: 'Vencimiento',
        width: 110,
        render: (row) => (
          <span className="text-xs text-[var(--vtx-textSecondary)]">
            {row.dueDateUtc ? new Date(row.dueDateUtc).toLocaleDateString('es-MX') : '-'}
          </span>
        ),
      },
      {
        key: 'totalAmount',
        label: 'Importe Total',
        width: 130,
        align: 'right',
        render: (row) => (
          <span className="font-bold text-xs font-mono" style={{ color: tokens.accentPrimary }}>
            ${row.totalAmount?.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
          </span>
        ),
      },
      {
        key: 'status',
        label: 'Estatus',
        width: 130,
        align: 'center',
        render: (row) => {
          const status =
            row.status === 'PAID'
              ? 'OK'
              : row.status === 'PARTIALLY_PAID'
              ? 'WARNING'
              : 'INFO';
          return <VortexStatusBadge status={status} labelOverride={row.status || 'REGISTRADA'} />;
        },
      },
      {
        key: 'id',
        label: 'Acciones',
        width: 130,
        align: 'center',
        render: (row) => (
          <VortexButton
            variant="ghost"
            size="xs"
            icon={FileText}
            onClick={() => {
              if (row.pdfUrl) window.open(row.pdfUrl, '_blank');
              else if (row.xmlUrl) window.open(row.xmlUrl, '_blank');
              else if (row.fiscalUuid) void navigator.clipboard?.writeText(row.fiscalUuid);
            }}
            title={row.fiscalUuid ? `UUID: ${row.fiscalUuid}` : undefined}
          >
            Ver CFDI
          </VortexButton>
        ),
      },
    ],
    [tokens]
  );

  return {
    orderColumns,
    invoiceColumns,
  };
};
