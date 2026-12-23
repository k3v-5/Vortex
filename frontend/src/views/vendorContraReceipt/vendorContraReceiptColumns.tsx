import {
  CheckCircle,
  XCircle,
  Eye,
} from 'lucide-react';
import {
  VortexButton,
  VortexDataTableColumn,
  VortexStatusBadge,
} from '../../components/vortex';
import {
  VendorContraReceiptDto,
  VendorContraReceiptInvoiceItemDto,
} from '../../types/modular-engine';

export const formatCurrency = (val: number | undefined): string => {
  return (val || 0).toLocaleString('es-MX', { style: 'currency', currency: 'MXN' });
};

export const getContraReceiptsColumns = (
  onViewDetail: (cr: VendorContraReceiptDto) => void,
  onApprove: (id: number) => void,
  onCancel: (id: number) => void
): VortexDataTableColumn<VendorContraReceiptDto>[] => [
  {
    header: 'Folio',
    accessor: 'contraReceiptFolio',
    render: (cr) => <span className="font-semibold text-[var(--vtx-semanticCryoText)] font-mono">{cr.contraReceiptFolio}</span>,
  },
  {
    header: 'Proveedor / RFC',
    accessor: 'vendorBusinessName',
    render: (cr) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{cr.vendorBusinessName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{cr.vendorRfc}</div>
      </div>
    ),
  },
  {
    header: 'Fecha Recepción',
    accessor: 'receptionDateUtc',
    render: (cr) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {new Date(cr.receptionDateUtc).toLocaleDateString('es-MX')}
      </span>
    ),
  },
  {
    header: 'Prog. Pago',
    accessor: 'scheduledPaymentDateUtc',
    render: (cr) => (
      <span className="text-xs text-[var(--vtx-textSecondary)]">
        {new Date(cr.scheduledPaymentDateUtc).toLocaleDateString('es-MX')}
      </span>
    ),
  },
  {
    header: 'Total',
    accessor: 'totalAmount',
    align: 'right',
    render: (cr) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(cr.totalAmount)}</span>,
  },
  {
    header: 'Saldo',
    accessor: 'balanceRemainingAmount',
    align: 'right',
    render: (cr) => <span className="font-bold text-[var(--vtx-semanticWarnText)]">{formatCurrency(cr.balanceRemainingAmount)}</span>,
  },
  {
    header: 'Estatus',
    accessor: 'status',
    align: 'center',
    render: (cr) => (
      <VortexStatusBadge
        status={
          cr.status === 'ApprovedForPayment' || cr.status === 'PaidInFull'
            ? 'active'
            : cr.status === 'Cancelled'
            ? 'inactive'
            : 'pending'
        }
        labelOverride={cr.status}
      />
    ),
  },
  {
    header: 'Acciones',
    align: 'center',
    render: (cr) => (
      <div className="flex items-center justify-center gap-1.5">
        <VortexButton
          size="xs"
          variant="ghost"
          icon={Eye}
          onClick={() => onViewDetail(cr)}
          title="Ver Detalle y Facturas"
        />
        {cr.status !== 'ApprovedForPayment' && cr.status !== 'PaidInFull' && cr.status !== 'Cancelled' && (
          <VortexButton
            size="xs"
            variant="ghost"
            icon={CheckCircle}
            onClick={() => onApprove(cr.id)}
            title="Autorizar para Pago"
          />
        )}
        {cr.status !== 'Cancelled' && cr.status !== 'PaidInFull' && (
          <VortexButton
            size="xs"
            variant="ghost"
            icon={XCircle}
            onClick={() => onCancel(cr.id)}
            title="Cancelar Contra-Recibo"
          />
        )}
      </div>
    ),
  },
];

export const getInvoicesDetailColumns = (): VortexDataTableColumn<VendorContraReceiptInvoiceItemDto>[] => [
  {
    header: 'Factura',
    render: (inv) => <span className="font-medium text-[var(--vtx-textPrimary)]">{inv.invoiceSeries} {inv.invoiceFolio}</span>,
  },
  {
    header: 'UUID SAT',
    render: (inv) => <span className="font-mono text-[var(--vtx-semanticCryoText)] text-xs">{inv.satUuid.substring(0, 16)}...</span>,
  },
  {
    header: 'Subtotal',
    align: 'right',
    render: (inv) => formatCurrency(inv.subtotal),
  },
  {
    header: 'IVA',
    align: 'right',
    render: (inv) => formatCurrency(inv.vatAmount),
  },
  {
    header: 'Total',
    align: 'right',
    render: (inv) => <span className="font-medium text-[var(--vtx-textPrimary)]">{formatCurrency(inv.totalAmount)}</span>,
  },
  {
    header: 'Saldo',
    align: 'right',
    render: (inv) => <span className="font-bold text-[var(--vtx-semanticWarnText)]">{formatCurrency(inv.pendingBalance)}</span>,
  },
];
