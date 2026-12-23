import {
  VortexButton,
  VortexStatusBadge,
  VortexCopyChip,
  VortexDataTableColumn,
} from '../../components/vortex';
import {
  CostCenterDto,
  AnnualBudgetDto,
  BudgetOperationalGoalDto,
} from '../../types/modular-engine';

export * from './costAccountingFinancialColumns';

export function getCostCenterColumns(): VortexDataTableColumn<CostCenterDto>[] {
  return [
    {
      key: 'code',
      header: 'Clave',
      render: (cc) => (
        <span className="font-mono font-semibold text-[var(--vtx-accentPrimary)]">
          <VortexCopyChip value={cc.code} />
        </span>
      ),
    },
    {
      key: 'name',
      header: 'Nombre Centro',
      render: (cc) => <span className="font-medium text-[var(--vtx-textPrimary)]">{cc.name}</span>,
    },
    {
      key: 'costType',
      header: 'Tipo de Costo',
      render: (cc) => (
        <span className="px-2.5 py-1 rounded-full text-xs font-semibold bg-[var(--vtx-bgSubtle)] text-[var(--vtx-accentPrimary)]">
          {cc.costType}
        </span>
      ),
    },
    {
      key: 'businessUnitName',
      header: 'Unidad de Negocio',
      render: (cc) => <span className="text-[var(--vtx-textSecondary)]">{cc.businessUnitName || 'General'}</span>,
    },
    {
      key: 'address',
      header: 'Ubicación / Sucursal',
      render: (cc) => <span className="text-[var(--vtx-textSecondary)]">{cc.address || 'Matriz'}</span>,
    },
    {
      key: 'status',
      header: 'Estatus',
      render: (cc) => <VortexStatusBadge status={cc.status} />,
    },
  ];
}

export function getAnnualBudgetColumns(
  onExecute: (b: AnnualBudgetDto) => void
): VortexDataTableColumn<AnnualBudgetDto>[] {
  return [
    {
      key: 'accountCode',
      header: 'Cuenta',
      className: 'font-mono font-medium',
    },
    {
      key: 'accountDescription',
      header: 'Descripción Cuenta',
      render: (b) => <span className="font-medium text-[var(--vtx-textPrimary)]">{b.accountDescription}</span>,
    },
    {
      key: 'costCenterCode',
      header: 'Centro Costo',
      render: (b) => <span className="text-[var(--vtx-textSecondary)]">{b.costCenterCode || 'Corporativo'}</span>,
    },
    {
      key: 'totalAnnualBudget',
      header: 'Presupuesto ($)',
      align: 'right',
      render: (b) => (
        <span className="font-mono font-semibold text-[var(--vtx-textPrimary)]">
          ${b.totalAnnualBudget.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'totalExecutedAmount',
      header: 'Ejercido Real ($)',
      align: 'right',
      render: (b) => (
        <span className="font-mono font-semibold text-[var(--vtx-accentPrimary)]">
          ${b.totalExecutedAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
    },
    {
      key: 'executionVariancePercentage',
      header: 'Variación',
      align: 'center',
      render: (b) => (
        <span
          className={`px-2 py-0.5 rounded text-xs font-mono font-bold ${
            b.executionVariancePercentage > 10
              ? 'bg-[var(--vtx-semanticCritBg)] text-[var(--vtx-semanticCritText)]'
              : b.executionVariancePercentage > 0
              ? 'bg-[var(--vtx-semanticWarnBg)] text-[var(--vtx-semanticWarnText)]'
              : 'bg-[var(--vtx-semanticOkBg)] text-[var(--vtx-semanticOkText)]'
          }`}
        >
          {b.executionVariancePercentage > 0
            ? `+${b.executionVariancePercentage}%`
            : `${b.executionVariancePercentage}%`}
        </span>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (b) => <VortexStatusBadge status={b.status} />,
    },
    {
      key: 'actions',
      header: 'Acciones',
      align: 'right',
      render: (b) => (
        <VortexButton
          variant="secondary"
          size="sm"
          onClick={() => onExecute(b)}
        >
          Aplicar Gasto
        </VortexButton>
      ),
    },
  ];
}

export function getBudgetGoalColumns(): VortexDataTableColumn<BudgetOperationalGoalDto>[] {
  return [
    {
      key: 'conceptCode',
      header: 'Código',
      className: 'font-mono font-semibold text-[var(--vtx-accentPrimary)]',
    },
    {
      key: 'conceptName',
      header: 'Nombre de Meta',
      render: (g) => <span className="font-medium text-[var(--vtx-textPrimary)]">{g.conceptName}</span>,
    },
    {
      key: 'targetCategory',
      header: 'Categoría',
      render: (g) => (
        <span className="px-2.5 py-1 rounded text-xs font-semibold bg-[var(--vtx-bgElevated)] text-[var(--vtx-textPrimary)]">
          {g.targetCategory}
        </span>
      ),
    },
    {
      key: 'unitOfMeasure',
      header: 'Unidad',
      className: 'font-mono text-[var(--vtx-textSecondary)]',
    },
    {
      key: 'annualTargetTotal',
      header: 'Objetivo Anual',
      align: 'right',
      render: (g) => (
        <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">
          {g.annualTargetTotal.toLocaleString('es-MX')}
        </span>
      ),
    },
    {
      key: 'achievedActualTotal',
      header: 'Alcanzado Real',
      align: 'right',
      render: (g) => (
        <span className="font-mono font-bold text-[var(--vtx-accentPrimary)]">
          {g.achievedActualTotal.toLocaleString('es-MX')}
        </span>
      ),
    },
    {
      key: 'compliancePercentage',
      header: 'Cumplimiento',
      align: 'center',
      render: (g) => (
        <div className="flex items-center justify-center gap-2">
          <div className="w-16 bg-[var(--vtx-bgElevated)] rounded-full h-2 overflow-hidden">
            <div
              className="bg-[var(--vtx-accentPrimary)] h-2 rounded-full"
              style={{ width: `${Math.min(100, g.compliancePercentage)}%` }}
            />
          </div>
          <span className="font-mono text-xs font-bold">{g.compliancePercentage}%</span>
        </div>
      ),
    },
    {
      key: 'status',
      header: 'Estatus',
      align: 'center',
      render: (g) => <VortexStatusBadge status={g.status} />,
    },
  ];
}
