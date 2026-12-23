import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type { VortexGridColumnConfig, VortexThemeTokens } from '../../components/vortex';
import type { VendorPayableInvoiceDto } from '../../types/modular-engine';

export const createInvoiceColumns = (
  tokens: VortexThemeTokens,
  onManage: (inv: VendorPayableInvoiceDto) => void
): VortexGridColumnConfig<VendorPayableInvoiceDto>[] => [
  {
    key: 'invoiceFolio',
    header: 'Folio Factura',
    width: 130,
    render: (inv) => (
      <span className="font-mono font-semibold" style={{ color: tokens.textPrimary }}>
        {inv.invoiceSeries ? `${inv.invoiceSeries}-` : ''}{inv.invoiceFolio}
      </span>
    ),
  },
  {
    key: 'vendorName',
    header: 'Proveedor / Razón Social',
    render: (inv) => (
      <div>
        <div className="font-medium" style={{ color: tokens.textPrimary }}>{inv.vendorName}</div>
        <div className="text-xs font-mono" style={{ color: tokens.textMuted }}>{inv.vendorRfc}</div>
      </div>
    ),
  },
  {
    key: 'issueDate',
    header: 'Emisión / Vencimiento',
    width: 160,
    render: (inv) => (
      <div className="text-xs">
        <div>Emisión: {new Date(inv.issueDate).toLocaleDateString()}</div>
        <div style={{ color: new Date(inv.dueDate) < new Date() && inv.currentBalance > 0 ? tokens.semanticCritText : tokens.textMuted }}>
          Vence: {new Date(inv.dueDate).toLocaleDateString()}
        </div>
      </div>
    ),
  },
  {
    key: 'totalAmount',
    header: 'Total Facturado',
    width: 140,
    render: (inv) => (
      <span className="font-mono font-medium">
        ${inv.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {inv.currency}
      </span>
    ),
  },
  {
    key: 'currentBalance',
    header: 'Saldo Pendiente',
    width: 140,
    render: (inv) => (
      <span className="font-mono font-bold" style={{ color: inv.currentBalance > 0 ? tokens.semanticWarnText : tokens.semanticOkText }}>
        ${inv.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    width: 130,
    render: (inv) => <VortexStatusBadge status={inv.status} labelOverride={inv.status} />,
  },
  {
    key: 'id',
    header: 'Acciones',
    width: 120,
    render: (inv) => (
      <VortexButton
        size="sm"
        variant="secondary"
        onClick={() => onManage(inv)}
      >
        Gestionar
      </VortexButton>
    ),
  },
];
