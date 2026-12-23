import {
  VortexStatusBadge,
  type VortexDataTableColumn,
} from '../../components/vortex';
import type {
  SavingsWorkerAccountDto,
  SavingsAndLoansContributionDto,
  SavingsAndLoansPaymentDto,
  AgreementVehicleRateDto,
} from './savingsAndLoansTypes';

export function getAccountColumns(tokens: any): VortexDataTableColumn<SavingsWorkerAccountDto>[] {
  return [
    {
      id: 'workerNumber',
      header: 'Expediente',
      accessor: 'workerNumber',
      render: (a: SavingsWorkerAccountDto) => (
        <span className="font-mono font-medium" style={{ color: tokens.textPrimary }}>
          {a.workerNumber}
        </span>
      ),
    },
    {
      id: 'workerFullName',
      header: 'Trabajador / Operador',
      accessor: 'workerFullName',
      render: (a: SavingsWorkerAccountDto) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {a.workerFullName}
        </span>
      ),
    },
    {
      id: 'biweeklyContributionAmount',
      header: 'Aportación Quincenal',
      accessor: 'biweeklyContributionAmount',
      render: (a: SavingsWorkerAccountDto) => (
        <span className="font-medium text-[var(--vtx-semanticOkText)]">
          ${a.biweeklyContributionAmount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'totalContributed',
      header: 'Total Aportado',
      accessor: 'totalContributed',
      render: (a: SavingsWorkerAccountDto) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          ${a.totalContributed.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'totalYieldEarned',
      header: 'Rendimientos',
      accessor: 'totalYieldEarned',
      render: (a: SavingsWorkerAccountDto) => (
        <span className="font-medium text-[var(--vtx-semanticCryoText)]">
          +${a.totalYieldEarned.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'currentBalance',
      header: 'Saldo Actual',
      accessor: 'currentBalance',
      render: (a: SavingsWorkerAccountDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${a.currentBalance.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'beneficiary',
      header: 'Beneficiario',
      render: (a: SavingsWorkerAccountDto) => (
        <div className="text-xs">
          <span className="block" style={{ color: tokens.textPrimary }}>{a.beneficiaryName}</span>
          <span className="text-[var(--vtx-textMuted)]">({a.beneficiaryRelationship})</span>
        </div>
      ),
    },
    {
      id: 'status',
      header: 'Estatus',
      accessor: 'status',
      render: (a: SavingsWorkerAccountDto) => (
        <VortexStatusBadge status={a.status === 'ACTIVO' ? 'ACTIVA' : 'INACTIVA'} />
      ),
      className: 'text-center',
    },
  ];
}

export function getContributionColumns(tokens: any): VortexDataTableColumn<SavingsAndLoansContributionDto>[] {
  return [
    {
      id: 'contributionDate',
      header: 'Fecha',
      render: (c: SavingsAndLoansContributionDto) => (
        <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
          {c.contributionDate.slice(0, 10)}
        </span>
      ),
    },
    {
      id: 'payrollPeriodCode',
      header: 'Periodo Nómina',
      render: (c: SavingsAndLoansContributionDto) => (
        <span className="font-mono text-xs font-semibold text-[var(--vtx-semanticCryoText)]">
          {c.payrollPeriodCode || 'N/A'}
        </span>
      ),
    },
    {
      id: 'contributionType',
      header: 'Tipo',
      render: (c: SavingsAndLoansContributionDto) => (
        <span className="text-xs uppercase" style={{ color: tokens.textSecondary }}>
          {c.contributionType.replace('_', ' ')}
        </span>
      ),
    },
    {
      id: 'amount',
      header: 'Monto Retenido',
      accessor: 'amount',
      render: (c: SavingsAndLoansContributionDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${c.amount.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'notes',
      header: 'Notas / Justificación',
      render: (c: SavingsAndLoansContributionDto) => (
        <span className="text-xs" style={{ color: tokens.textSecondary }}>
          {c.notes || 'Deducción de nómina'}
        </span>
      ),
    },
    {
      id: 'status',
      header: 'Estado',
      accessor: 'status',
      render: (c: SavingsAndLoansContributionDto) => (
        <VortexStatusBadge status={c.status === 'APLICADO' ? 'COMPLETADO' : 'PENDIENTE'} />
      ),
      className: 'text-center',
    },
  ];
}

export function getPaymentColumns(tokens: any): VortexDataTableColumn<SavingsAndLoansPaymentDto>[] {
  return [
    {
      id: 'paymentDate',
      header: 'Fecha',
      render: (p: SavingsAndLoansPaymentDto) => (
        <span className="font-mono text-xs" style={{ color: tokens.textSecondary }}>
          {p.paymentDate.slice(0, 10)}
        </span>
      ),
    },
    {
      id: 'paymentMethod',
      header: 'Método',
      render: (p: SavingsAndLoansPaymentDto) => (
        <span className="text-xs" style={{ color: tokens.textPrimary }}>
          {p.paymentMethod.replace('_', ' ')}
        </span>
      ),
    },
    {
      id: 'principalAmountPaid',
      header: 'Capital',
      accessor: 'principalAmountPaid',
      render: (p: SavingsAndLoansPaymentDto) => (
        <span className="text-xs" style={{ color: tokens.textPrimary }}>
          ${p.principalAmountPaid.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'interestAmountPaid',
      header: 'Interés',
      accessor: 'interestAmountPaid',
      render: (p: SavingsAndLoansPaymentDto) => (
        <span className="text-xs text-[var(--vtx-semanticWarnText)]">
          ${p.interestAmountPaid.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'totalAmountPaid',
      header: 'Total Pagado',
      accessor: 'totalAmountPaid',
      render: (p: SavingsAndLoansPaymentDto) => (
        <span className="text-xs font-bold text-[var(--vtx-semanticOkText)]">
          ${p.totalAmountPaid.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'status',
      header: 'Estado',
      accessor: 'status',
      render: (p: SavingsAndLoansPaymentDto) => (
        <VortexStatusBadge status={p.status === 'APLICADO' ? 'COMPLETADO' : 'PENDIENTE'} />
      ),
      className: 'text-center',
    },
  ];
}

export function getRateColumns(tokens: any): VortexDataTableColumn<AgreementVehicleRateDto>[] {
  return [
    {
      id: 'category',
      header: 'Categoría',
      render: (r: AgreementVehicleRateDto) => (
        <span className="font-medium" style={{ color: tokens.textPrimary }}>
          {r.vehicleCategoryName} ({r.vehicleCategoryCode})
        </span>
      ),
    },
    {
      id: 'agreedRate',
      header: 'Tarifa Acordada',
      accessor: 'agreedRate',
      render: (r: AgreementVehicleRateDto) => (
        <span className="font-bold text-[var(--vtx-semanticOkText)]">
          ${r.agreedRate.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'overtimeRatePerHour',
      header: 'Hora Extra',
      accessor: 'overtimeRatePerHour',
      render: (r: AgreementVehicleRateDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          ${r.overtimeRatePerHour.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'maneuverCost',
      header: 'Maniobra',
      accessor: 'maneuverCost',
      render: (r: AgreementVehicleRateDto) => (
        <span className="text-[var(--vtx-textSecondary)]">
          ${r.maneuverCost.toLocaleString('es-MX', { minimumFractionDigits: 2 })}
        </span>
      ),
      className: 'text-right',
    },
    {
      id: 'status',
      header: 'Estado',
      accessor: 'status',
      render: (r: AgreementVehicleRateDto) => (
        <VortexStatusBadge status={r.status === 'ACTIVO' ? 'ACTIVO' : 'INACTIVO'} />
      ),
      className: 'text-center',
    },
  ];
}
