import { CheckCircle2, AlertTriangle } from 'lucide-react';
import { VortexButton, VortexDataTableColumn } from '../../components/vortex';
import {
  AccountingVoucherDto,
  TrialBalanceItemDto,
  ChartOfAccountDto,
} from '../../types/modular-engine';

export const getVoucherColumns = (
  onAuditVoucher: (id: number) => void
): VortexDataTableColumn<AccountingVoucherDto>[] => [
  {
    header: 'Folio Póliza',
    render: (v) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{v.folio}</span>,
  },
  {
    header: 'Tipo',
    render: (v) => (
      <span
        className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
          v.voucherType === 'INGRESO'
            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
            : v.voucherType === 'EGRESO'
            ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
            : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]'
        }`}
      >
        {v.voucherType}
      </span>
    ),
  },
  {
    header: 'Fecha',
    render: (v) => new Date(v.accountingDateUtc).toLocaleDateString(),
  },
  {
    header: 'Concepto',
    render: (v) => (
      <span className="text-[var(--vtx-textPrimary)] max-w-xs truncate block" title={v.concept}>
        {v.concept}
      </span>
    ),
  },
  {
    header: 'Total Debe',
    align: 'right',
    render: (v) => (
      <span className="font-mono">${v.totalDebit.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    header: 'Total Haber',
    align: 'right',
    render: (v) => (
      <span className="font-mono">${v.totalCredit.toLocaleString('es-MX', { minimumFractionDigits: 2 })}</span>
    ),
  },
  {
    header: 'Cuadratura',
    align: 'center',
    render: (v) =>
      v.isBalanced ? (
        <span className="inline-flex items-center gap-1 text-xs text-[var(--vtx-semanticOkText)] font-semibold bg-[var(--vtx-semanticOkBg)] px-2 py-0.5 rounded-full">
          <CheckCircle2 className="w-3.5 h-3.5" /> Exacta
        </span>
      ) : (
        <span className="inline-flex items-center gap-1 text-xs text-[var(--vtx-semanticCritText)] font-semibold bg-[var(--vtx-semanticCritBg)] px-2 py-0.5 rounded-full">
          <AlertTriangle className="w-3.5 h-3.5" /> Descuadrada
        </span>
      ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: (v) => (
      <span
        className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
          v.status === 'AUDITADA'
            ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
            : 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
        }`}
      >
        {v.status}
      </span>
    ),
  },
  {
    header: 'Acciones',
    align: 'center',
    render: (v) => (
      <VortexButton
        size="xs"
        variant="secondary"
        onClick={() => onAuditVoucher(v.id)}
      >
        Auditar SAT
      </VortexButton>
    ),
  },
];

export const trialBalanceColumns: VortexDataTableColumn<TrialBalanceItemDto>[] = [
  {
    header: 'Cuenta',
    render: (item) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{item.accountNumber}</span>,
  },
  {
    header: 'Cód. SAT',
    render: (item) => <span className="font-mono text-xs text-[var(--vtx-textMuted)]">{item.satGroupingCode}</span>,
  },
  {
    header: 'Nombre de la Cuenta',
    render: (item) => <span className="text-[var(--vtx-textPrimary)]">{item.accountName}</span>,
  },
  {
    header: 'Saldo Inicial',
    align: 'right',
    render: (item) => (
      <span className="font-mono">
        ${(item.initialDebit - item.initialCredit).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Debe ($)',
    align: 'right',
    render: (item) => (
      <span className="font-mono text-[var(--vtx-semanticOkText)]">
        ${item.periodDebit.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Haber ($)',
    align: 'right',
    render: (item) => (
      <span className="font-mono text-[var(--vtx-semanticCritText)]">
        ${item.periodCredit.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
  {
    header: 'Saldo Final',
    align: 'right',
    render: (item) => (
      <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
        ${(item.endingDebit - item.endingCredit).toLocaleString('es-MX', { minimumFractionDigits: 2 })}
      </span>
    ),
  },
];

export const accountColumns: VortexDataTableColumn<ChartOfAccountDto>[] = [
  {
    header: 'No. Cuenta',
    render: (a) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{a.accountNumber}</span>,
  },
  {
    header: 'Nombre de la Cuenta',
    render: (a) => <span className="text-[var(--vtx-textPrimary)] font-medium">{a.accountName}</span>,
  },
  {
    header: 'Cód. Agrupador SAT',
    render: (a) => <span className="font-mono text-xs text-[var(--vtx-semanticCryoText)] font-semibold">{a.satGroupingCode}</span>,
  },
  {
    header: 'Nivel',
    align: 'center',
    render: (a) => a.accountLevel,
  },
  {
    header: 'Naturaleza',
    align: 'center',
    render: (a) => (
      <span
        className={`px-2 py-0.5 rounded-full text-xs font-semibold ${
          a.nature === 'DEUDORA'
            ? 'bg-[var(--vtx-semanticCryoBg)] text-[var(--vtx-semanticCryoText)]'
            : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
        }`}
      >
        {a.nature}
      </span>
    ),
  },
  {
    header: 'Afectable',
    align: 'center',
    render: (a) =>
      a.isAffectable ? (
        <span className="text-xs text-[var(--vtx-semanticOkText)] font-semibold">Sí</span>
      ) : (
        <span className="text-xs text-[var(--vtx-textMuted)]">Acumuladora</span>
      ),
  },
  {
    header: 'Estatus',
    align: 'center',
    render: () => (
      <span className="px-2 py-0.5 bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] rounded-full text-xs font-semibold">
        Activa
      </span>
    ),
  },
];
