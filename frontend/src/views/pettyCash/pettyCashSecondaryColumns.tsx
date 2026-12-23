import {
  VortexButton,
  VortexCheckbox,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  PettyCashReplenishmentResponseDto,
  PettyCashAuditCountResponseDto,
  PettyCashTransactionResponseDto,
} from '../../types/modular-engine';
import { formatCurrency } from './pettyCashColumns';

export const getReplenishmentColumns = (
  onOpenLayout: (repId: number) => void,
  onOpenDisburse: (repId: number) => void
): VortexDataTableColumn<PettyCashReplenishmentResponseDto>[] => [
  {
    header: 'Folio Reposición',
    accessor: (rep) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{rep.replenishmentFolio}</span>,
  },
  {
    header: 'Caja Chica / Patio',
    accessor: (rep) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{rep.fundName}</div>
        <div className="text-[11px] text-[var(--vtx-textMuted)] font-mono">{rep.fundCode}</div>
      </div>
    ),
  },
  {
    header: 'Solicitante',
    accessor: (rep) => <span className="font-medium text-[var(--vtx-textSecondary)]">{rep.requestedBy}</span>,
  },
  {
    header: 'Fecha Solicitud',
    accessor: (rep) => <span className="text-[var(--vtx-textMuted)]">{new Date(rep.requestDateUtc).toLocaleDateString('es-MX')}</span>,
  },
  {
    header: 'Comprobantes',
    align: 'center',
    accessor: (rep) => <span className="font-bold text-[var(--vtx-textPrimary)]">{rep.totalExpensesCount}</span>,
  },
  {
    header: 'Monto Total',
    align: 'right',
    accessor: (rep) => (
      <span className="font-bold text-[var(--vtx-semanticOkText)] text-sm">
        {formatCurrency(rep.totalReplenishmentAmount)}
      </span>
    ),
  },
  {
    header: 'Referencia Bancaria',
    accessor: (rep) => (
      rep.bankDisbursementReference ? (
        <div>
          <div className="font-mono text-[var(--vtx-textPrimary)]">{rep.bankDisbursementReference}</div>
          <div className="text-[10px] text-[var(--vtx-textMuted)]">{rep.accountingVoucherNumber || 'Sin póliza'}</div>
        </div>
      ) : (
        <span className="text-[var(--vtx-textMuted)] italic">Pendiente dispersión</span>
      )
    ),
  },
  {
    header: 'Estado',
    align: 'center',
    accessor: (rep) => (
      <span className={`px-2 py-0.5 rounded-full text-[10px] font-semibold ${
        rep.status === 'DISPERSADA_BANCO'
          ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
          : rep.status === 'AUTORIZADA_TESORERIA'
          ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
          : rep.status === 'AUDITADA'
          ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
          : 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
      }`}>
        {rep.status.replace('_', ' ')}
      </span>
    ),
  },
  {
    header: 'Acciones',
    align: 'center',
    accessor: (rep) => (
      <div className="flex items-center justify-center gap-1.5">
        <VortexButton
          variant="ghost"
          size="xs"
          onClick={() => onOpenLayout(rep.id)}
          title="Generar Layout Bancario"
        >
          Layout
        </VortexButton>
        {rep.status !== 'DISPERSADA_BANCO' && (
          <VortexButton
            variant="primary"
            size="xs"
            onClick={() => onOpenDisburse(rep.id)}
          >
            Dispersar
          </VortexButton>
        )}
      </div>
    ),
  },
];

