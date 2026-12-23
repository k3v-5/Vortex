import { CreditCard } from 'lucide-react';
import {
  VortexButton,
  VortexStatusBadge,
  VortexDataGridColumn,
  VortexCopyChip,
} from '../../components/vortex';
import {
  OperatorWageScaleDto,
  OperatorWageMatrixRuleDto,
  OperatorSuaAffiliationMovementDto,
  OperatorDebtBalanceDto,
} from '../../types/modular-engine';

export const scaleColumns: VortexDataGridColumn<OperatorWageScaleDto>[] = [
  {
    key: 'code',
    header: 'Código',
    width: 150,
    render: (row) => <span className="font-mono font-bold text-[var(--vtx-semanticCryoText)]">{row.code}</span>,
  },
  {
    key: 'name',
    header: 'Nombre del Tabulador',
    width: 250,
    render: (row) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">{row.name}</div>
        <div className="text-xs text-[var(--vtx-textMuted)]">{row.description}</div>
      </div>
    ),
  },
  {
    key: 'scaleType',
    header: 'Tipo Tabulador',
    width: 140,
    render: (row) => <VortexStatusBadge status={row.scaleType} />,
  },
  {
    key: 'rulesCount',
    header: 'Reglas Activas',
    width: 120,
    align: 'center',
    render: (row) => <span className="font-mono text-[var(--vtx-textPrimary)]">{row.rulesCount}</span>,
  },
  {
    key: 'effectiveDate',
    header: 'Fecha Efectiva',
    width: 130,
    render: (row) => <span className="font-mono text-[var(--vtx-textSecondary)]">{row.effectiveDate.split('T')[0]}</span>,
  },
  {
    key: 'status',
    header: 'Estatus',
    width: 110,
    align: 'center',
    render: (row) => <VortexStatusBadge status={row.isActive ? 'ACTIVE' : 'INACTIVE'} />,
  },
];

export const ruleColumns: VortexDataGridColumn<OperatorWageMatrixRuleDto>[] = [
  {
    key: 'ruleName',
    header: 'Rango / Tramo',
    width: 220,
    render: (row) => (
      <div>
        <div className="font-semibold text-[var(--vtx-textPrimary)]">{row.ruleName}</div>
        <div className="text-xs font-mono text-[var(--vtx-textMuted)]">
          {row.minKilometers} - {row.maxKilometers} KM
        </div>
      </div>
    ),
  },
  {
    key: 'loadedRate',
    header: 'KM Cargado (Titular)',
    width: 150,
    align: 'right',
    render: (row) => (
      <span className="font-mono font-bold text-[var(--vtx-semanticOkText)]">
        ${row.loadedRatePerKmPrimaryOperator.toFixed(2)}/km
      </span>
    ),
  },
  {
    key: 'emptyRate',
    header: 'KM Vacío (Titular)',
    width: 140,
    align: 'right',
    render: (row) => (
      <span className="font-mono text-[var(--vtx-textSecondary)]">
        ${row.emptyRatePerKmPrimaryOperator.toFixed(2)}/km
      </span>
    ),
  },
  {
    key: 'surcharges',
    header: 'Sobretasas HazMat / Full',
    width: 180,
    render: (row) => (
      <div className="text-xs font-mono">
        <div className="text-[var(--vtx-semanticWarnText)]">+${row.hazMatLoadedSurchargePerKm.toFixed(2)} HazMat</div>
        <div className="text-[var(--vtx-semanticCritText)]">+${row.fullDoubleTrailerSurchargePerKm.toFixed(2)} Full</div>
      </div>
    ),
  },
  {
    key: 'border',
    header: 'Bono Transfer B1',
    width: 140,
    align: 'right',
    render: (row) => (
      <span className="font-mono text-[var(--vtx-semanticCryoText)]">
        ${row.borderTransferFixedBonus.toFixed(2)}
      </span>
    ),
  },
  {
    key: 'status',
    header: 'Estatus',
    width: 100,
    align: 'center',
    render: (row) => <VortexStatusBadge status={row.isActive ? 'ACTIVE' : 'INACTIVE'} />,
  },
];

export const suaColumns: VortexDataGridColumn<OperatorSuaAffiliationMovementDto>[] = [
  {
    key: 'employee',
    header: 'Operador / NSS',
    width: 230,
    render: (row) => (
      <div>
        <div className="font-medium text-[var(--vtx-textPrimary)]">[{row.employeeNumber}] {row.fullName}</div>
        <div className="text-xs font-mono text-[var(--vtx-textMuted)]">NSS: {row.socialSecurityNumber}</div>
      </div>
    ),
  },
  {
    key: 'movementType',
    header: 'Tipo Movimiento',
    width: 160,
    render: (row) => <VortexStatusBadge status={row.movementType} />,
  },
  {
    key: 'sbc',
    header: 'SBC Anterior ➔ Nuevo',
    width: 180,
    align: 'right',
    render: (row) => (
      <div className="font-mono text-xs">
        <div className="text-[var(--vtx-textMuted)] line-through">${row.previousContributionWageSbc.toFixed(2)}</div>
        <div className="text-[var(--vtx-semanticOkText)] font-bold">${row.newContributionWageSbc.toFixed(2)}</div>
      </div>
    ),
  },
  {
    key: 'movementDate',
    header: 'Fecha',
    width: 120,
    render: (row) => <span className="font-mono text-[var(--vtx-textSecondary)]">{row.movementDate.split('T')[0]}</span>,
  },
  {
    key: 'status',
    header: 'Estatus Envío',
    width: 140,
    align: 'center',
    render: (row) => <VortexStatusBadge status={row.status} />,
  },
];

export function buildDebtColumns(
  onOpenPaymentModal: (debt: OperatorDebtBalanceDto) => void
): VortexDataGridColumn<OperatorDebtBalanceDto>[] {
  return [
    {
      key: 'employee',
      header: 'Operador / Nómina',
      width: 180,
      render: (row) => <span className="font-mono font-bold text-[var(--vtx-textPrimary)]">[{row.employeeNumber}]</span>,
    },
    {
      key: 'debtType',
      header: 'Concepto Adeudo',
      width: 160,
      render: (row) => <VortexStatusBadge status={row.debtType} />,
    },
    {
      key: 'folioReference',
      header: 'Referencia Folio',
      width: 170,
      render: (row) => <VortexCopyChip value={row.folioReference} />,
    },
    {
      key: 'balance',
      header: 'Saldo / Original',
      width: 170,
      align: 'right',
      render: (row) => (
        <div className="font-mono text-xs">
          <div className="text-[var(--vtx-semanticCritText)] font-bold">${row.balanceRemaining.toFixed(2)}</div>
          <div className="text-[var(--vtx-textMuted)]">De: ${row.originalAmount.toFixed(2)}</div>
        </div>
      ),
    },
    {
      key: 'restructured',
      header: 'Reestructurado',
      width: 130,
      align: 'center',
      render: (row) => (
        <VortexStatusBadge
          status={row.isRestructured ? 'OK' : 'CRIT'}
          labelOverride={row.isRestructured ? 'REESTRUCTURADO' : 'PENDIENTE'}
        />
      ),
    },
    {
      key: 'actions',
      header: 'Acciones',
      width: 140,
      align: 'center',
      render: (row) => (
        <VortexButton variant="secondary" size="sm" onClick={() => onOpenPaymentModal(row)}>
          <CreditCard className="w-3.5 h-3.5 mr-1" /> Abonar
        </VortexButton>
      ),
    },
  ];
}
