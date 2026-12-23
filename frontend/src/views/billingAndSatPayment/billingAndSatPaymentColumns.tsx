import { CheckCircle2, AlertTriangle } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
} from '../../components/vortex';
import type { VortexDataTableColumn } from '../../components/vortex';
import type {
  CreditDebitNoteDto,
  BillingConceptItemDto,
  SatPaymentMethodTermDto,
  ClientBillingSchedulePolicyDto,
  FiscalCancellationNoticeDto,
  InvoiceComplementAttachmentRecordDto,
} from '../../types/modular-engine';

export function createNotesColumns(
  onStampNote: (noteId: number) => void
): VortexDataTableColumn<CreditDebitNoteDto>[] {
  return [
    {
      header: 'Folio',
      render: (n) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{n.folio}</span>,
    },
    {
      header: 'Tipo',
      render: (n) => (
        <span
          className={`px-2 py-0.5 rounded text-xs font-medium ${
            n.noteType === 'NotaCredito'
              ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
              : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
          }`}
        >
          {n.noteType === 'NotaCredito' ? 'Nota Crédito (E)' : 'Nota Cargo (I)'}
        </span>
      ),
    },
    {
      header: 'Cliente / RFC',
      render: (n) => (
        <div>
          <div className="font-medium text-[var(--vtx-textPrimary)]">{n.customerBusinessName}</div>
          <div className="text-xs text-[var(--vtx-textMuted)] font-mono">{n.customerRfc}</div>
        </div>
      ),
    },
    {
      header: 'Factura Relacionada',
      render: (n) => (
        <div>
          <div className="text-xs font-mono">{n.relatedInvoiceFolio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">Tipo Rel: {n.cfdiRelationType}</div>
        </div>
      ),
    },
    {
      header: 'Subtotal',
      align: 'right',
      render: (n) => (
        <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)] font-mono">
          ${n.subtotal.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      header: 'Total',
      align: 'right',
      render: (n) => (
        <span className="font-semibold text-[var(--vtx-textPrimary)] font-mono">
          ${n.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {n.currency}
        </span>
      ),
    },
    {
      header: 'Estatus',
      align: 'center',
      render: (n) => (
        <VortexStatusBadge
          status={n.status === 'Timbrada' ? 'active' : n.status === 'PendienteAprobacionDual' ? 'warning' : 'neutral'}
          labelOverride={n.status}
        />
      ),
    },
    {
      header: 'Sello Digital',
      render: (n) => <VortexCopyChip value={n.digitalSealSha256} />,
    },
    {
      header: 'Acciones',
      align: 'right',
      render: (n) => (
        <div>
          {n.status !== 'Timbrada' && (
            <VortexButton
              variant="cryo"
              size="sm"
              icon={CheckCircle2}
              onClick={() => onStampNote(n.id)}
            >
              Timbrar PAC
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export const conceptsColumns: VortexDataTableColumn<BillingConceptItemDto>[] = [
  {
    header: 'Clave',
    render: (c) => <span className="font-mono font-semibold">{c.conceptCode}</span>,
  },
  {
    header: 'Descripción',
    render: (c) => <span className="text-[var(--vtx-textPrimary)]">{c.conceptName}</span>,
  },
  {
    header: 'Grupo',
    render: (c) => <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{c.conceptGroupName}</span>,
  },
  {
    header: 'ProdServ SAT',
    render: (c) => <span className="font-mono text-xs">{c.satProductServiceCode}</span>,
  },
  {
    header: 'Unidad SAT',
    render: (c) => <span className="font-mono text-xs">{c.satUnitCode}</span>,
  },
  {
    header: 'Precio Base',
    align: 'right',
    render: (c) => <span className="font-mono">${c.defaultUnitPrice.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>,
  },
  {
    header: 'Facturable Contado',
    align: 'center',
    render: (c) =>
      c.isCashBillable ? (
        <span className="text-xs text-[var(--vtx-semanticOkText)] font-medium">Sí (Contado)</span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Sólo Crédito</span>
      ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (c) => <VortexStatusBadge status={c.isActive ? 'active' : 'neutral'} labelOverride={c.isActive ? 'Activo' : 'Inactivo'} />,
  },
];

export const paymentTermsColumns: VortexDataTableColumn<SatPaymentMethodTermDto>[] = [
  {
    header: 'Clave SAT',
    render: (t) => <span className="font-mono font-bold">{t.code}</span>,
  },
  {
    header: 'Descripción',
    render: (t) => <span className="font-medium text-[var(--vtx-textPrimary)]">{t.description}</span>,
  },
  {
    header: 'Clasificación',
    render: (t) => (
      <span className="px-2 py-0.5 rounded text-xs bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)]">
        {t.termType}
      </span>
    ),
  },
  {
    header: 'Electrónico',
    align: 'center',
    render: (t) => <span>{t.isElectronic ? 'Sí' : 'No'}</span>,
  },
  {
    header: 'Comprobante Bancario',
    align: 'center',
    render: (t) => <span>{t.requiresVoucher ? 'Obligatorio' : 'Opcional'}</span>,
  },
  {
    header: 'Días Crédito',
    align: 'right',
    render: (t) => <span>{t.defaultDays} días</span>,
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (t) => <VortexStatusBadge status={t.isActive ? 'active' : 'neutral'} labelOverride={t.isActive ? 'Activo' : 'Inactivo'} />,
  },
];

export const clientPoliciesColumns: VortexDataTableColumn<ClientBillingSchedulePolicyDto>[] = [
  {
    header: 'RFC',
    render: (p) => <span className="font-mono font-bold text-xs">{p.customerRfc}</span>,
  },
  {
    header: 'Cliente / Razón Social',
    render: (p) => <span className="font-medium text-[var(--vtx-textPrimary)]">{p.customerName}</span>,
  },
  {
    header: 'Frecuencia Corte',
    render: (p) => <span>{p.billingFrequency}</span>,
  },
  {
    header: 'Timbrado Previo Mandatorio',
    render: (p) =>
      p.enforceStampBeforeDispatch ? (
        <span className="text-xs text-[var(--vtx-semanticCritText)] font-semibold flex items-center gap-1">
          <AlertTriangle className="w-3.5 h-3.5" /> Gating Activo
        </span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Permitido sin timbrar</span>
      ),
  },
  {
    header: 'Carta Porte XML',
    align: 'center',
    render: (p) => <span>{p.enforceCartaPorteXml ? 'Exigido' : 'Opcional'}</span>,
  },
  {
    header: 'Plazo Crédito',
    align: 'right',
    render: (p) => <span>{p.paymentTermsDays} días</span>,
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (p) => <VortexStatusBadge status={p.isActive ? 'active' : 'neutral'} labelOverride={p.isActive ? 'Activo' : 'Inactivo'} />,
  },
];

export const cancellationsColumns: VortexDataTableColumn<FiscalCancellationNoticeDto>[] = [
  {
    header: 'UUID Documento',
    render: (c) => <span className="font-mono text-xs">{c.documentUuid}</span>,
  },
  {
    header: 'Folio',
    render: (c) => <span className="font-medium">{c.documentFolio}</span>,
  },
  {
    header: 'Tipo',
    render: (c) => <span>{c.documentType}</span>,
  },
  {
    header: 'Motivo SAT',
    render: (c) => (
      <span className="font-mono text-xs font-semibold px-2 py-0.5 rounded bg-[var(--vtx-bgElevated)]">
        Motivo {c.cancellationReasonSatCode}
      </span>
    ),
  },
  {
    header: 'UUID Sustitución',
    render: (c) => <span className="font-mono text-xs">{c.replacementUuid || '—'}</span>,
  },
  {
    header: 'Estatus SAT',
    align: 'center',
    render: (c) => (
      <VortexStatusBadge
        status={c.cancellationStatus === 'Aceptada' || c.cancellationStatus === 'CanceladaSinAceptacion' ? 'active' : 'warning'}
        labelOverride={c.cancellationStatus}
      />
    ),
  },
  {
    header: 'Solicitante',
    render: (c) => <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{c.requestedBy}</span>,
  },
  {
    header: 'Firma Digital',
    render: (c) => <VortexCopyChip value={c.digitalSignatureHash} />,
  },
];

export const complementsColumns: VortexDataTableColumn<InvoiceComplementAttachmentRecordDto>[] = [
  {
    header: 'Factura',
    render: (comp) => <span className="font-semibold">{comp.invoiceFolio}</span>,
  },
  {
    header: 'UUID Factura',
    render: (comp) => <span className="font-mono text-xs">{comp.invoiceUuid}</span>,
  },
  {
    header: 'Contrarrecibo',
    render: (comp) => <span className="font-mono text-xs">{comp.relatedContraReceiptFolio || '—'}</span>,
  },
  {
    header: 'Tipo Complemento',
    render: (comp) => (
      <span className="px-2 py-0.5 rounded text-xs bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] font-medium">
        {comp.complementType}
      </span>
    ),
  },
  {
    header: 'Monto Aplicado',
    align: 'right',
    render: (comp) => (
      <span className="font-semibold text-[var(--vtx-textPrimary)] font-mono">
        ${comp.amountApplied.toLocaleString('es-MX', { minimumFractionDigits: 2 })} {comp.currency}
      </span>
    ),
  },
  {
    header: 'UUID Complemento',
    render: (comp) => <span className="font-mono text-xs">{comp.complementUuid || '—'}</span>,
  },
  {
    header: 'Operador / Usuario',
    render: (comp) => <span className="text-[var(--vtx-textSecondary)] text-[var(--vtx-textMuted)]">{comp.attachedBy}</span>,
  },
];