export const getAuditColumns = (): VortexDataTableColumn<PettyCashAuditCountResponseDto>[] => [
  {
    header: 'Folio / Fecha',
    accessor: (aud) => (
      <div>
        <div className="font-mono text-[var(--vtx-textPrimary)] font-medium">{aud.auditFolio}</div>
        <div className="text-[10px] text-[var(--vtx-textMuted)]">
          {new Date(aud.auditDateUtc).toLocaleDateString('es-MX')}
        </div>
      </div>
    ),
  },
  {
    header: 'Caja Chica',
    accessor: (aud) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{aud.fundName}</span>,
  },
  {
    header: 'Auditor Responsable',
    accessor: (aud) => <span className="text-[var(--vtx-textSecondary)]">{aud.auditorName}</span>,
  },
  {
    header: 'Efectivo Contado',
    align: 'right',
    accessor: (aud) => <span className="font-mono">{formatCurrency(aud.cashCountedAmount)}</span>,
  },
  {
    header: 'Vales Pendientes',
    align: 'right',
    accessor: (aud) => <span className="font-mono">{formatCurrency(aud.pendingVouchersAmount)}</span>,
  },
  {
    header: 'Facturas / CFDI',
    align: 'right',
    accessor: (aud) => <span className="font-mono">{formatCurrency(aud.pendingInvoicesAmount)}</span>,
  },
  {
    header: 'Total Físico',
    align: 'right',
    accessor: (aud) => <span className="font-bold text-[var(--vtx-textPrimary)]">{formatCurrency(aud.totalPhysicalBalance)}</span>,
  },
  {
    header: 'Saldo Libros',
    align: 'right',
    accessor: (aud) => <span className="font-mono text-[var(--vtx-textSecondary)]">{formatCurrency(aud.bookBalance)}</span>,
  },
  {
    header: 'Diferencia',
    align: 'right',
    accessor: (aud) => (
      <span className={`font-bold font-mono ${
        aud.differenceAmount === 0
          ? 'text-[var(--vtx-semanticOkText)]'
          : aud.differenceAmount > 0
          ? 'text-[var(--vtx-semanticCryoText)]'
          : 'text-[var(--vtx-semanticCritText)]'
      }`}>
        {formatCurrency(aud.differenceAmount)}
      </span>
    ),
  },
  {
    header: 'Resultado',
    align: 'center',
    accessor: (aud) => (
      <span className={`px-2 py-0.5 rounded-full text-[10px] font-semibold ${
        aud.auditResult === 'CUADRADA'
          ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
          : aud.auditResult === 'SOBRANTE'
          ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
          : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
      }`}>
        {aud.auditResult}
      </span>
    ),
  },
];

export const getEligibleExpenseColumns = (
  selectedTxIds: number[]
): VortexDataTableColumn<PettyCashTransactionResponseDto>[] => [
  {
    header: 'Sel',
    align: 'center',
    accessor: (t) => (
      <VortexCheckbox
        checked={selectedTxIds.includes(t.id)}
        onChange={() => {}}
      />
    ),
  },
  {
    header: 'Folio',
    accessor: (t) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{t.transactionFolio}</span>,
  },
  {
    header: 'Concepto',
    accessor: (t) => <span className="truncate max-w-xs block">{t.conceptDescription}</span>,
  },
  {
    header: 'Proveedor / Beneficiario',
    accessor: (t) => <span className="truncate max-w-xs block">{t.supplierName || t.beneficiaryName}</span>,
  },
  {
    header: 'Importe',
    align: 'right',
    accessor: (t) => <span className="font-bold text-[var(--vtx-textPrimary)]">{formatCurrency(t.totalAmount)}</span>,
  },
];

export const statementMovementColumns: VortexDataTableColumn<any>[] = [
  {
    header: 'Folio',
    accessor: (m) => <span className="font-mono font-medium text-[var(--vtx-textPrimary)]">{m.transactionFolio}</span>,
  },
  {
    header: 'Concepto',
    accessor: (m) => <span className="truncate max-w-[200px] block">{m.conceptDescription}</span>,
  },
  {
    header: 'Monto',
    align: 'right',
    accessor: (m) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{formatCurrency(m.totalAmount)}</span>,
  },
  {
    header: 'Estado',
    align: 'center',
    accessor: (m) => (
      <span className="px-1.5 py-0.5 rounded text-[10px] font-semibold bg-[var(--vtx-bgSubtle)] text-[var(--vtx-textSecondary)]">
        {m.status}
      </span>
    ),
  },
];
