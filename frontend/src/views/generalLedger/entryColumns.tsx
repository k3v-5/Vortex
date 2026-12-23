import type { VortexDataTableColumn } from '../../components/vortex';
import { VortexStatusBadge, VortexButton } from '../../components/vortex';
import type {
  JournalEntrySummaryDto,
  JournalEntryItemDto,
} from '../../types/modular-engine';

export interface EntryColumnsCallbacks {
  onViewDetail: (id: number) => void;
  onApply: (id: number) => void;
  onCancel: (id: number) => void;
}

export const createEntryColumns = ({
  onViewDetail,
  onApply,
  onCancel,
}: EntryColumnsCallbacks): VortexDataTableColumn<JournalEntrySummaryDto>[] => [
  {
    key: 'folio',
    header: 'Folio / Tipo',
    render: (entry: JournalEntrySummaryDto) => {
      const typeLabel =
        entry.entryType === 1
          ? 'INGRESO'
          : entry.entryType === 2
          ? 'EGRESO'
          : entry.entryType === 3
          ? 'DIARIO'
          : 'AJUSTE';
      const typeStatus =
        entry.entryType === 1 ? 'ok' : entry.entryType === 2 ? 'crit' : 'cryo';
      return (
        <div className="font-mono">
          <span className="font-bold text-[var(--vtx-textPrimary)]">{entry.folio}</span>
          <div className="mt-0.5">
            <VortexStatusBadge status={typeStatus} size="sm" labelOverride={typeLabel} />
          </div>
        </div>
      );
    },
  },
  {
    key: 'date',
    header: 'Fecha',
    render: (entry: JournalEntrySummaryDto) => (
      <span className="text-[var(--vtx-textSecondary)] text-xs font-mono">
        {new Date(entry.entryDateUtc).toLocaleDateString('es-MX')}
      </span>
    ),
  },
  {
    key: 'concept',
    header: 'Concepto / Beneficiario',
    render: (entry: JournalEntrySummaryDto) => (
      <div>
        <p className="text-[var(--vtx-textPrimary)] font-medium line-clamp-1">{entry.concept}</p>
        {entry.beneficiaryName && (
          <p className="text-xs text-[var(--vtx-textMuted)]">Beneficiario: {entry.beneficiaryName}</p>
        )}
        <span className="text-[10px] font-mono text-[var(--vtx-textMuted)]">
          Hash: {entry.cryptographicHash ? entry.cryptographicHash.substring(0, 14) : ''}...
        </span>
      </div>
    ),
  },
  {
    key: 'debits',
    header: 'Cargos (Debe)',
    align: 'right',
    render: (entry: JournalEntrySummaryDto) => (
      <span className="font-mono font-medium text-[var(--vtx-semanticOkText)]">
        ${entry.totalDebits.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'credits',
    header: 'Abonos (Haber)',
    align: 'right',
    render: (entry: JournalEntrySummaryDto) => (
      <span className="font-mono font-medium text-[var(--vtx-semanticCryoText)]">
        ${entry.totalCredits.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    key: 'balance',
    header: 'Cuadre',
    align: 'center',
    render: (entry: JournalEntrySummaryDto) => (
      <VortexStatusBadge
        status={entry.isBalanced ? 'ok' : 'crit'}
        size="sm"
        labelOverride={entry.isBalanced ? '✓ Cuadrada' : '✕ Descuadre'}
      />
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    align: 'center',
    render: (entry: JournalEntrySummaryDto) => {
      const statusType = entry.status === 2 ? 'ok' : entry.status === 3 ? 'crit' : 'warn';
      const statusText = entry.status === 2 ? 'Aplicada' : entry.status === 3 ? 'Cancelada' : 'Borrador';
      return <VortexStatusBadge status={statusType} size="sm" labelOverride={statusText} />;
    },
  },
  {
    key: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (entry: JournalEntrySummaryDto) => (
      <div className="flex items-center justify-center gap-1.5">
        <VortexButton
          variant="ghost"
          size="sm"
          onClick={() => onViewDetail(entry.id)}
          title="Ver Asientos y Comprobantes Fiscales"
        >
          Ver Detalle
        </VortexButton>
        {entry.status === 1 && (
          <VortexButton
            variant="cryo"
            size="sm"
            onClick={() => onApply(entry.id)}
            title="Aprobar y Aplicar Contablemente"
          >
            Aplicar
          </VortexButton>
        )}
        {entry.status !== 3 && (
          <VortexButton
            variant="danger"
            size="sm"
            onClick={() => onCancel(entry.id)}
            title="Cancelar Póliza"
          >
            Cancelar
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const detailItemColumns: VortexDataTableColumn<JournalEntryItemDto>[] = [
  {
    key: 'line',
    header: 'Línea',
    align: 'center',
    render: (it: JournalEntryItemDto) => (
      <span className="font-mono text-[var(--vtx-textMuted)]">{it.lineNumber}</span>
    ),
  },
  {
    key: 'account',
    header: 'Cuenta Contable',
    render: (it: JournalEntryItemDto) => (
      <span>
        <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{it.accountCode}</span> -{' '}
        {it.accountName}
      </span>
    ),
  },
  {
    key: 'concept',
    header: 'Concepto Partida',
    render: (it: JournalEntryItemDto) => (
      <span className="text-[var(--vtx-textSecondary)]">{it.lineConcept}</span>
    ),
  },
  {
    key: 'debit',
    header: 'Debe (Cargo)',
    align: 'right',
    render: (it: JournalEntryItemDto) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)] font-bold">${it.debit.toFixed(2)}</span>
    ),
  },
  {
    key: 'credit',
    header: 'Haber (Abono)',
    align: 'right',
    render: (it: JournalEntryItemDto) => (
      <span className="font-mono text-[var(--vtx-semanticCryoText)] font-bold">${it.credit.toFixed(2)}</span>
    ),
  },
];
