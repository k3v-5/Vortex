import {
  ArrowDownLeft,
  ArrowUpRight,
  Eye,
  Stamp,
  Ban,
} from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import {
  BankMovementSummary,
  PaymentComplementSummary,
  PaymentComplementItem,
} from './types';

interface TreasuryColumnOptions {
  tokens: any;
  onReconcileMovement?: (movement: BankMovementSummary) => void;
  onOpenMovementDetails?: (id: number) => void;
  onStampComplement?: (id: number) => void;
  onCancelComplement?: (id: number) => void;
  onOpenComplementDetails?: (id: number) => void;
}

export function getBankMovementColumns({
  tokens,
  onReconcileMovement,
  onOpenMovementDetails,
}: TreasuryColumnOptions) {
  return [
    {
      key: 'movementFolio',
      header: 'Folio',
      render: (m: BankMovementSummary) => (
        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
          {m.movementFolio}
        </span>
      ),
    },
    {
      key: 'movementDateUtc',
      header: 'Fecha',
      render: (m: BankMovementSummary) => (
        <span style={{ color: tokens.textSecondary }}>
          {new Date(m.movementDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      key: 'movementType',
      header: 'Tipo',
      render: (m: BankMovementSummary) => (
        <span
          className="inline-flex items-center gap-1 text-[11px] px-2 py-0.5 rounded-[4px] font-medium"
          style={{
            backgroundColor:
              m.movementType === 'INGRESO' ? tokens.semanticOkBg : tokens.semanticCritBg,
            color:
              m.movementType === 'INGRESO' ? tokens.semanticOkText : tokens.semanticCritText,
          }}
        >
          {m.movementType === 'INGRESO' ? (
            <ArrowDownLeft className="w-3 h-3" />
          ) : (
            <ArrowUpRight className="w-3 h-3" />
          )}
          {m.movementType}
        </span>
      ),
    },
    {
      key: 'category',
      header: 'Categoría',
      render: (m: BankMovementSummary) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {m.category}
        </span>
      ),
    },
    {
      key: 'amount',
      header: 'Importe',
      align: 'right' as const,
      render: (m: BankMovementSummary) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          ${m.amount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'concept',
      header: 'Concepto / Referencia',
      render: (m: BankMovementSummary) => (
        <div className="max-w-xs truncate">
          <div className="font-medium" style={{ color: tokens.textPrimary }}>{m.concept}</div>
          <div className="font-mono text-[11px]" style={{ color: tokens.textSecondary }}>
            Ref: {m.referenceNumber}
          </div>
        </div>
      ),
    },
    {
      key: 'beneficiary',
      header: 'Beneficiario / Cliente',
      render: (m: BankMovementSummary) => (
        <span style={{ color: tokens.textSecondary }}>
          {m.beneficiaryOrClientName || 'N/A'}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center' as const,
      render: (m: BankMovementSummary) => (
        <VortexStatusBadge status={m.isReconciled ? 'Conciliado' : 'Pendiente'} size="sm" />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right' as const,
      render: (m: BankMovementSummary) => (
        <div className="space-x-1.5 whitespace-nowrap">
          {!m.isReconciled && onReconcileMovement && (
            <VortexButton
              variant="secondary"
              size="xs"
              onClick={() => onReconcileMovement(m)}
            >
              Conciliar
            </VortexButton>
          )}
          <VortexButton
            variant="ghost"
            size="xs"
            icon={Eye}
            onClick={() => onOpenMovementDetails?.(m.id)}
          >
            Ver
          </VortexButton>
        </div>
      ),
    },
  ];
}

export function getPaymentComplementColumns({
  tokens,
  onStampComplement,
  onCancelComplement,
  onOpenComplementDetails,
}: TreasuryColumnOptions) {
  return [
    {
      key: 'folio',
      header: 'Folio / Serie',
      className: 'font-mono font-medium',
      render: (c: PaymentComplementSummary) => <span style={{ color: tokens.textPrimary }}>{c.folio}</span>,
    },
    {
      key: 'paymentDate',
      header: 'Fecha de Pago',
      render: (c: PaymentComplementSummary) => (
        <span style={{ color: tokens.textSecondary }}>
          {new Date(c.paymentDateUtc).toLocaleDateString()}
        </span>
      ),
    },
    {
      key: 'client',
      header: 'Cliente Receptor',
      render: (c: PaymentComplementSummary) => (
        <div>
          <div className="font-medium" style={{ color: tokens.textPrimary }}>
            {c.clientBusinessName}
          </div>
          <div className="font-mono text-[11px]" style={{ color: tokens.textSecondary }}>
            {c.clientRfc}
          </div>
        </div>
      ),
    },
    {
      key: 'amount',
      header: 'Monto Pagado',
      align: 'right' as const,
      render: (c: PaymentComplementSummary) => (
        <span className="font-mono font-bold" style={{ color: tokens.textPrimary }}>
          ${c.totalAmountPaid.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'method',
      header: 'Forma de Pago',
      render: (c: PaymentComplementSummary) => (
        <span style={{ color: tokens.textSecondary }}>
          {c.paymentForm === '03' ? '03 - Transferencia Electrónica' : `${c.paymentForm} - SAT`}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center' as const,
      render: (c: PaymentComplementSummary) => <VortexStatusBadge status={c.status} size="sm" />,
    },
    {
      key: 'satUuid',
      header: 'UUID Fiscal',
      render: (c: PaymentComplementSummary) => (
        <span
          className="font-mono text-[11px] max-w-xs truncate inline-block"
          style={{ color: tokens.textSecondary }}
        >
          {c.satUuid || 'Sin timbrar'}
        </span>
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right' as const,
      render: (c: PaymentComplementSummary) => (
        <div className="space-x-1.5 whitespace-nowrap">
          {c.status === 'BORRADOR' && onStampComplement && (
            <VortexButton
              variant="primary"
              size="xs"
              icon={Stamp}
              onClick={() => onStampComplement(c.id)}
            >
              Timbrar CFDI
            </VortexButton>
          )}
          {c.status === 'TIMBRADO' && onCancelComplement && (
            <VortexButton
              variant="danger"
              size="xs"
              icon={Ban}
              onClick={() => onCancelComplement(c.id)}
            >
              Cancelar
            </VortexButton>
          )}
          {onOpenComplementDetails && (
            <VortexButton
              variant="ghost"
              size="xs"
              icon={Eye}
              onClick={() => onOpenComplementDetails(c.id)}
            >
              Ver
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function getRelatedDocumentsColumns(tokens: any) {
  return [
    {
      key: 'invoice',
      header: 'Factura',
      className: 'font-mono',
      render: (doc: PaymentComplementItem) => (
        <span style={{ color: tokens.textPrimary }}>
          {doc.relatedInvoiceFolio || `ID #${doc.relatedInvoiceId}`}
        </span>
      ),
    },
    {
      key: 'installment',
      header: 'Parcialidad',
      align: 'center' as const,
      className: 'font-mono',
      render: (doc: PaymentComplementItem) => (
        <span style={{ color: tokens.textSecondary }}>#{doc.installmentNumber}</span>
      ),
    },
    {
      key: 'previousBalance',
      header: 'Saldo Anterior',
      align: 'right' as const,
      className: 'font-mono',
      render: (doc: PaymentComplementItem) => (
        <span style={{ color: tokens.textPrimary }}>
          ${doc.previousBalanceAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'paidAmount',
      header: 'Importe Pagado',
      align: 'right' as const,
      className: 'font-mono font-bold',
      render: (doc: PaymentComplementItem) => (
        <span style={{ color: tokens.accentPrimary }}>
          ${doc.paidAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'remainingBalance',
      header: 'Saldo Insoluto',
      align: 'right' as const,
      className: 'font-mono font-bold',
      render: (doc: PaymentComplementItem) => (
        <span style={{ color: tokens.textPrimary }}>
          ${doc.outstandingBalanceAmount.toLocaleString('en-US', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
  ];
}
