import { Eye, CheckCircle, Send, DollarSign } from 'lucide-react';
import { VortexButton, VortexStatusBadge } from '../../components/vortex';
import type { CreditNoteSummary } from '../../types/modular-engine';
import type { ApplyFormState } from './creditNoteAndRepTypes';

interface NoteColumnActions {
  onOpenDetail: (id: number) => void;
  onAuthorize: (note: CreditNoteSummary) => void;
  onStamp: (note: CreditNoteSummary) => void;
  onApply: (note: CreditNoteSummary) => void;
  applyForm: ApplyFormState;
  setApplyForm: (form: ApplyFormState) => void;
}

export function getNoteColumns(actions: NoteColumnActions) {
  const { onOpenDetail, onAuthorize, onStamp, onApply, applyForm, setApplyForm } = actions;

  return [
    {
      id: 'folio',
      header: 'Folio / Serie',
      render: (note: CreditNoteSummary) => (
        <div>
          <div className="font-bold text-[var(--vtx-textPrimary)] font-mono">{note.folio}</div>
          <div className="text-xs text-[var(--vtx-textMuted)]">
            {new Date(note.createdAtUtc).toLocaleDateString()}
          </div>
        </div>
      ),
    },
    {
      id: 'customer',
      header: 'Cliente & RFC',
      render: (note: CreditNoteSummary) => (
        <div>
          <div className="font-semibold text-[var(--vtx-textPrimary)]">{note.customerName}</div>
          <div className="text-xs font-mono text-[var(--vtx-textMuted)]">{note.customerRfc}</div>
        </div>
      ),
    },
    {
      id: 'conceptType',
      header: 'Concepto SAT',
      render: (note: CreditNoteSummary) => (
        <span className="text-xs px-2 py-0.5 rounded font-medium bg-[var(--vtx-bgElevated)] bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]">
          {note.conceptType}
        </span>
      ),
    },
    {
      id: 'totalAmount',
      header: 'Monto Total',
      align: 'right' as const,
      render: (note: CreditNoteSummary) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          ${note.totalAmount.toLocaleString()} {note.currency}
        </span>
      ),
    },
    {
      id: 'availableBalance',
      header: 'Saldo Disponible',
      align: 'right' as const,
      render: (note: CreditNoteSummary) => (
        <span
          className={`font-mono font-bold ${
            note.availableBalance > 0
              ? 'text-[var(--vtx-semanticOkText)]'
              : 'text-[var(--vtx-textMuted)]'
          }`}
        >
          ${note.availableBalance.toLocaleString()}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estatus SAT',
      align: 'center' as const,
      render: (note: CreditNoteSummary) => (
        <div>
          {note.status === 'Stamped' ? (
            <VortexStatusBadge status="completed" labelOverride="Timbrada SAT" />
          ) : note.status === 'ReadyToStamp' ? (
            <VortexStatusBadge status="warning" labelOverride="Listo para Timbrar" />
          ) : (
            <VortexStatusBadge status="pending" labelOverride="Borrador" />
          )}
          {note.fiscalUuid && (
            <div
              className="text-[10px] font-mono text-[var(--vtx-textMuted)] truncate max-w-[140px] mt-1 mx-auto"
              title={note.fiscalUuid}
            >
              {note.fiscalUuid}
            </div>
          )}
        </div>
      ),
    },
    {
      id: 'approval',
      header: 'Visto Bueno',
      align: 'center' as const,
      render: (note: CreditNoteSummary) =>
        note.requiresDualApproval ? (
          note.isApproved ? (
            <span
              className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)] border border-[var(--vtx-semanticCryoBorder)]"
              title={`Aprobado por: ${note.approvedByUser}`}
            >
              ✓ Dual Aprobada
            </span>
          ) : (
            <span className="text-xs px-2 py-0.5 rounded bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)] border border-[var(--vtx-semanticCritBorder)] font-semibold animate-pulse">
              ⚠ Requiere Aprobación
            </span>
          )
        ) : (
          <span className="text-xs text-[var(--vtx-textMuted)]">Ordinaria</span>
        ),
    },
    {
      id: 'actions',
      header: 'Acciones',
      align: 'center' as const,
      render: (note: CreditNoteSummary) => (
        <div className="flex items-center justify-center gap-1.5">
          <VortexButton
            variant="ghost"
            size="xs"
            icon={Eye}
            onClick={() => onOpenDetail(note.id)}
            title="Ver Detalle y Partidas"
          />
          {note.requiresDualApproval && !note.isApproved && (
            <VortexButton
              variant="cryo"
              size="xs"
              icon={CheckCircle}
              onClick={() => onAuthorize(note)}
              title="Autorización Dual Finanzas & Dirección"
            >
              Autorizar
            </VortexButton>
          )}
          {note.status !== 'Stamped' && (
            <VortexButton
              variant="primary"
              size="xs"
              icon={Send}
              disabled={note.requiresDualApproval && !note.isApproved}
              onClick={() => onStamp(note)}
              title={
                note.requiresDualApproval && !note.isApproved
                  ? 'Requiere visto bueno dual previo'
                  : 'Timbrar CFDI 4.0 ante el SAT'
              }
            >
              Timbrar
            </VortexButton>
          )}
          {note.status === 'Stamped' && note.availableBalance > 0 && (
            <VortexButton
              variant="secondary"
              size="xs"
              icon={DollarSign}
              onClick={() => {
                onApply(note);
                setApplyForm({
                  ...applyForm,
                  amountToApply: note.availableBalance,
                });
              }}
              title="Aplicar saldo a Factura de Flete"
            >
              Aplicar
            </VortexButton>
          )}
        </div>
      ),
    },
  ];
}

export function getApplicationColumns() {
  return [
    {
      id: 'creditNote',
      header: 'Nota Crédito',
      render: (row: CreditNoteSummary) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{row.folio}</span>
      ),
    },
    {
      id: 'customer',
      header: 'Cliente',
      render: (row: CreditNoteSummary) => (
        <span className="text-[var(--vtx-textPrimary)] text-[var(--vtx-textSecondary)]">{row.customerName}</span>
      ),
    },
    {
      id: 'total',
      header: 'Total Nota',
      align: 'right' as const,
      render: (row: CreditNoteSummary) => (
        <span className="font-mono text-[var(--vtx-textMuted)]">
          ${row.totalAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'available',
      header: 'Saldo Disponible',
      align: 'right' as const,
      render: (row: CreditNoteSummary) => (
        <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
          ${row.availableBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estado',
      align: 'center' as const,
      render: (row: CreditNoteSummary) => (
        <span className="text-xs font-semibold text-[var(--vtx-textSecondary)]">{row.status}</span>
      ),
    },
    {
      id: 'approvedBy',
      header: 'Aprobado Por',
      render: (row: CreditNoteSummary) => (
        <span className="text-xs text-[var(--vtx-textMuted)]">{row.approvedByUser || '—'}</span>
      ),
    },
    {
      id: 'uuid',
      header: 'UUID Fiscal',
      render: (row: CreditNoteSummary) => (
        <span className="font-mono text-[10px] text-[var(--vtx-textMuted)] truncate max-w-[180px] inline-block">
          {row.fiscalUuid || '—'}
        </span>
      ),
    },
    {
      id: 'createdAt',
      header: 'Fecha / Hora',
      render: (row: CreditNoteSummary) => (
        <span className="text-xs text-[var(--vtx-textMuted)]">{new Date(row.createdAtUtc).toLocaleString('es-MX')}</span>
      ),
    },
  ];
}
