import { Eye, Send, FileCode, Ban, Truck } from 'lucide-react';
import type { VortexDataTableColumn } from '../../components/vortex';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type { InvoiceSummary } from '../../types/modular-engine';

export interface BillingInvoiceColumnsCallbacks {
  onOpenDetail: (id: number) => void;
  onStampInvoice: (id: number) => void;
  onViewXml: (id: number) => void;
  onCancelInvoice: (inv: InvoiceSummary) => void;
  onViewAcuse: (id: number) => void;
}

export const createBillingInvoiceColumns = ({
  onOpenDetail,
  onStampInvoice,
  onViewXml,
  onCancelInvoice,
  onViewAcuse,
}: BillingInvoiceColumnsCallbacks): VortexDataTableColumn<InvoiceSummary>[] => [
  {
    id: 'folio',
    header: 'Folio',
    render: (inv) => (
      <div>
        <span className="font-mono font-semibold text-[var(--vtx-semanticCryoText)]">
          {inv.serie}-{inv.folio}
        </span>
        {inv.uuid ? (
          <div className="text-[10px] text-[var(--vtx-textMuted)] font-mono truncate max-w-[140px]" title={inv.uuid}>
            UUID: {inv.uuid}
          </div>
        ) : (
          <div className="text-[10px] text-[var(--vtx-semanticWarnText)] font-sans">Borrador (Sin Timbrar)</div>
        )}
      </div>
    ),
  },
  {
    id: 'invoiceType',
    header: 'Tipo',
    render: (inv) => (
      <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] border border-[var(--vtx-borderStrong)]">
        {inv.invoiceType}
      </span>
    ),
  },
  {
    id: 'clientBusinessName',
    header: 'Cliente / Receptor',
    render: (inv) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)] truncate max-w-[200px]" title={inv.clientBusinessName}>
          {inv.clientBusinessName}
        </div>
        <div className="text-[10px] font-mono text-[var(--vtx-textMuted)]">{inv.clientRfc}</div>
      </div>
    ),
  },
  {
    id: 'expeditionDate',
    header: 'Expedición',
    render: (inv) => (
      <div className="text-[var(--vtx-textSecondary)]">
        {inv.issueDateUtc ? new Date(inv.issueDateUtc).toLocaleDateString() : 'N/A'}
      </div>
    ),
  },
  {
    id: 'total',
    header: 'Total',
    align: 'right',
    render: (inv) => (
      <div className="text-right">
        <div className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
          ${inv.total.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </div>
        {inv.hasCartaPorte && (
          <div className="flex items-center justify-end gap-1 text-[10px] text-[var(--vtx-semanticCryoText)] font-medium">
            <Truck className="w-3 h-3" />
            <span>Carta Porte 3.1</span>
          </div>
        )}
      </div>
    ),
  },
  {
    id: 'status',
    header: 'Estatus SAT',
    render: (inv) => <VortexStatusBadge status={inv.status} size="sm" />,
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'right',
    render: (inv) => (
      <div className="flex items-center justify-end gap-1">
        <VortexButton
          variant="ghost"
          size="sm"
          icon={Eye}
          onClick={() => onOpenDetail(inv.id)}
          title="Ver Detalle"
        />
        {inv.status === 'BORRADOR' && (
          <VortexButton
            variant="primary"
            size="sm"
            icon={Send}
            onClick={() => onStampInvoice(inv.id)}
            title="Timbrar con PAC"
          />
        )}
        {inv.uuid && (
          <VortexButton
            variant="ghost"
            size="sm"
            icon={FileCode}
            onClick={() => onViewXml(inv.id)}
            title="Ver XML CFDI"
          />
        )}
        {inv.status === 'TIMBRADO' && (
          <VortexButton
            variant="danger"
            size="sm"
            icon={Ban}
            onClick={() => onCancelInvoice(inv)}
            title="Cancelar Factura"
          />
        )}
        {inv.status === 'CANCELADO' && (
          <VortexButton
            variant="ghost"
            size="sm"
            icon={FileCode}
            onClick={() => onViewAcuse(inv.id)}
            title="Ver Acuse de Cancelación"
          />
        )}
      </div>
    ),
  },
];
