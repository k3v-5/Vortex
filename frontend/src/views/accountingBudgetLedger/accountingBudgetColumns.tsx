import { CheckCircle2 } from 'lucide-react';
import { VortexButton, VortexDataTableColumn } from '../../components/vortex';
import {
  AccountingAnnualBudgetDto,
  AccountingPeriodBalanceRecordDto,
  SatElectronicAccountingXmlSubmissionDto,
  JournalPolicyRegenerationBatchDto
} from '../../types/modular-engine';

export const formatCurrency = (amount: number) => {
  return new Intl.NumberFormat('es-MX', { style: 'currency', currency: 'MXN' }).format(amount);
};

export const getBudgetColumns = (): VortexDataTableColumn<AccountingAnnualBudgetDto>[] => [
  {
    id: 'fiscalYear',
    header: 'Ejercicio',
    render: (b) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{b.fiscalYear}</span>,
  },
  {
    id: 'accountCode',
    header: 'Cuenta Contable',
    render: (b) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{b.accountCode}</span>,
  },
  {
    id: 'accountName',
    header: 'Descripción de Cuenta',
    render: (b) => <span className="font-medium text-[var(--vtx-textPrimary)]">{b.accountName}</span>,
  },
  {
    id: 'costCenterCode',
    header: 'Centro de Costos',
    render: (b) => <span className="font-mono text-[var(--vtx-textSecondary)]">{b.costCenterCode}</span>,
  },
  {
    id: 'totalAnnualBudget',
    header: 'Presupuesto Anual',
    align: 'right',
    render: (b) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{formatCurrency(b.totalAnnualBudget)}</span>,
  },
  {
    id: 'executedAmountYtd',
    header: 'Ejercido YTD',
    align: 'right',
    render: (b) => <span className="font-mono text-[var(--vtx-semanticOkText)]">{formatCurrency(b.executedAmountYtd)}</span>,
  },
  {
    id: 'remainingBudgetAmount',
    header: 'Remanente',
    align: 'right',
    render: (b) => <span className="font-mono text-[var(--vtx-textSecondary)]">{formatCurrency(b.remainingBudgetAmount)}</span>,
  },
  {
    id: 'executionPercentage',
    header: '% Avance',
    align: 'center',
    render: (b) => (
      <div className="flex items-center justify-center gap-1.5">
        <div className="w-16 bg-[var(--vtx-bgSubtle)] rounded-full h-2 overflow-hidden">
          <div
            className={`h-full ${b.executionPercentage > 100 ? 'bg-[var(--vtx-semanticCritText)]' : 'bg-[var(--vtx-accentPrimary)]'}`}
            style={{ width: `${Math.min(b.executionPercentage, 100)}%` }}
          />
        </div>
        <span className="font-mono text-[11px] font-bold">{b.executionPercentage.toFixed(0)}%</span>
      </div>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (b) => (
      <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
        {b.status}
      </span>
    ),
  },
];

export const getPeriodColumns = (): VortexDataTableColumn<AccountingPeriodBalanceRecordDto>[] => [
  {
    id: 'period',
    header: 'Periodo',
    render: (p) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{p.fiscalYear}-{String(p.fiscalMonth).padStart(2, '0')}</span>,
  },
  {
    id: 'accountCode',
    header: 'Cuenta Contable',
    render: (p) => <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">{p.accountCode}</span>,
  },
  {
    id: 'satGroupCode',
    header: 'Agrupador SAT',
    render: (p) => <span className="font-mono text-[var(--vtx-semanticCritText)]">{p.satGroupCode}</span>,
  },
  {
    id: 'openingBalance',
    header: 'Saldo Inicial',
    align: 'right',
    render: (p) => <span className="font-mono">{formatCurrency(p.openingBalance)}</span>,
  },
  {
    id: 'totalDebits',
    header: 'Cargos',
    align: 'right',
    render: (p) => <span className="font-mono text-[var(--vtx-semanticOkText)]">{formatCurrency(p.totalDebits)}</span>,
  },
  {
    id: 'totalCredits',
    header: 'Abonos',
    align: 'right',
    render: (p) => <span className="font-mono text-[var(--vtx-semanticCritText)]">{formatCurrency(p.totalCredits)}</span>,
  },
  {
    id: 'closingBalance',
    header: 'Saldo Final',
    align: 'right',
    render: (p) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{formatCurrency(p.closingBalance)}</span>,
  },
  {
    id: 'periodLockStatus',
    header: 'Estatus Periodo',
    align: 'center',
    render: (p) => (
      <span
        className={`px-2 py-0.5 rounded-full text-[10px] font-bold ${
          p.periodLockStatus === 'ABIERTO' ? 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]' : 'bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]'
        }`}
      >
        {p.periodLockStatus}
      </span>
    ),
  },
  {
    id: 'lockedModulesList',
    header: 'Módulos Bloqueados',
    render: (p) => <span className="text-[var(--vtx-textMuted)] font-mono text-[11px]">{p.lockedModulesList || 'Ninguno'}</span>,
  },
];

export const getXmlColumns = (
  onPreview: (item: SatElectronicAccountingXmlSubmissionDto) => void
): VortexDataTableColumn<SatElectronicAccountingXmlSubmissionDto>[] => [
  {
    id: 'submissionFolio',
    header: 'Folio Envío',
    render: (x) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{x.submissionFolio}</span>,
  },
  {
    id: 'rfc',
    header: 'RFC Emisor',
    render: (x) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">{x.rfc}</span>,
  },
  {
    id: 'period',
    header: 'Periodo',
    render: (x) => <span className="font-mono">{x.fiscalYear}-{String(x.fiscalMonth).padStart(2, '0')}</span>,
  },
  {
    id: 'documentType',
    header: 'Tipo Documento',
    render: (x) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{x.documentType.replace('_', ' ')}</span>,
  },
  {
    id: 'sendType',
    header: 'Tipo Envío',
    align: 'center',
    render: (x) => (
      <span className="px-2 py-0.5 rounded text-[10px] font-bold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textSecondary)] font-mono">
        {x.sendType === 'N' ? 'Normal' : 'Complementaria'}
      </span>
    ),
  },
  {
    id: 'totalAccountsOrPolicies',
    header: 'Cuentas / Pólizas',
    align: 'center',
    render: (x) => <span className="font-bold text-[var(--vtx-textPrimary)]">{x.totalAccountsOrPolicies}</span>,
  },
  {
    id: 'status',
    header: 'Estatus SAT',
    align: 'center',
    render: (x) => (
      <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
        {x.status}
      </span>
    ),
  },
  {
    id: 'actions',
    header: 'Acciones',
    align: 'center',
    render: (x) => (
      <VortexButton
        size="xs"
        variant="secondary"
        onClick={() => onPreview(x)}
      >
        Ver XML
      </VortexButton>
    ),
  },
];

export const getBatchColumns = (): VortexDataTableColumn<JournalPolicyRegenerationBatchDto>[] => [
  {
    id: 'batchFolio',
    header: 'Folio Lote',
    render: (b) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{b.batchFolio}</span>,
  },
  {
    id: 'operationType',
    header: 'Operación',
    render: (b) => <span className="font-semibold text-[var(--vtx-textPrimary)]">{b.operationType.replace('_', ' ')}</span>,
  },
  {
    id: 'sourceModule',
    header: 'Módulo Origen',
    render: (b) => <span className="font-mono">{b.sourceModule}</span>,
  },
  {
    id: 'period',
    header: 'Periodo',
    render: (b) => <span className="font-mono">{b.fiscalYear}-{String(b.fiscalMonth).padStart(2, '0')}</span>,
  },
  {
    id: 'totalPoliciesProcessed',
    header: 'Pólizas',
    align: 'center',
    render: (b) => <span className="font-bold text-[var(--vtx-textPrimary)]">{b.totalPoliciesProcessed}</span>,
  },
  {
    id: 'totalDebitsAmount',
    header: 'Total Cargos',
    align: 'right',
    render: (b) => <span className="font-mono text-[var(--vtx-semanticOkText)]">{formatCurrency(b.totalDebitsAmount)}</span>,
  },
  {
    id: 'totalCreditsAmount',
    header: 'Total Abonos',
    align: 'right',
    render: (b) => <span className="font-mono text-[var(--vtx-semanticCritText)]">{formatCurrency(b.totalCreditsAmount)}</span>,
  },
  {
    id: 'doubleEntry',
    header: 'Partida Doble',
    align: 'center',
    render: () => (
      <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)] flex items-center justify-center gap-1">
        <CheckCircle2 className="w-3 h-3" />
        Cuadrado
      </span>
    ),
  },
  {
    id: 'status',
    header: 'Estatus',
    align: 'center',
    render: (b) => (
      <span className="px-2 py-0.5 rounded-full text-[10px] font-bold bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]">
        {b.status}
      </span>
    ),
  },
];
