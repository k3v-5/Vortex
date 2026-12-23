import { useMemo } from 'react';
import {
  RestructuredDebtAgreement,
  PromissoryNoteInstallment,
  UncollectibleDebtWriteOff,
  RecordPromissoryNotePaymentPayload,
} from '../../types/modular-engine';
import {
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';

interface UseLegalDebtCollectionAgreementColumnsProps {
  setSelectedAgreementForAction: (a: RestructuredDebtAgreement) => void;
  setShowSuspendModal: (open: boolean) => void;
  setSelectedInstallmentForAction: (i: PromissoryNoteInstallment) => void;
  setPaymentForm: React.Dispatch<React.SetStateAction<RecordPromissoryNotePaymentPayload>>;
  setShowPaymentModal: (open: boolean) => void;
}

export function useLegalDebtCollectionAgreementColumns({
  setSelectedAgreementForAction,
  setShowSuspendModal,
  setSelectedInstallmentForAction,
  setPaymentForm,
  setShowPaymentModal,
}: UseLegalDebtCollectionAgreementColumnsProps) {
  const agreementColumns = useMemo<VortexDataTableColumn<RestructuredDebtAgreement>[]>(() => [
    {
      key: 'agreementFolio',
      header: 'Folio Convenio',
      render: (a) => <span className="font-mono font-medium">{a.agreementFolio}</span>,
    },
    {
      key: 'customerName',
      header: 'Cliente Deudor',
      render: (a) => <span className="font-semibold">{a.customerName}</span>,
    },
    {
      key: 'agreementType',
      header: 'Tipo / Juzgado',
      render: (a) => (
        <div>
          <span>{a.agreementType}</span>
          {a.courtAgreementFolio && (
            <span className="block text-[10px] text-[var(--vtx-semanticCryoText)] font-mono">Oficio: {a.courtAgreementFolio}</span>
          )}
        </div>
      ),
    },
    {
      key: 'originalTotalDebtMxn',
      header: 'Adeudo Original',
      align: 'right',
      render: (a) => (
        <span className="font-mono text-[var(--vtx-textMuted)]">
          ${a.originalTotalDebtMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'agreedDiscountQuitaMxn',
      header: 'Quita Autorizada',
      align: 'right',
      render: (a) => (
        <span className="font-mono text-[var(--vtx-semanticCritText)]">
          -${a.agreedDiscountQuitaMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'netRestructuredDebtMxn',
      header: 'Neto a Liquidar',
      align: 'right',
      render: (a) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">
          ${a.netRestructuredDebtMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'installmentsCount',
      header: 'Plazo / Cuotas',
      align: 'center',
      render: (a) => <span>{a.installmentsCount} cuotas ({a.paymentFrequency})</span>,
    },
    {
      key: 'paid',
      header: 'Pagado / Saldo',
      align: 'right',
      render: (a) => (
        <div className="font-mono text-[11px]">
          <span className="text-[var(--vtx-semanticOkText)]">${a.totalPaidMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
          <span className="block text-[var(--vtx-textMuted)]">Restan: ${a.remainingBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
        </div>
      ),
    },
    {
      key: 'status',
      header: 'Estado',
      align: 'center',
      render: (a) => (
        <VortexStatusBadge
          status={a.status === 'COMPLETED' ? 'APROBADO' : a.status === 'SUSPENDED' ? 'RECHAZADO' : 'ALERTA'}
          labelOverride={a.status}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (a) => (
        a.status === 'ACTIVE' ? (
          <VortexButton
            size="xs"
            variant="danger"
            onClick={(e) => {
              e?.stopPropagation();
              setSelectedAgreementForAction(a);
              setShowSuspendModal(true);
            }}
          >
            ⚠️ Suspender
          </VortexButton>
        ) : null
      ),
    },
  ], [setSelectedAgreementForAction, setShowSuspendModal]);

  const installmentColumns = useMemo<VortexDataTableColumn<PromissoryNoteInstallment>[]>(() => [
    {
      key: 'installmentNumber',
      header: 'No. Cuota',
      align: 'center',
      render: (i) => <span className="font-bold">#{i.installmentNumber}</span>,
    },
    {
      key: 'promissoryNoteFolio',
      header: 'Folio Pagaré',
      render: (i) => <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">{i.promissoryNoteFolio}</span>,
    },
    {
      key: 'dueDateUtc',
      header: 'Vencimiento',
      render: (i) => <span className="font-mono">{new Date(i.dueDateUtc).toLocaleDateString()}</span>,
    },
    {
      key: 'totalInstallmentAmountMxn',
      header: 'Monto Cuota MXN',
      align: 'right',
      render: (i) => (
        <span className="font-mono font-semibold">
          ${i.totalInstallmentAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'paidAmountMxn',
      header: 'Monto Pagado',
      align: 'right',
      render: (i) => (
        <span className="font-mono text-[var(--vtx-semanticOkText)]">
          ${i.paidAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'remainingBalanceMxn',
      header: 'Saldo Insoluto',
      align: 'right',
      render: (i) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticWarnText)]">
          ${i.remainingBalanceMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'bankDepositReference',
      header: 'Referencia SPEI / Banco',
      render: (i) => <span className="font-mono text-[11px] text-[var(--vtx-textMuted)]">{i.bankDepositReference || '—'}</span>,
    },
    {
      key: 'status',
      header: 'Estado',
      align: 'center',
      render: (i) => (
        <VortexStatusBadge
          status={i.status === 'PAID' ? 'APROBADO' : i.status === 'PARTIALLY_PAID' ? 'ALERTA' : 'PENDIENTE'}
          labelOverride={i.status}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'center',
      render: (i) => (
        i.status !== 'PAID' ? (
          <VortexButton
            size="xs"
            variant="primary"
            onClick={() => {
              setSelectedInstallmentForAction(i);
              setPaymentForm({
                installmentId: i.id,
                paidAmountMxn: i.remainingBalanceMxn,
                paymentDateUtc: new Date().toISOString().split('T')[0],
                bankDepositReference: '',
              });
              setShowPaymentModal(true);
            }}
          >
            💵 Aplicar Pago
          </VortexButton>
        ) : null
      ),
    },
  ], [setSelectedInstallmentForAction, setPaymentForm, setShowPaymentModal]);

  const writeOffColumns = useMemo<VortexDataTableColumn<UncollectibleDebtWriteOff>[]>(() => [
    {
      key: 'writeOffFolio',
      header: 'Folio Castigo',
      render: (w) => <span className="font-mono font-medium">{w.writeOffFolio}</span>,
    },
    {
      key: 'customerName',
      header: 'Cliente / Deudor',
      render: (w) => <span className="font-semibold">{w.customerName}</span>,
    },
    {
      key: 'invoiceFolio',
      header: 'Factura Fiscal',
      render: (w) => <span className="font-mono text-[var(--vtx-semanticCryoText)]">{w.invoiceFolio}</span>,
    },
    {
      key: 'outstandingAmountMxn',
      header: 'Monto Castigado MXN',
      align: 'right',
      render: (w) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCritText)]">
          ${w.outstandingAmountMxn.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'uncollectibleReason',
      header: 'Motivo / Fundamento LISR',
      render: (w) => <span className="max-w-xs truncate block" title={w.uncollectibleReason}>{w.uncollectibleReason}</span>,
    },
    {
      key: 'accountingJournalEntryFolio',
      header: 'Póliza Contable',
      render: (w) => <span className="font-mono text-[11px] text-[var(--vtx-textSecondary)]">{w.accountingJournalEntryFolio}</span>,
    },
    {
      key: 'authorizedByUser',
      header: 'Autorizado Por',
      render: (w) => (
        <div className="text-[11px]">
          <div>{w.authorizedByUser}</div>
          <div className="text-[var(--vtx-textMuted)]">{new Date(w.authorizedAtUtc).toLocaleDateString()}</div>
        </div>
      ),
    },
    {
      key: 'taxDeductionApproved',
      header: 'Deducción SAT',
      align: 'center',
      render: (w) => (
        <VortexStatusBadge
          status={w.taxDeductionApproved ? 'APROBADO' : 'RECHAZADO'}
          labelOverride={w.taxDeductionApproved ? 'LISR FRACC XV' : 'NO DEDUCIBLE'}
        />
      ),
    },
    {
      key: 'digitalSealSha256',
      header: 'Sello Criptográfico',
      align: 'center',
      render: (w) => (
        <span className="font-mono text-[10px] text-[var(--vtx-textMuted)] bg-[var(--vtx-bgSurface)] px-2 py-1 rounded block truncate max-w-[140px]" title={w.digitalSealSha256}>
          {w.digitalSealSha256 ? `${w.digitalSealSha256.substring(0, 16)}...` : 'N/A'}
        </span>
      ),
    },
  ], []);

  return {
    agreementColumns,
    installmentColumns,
    writeOffColumns,
  };
}
