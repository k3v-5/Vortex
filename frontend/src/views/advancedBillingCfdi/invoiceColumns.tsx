import { Send, Plus, CheckCircle2, XCircle, AlertTriangle } from 'lucide-react';
import type { VortexDataTableColumn } from '../../components/vortex';
import { VortexButton } from '../../components/vortex';
import type { BillingInvoiceMasterDto } from '../../types/modular-engine';

export interface InvoiceColumnsCallbacks {
  onStampInvoice: (invoiceId: number) => void;
  onOpenAddOrdersModal: (inv: BillingInvoiceMasterDto) => void;
  onReleaseInvoice: (invoiceId: number) => void;
  onOpenCancelModal: (inv: BillingInvoiceMasterDto) => void;
}

export const createInvoiceColumns = ({
  onStampInvoice,
  onOpenAddOrdersModal,
  onReleaseInvoice,
  onOpenCancelModal,
}: InvoiceColumnsCallbacks): VortexDataTableColumn<BillingInvoiceMasterDto>[] => [
  {
    id: 'folio',
    header: 'Folio / Serie',
    render: (inv) => (
      <div>
        <div className="font-semibold text-[var(--vtx-semanticCryoText)] font-sans">{inv.series}-{inv.folio}</div>
        {inv.fiscalUuid ? (
          <div className="text-[11px] text-[var(--vtx-textMuted)] truncate max-w-[140px]" title={inv.fiscalUuid}>
            UUID: {inv.fiscalUuid}
          </div>
        ) : (
          <div className="text-[11px] text-[var(--vtx-semanticWarnText)] font-sans">Sin Timbrar (Borrador)</div>
        )}
      </div>
    ),
  },
  {
    id: 'client',
    header: 'Cliente / Receptor',
    render: (inv) => (
      <div className="font-sans">
        <div className="text-[var(--vtx-textPrimary)] font-medium">{inv.clientBusinessName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{inv.clientRfc}</div>
      </div>
    ),
  },
  {
    id: 'method',
    header: 'Método / Uso',
    render: (inv) => (
      <div className="font-sans">
        <div className="text-[var(--vtx-textSecondary)]">{inv.paymentMethod} - {inv.paymentForm}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">Uso: {inv.cfdiUse}</div>
      </div>
    ),
  },
  {
    id: 'subtotal',
    header: 'Subtotal',
    align: 'right',
    render: (inv) => (
      <span className="font-mono text-[var(--vtx-textSecondary)]">
        ${inv.subtotalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'retentionVat',
    header: 'Ret. IVA 4%',
    align: 'right',
    render: (inv) => (
      <span className="font-mono text-[var(--vtx-semanticCritText)]">
        -${inv.retentionVatAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'total',
    header: 'Total Factura',
    align: 'right',
    render: (inv) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">
        ${inv.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (inv) => (
      <div className="font-sans">
        <span
          className={`inline-flex px-2 py-0.5 rounded-full text-xs font-medium ${
            inv.status === 'TIMBRADA'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] border border-[var(--vtx-semanticOkBorder)]'
              : inv.status === 'CANCELADA'
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)]'
              : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)] border border-[var(--vtx-semanticWarnBorder)]'
          }`}
        >
          {inv.status}
        </span>
        {inv.isRetained && (
          <div className="text-[10px] text-[var(--vtx-semanticWarnText)] mt-1 flex items-center justify-center gap-1">
            <AlertTriangle className="w-3 h-3" /> Retenida
          </div>
        )}
      </div>
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (inv) => (
      <div className="flex items-center justify-center gap-2">
        {inv.status === 'PREFACTURA' && (
          <>
            <VortexButton
              size="xs"
              variant="secondary"
              onClick={() => onStampInvoice(inv.id)}
              icon={Send}
              title="Timbrar ante el SAT"
            />
            <VortexButton
              size="xs"
              variant="secondary"
              onClick={() => onOpenAddOrdersModal(inv)}
              icon={Plus}
              title="Asociar más pedidos"
            />
          </>
        )}
        {inv.isRetained && (
          <VortexButton
            size="xs"
            variant="secondary"
            onClick={() => onReleaseInvoice(inv.id)}
            icon={CheckCircle2}
            title="Liberar retención"
          />
        )}
        {inv.status === 'TIMBRADA' && (
          <VortexButton
            size="xs"
            variant="danger"
            onClick={() => onOpenCancelModal(inv)}
            icon={XCircle}
            title="Solicitar cancelación SAT"
          />
        )}
      </div>
    ),
  },
];
