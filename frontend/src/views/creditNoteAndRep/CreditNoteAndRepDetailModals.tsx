import {
  VortexModal,
  VortexButton,
  VortexDataTable, useVortexI18n,
} from '../../components/vortex';
import type {
  CreditNoteDetail,
  PaymentReceiptDetail,
  CreditNoteItem,
  CreditNoteApplication,
  PaymentReceiptDocRelated,
} from '../../types/modular-engine';

interface DetailCreditNoteModalProps {
  detail: CreditNoteDetail | null;
  onClose: () => void;
}

export function DetailCreditNoteModal({ detail, onClose }: DetailCreditNoteModalProps) {
  const { t } = useVortexI18n();
  if (!detail) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Nota de Crédito CFDI 4.0 • ${detail.note.folio}`}
      subtitle={`${detail.note.customerName} (${detail.note.customerRfc})`}
      maxWidthClass="max-w-3xl"
    >
      <div className="p-6 space-y-4 overflow-y-auto flex-1">
        <div className="p-3.5 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] grid grid-cols-2 sm:grid-cols-4 gap-3 text-xs">
          <div>
            <span className="text-[var(--vtx-textMuted)]">{t('Estatus:')}</span>
            <div className="font-bold text-[var(--vtx-semanticOkText)] uppercase mt-0.5">
              {detail.note.status}
            </div>
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">Monto Total:</span>
            <div className="font-mono font-bold text-[var(--vtx-textPrimary)] mt-0.5">
              ${detail.note.totalAmount.toLocaleString()} MXN
            </div>
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">Saldo Disp.:</span>
            <div className="font-mono font-bold text-[var(--vtx-semanticCryoText)] mt-0.5">
              ${detail.note.availableBalance.toLocaleString()} MXN
            </div>
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">PAC:</span>
            <div className="font-semibold text-[var(--vtx-semanticCryoText)] mt-0.5">
              {detail.note.pacProvider}
            </div>
          </div>
        </div>

        {detail.note.fiscalUuid && (
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] text-xs">
            <span className="text-[var(--vtx-textMuted)] block mb-1">Folio Fiscal Digital (UUID SAT):</span>
            <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)] select-all">
              {detail.note.fiscalUuid}
            </span>
          </div>
        )}

        <div>
          <h4 className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase tracking-wider mb-2">
            Partidas Facturadas (Conceptos)
          </h4>
          <VortexDataTable
            data={detail.items}
            columns={[
              {
                id: 'satProductCode',
                header: 'Clave SAT',
                render: (item: CreditNoteItem) => <span className="font-mono">{item.satProductCode}</span>,
              },
              {
                id: 'description',
                header: 'Descripción',
                render: (item: CreditNoteItem) => <span>{item.description}</span>,
              },
              {
                id: 'quantity',
                header: 'Cant.',
                align: 'right',
                render: (item: CreditNoteItem) => <span className="font-mono">{item.quantity}</span>,
              },
              {
                id: 'unitPrice',
                header: 'P. Unitario',
                align: 'right',
                render: (item: CreditNoteItem) => <span className="font-mono">${item.unitPrice.toLocaleString()}</span>,
              },
              {
                id: 'totalAmount',
                header: 'Total',
                align: 'right',
                render: (item: CreditNoteItem) => (
                  <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
                    ${item.totalAmount.toLocaleString()}
                  </span>
                ),
              },
            ]}
            emptyMessage="No hay partidas registradas."
          />
        </div>

        <div>
          <h4 className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase tracking-wider mb-2">
            Historial de Aplicaciones a Facturas
          </h4>
          <VortexDataTable
            data={detail.applications}
            columns={[
              {
                id: 'invoiceFolio',
                header: 'Factura Flete',
                render: (app: CreditNoteApplication) => (
                  <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{app.invoiceFolio}</span>
                ),
              },
              {
                id: 'appliedAmount',
                header: 'Monto Aplicado',
                align: 'right',
                render: (app: CreditNoteApplication) => (
                  <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
                    ${app.appliedAmount.toLocaleString()}
                  </span>
                ),
              },
              {
                id: 'remainingInvoiceBalance',
                header: 'Saldo Remanente',
                align: 'right',
                render: (app: CreditNoteApplication) => (
                  <span className="font-mono text-[var(--vtx-semanticWarnText)]">
                    ${app.remainingInvoiceBalance.toLocaleString()}
                  </span>
                ),
              },
              {
                id: 'date',
                header: 'Fecha / Usuario',
                render: (app: CreditNoteApplication) => (
                  <span className="text-[var(--vtx-textMuted)]">
                    {new Date(app.appliedAtUtc).toLocaleDateString()} por {app.appliedByUser}
                  </span>
                ),
              },
            ]}
            emptyMessage={t('No se han registrado aplicaciones de saldo a facturas aún.')}
          />
        </div>
      </div>

      <div className="px-6 py-3 bg-[var(--vtx-bgElevated)] border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] flex justify-end">
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={onClose}
        >
          
          {t('Cerrar')}
        </VortexButton>
      </div>
    </VortexModal>
  );
}

interface DetailPaymentReceiptModalProps {
  detail: PaymentReceiptDetail | null;
  onClose: () => void;
}

export function DetailPaymentReceiptModal({ detail, onClose }: DetailPaymentReceiptModalProps) {
  const { t } = useVortexI18n();
  if (!detail) return null;

  return (
    <VortexModal
      isOpen={true}
      onClose={onClose}
      title={`Recibo Electrónico de Pago REP 2.0 • ${detail.receipt.folio}`}
      subtitle={`${detail.receipt.customerName} (${detail.receipt.customerRfc})`}
      maxWidthClass="max-w-3xl"
    >
      <div className="p-6 space-y-4 overflow-y-auto flex-1">
        <div className="p-3.5 bg-[var(--vtx-bgElevated)] rounded-xl border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] grid grid-cols-2 sm:grid-cols-4 gap-3 text-xs">
          <div>
            <span className="text-[var(--vtx-textMuted)]">{t('Estatus:')}</span>
            <div className="font-bold text-[var(--vtx-semanticOkText)] uppercase mt-0.5">
              {detail.receipt.status}
            </div>
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">Total Pagado:</span>
            <div className="font-mono font-bold text-[var(--vtx-semanticOkText)] mt-0.5">
              ${detail.receipt.totalAmountPaid.toLocaleString()} MXN
            </div>
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">Fecha Pago:</span>
            <div className="font-medium text-[var(--vtx-textSecondary)] text-[var(--vtx-textPrimary)] mt-0.5">
              {detail.receipt.paymentDateUtc}
            </div>
          </div>
          <div>
            <span className="text-[var(--vtx-textMuted)]">Forma SAT:</span>
            <div className="font-semibold text-[var(--vtx-semanticCryoText)] mt-0.5">
              {detail.receipt.paymentFormSat}
            </div>
          </div>
        </div>

        {detail.receipt.fiscalUuid && (
          <div className="p-3 bg-[var(--vtx-bgElevated)] rounded-lg border border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] text-xs">
            <span className="text-[var(--vtx-textMuted)] block mb-1">Folio Fiscal Digital (UUID SAT REP 2.0):</span>
            <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)] select-all">
              {detail.receipt.fiscalUuid}
            </span>
          </div>
        )}

        <div>
          <h4 className="text-xs font-bold text-[var(--vtx-textSecondary)] uppercase tracking-wider mb-2">
            Facturas Amparadas (DoctoRelacionado)
          </h4>
          <VortexDataTable
            data={detail.relatedDocuments}
            columns={[
              {
                id: 'invoiceFolio',
                header: 'Folio Factura',
                render: (doc: PaymentReceiptDocRelated) => (
                  <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{doc.invoiceFolio}</span>
                ),
              },
              {
                id: 'uuid',
                header: 'UUID Fiscal Factura',
                render: (doc: PaymentReceiptDocRelated) => (
                  <span
                    className="font-mono text-[11px] text-[var(--vtx-textMuted)] truncate max-w-[120px] block"
                    title={doc.invoiceFiscalUuid}
                  >
                    {doc.invoiceFiscalUuid}
                  </span>
                ),
              },
              {
                id: 'installment',
                header: 'Parcialidad',
                align: 'center',
                render: (doc: PaymentReceiptDocRelated) => <span className="font-mono">{doc.installmentNumber}</span>,
              },
              {
                id: 'prevBalance',
                header: 'Saldo Anterior',
                align: 'right',
                render: (doc: PaymentReceiptDocRelated) => <span className="font-mono">${doc.previousBalanceAmount.toLocaleString()}</span>,
              },
              {
                id: 'paid',
                header: 'Abono',
                align: 'right',
                render: (doc: PaymentReceiptDocRelated) => (
                  <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
                    ${doc.paidAmount.toLocaleString()}
                  </span>
                ),
              },
              {
                id: 'remaining',
                header: 'Saldo Insoluto',
                align: 'right',
                render: (doc: PaymentReceiptDocRelated) => (
                  <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">
                    ${doc.remainingBalanceAmount.toLocaleString()}
                  </span>
                ),
              },
            ]}
            emptyMessage="No hay documentos relacionados."
          />
        </div>
      </div>

      <div className="px-6 py-3 bg-[var(--vtx-bgElevated)] border-t border-[var(--vtx-borderDefault)] border-[var(--vtx-borderStrong)] flex justify-end">
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={onClose}
        >
          
          {t('Cerrar')}
        </VortexButton>
      </div>
    </VortexModal>
  );
}
