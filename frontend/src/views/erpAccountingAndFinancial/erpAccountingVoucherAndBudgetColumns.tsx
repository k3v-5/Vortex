import {
  InProcessAccountingVoucherDto,
  CorporateBudgetPlanningDto,
} from '../../types/modular-engine';
import {
  VortexDataTableColumn,
  VortexButton,
  VortexStatusBadge,
} from '../../components/vortex';

export function getVouchersColumns(
  onPostVoucher: (v: InProcessAccountingVoucherDto) => void
): VortexDataTableColumn<InProcessAccountingVoucherDto>[] {
  return [
    {
      header: 'Folio Póliza',
      key: 'voucherFolio',
      render: (v) => <span className="font-mono font-bold text-[var(--vtx-accentPrimary)]">{v.voucherFolio}</span>,
    },
    {
      header: 'Tipo',
      key: 'voucherType',
      render: (v) => (
        <span className="px-2 py-0.5 rounded text-xs bg-[var(--vtx-bgElevated)] border border-[var(--vtx-borderDefault)]">
          {v.voucherType}
        </span>
      ),
    },
    {
      header: 'Fecha',
      key: 'voucherDateUtc',
      render: (v) => <span className="text-xs">{new Date(v.voucherDateUtc).toLocaleDateString()}</span>,
    },
    {
      header: 'Concepto General',
      key: 'conceptDescription',
      render: (v) => <span className="text-[var(--vtx-textPrimary)] max-w-xs truncate block">{v.conceptDescription}</span>,
    },
    {
      header: 'Cargos (MXN)',
      key: 'totalDebitMxn',
      align: 'right',
      render: (v) => <span className="font-mono font-medium">${v.totalDebitMxn.toLocaleString()}</span>,
    },
    {
      header: 'Abonos (MXN)',
      key: 'totalCreditMxn',
      align: 'right',
      render: (v) => <span className="font-mono font-medium">${v.totalCreditMxn.toLocaleString()}</span>,
    },
    {
      header: 'Balance',
      key: 'isBalanced',
      align: 'center',
      render: (v) => (
        <span className={`px-2 py-0.5 rounded text-xs font-semibold ${v.isBalanced ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'}`}>
          {v.isBalanced ? 'Cuadrada' : 'Descuadrada'}
        </span>
      ),
    },
    {
      header: 'Estatus',
      key: 'status',
      align: 'center',
      render: (v) => <VortexStatusBadge status={v.status} />,
    },
    {
      header: 'Acción',
      key: 'actions',
      align: 'right',
      render: (v) => (
        <>
          {v.status === 'EN_PROCESO' && v.isBalanced && (
            <VortexButton
              variant="cryo"
              size="sm"
              onClick={() => onPostVoucher(v)}
            >
              Afectar
            </VortexButton>
          )}
          {v.status === 'APLICADA' && (
            <span className="text-xs text-[var(--vtx-semanticOkText)] font-medium">Contabilizada</span>
          )}
        </>
      ),
    },
  ];
}

export const budgetsColumns: VortexDataTableColumn<CorporateBudgetPlanningDto>[] = [
  {
    header: 'Ejercicio',
    key: 'fiscalYear',
    render: (b) => <span className="font-mono font-bold text-[var(--vtx-accentPrimary)]">{b.fiscalYear}</span>,
  },
  {
    header: 'Cuenta Contable',
    key: 'accountCode',
    render: (b) => <span className="font-mono">{b.accountCode}</span>,
  },
  {
    header: 'Centro Costo',
    key: 'costCenterCode',
    render: (b) => <span className="font-mono font-semibold">{b.costCenterCode}</span>,
  },
  {
    header: 'Presupuesto Asignado',
    key: 'allocatedBudgetMxn',
    align: 'right',
    render: (b) => <span className="font-mono font-medium">${b.allocatedBudgetMxn.toLocaleString()}</span>,
  },
  {
    header: 'Presupuesto Ejercido',
    key: 'executedBudgetMxn',
    align: 'right',
    render: (b) => <span className="font-mono font-medium text-[var(--vtx-semanticOkText)]">${b.executedBudgetMxn.toLocaleString()}</span>,
  },
  {
    header: 'Disponible',
    key: 'remainingBudgetMxn',
    align: 'right',
    render: (b) => <span className="font-mono font-bold text-[var(--vtx-accentPrimary)]">${b.remainingBudgetMxn.toLocaleString()}</span>,
  },
  {
    header: 'Variación %',
    key: 'variancePercentage',
    align: 'center',
    render: (b) => (
      <span className={`px-2 py-0.5 rounded text-xs ${b.variancePercentage > 90 ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]' : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'}`}>
        {b.variancePercentage.toFixed(1)}%
      </span>
    ),
  },
  {
    header: 'Notas',
    key: 'notes',
    render: (b) => <span className="text-xs text-[var(--vtx-textSecondary)] max-w-xs truncate block">{b.notes}</span>,
  },
];
