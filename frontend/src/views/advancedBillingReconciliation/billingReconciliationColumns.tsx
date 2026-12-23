import { FileCheck, Ban } from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import {
  AdvancedBillingMasterInvoiceDto,
  PaymentReconciliationApplicationDto,
} from '../../types/modular-engine';

interface InvoiceColumnsProps {
  onStamp: (inv: AdvancedBillingMasterInvoiceDto) => void;
  onCancel: (inv: AdvancedBillingMasterInvoiceDto) => void;
}

export const createMasterInvoiceColumns = ({ onStamp, onCancel }: InvoiceColumnsProps) => [
  {
    key: 'folio',
    header: 'Folio',
    render: (inv: AdvancedBillingMasterInvoiceDto) => (
      <span className="font-medium text-[var(--vtx-semanticCryoText)]">
        {inv.series}-{inv.folio}
      </span>
    ),
  },
  {
    key: 'receiver',
    header: 'Receptor / Cliente',
    render: (inv: AdvancedBillingMasterInvoiceDto) => (
      <div>
        <div className="font-medium">{inv.receiverBusinessName}</div>
        <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{inv.receiverRfc}</div>
      </div>
    ),
  },
  {
    key: 'date',
    header: 'Fecha',
    render: (inv: AdvancedBillingMasterInvoiceDto) => (
      <span className="font-mono text-xs">
        {inv.invoiceDateUtc ? inv.invoiceDateUtc.substring(0, 10) : '-'}
      </span>
    ),
  },
  {
    key: 'total',
    header: 'Total',
    align: 'right' as const,
    render: (inv: AdvancedBillingMasterInvoiceDto) => (
      <span className="font-mono font-medium">
        ${Number(inv.totalAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'balance',
    header: 'Saldo Insoluto',
    align: 'right' as const,
    render: (inv: AdvancedBillingMasterInvoiceDto) => (
      <span className="font-mono font-medium text-[var(--vtx-semanticWarnText)]">
        ${Number(inv.outstandingBalanceAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center' as const,
    render: (inv: AdvancedBillingMasterInvoiceDto) => (
      <VortexStatusBadge status={inv.invoiceStatus} size="sm" />
    ),
  },
  {
    key: 'actions',
    header: 'Acciones',
    align: 'center' as const,
    render: (inv: AdvancedBillingMasterInvoiceDto) => (
      <div className="space-x-1">
        {inv.invoiceStatus === 'BORRADOR' && (
          <VortexButton
            variant="cryo"
            size="sm"
            onClick={() => onStamp(inv)}
          >
            <FileCheck className="w-3.5 h-3.5 mr-1" /> Timbrar
          </VortexButton>
        )}
        {inv.invoiceStatus === 'TIMBRADA' && (
          <VortexButton
            variant="danger"
            size="sm"
            onClick={() => onCancel(inv)}
          >
            <Ban className="w-3.5 h-3.5 mr-1" /> Cancelar
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const paymentReconciliationColumns = [
  {
    key: 'folio',
    header: 'Folio Pago',
    render: (r: PaymentReconciliationApplicationDto) => (
      <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{r.paymentComplementFolio}</span>
    ),
  },
  {
    key: 'uuid',
    header: 'UUID Fiscal REP',
    render: (r: PaymentReconciliationApplicationDto) => (
      <span className="font-mono text-xs truncate max-w-[180px]">{r.paymentUuid}</span>
    ),
  },
  {
    key: 'installment',
    header: 'Parcialidad',
    align: 'center' as const,
    render: (r: PaymentReconciliationApplicationDto) => (
      <span className="font-mono">#{r.installmentNumber}</span>
    ),
  },
  {
    key: 'prevBalance',
    header: 'Saldo Anterior',
    align: 'right' as const,
    render: (r: PaymentReconciliationApplicationDto) => (
      <span className="font-mono">
        ${Number(r.previousBalanceAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'paid',
    header: 'Monto Pagado',
    align: 'right' as const,
    render: (r: PaymentReconciliationApplicationDto) => (
      <span className="font-mono font-semibold text-[var(--vtx-semanticOkText)]">
        ${Number(r.paidAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'remaining',
    header: 'Saldo Insoluto',
    align: 'right' as const,
    render: (r: PaymentReconciliationApplicationDto) => (
      <span className="font-mono text-[var(--vtx-semanticWarnText)]">
        ${Number(r.remainingBalanceAmount).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center' as const,
    render: (r: PaymentReconciliationApplicationDto) => (
      <VortexStatusBadge status={r.reconciliationStatus} size="sm" />
    ),
  },
];
