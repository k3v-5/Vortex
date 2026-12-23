import { Eye, Send } from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type { PaymentReceiptSummary, CollectionForecastItem } from '../../types/modular-engine';

interface ReceiptColumnActions {
  onOpenDetail: (id: number) => void;
  onStamp: (receipt: PaymentReceiptSummary) => void;
}

export function getReceiptColumns(actions: ReceiptColumnActions) {
  const { onOpenDetail, onStamp } = actions;

  return [
    {
      id: 'folio',
      header: 'Folio REP',
      render: (rep: PaymentReceiptSummary) => (
        <div>
          <div className="font-bold text-[var(--vtx-textPrimary)] font-mono">{rep.folio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            {new Date(rep.createdAtUtc).toLocaleDateString()}
          </div>
        </div>
      ),
    },
    {
      id: 'customer',
      header: 'Cliente & RFC',
      render: (rep: PaymentReceiptSummary) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{rep.customerName}</div>
          <div className="text-xs font-mono text-[var(--vtx-textMuted)]">{rep.customerRfc}</div>
        </div>
      ),
    },
    {
      id: 'paymentDetails',
      header: 'Fecha Pago & Forma SAT',
      render: (rep: PaymentReceiptSummary) => (
        <div className="text-xs">
          <div className="text-[var(--vtx-textPrimary)] text-[var(--vtx-textSecondary)] font-medium">{rep.paymentDateUtc}</div>
          <div className="text-[var(--vtx-semanticCryoText)] font-mono">
            Forma SAT: {rep.paymentFormSat === '03' ? '03 (Transferencia)' : rep.paymentFormSat}
          </div>
        </div>
      ),
    },
    {
      id: 'banks',
      header: 'Bancos & Cuentas',
      render: (rep: PaymentReceiptSummary) => (
        <div className="text-xs">
          <div className="text-[var(--vtx-textSecondary)]">
            {rep.receiverBankName
              ? `${rep.receiverBankName} - ${rep.receiverAccountOrClabe}`
              : 'Bancos Ordinarios'}
          </div>
          {rep.operationReference && (
            <div className="text-[var(--vtx-textMuted)] font-mono text-[11px]">Ref: {rep.operationReference}</div>
          )}
        </div>
      ),
    },
    {
      id: 'totalAmountPaid',
      header: 'Monto Pagado',
      align: 'right' as const,
      render: (rep: PaymentReceiptSummary) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
          ${rep.totalAmountPaid.toLocaleString()} {rep.currency}
        </span>
      ),
    },
    {
      id: 'relatedCount',
      header: 'Doctos Amparados',
      align: 'center' as const,
      render: (rep: PaymentReceiptSummary) => (
        <span className="text-xs px-2 py-0.5 rounded font-mono font-semibold bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)] text-[var(--vtx-textPrimary)]">
          {rep.relatedDocumentsCount} factura(s)
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus SAT',
      align: 'center' as const,
      render: (rep: PaymentReceiptSummary) => (
        <div>
          {rep.status === 'Stamped' ? (
            <VortexStatusBadge status="completed" labelOverride="Timbrado SAT" />
          ) : rep.status === 'PendingPac' ? (
            <VortexStatusBadge status="warning" labelOverride="En Cola PAC" />
          ) : (
            <VortexStatusBadge status="pending" labelOverride="Borrador" />
          )}
          {rep.fiscalUuid && (
            <div
              className="text-[10px] font-mono text-[var(--vtx-textMuted)] truncate max-w-[130px] mt-1 mx-auto"
              title={rep.fiscalUuid}
            >
              {rep.fiscalUuid}
            </div>
          )}
        </div>
      ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center' as const,
      render: (rep: PaymentReceiptSummary) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            variant="ghost"
            size="xs"
            icon={Eye}
            onClick={() => onOpenDetail(rep.id)}
            title="Ver Doctos Relacionados"
          />
          {rep.status !== 'Stamped' && (
            <VortexButton
              variant="primary"
              size="xs"
              icon={Send}
              onClick={() => onStamp(rep)}
              title="Timbrar REP 2.0 ante el SAT"
            >
              Timbrar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function getForecastColumns() {
  return [
    {
      id: 'invoice',
      header: 'Factura & Cliente',
      render: (item: CollectionForecastItem) => (
        <div>
          <div className="font-mono font-bold text-[var(--vtx-textPrimary)]">{item.invoiceFolio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">{item.customerName}</div>
        </div>
      ),
    },
    {
      id: 'dates',
      header: 'Emisión / Vencimiento',
      render: (item: CollectionForecastItem) => (
        <div className="text-xs">
          <div>E: {new Date(item.invoiceIssueDateUtc).toLocaleDateString()}</div>
          <div className="text-[var(--vtx-semanticWarnText)]">
            V: {new Date(item.dueDateUtc).toLocaleDateString()}
          </div>
        </div>
      ),
    },
    {
      id: 'overdueDays',
      header: 'Días Vencidos',
      align: 'center' as const,
      render: (item: CollectionForecastItem) => (
        <span
          className={`px-2 py-0.5 rounded text-xs font-semibold ${
            item.overdueDays > 30
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
              : item.overdueDays > 0
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
              : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
          }`}
        >
          {item.overdueDays > 0 ? `+${item.overdueDays} días` : 'Al corriente'}
        </span>
      ),
    },
    {
      id: 'totalInvoiceAmount',
      header: 'Total Factura',
      align: 'right' as const,
      render: (item: CollectionForecastItem) => (
        <span className="font-mono text-[var(--vtx-textSecondary)]">
          ${item.totalInvoiceAmount.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'totalAppliedCreditNotes',
      header: 'NC Aplicadas',
      align: 'right' as const,
      render: (item: CollectionForecastItem) => (
        <span className="font-mono text-[var(--vtx-semanticCritText)]">
          {item.totalAppliedCreditNotes > 0
            ? `-$${item.totalAppliedCreditNotes.toLocaleString()}`
            : '$0.00'}
        </span>
      ),
    },
    {
      id: 'totalPaidAmount',
      header: 'Pagos REP',
      align: 'right' as const,
      render: (item: CollectionForecastItem) => (
        <span className="font-mono text-[var(--vtx-semanticOkText)]">
          {item.totalPaidAmount > 0
            ? `-$${item.totalPaidAmount.toLocaleString()}`
            : '$0.00'}
        </span>
      ),
    },
    {
      id: 'currentBalance',
      header: 'Saldo Actual',
      align: 'right' as const,
      render: (item: CollectionForecastItem) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          ${item.currentBalance.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'projectedCollectionAmount',
      header: 'Proyección',
      align: 'right' as const,
      render: (item: CollectionForecastItem) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">
          ${item.projectedCollectionAmount.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'riskLevel',
      header: 'Riesgo',
      align: 'center' as const,
      render: (item: CollectionForecastItem) => (
        <VortexStatusBadge
          status={
            item.riskLevel === 'LowRisk'
              ? 'completed'
              : item.riskLevel === 'MediumRisk'
              ? 'warning'
              : 'danger'
          }
          labelOverride={item.riskLevel}
        />
      ),
    },
    {
      id: 'collectorNotes',
      header: 'Notas Gestor',
      render: (item: CollectionForecastItem) => (
        <span className="text-xs text-[var(--vtx-textMuted)] max-w-xs truncate block" title={item.collectorNotes}>
          {item.collectorNotes}
        </span>
      ),
    },
  ];
}
